// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Publication;

/// <summary>
/// The only way to create a published entry or a version of one (ARCHITECTURE §4.3, §5.5; PUB-01,
/// ARC-07; S7-22). All three write paths — the publication from a workspace (Flow B), the
/// experience report (Flow D) and the vendor publication (Flow E) — hand it one
/// <see cref="PublicationRequest"/>, and it enforces the rules they share (PUB-02), so no path can
/// publish what another could not.
/// </summary>
/// <remarks>
/// <para><b>Rules</b> (<see cref="Check"/>), by origin kind:</para>
/// <list type="bullet">
/// <item><b>Channel and context source</b> follow from the origin; a request cannot state them
/// (PUB-10, C32).</item>
/// <item><b>Test status:</b> definite for Flows B and E, none for a report (SIG-03, SIG-12; C66 —
/// origin and status are in two tables, so no CHECK constraint can hold this).</item>
/// <item><b>Test evidences:</b> only with „geprüft: Ja“, at least one for Flow E, never for a
/// report, one per catalog procedure (C46).</item>
/// <item><b>Consent:</b> the consent record exactly for Flow E, the report with its consent exactly
/// for Flow D (C48, C67).</item>
/// <item><b>Context:</b> Flow B at most one use case, Flow E at least one app type, Flow D no use
/// case (C32, C57).</item>
/// <item><b>Assessments:</b> only of criteria in the scope and only with a rating the criterion
/// allows (CAT-15). A test-result version stores every criterion of its scope, „Nicht
/// eingeschätzt“ where none was stated (C43, PUB-12); a report stores the assessed criteria only;
/// a statement without a scope stores none (C54).</item>
/// </list>
/// <para><b>What the factory trusts</b> (owner decision S7-22 1 (a)): the scope and its allowed
/// ratings, which each write path resolves from the catalog, and the request hash, which the
/// write path computes from the request body. Whether the profile is the caller's, whether the
/// product may be created and whether the caller may republish are the write paths' rules.</para>
/// <para><b>Storing and replays</b> (PUB-06, C64; owner decision 2 (a)): the factory saves entry
/// and version in one save, together with whatever the caller added to the same context before
/// (a new product identity). A request id that was stored before is answered with what it stored
/// then, or as a conflict when the hash differs; nothing is saved in either case, so the caller
/// must not save its own additions after a result other than
/// <see cref="PublicationOutcome.Published"/>.</para>
/// </remarks>
internal sealed class PublishedEntryFactory(DirectoryDbContext db, TimeProvider time)
{
    /// <summary>The unique index of PUB-06, as the migration names it.</summary>
    internal const string ClientRequestIdIndex = "IX_PublishedEntryVersions_ClientRequestId";

    /// <summary>Checks, builds and stores what <paramref name="request"/> publishes.</summary>
    public async Task<PublicationResult> PublishAsync(PublicationRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var broken = Check(request);
        if (broken.Count > 0)
        {
            return Rejected(broken);
        }

        if (await EarlierResultOfAsync(request, cancellationToken) is { } earlier)
        {
            return earlier;
        }

        // FindAsync also returns a product the caller added to this context and has not saved yet.
        var product = await db.SoftwareProducts.FindAsync([request.SoftwareProductId], cancellationToken);
        if (product is null)
        {
            return Rejected([new PublicationError(PublicationRule.ProductUnknown, "softwareProductId")]);
        }

        PublishedEntry? republished = null;
        var versionNumber = 1;
        if (request.RepublishedEntryId is { } entryId)
        {
            republished = await db.PublishedEntries.SingleOrDefaultAsync(e => e.Id == entryId, cancellationToken);
            broken = CheckRepublication(republished, request);
            if (broken.Count > 0)
            {
                return Rejected(broken);
            }

            var newest = await db.PublishedEntryVersions
                .Where(v => v.PublishedEntryId == entryId)
                .MaxAsync(v => (int?)v.VersionNumber, cancellationToken);
            versionNumber = (newest ?? 0) + 1;
        }

        var (entry, version) = Build(product, republished, versionNumber, request, time.GetUtcNow());
        if (republished is null)
        {
            db.PublishedEntries.Add(entry);
        }

        db.PublishedEntryVersions.Add(version);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: ClientRequestIdIndex,
        })
        {
            // The same request arrived twice at once and the other one was stored first. Nothing
            // of this attempt may stay tracked: the caller's context would save it later.
            db.ChangeTracker.Clear();
            return await EarlierResultOfAsync(request, cancellationToken) ?? throw new InvalidOperationException(
                "The request id was refused as a duplicate, but no version with it is stored.", exception);
        }

        return new PublicationResult(PublicationOutcome.Published, entry.Id, version.Id, version.VersionNumber);
    }

    /// <summary>
    /// Every rule <paramref name="request"/> breaks on its own, without the database; empty for a
    /// request that can be built.
    /// </summary>
    /// <summary>
    /// The entry and the version <see cref="PublishAsync"/> would store for <paramref name="request"/>
    /// at this moment, for a preview (R-VEN-06; S8-17b): built by the same <see cref="Build"/> and
    /// <b>not</b> added to the context. The caller passes entities the context does not track and
    /// never saves; it has run <see cref="Check"/> and, for a republication,
    /// <see cref="CheckRepublication"/> — a request that breaks a rule throws here.
    /// </summary>
    /// <param name="product">The product, stored or as the resolver previews it.</param>
    /// <param name="republished">The entry a republication adds its version to, read without tracking; <c>null</c> for a new entry.</param>
    /// <param name="versionNumber">The number the version would get.</param>
    /// <param name="request">The statement.</param>
    public (PublishedEntry Entry, PublishedEntryVersion Version) Preview(
        SoftwareProduct product, PublishedEntry? republished, int versionNumber, PublicationRequest request) =>
        Build(product, republished, versionNumber, request, time.GetUtcNow());

    internal static IReadOnlyList<PublicationError> Check(PublicationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var broken = new List<PublicationError>();
        var origin = request.OriginKind;
        if (!Enum.IsDefined(origin))
        {
            return [new PublicationError(PublicationRule.OriginKindUnknown, "originKind")];
        }

        var isReport = origin == OriginKind.DirectContribution;
        var isVendor = origin == OriginKind.VendorPublication;

        void Broken(bool condition, PublicationRule rule, string path)
        {
            if (condition)
            {
                broken.Add(new PublicationError(rule, path));
            }
        }

        Broken(request.ContributorProfileId == Guid.Empty, PublicationRule.ContributorProfileMissing, "contributorProfileId");
        Broken(string.IsNullOrWhiteSpace(request.CatalogReleaseVersion), PublicationRule.CatalogReleaseMissing, "catalogReleaseVersion");
        Broken(request.ClientRequestId == Guid.Empty, PublicationRule.ClientRequestIdMissing, "clientRequestId");
        Broken(
            request.SourceCandidateProductId is not null && origin != OriginKind.WorkspacePublication,
            PublicationRule.SourceCandidateNotAllowed,
            "sourceCandidateProductId");

        // Test status and evidences (SIG-03, SIG-12, C46).
        Broken(!isReport && request.WasTested is null, PublicationRule.TestStatusRequired, "wasTested");
        Broken(isReport && request.WasTested is not null, PublicationRule.TestStatusNotAllowed, "wasTested");
        Broken(request.TestEvidences.Count > 0 && request.WasTested != true, PublicationRule.TestEvidenceNotAllowed, "testEvidences");
        Broken(isVendor && request.WasTested == true && request.TestEvidences.Count == 0, PublicationRule.TestEvidenceRequired, "testEvidences");
        foreach (var index in RepeatedIndexes(request.TestEvidences.Select(e => e.TestTypeKey)))
        {
            broken.Add(new PublicationError(PublicationRule.TestEvidenceDuplicate, $"testEvidences[{index}].testTypeKey"));
        }

        // Consent records (C48, C67).
        Broken(isVendor && request.Consent is null, PublicationRule.ConsentRequired, "consent");
        Broken(!isVendor && request.Consent is not null, PublicationRule.ConsentNotAllowed, "consent");
        Broken(isReport && request.ExperienceReport is null, PublicationRule.ExperienceReportRequired, "experienceReport");
        Broken(!isReport && request.ExperienceReport is not null, PublicationRule.ExperienceReportNotAllowed, "experienceReport");

        // Context (C32, C57).
        Broken(isVendor && request.AppTypeKeys.Count == 0, PublicationRule.AppTypeRequired, "appTypeKeys");
        Broken(isReport && request.UseCaseTemplateKeys.Count > 0, PublicationRule.UseCaseNotAllowed, "useCaseTemplateKeys");
        Broken(
            origin == OriginKind.WorkspacePublication && request.UseCaseTemplateKeys.Count > 1,
            PublicationRule.TooManyUseCases,
            "useCaseTemplateKeys");
        foreach (var index in RepeatedIndexes(request.AppTypeKeys))
        {
            broken.Add(new PublicationError(PublicationRule.ContextKeyDuplicate, $"appTypeKeys[{index}]"));
        }

        foreach (var index in RepeatedIndexes(request.UseCaseTemplateKeys))
        {
            broken.Add(new PublicationError(PublicationRule.ContextKeyDuplicate, $"useCaseTemplateKeys[{index}]"));
        }

        CheckAssessments(request, isReport, broken);
        return broken;
    }

    /// <summary>Whether <paramref name="request"/> may add a version to <paramref name="entry"/> (C55).</summary>
    internal static IReadOnlyList<PublicationError> CheckRepublication(PublishedEntry? entry, PublicationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (entry is null)
        {
            return [new PublicationError(PublicationRule.EntryUnknown, "republishedEntryId")];
        }

        var broken = new List<PublicationError>();
        if (entry.OriginKind != request.OriginKind)
        {
            broken.Add(new PublicationError(PublicationRule.EntryOfAnotherOrigin, "originKind"));
        }

        if (entry.ContributorProfileId != request.ContributorProfileId)
        {
            broken.Add(new PublicationError(PublicationRule.EntryOfAnotherProfile, "contributorProfileId"));
        }

        if (entry.SoftwareProductId != request.SoftwareProductId)
        {
            broken.Add(new PublicationError(PublicationRule.EntryOfAnotherProduct, "softwareProductId"));
        }
        else if (entry.SourceCandidateProductId != request.SourceCandidateProductId)
        {
            broken.Add(new PublicationError(PublicationRule.EntryOfAnotherProduct, "sourceCandidateProductId"));
        }

        if (entry.State == EntryState.Withdrawn)
        {
            broken.Add(new PublicationError(PublicationRule.EntryWithdrawn, "republishedEntryId"));
        }

        return broken;
    }

    /// <summary>
    /// The version <paramref name="request"/> publishes, with its entry: a new one, or
    /// <paramref name="republished"/> moved to the new version. Nothing is stored. Throws for a
    /// request that breaks a rule — <see cref="PublishAsync"/> answers those before it builds.
    /// </summary>
    internal static (PublishedEntry Entry, PublishedEntryVersion Version) Build(
        SoftwareProduct product,
        PublishedEntry? republished,
        int versionNumber,
        PublicationRequest request,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(product);
        var broken = republished is null ? Check(request) : [.. Check(request), .. CheckRepublication(republished, request)];
        if (product.Id != request.SoftwareProductId)
        {
            throw new InvalidOperationException("The request is about another product than the one given.");
        }

        if (broken.Count > 0)
        {
            throw new InvalidOperationException(
                $"The request cannot be published: {string.Join(", ", broken.Select(b => $"{b.Rule} ({b.Path})"))}.");
        }

        var origin = request.OriginKind;
        var entry = republished ?? PublishedEntry.Create(
            product, ChannelOf(origin), origin, request.ContributorProfileId, now, request.SourceCandidateProductId);
        var version = PublishedEntryVersion.Create(
            entry, versionNumber, now, request.CatalogReleaseVersion, request.WasTested, request.ClientRequestId, request.RequestHash.ToArray());

        if (request.AppTypeKeys.Count + request.UseCaseTemplateKeys.Count > 0)
        {
            version.StateContext(ContextSourceOf(origin), request.AppTypeKeys, request.UseCaseTemplateKeys);
        }

        if (request.Scope is not null)
        {
            if (origin == OriginKind.DirectContribution)
            {
                // A report has no defined scope: only what was assessed is stored (C33).
                foreach (var assessment in request.Assessments)
                {
                    version.AddAssessment(assessment.CriterionRevisionId, assessment.Fulfillment, assessment.EvidenceNote);
                }
            }
            else
            {
                // The rows are the scope (C43): every criterion, „Nicht eingeschätzt“ where nothing was stated.
                var stated = request.Assessments.ToDictionary(a => a.CriterionRevisionId);
                foreach (var criterion in request.Scope)
                {
                    stated.TryGetValue(criterion.CriterionRevisionId, out var assessment);
                    version.AddAssessment(
                        criterion.CriterionRevisionId, assessment?.Fulfillment ?? Fulfillment.Unknown, assessment?.EvidenceNote);
                }
            }
        }

        foreach (var evidence in request.TestEvidences)
        {
            version.AddTestEvidence(new PublishedTestEvidenceFacts(
                evidence.TestKind, evidence.TestTypeKey, evidence.OtherTestTypeName, evidence.TestedByName,
                evidence.TestDate, evidence.TestedVersion, evidence.EvidenceUrl));
        }

        if (request.ExperienceReport is { } report)
        {
            // Sending the report is the consent (C48): the moment is this publication's.
            version.AttachExperienceReport(
                report.NarrativeDe, report.AssistiveTechnologyContext, report.ProductVersionUsed, now, report.ConsentTextVersion);
        }

        if (request.Consent is { } consent)
        {
            version.AttachConsent(consent.ConsentGivenBy, consent.OnBehalfOf, consent.ConsentedAt, consent.EvidenceNote);
        }

        entry.ShowVersion(version);
        return (entry, version);
    }

    /// <summary>Kanal 1 exists only for the vendor publication (PUB-10, D16).</summary>
    internal static Channel ChannelOf(OriginKind origin) =>
        origin == OriginKind.VendorPublication ? Channel.VendorOrAuditor : Channel.Independent;

    /// <summary>Who states the context follows from the write path (C32).</summary>
    internal static ContextSource ContextSourceOf(OriginKind origin) => origin switch
    {
        OriginKind.WorkspacePublication => ContextSource.ProjectSelection,
        OriginKind.VendorPublication => ContextSource.VendorDeclared,
        _ => ContextSource.ContributorDeclared,
    };

    /// <summary>
    /// Whether a criterion that allows <paramref name="allowed"/> may be published with
    /// <paramref name="value"/> (CAT-15); „Nicht eingeschätzt“ is always allowed.
    /// </summary>
    internal static bool IsAllowed(Fulfillment value, IReadOnlyCollection<Fulfillment> allowed) =>
        value == Fulfillment.Unknown || (Enum.IsDefined(value) && allowed.Contains(value));

    private static void CheckAssessments(PublicationRequest request, bool isReport, List<PublicationError> broken)
    {
        if (request.Scope is null)
        {
            // A workspace publication always has a scope (C54); the others only with assessments.
            if (request.OriginKind == OriginKind.WorkspacePublication || request.Assessments.Count > 0)
            {
                broken.Add(new PublicationError(PublicationRule.ScopeRequired, "scope"));
            }

            return;
        }

        foreach (var index in RepeatedIndexes(request.Scope.Select(c => (int?)c.CriterionRevisionId)))
        {
            broken.Add(new PublicationError(PublicationRule.ScopeCriterionDuplicate, $"scope[{index}]"));
        }

        var allowed = request.Scope
            .GroupBy(c => c.CriterionRevisionId)
            .ToDictionary(group => group.Key, group => group.First().AllowedRatings);
        var repeated = RepeatedIndexes(request.Assessments.Select(a => (int?)a.CriterionRevisionId)).ToHashSet();
        for (var index = 0; index < request.Assessments.Count; index++)
        {
            var assessment = request.Assessments[index];
            if (!allowed.TryGetValue(assessment.CriterionRevisionId, out var ratings))
            {
                broken.Add(new PublicationError(PublicationRule.AssessmentOutsideScope, $"assessments[{index}].criterionRevisionId"));
            }
            else if (repeated.Contains(index))
            {
                broken.Add(new PublicationError(PublicationRule.AssessmentDuplicate, $"assessments[{index}].criterionRevisionId"));
            }
            else if (isReport && assessment.Fulfillment == Fulfillment.Unknown)
            {
                broken.Add(new PublicationError(PublicationRule.AssessmentWithoutValue, $"assessments[{index}].fulfillment"));
            }
            else if (!IsAllowed(assessment.Fulfillment, ratings))
            {
                broken.Add(new PublicationError(PublicationRule.RatingNotAllowed, $"assessments[{index}].fulfillment"));
            }
        }
    }

    /// <summary>The indexes of the values that repeat an earlier one; <c>null</c> never repeats.</summary>
    private static IEnumerable<int> RepeatedIndexes<T>(IEnumerable<T?> values)
    {
        var seen = new HashSet<T>();
        var index = 0;
        foreach (var value in values)
        {
            if (value is not null && !seen.Add(value))
            {
                yield return index;
            }

            index++;
        }
    }

    private static PublicationResult Rejected(IReadOnlyList<PublicationError> broken) =>
        new(PublicationOutcome.Rejected) { Errors = broken };

    /// <summary>What an earlier request with the same id stored, or the conflict when it was another request; <c>null</c> for a new id.</summary>
    private async Task<PublicationResult?> EarlierResultOfAsync(PublicationRequest request, CancellationToken cancellationToken)
    {
        var earlier = await db.PublishedEntryVersions.AsNoTracking()
            .Where(v => v.ClientRequestId == request.ClientRequestId)
            .Select(v => new { v.Id, v.PublishedEntryId, v.VersionNumber, v.RequestHash })
            .SingleOrDefaultAsync(cancellationToken);
        if (earlier is null)
        {
            return null;
        }

        return request.RequestHash.Span.SequenceEqual(earlier.RequestHash)
            ? new PublicationResult(PublicationOutcome.Replayed, earlier.PublishedEntryId, earlier.Id, earlier.VersionNumber)
            : new PublicationResult(PublicationOutcome.RequestConflict);
    }
}
