// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;

namespace ProcureAccess.Modules.Directory.Contribution;

/// <summary>
/// The write path of Flow D (ARCHITECTURE §4.3, §4.5; SPEC R-CTR-02 – R-CTR-04, §8.23; PUB-03,
/// PUB-16, CAT-15, ARC-07; S8-13): an experience report about a product of the directory, stored
/// through <see cref="PublishedEntryFactory"/> as a new entry of „Unabhängige Angaben“. Neither
/// channel nor test status is an input (PUB-10, SIG-12).
/// </summary>
/// <remarks>
/// <para><b>Only an existing product (PUB-03).</b> The product comes through
/// <see cref="ProductIdentityResolver.ResolveAsync"/> — a merged one means its target — and this
/// class never calls <see cref="ProductIdentityResolver.Create"/>: an unlisted product goes
/// through a product request.</para>
/// <para><b>Always a new entry (owner decision O-S8-10).</b> A report is not updated: it is
/// withdrawn and written anew, so no request names an entry to republish, and the same profile
/// may report on a product more than once.</para>
/// <para><b>Scope from the catalog (CAT-15).</b> App types, the pinned release and the criteria a
/// report may assess with their levels are the catalog's (<see cref="ICatalogFilterCheck"/>,
/// <see cref="ICatalogReportCriteria"/>); nothing of them is taken from the client. A report
/// without assessments has no scope and stores no assessment row.</para>
/// <para><b>No transaction of its own.</b> The factory stores entry and version in one save, and
/// this path adds nothing to the context; a request that arrives twice is answered by the
/// factory's replay (PUB-06).</para>
/// </remarks>
internal sealed class ContributionService(
    DirectoryDbContext db,
    ProductIdentityResolver resolver,
    PublishedEntryFactory factory,
    ICatalogFilterCheck filters,
    ICatalogReportCriteria reportCriteria)
{
    private const string AppTypesField = "context.appTypeIds";

    public async Task<ContributionResult> ContributeAsync(Guid productId, ContributionInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);

        var offer = await OfferAsync(input.AppTypeIds, cancellationToken);
        if (offer.Criteria is not { } offered)
        {
            return new ContributionResult(offer.Outcome)
            {
                // The catalog keys its errors by the list (`appTypeIds[1]`); the body has it inside `context`.
                Errors = offer.Errors.ToDictionary(
                    e => e.Key.Replace("appTypeIds", AppTypesField, StringComparison.Ordinal), e => e.Value, StringComparer.Ordinal),
            };
        }

        // SPEC §7.2 (S9-06, TD-122): never more assessments than the release has criteria. Each
        // criterion is assessed once, so a longer list cannot be in order; it is refused here as a
        // whole, before the product is looked up and the factory checks it entry by entry.
        if (input.Assessments.Count > offered.ReleaseCriterionCount)
        {
            return new ContributionResult(ContributionOutcome.Invalid)
            {
                Errors = new Dictionary<string, string[]>(StringComparer.Ordinal)
                {
                    [ContributionBodyReader.AssessmentsField] =
                        [AssessmentLimit.Message(offered.ReleaseVersion, offered.ReleaseCriterionCount, input.Assessments.Count)],
                },
            };
        }

        if (await resolver.ResolveAsync(productId, cancellationToken) is not { } product)
        {
            return new ContributionResult(ContributionOutcome.ProductUnknown);
        }

        var result = await factory.PublishAsync(
            new PublicationRequest
            {
                OriginKind = OriginKind.DirectContribution,
                SoftwareProductId = product.Id,
                ContributorProfileId = input.ContributorProfileId,
                CatalogReleaseVersion = offered.ReleaseVersion,
                ClientRequestId = input.ClientRequestId,
                // The product as the client named it: a merge between two sendings must not turn a replay into a conflict.
                RequestHash = ContributionBodyReader.RequestHashOf(productId, input, offer.AppTypeKeys),
                AppTypeKeys = offer.AppTypeKeys,
                Scope = input.Assessments.Count == 0
                    ? null
                    : [.. offered.Criteria.Select(c => new PublicationScopeCriterion(c.RevisionId, ScopeRatings.Of(c.AllowedRatings)))],
                Assessments = input.Assessments,
                ExperienceReport = new PublicationExperienceReport(
                    input.Narrative, input.AssistiveTechnologyContext, input.ProductVersionUsed, input.ConsentTextVersion),
            },
            cancellationToken);

        switch (result.Outcome)
        {
            case PublicationOutcome.Published:
            case PublicationOutcome.Replayed:
                // Also for a replay: what the request stored then.
                var stored = await (from version in db.PublishedEntryVersions.AsNoTracking()
                                    where version.Id == result.PublishedEntryVersionId
                                    join entry in db.PublishedEntries.AsNoTracking() on version.PublishedEntryId equals entry.Id
                                    select new { version.PublishedAt, entry.SoftwareProductId }).SingleAsync(cancellationToken);
                return new ContributionResult(
                    ContributionOutcome.Done,
                    new ContributionResponse(
                        stored.SoftwareProductId, result.PublishedEntryId!.Value, result.VersionNumber!.Value, stored.PublishedAt));
            case PublicationOutcome.RequestConflict:
                return new ContributionResult(ContributionOutcome.RequestConflict);
            case PublicationOutcome.Rejected:
                // Nothing was saved (S7-22), and this path added nothing to the context.
                return new ContributionResult(ContributionOutcome.Invalid) { Errors = FieldErrorsOf(result.Errors) };
            default:
                throw new InvalidOperationException($"Unknown outcome {result.Outcome} of a publication.");
        }
    }

    /// <summary>
    /// What the catalog offers a report that states <paramref name="appTypeIds"/>: the checked app
    /// types, the active release and the criteria with their levels. The one resolution of the
    /// write path above and of the read that fills S51 (<c>ContributionCriteriaEndpoint</c>), so
    /// what a form offers and what a report may contain cannot differ (CAT-15; S8-13b).
    /// </summary>
    /// <param name="appTypeIds">As sent; errors are keyed <c>appTypeIds[i]</c>.</param>
    public async Task<ContributionOffer> OfferAsync(IReadOnlyList<string?> appTypeIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(appTypeIds);

        // Known keys, and the exclusions of the active release (ARCHITECTURE §4.5 step 5).
        var context = await filters.CheckAsync(new CatalogFilterQuery(null, appTypeIds, []), cancellationToken);
        if (context.Outcome != CatalogFilterCheckOutcome.Valid)
        {
            return new ContributionOffer(
                context.Outcome == CatalogFilterCheckOutcome.ExcludedValue ? ContributionOutcome.Excluded : ContributionOutcome.Invalid,
                context.Errors,
                [],
                null);
        }

        var offered = await reportCriteria.GetAsync(context.AppTypeKeys, cancellationToken);
        return offered is null
            ? new ContributionOffer(ContributionOutcome.NoActiveRelease, context.Errors, [], null)
            : new ContributionOffer(ContributionOutcome.Done, context.Errors, context.AppTypeKeys, offered);
    }

    /// <summary>
    /// What a refusal of the factory means for the body (S7-22 open point 4). Only the assessments
    /// can break a rule here — which criterion is offered and which level it allows is decided
    /// with the catalog. Any other rule is one the request built above should keep: it throws,
    /// because answering it as the client's mistake would hide a defect.
    /// </summary>
    internal static Dictionary<string, string[]> FieldErrorsOf(IReadOnlyList<PublicationError> broken)
    {
        ArgumentNullException.ThrowIfNull(broken);
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var error in broken)
        {
            var message = error.Rule switch
            {
                PublicationRule.AssessmentOutsideScope =>
                    "This criterion is not offered for the stated app types under the current catalog release.",
                PublicationRule.AssessmentDuplicate => "A criterion is assessed once.",
                PublicationRule.RatingNotAllowed => "The criterion does not allow this value for the stated app types.",
                _ => throw new InvalidOperationException(
                    $"The directory refused an experience report for a rule its request should keep: {string.Join(", ", broken.Select(b => $"{b.Rule} ({b.Path})"))}."),
            };

            // The factory names the property of its request; the body calls the level `value`.
            var path = error.Path.EndsWith(".fulfillment", StringComparison.Ordinal)
                ? string.Concat(error.Path.AsSpan(0, error.Path.Length - ".fulfillment".Length), ".value")
                : error.Path;
            errors[path] = [message];
        }

        return errors;
    }
}

/// <summary>The ends of an experience report.</summary>
internal enum ContributionOutcome
{
    /// <summary>Published, or published before by the same request (PUB-06).</summary>
    Done = 1,

    /// <summary>No such product: this path cannot add one (PUB-03).</summary>
    ProductUnknown,

    /// <summary>No catalog release is active, so the report cannot be pinned to one (ADR-002).</summary>
    NoActiveRelease,

    /// <summary>An app type the catalog does not know, or an assessment the catalog does not offer.</summary>
    Invalid,

    /// <summary>An app type the rules of the active release exclude (CAT-12).</summary>
    Excluded,

    /// <summary>The request id was used for another request (C64).</summary>
    RequestConflict,
}

/// <summary>The answer of <see cref="ContributionService.OfferAsync"/>.</summary>
/// <param name="Outcome"><see cref="ContributionOutcome.Done"/>, <c>Invalid</c>, <c>Excluded</c> or <c>NoActiveRelease</c>.</param>
/// <param name="Errors">The field errors of a refused app type, keyed <c>appTypeIds[i]</c>.</param>
/// <param name="AppTypeKeys">The stated app types, each once.</param>
/// <param name="Criteria">Set exactly for <see cref="ContributionOutcome.Done"/>.</param>
internal sealed record ContributionOffer(
    ContributionOutcome Outcome,
    IReadOnlyDictionary<string, string[]> Errors,
    IReadOnlyList<string> AppTypeKeys,
    CatalogReportCriteria? Criteria);

/// <param name="Contribution">Set for <see cref="ContributionOutcome.Done"/>.</param>
internal sealed record ContributionResult(ContributionOutcome Outcome, ContributionResponse? Contribution = null)
{
    /// <summary>The field errors of <see cref="ContributionOutcome.Invalid"/> and <see cref="ContributionOutcome.Excluded"/>, keyed as the body names the fields.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; init; } = new Dictionary<string, string[]>(StringComparer.Ordinal);
}
