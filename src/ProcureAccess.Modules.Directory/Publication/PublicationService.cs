// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Publication;

/// <summary>
/// The write path of Flow B inside the directory (ARCHITECTURE §4.3, §4.4; SPEC R-PUB-03,
/// R-PUB-07; PUB-07, PUB-15, ARC-07; S8-10): behind <see cref="IPublicationGateway"/> it finds the
/// entry of the candidate, decides the product identity through the shared resolver and stores
/// the version through <see cref="PublishedEntryFactory"/>. The channel is never an input: a
/// workspace publication is always „Unabhängige Angaben“ (PUB-09, D16).
/// </summary>
/// <remarks>
/// <para><b>The entry of a candidate</b> is the one that names it and is not withdrawn — also one
/// a moderator restricted, so a new publication cannot step around a moderation decision. Such an
/// entry gets a new version, under the profile it was published with only (C55); a withdrawn
/// entry is never republished, the next publication creates a new one.</para>
/// <para><b>Product.</b> A republication keeps the product of its entry (an identity field),
/// also when that product was merged since: the version is stored with the duplicate's entry,
/// every read folds it into the target (<see cref="MergedProducts"/>), and the answer names the
/// target (S9-04, #590). A
/// new entry takes the chosen product through <see cref="ProductIdentityResolver.ResolveAsync"/>
/// — a merged one means its target — or a new identity from
/// <see cref="ProductIdentityResolver.Create"/>, which the factory saves with the entry.</para>
/// <para><b>One at a time per entry.</b> The republication holds <see cref="EntryRowLock"/> from
/// before it reads the entry until its commit. The first publication of a candidate has no entry
/// to lock: the Workspace holds the candidate's row lock around the call.</para>
/// </remarks>
internal sealed class PublicationService(
    DirectoryDbContext db, ProductIdentityResolver resolver, PublishedEntryFactory factory) : IPublicationGateway
{
    public async Task<WorkspacePublicationResult> PublishAsync(
        PublicationRequest statement, ProductIdentityChoice product, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        ArgumentNullException.ThrowIfNull(product);
        if (statement.OriginKind != OriginKind.WorkspacePublication || statement.SourceCandidateProductId is null)
        {
            throw new ArgumentException("The gateway publishes a workspace publication with its candidate.", nameof(statement));
        }

        // The execution strategy retries a transient failure from the start: nothing of a failed
        // attempt may stay tracked.
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(
            async ct =>
            {
                db.ChangeTracker.Clear();
                await using var transaction = await db.Database.BeginTransactionAsync(ct);
                var result = await PublishOnceAsync(statement, product, ct);
                if (result.Publication.Outcome == PublicationOutcome.Published)
                {
                    await transaction.CommitAsync(ct);
                }
                else
                {
                    // Nothing was saved (S7-22); a new identity added for this attempt must not stay.
                    db.ChangeTracker.Clear();
                }

                return result;
            },
            cancellationToken);
    }

    private async Task<WorkspacePublicationResult> PublishOnceAsync(
        PublicationRequest statement, ProductIdentityChoice product, CancellationToken cancellationToken)
    {
        var candidateId = statement.SourceCandidateProductId;
        var entryId = await db.PublishedEntries.AsNoTracking()
            .Where(e => e.SourceCandidateProductId == candidateId && e.State != EntryState.Withdrawn)
            .OrderBy(e => e.FirstPublishedAt)
            .Select(e => (Guid?)e.Id)
            .FirstOrDefaultAsync(cancellationToken);

        PublishedEntry? entry = null;
        if (entryId is { } id)
        {
            if (!await EntryRowLock.TryLockAsync(db, id, cancellationToken))
            {
                return Rejected(PublicationRule.EntryBusy, "republishedEntryId");
            }

            // As it is now, under the lock: withdrawn in between, it is no longer the candidate's entry.
            entry = await db.PublishedEntries.SingleAsync(e => e.Id == id, cancellationToken);
            if (entry.State == EntryState.Withdrawn)
            {
                entry = null;
            }
        }

        Guid productId;
        if (entry is not null)
        {
            if (entry.ContributorProfileId != statement.ContributorProfileId)
            {
                return Rejected(PublicationRule.EntryOfAnotherProfile, "contributorProfileId");
            }

            productId = entry.SoftwareProductId;
        }
        else if (product is { SoftwareProductId: { } chosen, NewProduct: null })
        {
            if (await resolver.ResolveAsync(chosen, cancellationToken) is not { } resolved)
            {
                return Rejected(PublicationRule.ProductUnknown, "softwareProductId");
            }

            productId = resolved.Id;
        }
        else if (product is { SoftwareProductId: null, NewProduct: { } identity })
        {
            productId = resolver.Create(identity.Name, identity.VendorName, identity.WebsiteUrl).Id;
        }
        else
        {
            return Rejected(PublicationRule.ProductUnknown, "softwareProductId");
        }

        var result = await factory.PublishAsync(
            statement with { SoftwareProductId = productId, RepublishedEntryId = entry?.Id }, cancellationToken);
        if (result.Outcome is not (PublicationOutcome.Published or PublicationOutcome.Replayed))
        {
            return new WorkspacePublicationResult(result);
        }

        // Also for a replay: what the request stored then, not what this attempt would have chosen.
        // The product is the one the directory shows the entry under: the target of a duplicate
        // merged since the entry was created (S9-04, #590).
        var stored = await (from version in db.PublishedEntryVersions.AsNoTracking()
                            where version.Id == result.PublishedEntryVersionId
                            join published in MergedProducts.Fold(db, db.PublishedEntries.AsNoTracking())
                                on version.PublishedEntryId equals published.Entry.Id
                            select new { version.PublishedAt, published.ProductId }).SingleAsync(cancellationToken);
        return new WorkspacePublicationResult(result, stored.ProductId, stored.PublishedAt);
    }

    private static WorkspacePublicationResult Rejected(PublicationRule rule, string path) =>
        new(new PublicationResult(PublicationOutcome.Rejected) { Errors = [new PublicationError(rule, path)] });
}
