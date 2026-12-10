// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Directory.Administration;

/// <summary>
/// The product requests on S81 (SPEC R-ADM-02, §8.29; ARCHITECTURE §7.2; TEN-06; S8-22a), below
/// <c>/api/v1/admin</c>: <c>GET product-identity-requests</c>, <c>POST …/{id}/accept</c> and
/// <c>POST …/{id}/reject</c>. The group requires the role PlatformAdmin
/// (<c>IdentityAccessPolicies.PlatformAdmin</c>); antiforgery by the middleware; every answer
/// leaves with the platform's <c>no-store</c>.
/// </summary>
/// <remarks>
/// Nothing of the requester is in an answer: the list names the proposal and its date, as
/// <c>admin.requests.item</c> shows it.
/// </remarks>
internal static partial class ProductRequestAdminEndpoints
{
    public const string ListPath = "/product-identity-requests";

    /// <summary>Without a route constraint, like every write endpoint: an id that is no GUID answers 400 <c>validation</c>, not 404 (API-01).</summary>
    public const string AcceptPath = "/product-identity-requests/{id}/accept";

    public const string RejectPath = "/product-identity-requests/{id}/reject";

    /// <summary>The query parameter of the list; <c>open</c> is its only value (ARCHITECTURE §7.2).</summary>
    public const string StateParameter = "state";

    private const string OpenState = "open";

    private const string ReasonField = "reason";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet(ListPath, ListAsync)
            .WithName("ListProductIdentityRequests")
            .WithSummary("The open product requests, the oldest first, each with the stored products of a similar name")
            .WithDescription(
                "PlatformAdmin. At most 50 requests; total counts all open ones. matches are the products the identity " +
                "resolver offers for the proposed name — look at them before accepting, because accepting always creates a " +
                "new product. Nothing of the requester is returned. state may be omitted or 'open'. 400 validation at state; 401; 403.")
            .Produces<OpenProductRequestsResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        routes.MapPost(AcceptPath, AcceptAsync)
            .WithName("AcceptProductIdentityRequest")
            .WithSummary("Accepts a product request: creates the product and e-mails the requester the link to the experience report")
            .WithDescription(
                "PlatformAdmin. No body. 200 with softwareProductId and requesterNotified — false when the e-mail could not " +
                "be sent or the account is gone; the acceptance stands. The action is stored with user and time. " +
                "400 antiforgery; 401; 403; 404 not-found; 409 conflict for a request that is decided already.")
            .Produces<AcceptedProductRequestResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        routes.MapPost(RejectPath, RejectAsync)
            .WithName("RejectProductIdentityRequest")
            .WithSummary("Rejects a product request with a reason, which is e-mailed to the requester")
            .WithDescription(
                "PlatformAdmin. Body { reason }: required, at most 1 000 characters; line breaks and runs of white space " +
                "become one space, because the reason is one paragraph of the e-mail. 200 with requesterNotified — false when " +
                "the e-mail could not be sent or the account is gone; the rejection stands. The action is stored with user, " +
                "time and reason. 400 validation at reason; 400 antiforgery; 401; 403; 404 not-found; 409 conflict for a " +
                "request that is decided already.")
            .Accepts<RejectProductRequestBody>("application/json")
            .Produces<RejectedProductRequestResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> ListAsync(
        HttpContext context, ProductRequestAdministration administration, CancellationToken cancellationToken)
    {
        if (context.Request.Query.TryGetValue(StateParameter, out var state)
            && (state.Count != 1 || !string.Equals(state[0], OpenState, StringComparison.Ordinal)))
        {
            return Invalid(StateParameter, "Only 'open' requests are listed.");
        }

        return TypedResults.Ok(await administration.ListOpenAsync(cancellationToken));
    }

    private static async Task<IResult> AcceptAsync(
        Guid id, ClaimsPrincipal user, ProductRequestAdministration administration, CancellationToken cancellationToken)
    {
        var decision = await administration.AcceptAsync(id, UserIdOf(user), cancellationToken);
        return Refusal(decision)
            ?? TypedResults.Ok(new AcceptedProductRequestResponse(decision.SoftwareProductId!.Value, decision.RequesterNotified));
    }

    private static async Task<IResult> RejectAsync(
        Guid id,
        RejectProductRequestBody body,
        ClaimsPrincipal user,
        ProductRequestAdministration administration,
        CancellationToken cancellationToken)
    {
        var (reason, error) = ReadReason(body);
        if (error is not null)
        {
            return Invalid(ReasonField, error);
        }

        var decision = await administration.RejectAsync(id, reason!, UserIdOf(user), cancellationToken);
        return Refusal(decision) ?? TypedResults.Ok(new RejectedProductRequestResponse(decision.RequesterNotified));
    }

    /// <summary>
    /// The reason as it is stored and mailed — trimmed, every run of white space (a line break
    /// too) one space — or what is wrong with it.
    /// </summary>
    internal static (string? Reason, string? Error) ReadReason(RejectProductRequestBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        var reason = WhiteSpace().Replace(body.Reason ?? string.Empty, " ").Trim();
        if (reason.Length == 0)
        {
            return (null, "Required.");
        }

        if (reason.Length > AdministrationLogEntry.ReasonMaxLength)
        {
            return (null, $"At most {AdministrationLogEntry.ReasonMaxLength} characters.");
        }

        // What is left after the white space: a U+0000 never reaches PostgreSQL or an e-mail.
        return reason.Any(char.IsControl) ? (null, "No control characters.") : (reason, null);
    }

    private static IResult? Refusal(ProductRequestDecision decision) => decision.Outcome switch
    {
        ProductRequestOutcome.Done => null,
        ProductRequestOutcome.NotFound => TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound),
        ProductRequestOutcome.AlreadyDecided => TypedResults.Problem(
            statusCode: StatusCodes.Status409Conflict,
            type: ProblemTypes.Conflict,
            title: "Request decided already",
            detail: "This product request was accepted or rejected already. Load the list again."),
        _ => throw new InvalidOperationException($"Unknown outcome {decision.Outcome} of a decision."),
    };

    private static IResult Invalid(string field, string message) =>
        TypedResults.ValidationProblem(
            new Dictionary<string, string[]>(StringComparer.Ordinal) { [field] = [message] }, type: ProblemTypes.Validation);

    private static string UserIdOf(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("The signed-in user has no id.");

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpace();
}

/// <summary>The open requests of one answer and how many are open in all.</summary>
internal sealed record OpenProductRequestsResponse(int Total, IReadOnlyList<OpenProductRequestResponse> Requests);

/// <summary>
/// One open request as <c>admin.requests.item</c> and <c>admin.requests.match</c> show it: the
/// proposal, its date and the stored products of a similar name. Nothing of the requester.
/// </summary>
internal sealed record OpenProductRequestResponse(
    Guid Id,
    string Name,
    string Vendor,
    string? WebsiteUrl,
    DateTimeOffset CreatedAt,
    IReadOnlyList<IdentityMatchResponse> Matches);

/// <param name="Reason">Required; at most 1 000 characters after trimming.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record RejectProductRequestBody(string? Reason);

/// <param name="SoftwareProductId">The product that was created.</param>
/// <param name="RequesterNotified">Whether the e-mail to the requester was sent.</param>
internal sealed record AcceptedProductRequestResponse(Guid SoftwareProductId, bool RequesterNotified);

/// <param name="RequesterNotified">Whether the e-mail to the requester was sent.</param>
internal sealed record RejectedProductRequestResponse(bool RequesterNotified);
