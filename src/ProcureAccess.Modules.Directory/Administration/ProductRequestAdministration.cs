// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.Platform.Contracts.Email;

namespace ProcureAccess.Modules.Directory.Administration;

/// <summary>
/// What a PlatformAdmin does with the product requests of Flow D (SPEC R-ADM-02, R-CTR-04;
/// ARCHITECTURE §5.5, §7.2, ADR-005; S81, S8-22a): list the open ones, accept one — the product
/// is created — or reject it with a reason. The requester is told by e-mail, and every decision
/// is stored in the administration log in the same save.
/// </summary>
/// <remarks>
/// <para><b>Accepting never links.</b> The list shows the products the identity resolver offers
/// for the proposed name (PUB-07), so the administrator sees a product that is there already
/// before deciding; accepting then always creates a new identity (owner decision S8-22 3 (a)). A
/// product that is listed already is a reason to reject.</para>
/// <para><b>The one product without an entry.</b> An accepted product exists before anybody wrote
/// about it — the exception to ADR-005 that Flow D needs. The search and the product page do not
/// show it until its first visible entry; the report form reads it through
/// <c>ProductIdentityEndpoint</c>.</para>
/// <para><b>The e-mail follows the decision</b> (owner decision 6 (a)): the decision is saved
/// first and stands when the e-mail cannot be sent or the account is gone; the answer then says
/// that the requester was not told.</para>
/// </remarks>
internal sealed class ProductRequestAdministration(
    DirectoryDbContext db,
    ProductIdentityResolver resolver,
    IAccountContact contact,
    IEmailSender emails,
    TimeProvider time,
    ILogger<ProductRequestAdministration> logger)
{
    /// <summary>The most open requests one answer lists; <see cref="OpenProductRequestsResponse.Total"/> says how many there are.</summary>
    public const int PageSize = 50;

    /// <summary>The oldest open requests first, each with the products the resolver offers for its name.</summary>
    public async Task<OpenProductRequestsResponse> ListOpenAsync(CancellationToken cancellationToken)
    {
        var open = db.ProductIdentityRequests.AsNoTracking().Where(r => r.State == ProductIdentityRequestState.Open);
        var total = await open.CountAsync(cancellationToken);
        var page = await open.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).Take(PageSize).ToListAsync(cancellationToken);

        // One resolver query per listed request: the page is small and only an administrator reads it.
        var requests = new List<OpenProductRequestResponse>(page.Count);
        foreach (var request in page)
        {
            var matches = await resolver.FindMatchesAsync(request.ProposedName, request.ProposedVendor, cancellationToken);
            requests.Add(new OpenProductRequestResponse(
                request.Id,
                request.ProposedName,
                request.ProposedVendor,
                request.ProposedWebsiteUrl,
                request.CreatedAt,
                [.. matches.Select(m => new IdentityMatchResponse(m.ProductId, m.Name, m.VendorName, m.WebsiteUrl))]));
        }

        return new OpenProductRequestsResponse(total, requests);
    }

    /// <summary>Creates the proposed product, closes the request and tells the requester where to write the report.</summary>
    public async Task<ProductRequestDecision> AcceptAsync(Guid requestId, string administratorUserId, CancellationToken cancellationToken)
    {
        var request = await db.ProductIdentityRequests.SingleOrDefaultAsync(r => r.Id == requestId, cancellationToken);
        if (Refused(request) is { } refused)
        {
            return refused;
        }

        var product = resolver.Create(request!.ProposedName, request.ProposedVendor, request.ProposedWebsiteUrl);
        request.Accept();
        db.AdministrationLog.Add(AdministrationLogEntry.RequestAccepted(request.Id, product.Id, administratorUserId, time.GetUtcNow()));
        if (!await SaveDecisionAsync(cancellationToken))
        {
            return new ProductRequestDecision(ProductRequestOutcome.AlreadyDecided);
        }

        var link = contact.ClientPage(ExperienceReportPagePath(product.Id));
        var notified = await NotifyAsync(
            request, address => new ProductRequestAcceptedEmail(address, product.Name, link), cancellationToken);
        return new ProductRequestDecision(ProductRequestOutcome.Done, notified, product.Id);
    }

    /// <summary>Closes the request and sends <paramref name="reason"/> to the requester; no product is created.</summary>
    public async Task<ProductRequestDecision> RejectAsync(
        Guid requestId, string reason, string administratorUserId, CancellationToken cancellationToken)
    {
        var request = await db.ProductIdentityRequests.SingleOrDefaultAsync(r => r.Id == requestId, cancellationToken);
        if (Refused(request) is { } refused)
        {
            return refused;
        }

        request!.Reject();
        db.AdministrationLog.Add(AdministrationLogEntry.RequestRejected(request.Id, reason, administratorUserId, time.GetUtcNow()));
        if (!await SaveDecisionAsync(cancellationToken))
        {
            return new ProductRequestDecision(ProductRequestOutcome.AlreadyDecided);
        }

        var notified = await NotifyAsync(
            request, address => new ProductRequestRejectedEmail(address, request.ProposedName, reason), cancellationToken);
        return new ProductRequestDecision(ProductRequestOutcome.Done, notified);
    }

    /// <summary>The page of the client that writes an experience report about a product (S51, <c>/produkte/:id/erfahrungsbericht</c>).</summary>
    internal static string ExperienceReportPagePath(Guid productId) => $"/produkte/{productId}/erfahrungsbericht";

    private static ProductRequestDecision? Refused(ProductIdentityRequest? request) => request switch
    {
        null => new ProductRequestDecision(ProductRequestOutcome.NotFound),
        { State: not ProductIdentityRequestState.Open } => new ProductRequestDecision(ProductRequestOutcome.AlreadyDecided),
        _ => null,
    };

    /// <summary>
    /// Saves the decision with its log row; <c>false</c> when another administrator decided the
    /// request in between — its state is the concurrency token, so nothing of this save is stored.
    /// </summary>
    private async Task<bool> SaveDecisionAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    /// <summary>Whether the requester was told. Logged with the request only — never an address (PRV-11).</summary>
    private async Task<bool> NotifyAsync(
        ProductIdentityRequest request, Func<string, EmailMessage> compose, CancellationToken cancellationToken)
    {
        var address = await contact.FindEmailAddressAsync(request.RequestedByUserId, cancellationToken);
        if (address is null)
        {
            logger.LogInformation("The account behind product request {RequestId} is gone; no e-mail was sent.", request.Id);
            return false;
        }

        try
        {
            await emails.SendAsync(compose(address), cancellationToken);
            return true;
        }
        catch (EmailDeliveryException)
        {
            logger.LogWarning("The e-mail about the decided product request {RequestId} could not be sent.", request.Id);
            return false;
        }
    }
}

/// <summary>How a decision ended.</summary>
internal enum ProductRequestOutcome
{
    Done,
    NotFound,
    AlreadyDecided,
}

/// <param name="RequesterNotified">Whether the e-mail to the requester was sent; meaningful for <see cref="ProductRequestOutcome.Done"/>.</param>
/// <param name="SoftwareProductId">The product an acceptance created.</param>
internal sealed record ProductRequestDecision(ProductRequestOutcome Outcome, bool RequesterNotified = false, Guid? SoftwareProductId = null);
