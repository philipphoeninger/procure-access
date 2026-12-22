// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Contribution;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;

namespace ProcureAccess.Modules.Directory.VendorPublications;

/// <summary>
/// Flow E (ARCHITECTURE §4.6; SPEC R-VEN-01 – R-VEN-07, §8.26; S8-17): a vendor or an auditor
/// publishes a test result under a contributor profile, without an organisation or a project. The
/// third write path into the directory and, with Flow B, the second that may create a product
/// (ARC-07).
/// </summary>
/// <remarks>
/// <para>
/// <b>What it asks the catalog.</b> The app types and use cases with the exclusion rules of the
/// active release, to which the statement is pinned (PUB-11); the procedures of the evidences;
/// and, only with assessments, the scope: the requirement criteria of the stated app types and
/// product parts with the levels they allow — resolved as S11 resolves a selection, never taken
/// from the client (PUB-12, CAT-15).
/// </para>
/// <para>
/// <b>What it does not ask.</b> Who the caller is: the endpoint has checked that the profile is
/// the caller's and of the kind vendor or auditor (PUB-08). Nothing here reads a membership
/// (PUB-04).
/// </para>
/// <para>
/// <b>Republication.</b> A new version of the same entry under the row lock every change of an
/// entry takes (<see cref="EntryRowLock"/>), so it never meets a withdrawal half way. The factory
/// refuses another profile and a withdrawn entry (PUB-15, MOD-06); the consent is part of the
/// request like every other field and is never read from an earlier version (PUB-05). The entry
/// keeps its product, also one merged since (an identity field): the answer and the preview name
/// the merge target, under which every read shows the entry (S9-04, #590).
/// </para>
/// </remarks>
internal sealed class VendorPublicationService(
    DirectoryDbContext db,
    ProductIdentityResolver resolver,
    PublishedEntryFactory factory,
    ProductPage productPage,
    ICatalogFilterCheck filters,
    ICatalogSelectionResolver selections,
    ICatalogTestTypes testTypes)
{
    private const string ProductIdField = VendorPublicationBodyReader.ProductField + ".softwareProductId";

    /// <summary>Publishes <paramref name="input"/> as a new entry, or as the next version of <paramref name="entryId"/>.</summary>
    public async Task<VendorPublicationResult> SubmitAsync(Guid? entryId, VendorPublicationInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);

        var catalog = await AskCatalogAsync(input, cancellationToken);
        if (catalog.Statement is not { } statement)
        {
            return new VendorPublicationResult(catalog.Outcome) { Errors = catalog.Errors };
        }

        var request = RequestOf(entryId, input, statement);
        var outcome = entryId is { } id
            ? await RepublishAsync(id, request, cancellationToken)
            : await PublishNewAsync(input, request, cancellationToken);
        if (outcome.Publication is not { } result)
        {
            return new VendorPublicationResult(outcome.Outcome) { Errors = outcome.Errors };
        }

        switch (result.Outcome)
        {
            case PublicationOutcome.Published:
            case PublicationOutcome.Replayed:
                // Also for a replay: what the request stored then. The product is the one the
                // directory shows the entry under: the target of a merged duplicate (S9-04, #590).
                var stored = await (from version in db.PublishedEntryVersions.AsNoTracking()
                                    where version.Id == result.PublishedEntryVersionId
                                    join entry in MergedProducts.Fold(db, db.PublishedEntries.AsNoTracking())
                                        on version.PublishedEntryId equals entry.Entry.Id
                                    select new { version.PublishedAt, entry.ProductId }).SingleAsync(cancellationToken);
                return new VendorPublicationResult(
                    VendorPublicationOutcome.Done,
                    new VendorPublicationResponse(
                        stored.ProductId, result.PublishedEntryId!.Value, result.VersionNumber!.Value, stored.PublishedAt));
            case PublicationOutcome.RequestConflict:
                return new VendorPublicationResult(VendorPublicationOutcome.RequestConflict);
            case PublicationOutcome.Rejected:
                return OutcomeOf(result.Errors);
            default:
                throw new InvalidOperationException($"Unknown outcome {result.Outcome} of a publication.");
        }
    }

    /// <summary>
    /// The entry card <see cref="SubmitAsync"/> would publish for <paramref name="input"/>, without
    /// storing anything (R-VEN-06; S8-17b): the same catalog answers, the same product, the same
    /// rules of the factory and the projection of the product page — on entities no context tracks.
    /// </summary>
    /// <remarks>
    /// Read-only, so it takes no row lock: a republication that is refused a moment later (another
    /// request holds the entry, or withdrew it) says so when it is sent. What does not exist yet has
    /// no id: the entry of a new publication and a new product answer with an id of zeros.
    /// </remarks>
    public async Task<VendorPublicationPreviewResult> PreviewAsync(Guid? entryId, VendorPublicationInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);

        var catalog = await AskCatalogAsync(input, cancellationToken);
        if (catalog.Statement is not { } statement)
        {
            return new VendorPublicationPreviewResult(catalog.Outcome) { Errors = catalog.Errors };
        }

        var request = RequestOf(entryId, input, statement);
        SoftwareProduct? product;
        PublishedEntry? republished = null;
        var versionNumber = 1;
        var productIsNew = false;
        if (entryId is { } id)
        {
            // Without tracking: building the preview moves the entry's current version in memory.
            republished = await db.PublishedEntries.AsNoTracking()
                .SingleOrDefaultAsync(e => e.Id == id && e.OriginKind == OriginKind.VendorPublication, cancellationToken);
            if (republished is null)
            {
                return new VendorPublicationPreviewResult(VendorPublicationOutcome.EntryNotFound);
            }

            request = request with { SoftwareProductId = republished.SoftwareProductId, RepublishedEntryId = id };
            var broken = PublishedEntryFactory.CheckRepublication(republished, request);
            if (broken.Count > 0)
            {
                var refused = OutcomeOf(broken);
                return new VendorPublicationPreviewResult(refused.Outcome) { Errors = refused.Errors };
            }

            product = await db.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == republished.SoftwareProductId, cancellationToken);
            versionNumber = 1 + await db.PublishedEntryVersions.Where(v => v.PublishedEntryId == id).MaxAsync(v => v.VersionNumber, cancellationToken);
        }
        else if (input.SoftwareProductId is { } chosen)
        {
            product = await resolver.ResolveAsync(chosen, cancellationToken);
            if (product is null)
            {
                return new VendorPublicationPreviewResult(VendorPublicationOutcome.Invalid)
                {
                    Errors = new Dictionary<string, string[]>(StringComparer.Ordinal) { [ProductIdField] = ["This product is not in the directory."] },
                };
            }
        }
        else
        {
            var identity = input.NewProduct
                ?? throw new InvalidOperationException("A new vendor publication names a product of the directory or a new one.");
            product = resolver.Preview(identity.Name, identity.VendorName, identity.WebsiteUrl);
            productIsNew = true;
        }

        request = request with { SoftwareProductId = product.Id };
        var rules = PublishedEntryFactory.Check(request);
        if (rules.Count > 0)
        {
            var refused = OutcomeOf(rules);
            return new VendorPublicationPreviewResult(refused.Outcome) { Errors = refused.Errors };
        }

        var (entry, version) = factory.Preview(product, republished, versionNumber, request);
        var card = await productPage.PreviewEntryAsync(entry, version, cancellationToken);

        // The version is built for the product of its entry; the preview names the product the
        // directory shows it under — the target of a duplicate merged since (S9-04, #590).
        var shown = republished is null
            ? product
            : await resolver.ResolveAsync(product.Id, cancellationToken)
                ?? throw new InvalidOperationException($"The product of entry {republished.Id} is not stored.");
        return new VendorPublicationPreviewResult(
            VendorPublicationOutcome.Done,
            new VendorPublicationPreviewResponse(
                new ProductReference(productIsNew ? Guid.Empty : shown.Id, shown.Name, shown.VendorName),
                republished is null ? card with { Id = Guid.Empty } : card));
    }

    /// <summary>
    /// What the endpoint answers for the rules of the factory a vendor publication can break after
    /// the body and the catalog were checked. Any other rule throws: the request this service
    /// builds keeps them, and a 400 would hide the defect.
    /// </summary>
    internal static VendorPublicationResult OutcomeOf(IReadOnlyList<PublicationError> broken)
    {
        ArgumentNullException.ThrowIfNull(broken);
        var rules = broken.Select(b => b.Rule).ToHashSet();
        if (rules.Contains(PublicationRule.EntryOfAnotherProfile))
        {
            // A withdrawn entry is shown to nobody but its profile (SPEC §8.21): for another profile it does not exist.
            return new VendorPublicationResult(
                rules.Contains(PublicationRule.EntryWithdrawn) ? VendorPublicationOutcome.EntryNotFound : VendorPublicationOutcome.ProfileMismatch);
        }

        if (rules.Contains(PublicationRule.EntryWithdrawn))
        {
            return new VendorPublicationResult(VendorPublicationOutcome.EntryWithdrawn);
        }

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var error in broken)
        {
            var (path, message) = error.Rule switch
            {
                PublicationRule.ProductUnknown => (ProductIdField, "This product is not in the directory."),
                PublicationRule.AssessmentOutsideScope => (
                    error.Path, "This criterion is not in the scope of the stated app types and product parts under the current catalog release."),
                PublicationRule.AssessmentDuplicate => (error.Path, "A criterion is assessed once."),
                // The factory names the property of its request; the body calls the level `value`.
                PublicationRule.RatingNotAllowed => (
                    string.Concat(error.Path.AsSpan(0, error.Path.Length - "fulfillment".Length), "value"),
                    "The criterion does not allow this value for the stated app types."),
                _ => throw new InvalidOperationException(
                    $"The directory refused a vendor publication for a rule its request should keep: {string.Join(", ", broken.Select(b => $"{b.Rule} ({b.Path})"))}."),
            };
            errors[path] = [message];
        }

        return new VendorPublicationResult(VendorPublicationOutcome.Invalid) { Errors = errors };
    }

    /// <summary>The statement for the factory; its product is set by the caller: the entry's, the chosen one or a new one.</summary>
    private static PublicationRequest RequestOf(Guid? entryId, VendorPublicationInput input, CatalogStatement statement) => new()
    {
        OriginKind = OriginKind.VendorPublication,
        SoftwareProductId = Guid.Empty,
        ContributorProfileId = input.ContributorProfileId,
        CatalogReleaseVersion = statement.ReleaseVersion,
        ClientRequestId = input.ClientRequestId,
        RequestHash = VendorPublicationBodyReader.RequestHashOf(entryId, input, statement.AppTypeKeys, statement.ProductPartKeys),
        WasTested = input.WasTested,
        AppTypeKeys = statement.AppTypeKeys,
        UseCaseTemplateKeys = statement.UseCaseKeys,
        Scope = statement.Scope,
        Assessments = input.Assessments,
        TestEvidences = input.TestEvidences,
        Consent = input.Consent,
    };

    private async Task<Attempt> PublishNewAsync(VendorPublicationInput input, PublicationRequest request, CancellationToken cancellationToken)
    {
        Guid productId;
        if (input.SoftwareProductId is { } chosen)
        {
            // A product merged into another means its target (PUB-07).
            if (await resolver.ResolveAsync(chosen, cancellationToken) is not { } resolved)
            {
                return new Attempt(VendorPublicationOutcome.Invalid)
                {
                    Errors = new Dictionary<string, string[]>(StringComparer.Ordinal) { [ProductIdField] = ["This product is not in the directory."] },
                };
            }

            productId = resolved.Id;
        }
        else
        {
            var identity = input.NewProduct
                ?? throw new InvalidOperationException("A new vendor publication names a product of the directory or a new one.");
            // Added to the context, saved by the factory together with the entry (S7-23).
            productId = resolver.Create(identity.Name, identity.VendorName, identity.WebsiteUrl).Id;
        }

        var result = await factory.PublishAsync(request with { SoftwareProductId = productId }, cancellationToken);
        if (result.Outcome != PublicationOutcome.Published)
        {
            // Nothing was saved (S7-22); a new identity added for this attempt must not stay.
            db.ChangeTracker.Clear();
        }

        return new Attempt(VendorPublicationOutcome.Done, result);
    }

    private async Task<Attempt> RepublishAsync(Guid entryId, PublicationRequest request, CancellationToken cancellationToken)
    {
        // The execution strategy retries a transient failure from the start: nothing of a failed
        // attempt may stay tracked.
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(
            async ct =>
            {
                db.ChangeTracker.Clear();
                await using var transaction = await db.Database.BeginTransactionAsync(ct);

                // Product and origin of a stored entry never change, so they are read before the lock.
                var entry = await db.PublishedEntries.AsNoTracking()
                    .Where(e => e.Id == entryId && e.OriginKind == OriginKind.VendorPublication)
                    .Select(e => new { e.SoftwareProductId })
                    .SingleOrDefaultAsync(ct);
                if (entry is null)
                {
                    return new Attempt(VendorPublicationOutcome.EntryNotFound);
                }

                if (!await EntryRowLock.TryLockAsync(db, entryId, ct))
                {
                    return new Attempt(VendorPublicationOutcome.EntryBusy);
                }

                // The factory reads the entry as it is now, under the lock, and refuses another profile and a withdrawn entry.
                var result = await factory.PublishAsync(
                    request with { SoftwareProductId = entry.SoftwareProductId, RepublishedEntryId = entryId }, ct);
                if (result.Outcome == PublicationOutcome.Published)
                {
                    await transaction.CommitAsync(ct);
                }
                else
                {
                    db.ChangeTracker.Clear();
                }

                return new Attempt(VendorPublicationOutcome.Done, result);
            },
            cancellationToken);
    }

    /// <summary>
    /// The catalog's part of the statement: the release it is pinned to, its context and — with
    /// assessments — its scope; or the field errors of what the catalog does not know or excludes.
    /// </summary>
    private async Task<CatalogAnswer> AskCatalogAsync(VendorPublicationInput input, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        // `selection-excluded` only when nothing but an exclusion is wrong, as the directory search answers.
        var unknown = false;

        // The use cases as sent, each once, with its position; `null` alone when none is stated.
        List<(string? Key, int Index)> useCases = [];
        var stated = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < input.UseCaseTemplateIds.Count; index++)
        {
            var key = input.UseCaseTemplateIds[index];
            if (!string.IsNullOrEmpty(key) && stated.Add(key))
            {
                useCases.Add((key, index));
            }
        }

        List<(string? Key, int Index)> rounds = useCases.Count > 0 ? useCases : [(null, 0)];

        // Known keys and the exclusions of the active release (PUB-11): the catalog checks one use
        // case at a time, as S10 selects one, so each stated use case is checked with the app types.
        CatalogFilterCheckResult? context = null;
        foreach (var (useCase, index) in rounds)
        {
            context = await filters.CheckAsync(new CatalogFilterQuery(useCase, input.AppTypeIds, []), cancellationToken);
            Collect(context.Errors, index, errors);
            if (context.Outcome == CatalogFilterCheckOutcome.UnknownValue)
            {
                // One unknown key is enough to refuse the body; the known use cases are as few as
                // the catalog has, so a body cannot make this loop long.
                unknown = true;
                break;
            }
        }

        var procedures = await testTypes.GetKeysAsync(cancellationToken);
        for (var index = 0; index < input.TestEvidences.Count; index++)
        {
            if (input.TestEvidences[index] is { TestKind: TestKind.Procedure, TestTypeKey: var key }
                && !procedures.Contains(key ?? string.Empty, StringComparer.Ordinal))
            {
                unknown = true;
                errors[$"{VendorPublicationBodyReader.EvidencesField}[{index}].testTypeId"] =
                    [$"The test type must be one of: {string.Join(", ", procedures)}."];
            }
        }

        if (errors.Count > 0)
        {
            return CatalogAnswer.Refused(errors, unknown);
        }

        if (context!.ActiveReleaseVersion is not { } release)
        {
            return new CatalogAnswer(VendorPublicationOutcome.NoActiveRelease, errors, null);
        }

        IReadOnlyList<string> productPartKeys = [];
        IReadOnlyList<PublicationScopeCriterion>? scope = null;
        if (input.Assessments.Count > 0)
        {
            // The scope does not depend on a use case; each stated one is resolved too, because a
            // use case may exclude a product part.
            foreach (var (useCase, index) in (List<(string? Key, int Index)>)[(null, 0), .. useCases])
            {
                var resolved = await selections.ResolveAsync(
                    release, new CatalogSelectionQuery(useCase, input.AppTypeIds, input.ProductPartIds, []), cancellationToken);
                switch (resolved.Outcome)
                {
                    case CatalogSelectionOutcome.Resolved:
                        // SPEC §7.2 (S9-06, TD-122): never more assessments than the release has
                        // criteria; refused as a whole, before the factory checks entry by entry.
                        if (input.Assessments.Count > resolved.Release!.CriterionCount)
                        {
                            errors[VendorPublicationBodyReader.AssessmentsField] =
                                [AssessmentLimit.Message(release, resolved.Release.CriterionCount, input.Assessments.Count)];
                            return CatalogAnswer.Refused(errors, unknown: true);
                        }

                        if (scope is null)
                        {
                            productPartKeys = [.. resolved.Selection!.ProductParts.Select(p => p.Key)];
                            scope =
                            [
                                .. resolved.Selection.Criteria
                                    .Where(c => c.Kind == CriterionKind.Requirement)
                                    .Select(ScopeRatings.ScopeCriterionOf),
                            ];
                        }

                        break;
                    case CatalogSelectionOutcome.ReleaseNotFound:
                        // Another release was activated since the check above; the next request sees it.
                        return new CatalogAnswer(VendorPublicationOutcome.NoActiveRelease, errors, null);
                    default:
                        unknown |= resolved.Outcome == CatalogSelectionOutcome.InvalidSelection;
                        Collect(resolved.Errors, index, errors);
                        break;
                }
            }

            if (errors.Count > 0)
            {
                return CatalogAnswer.Refused(errors, unknown);
            }
        }

        return new CatalogAnswer(
            VendorPublicationOutcome.Done,
            errors,
            new CatalogStatement(release, context.AppTypeKeys, [.. useCases.Select(u => u.Key!)], productPartKeys, scope));
    }

    /// <summary>
    /// Adds the catalog's errors under the paths of the body: the catalog keys them by its own
    /// lists (<c>appTypeIds[1]</c>, <c>productPartIds</c>, <c>useCase</c>).
    /// </summary>
    private static void Collect(IReadOnlyDictionary<string, string[]> found, int useCaseIndex, Dictionary<string, string[]> errors)
    {
        foreach (var (key, messages) in found)
        {
            var path = key switch
            {
                _ when key.StartsWith("appTypeIds", StringComparison.Ordinal) => "context." + key,
                _ when key.StartsWith("productPartIds", StringComparison.Ordinal) => "scope." + key,
                "useCase" => $"{VendorPublicationBodyReader.UseCasesField}[{useCaseIndex}]",
                _ => throw new InvalidOperationException($"The catalog named a field a vendor publication does not have: '{key}'."),
            };
            errors.TryAdd(path, messages);
        }
    }

    private sealed record CatalogStatement(
        string ReleaseVersion,
        IReadOnlyList<string> AppTypeKeys,
        IReadOnlyList<string> UseCaseKeys,
        IReadOnlyList<string> ProductPartKeys,
        IReadOnlyList<PublicationScopeCriterion>? Scope);

    private sealed record CatalogAnswer(
        VendorPublicationOutcome Outcome, IReadOnlyDictionary<string, string[]> Errors, CatalogStatement? Statement)
    {
        public static CatalogAnswer Refused(Dictionary<string, string[]> errors, bool unknown) =>
            new(unknown ? VendorPublicationOutcome.Invalid : VendorPublicationOutcome.Excluded, errors, null);
    }

    /// <summary>One attempt to publish: an outcome of its own, or the factory's result.</summary>
    private sealed record Attempt(VendorPublicationOutcome Outcome, PublicationResult? Publication = null)
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; init; } = new Dictionary<string, string[]>(StringComparer.Ordinal);
    }
}

internal enum VendorPublicationOutcome
{
    /// <summary>Published, or published before by the same request.</summary>
    Done = 1,

    /// <summary>A key the catalog does not know, a product that is not in the directory, or an assessment outside the scope or with a level it does not allow.</summary>
    Invalid,

    /// <summary>A value the rules of the active release exclude.</summary>
    Excluded,

    /// <summary>No catalog release is active: there is nothing to pin the statement to.</summary>
    NoActiveRelease,

    /// <summary>The entry of a republication does not exist, is no vendor publication, or is withdrawn and of another profile.</summary>
    EntryNotFound,

    /// <summary>Another request publishes or withdraws the same entry right now.</summary>
    EntryBusy,

    /// <summary>The entry was published under another profile (PUB-15).</summary>
    ProfileMismatch,

    /// <summary>The entry was withdrawn and is never published again (MOD-06).</summary>
    EntryWithdrawn,

    /// <summary>The <c>clientRequestId</c> was used for another request.</summary>
    RequestConflict,
}

/// <param name="Outcome">How the preview ended; never <see cref="VendorPublicationOutcome.EntryBusy"/> or <see cref="VendorPublicationOutcome.RequestConflict"/>.</param>
/// <param name="Preview">The entry card; set for <see cref="VendorPublicationOutcome.Done"/>.</param>
internal sealed record VendorPublicationPreviewResult(VendorPublicationOutcome Outcome, VendorPublicationPreviewResponse? Preview = null)
{
    /// <summary>Field errors keyed by the path of the body.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; init; } = new Dictionary<string, string[]>(StringComparer.Ordinal);
}

/// <param name="Outcome">How the publication ended.</param>
/// <param name="Publication">What was published; set for <see cref="VendorPublicationOutcome.Done"/>.</param>
internal sealed record VendorPublicationResult(VendorPublicationOutcome Outcome, VendorPublicationResponse? Publication = null)
{
    /// <summary>Field errors keyed by the path of the body; for <see cref="VendorPublicationOutcome.Invalid"/> and <see cref="VendorPublicationOutcome.Excluded"/>.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; init; } = new Dictionary<string, string[]>(StringComparer.Ordinal);
}
