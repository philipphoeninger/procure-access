// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Projection;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// The read projections of the product page S41 and the entry detail S42 (Flow C, ARCHITECTURE
/// §4.4, §7.3; SPEC R-ENT-01 – R-ENT-09; S7-27a, S7-27b): the header and the visible statements
/// about one product, and one entry in full — projected against each entry's own criterion scope
/// (the public variant) or onto a criteria list of the caller's organisation (the compared
/// variant, <see cref="ComparisonList"/>).
/// </summary>
/// <remarks>
/// <para><b>Which product has a page</b> (owner decision S7-27 5 (a)): one that is not merged into
/// another and has at least one visible entry (<see cref="EntryVisibility"/>) — the products the
/// search lists. Everything else does not exist for the directory (ADR-005).</para>
/// <para><b>Merged duplicates</b> (SPEC R-ADM-02, PUB-07; owner decision S8-22 4 (a); S8-22b): the
/// id of a duplicate answers its target — with the target's id in the answer, so the client
/// replaces the address —, and the target's statements are its own and its duplicates'
/// (<see cref="MergedProducts"/>). An entry of a duplicate names the target as its product.</para>
/// <para><b>What is read.</b> The current versions with their context, assessments, evidences and
/// report — never the consent record (PRV-08), and of the entry never the candidate (PRV-03). The
/// fulfilment counts are computed here from the stored assessments and stored nowhere (SIG-05).
/// Nothing is ordered by them (D3): Kanal 1 first, then the newest publication first.</para>
/// </remarks>
internal sealed class ProductPage(
    DirectoryDbContext db,
    ProductIdentityResolver resolver,
    ICatalogValueNames valueNames,
    ICatalogCriterionTitles criterionTitles,
    IContributorProfiles contributors,
    ComparisonLoader comparisons,
    DirectoryEntrySettings settings,
    AppTimeZone timeZone,
    TimeProvider clock)
{
    /// <summary>The header of the page, or <c>null</c> when the product has none.</summary>
    public async Task<DirectoryProductResponse?> FindProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await FindListedProductAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var entries = await VisibleEntriesOf(product.Id)
            .Select(x => new { x.Entry.OriginKind, x.Version.PublishedAt })
            .ToListAsync(cancellationToken);
        if (entries.Count == 0)
        {
            return null;
        }

        return new DirectoryProductResponse(
            product.Id,
            product.Name,
            product.VendorName,
            product.WebsiteUrl,
            entries.Count(e => e.OriginKind == OriginKind.VendorPublication),
            entries.Count(e => e.OriginKind == OriginKind.WorkspacePublication),
            entries.Count(e => e.OriginKind == OriginKind.DirectContribution),
            entries.Max(e => e.PublishedAt));
    }

    /// <summary>
    /// The visible statements about the product, or <c>null</c> when the product has no page. With
    /// <paramref name="list"/> the test-result entries are projected onto that list; the experience
    /// reports are the same in both variants (C33).
    /// </summary>
    public async Task<ProductEntriesResponse?> FindEntriesAsync(Guid productId, ComparisonList? list, CancellationToken cancellationToken)
    {
        var product = await FindListedProductAsync(productId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var entries = await VisibleEntriesOf(product.Id).Select(x => x.Entry).ToListAsync(cancellationToken);
        if (entries.Count == 0)
        {
            return null;
        }

        // The current versions with what a statement shows. The consent record is never loaded (PRV-08).
        var versionIds = entries.Select(e => e.CurrentVersionId!.Value).ToList();
        var versions = await LoadVersionsAsync(versionIds, cancellationToken);

        var names = await valueNames.GetAsync(cancellationToken);
        var profiles = await contributors.GetAsync([.. entries.Select(e => e.ContributorProfileId).Distinct()], cancellationToken);
        var today = timeZone.DayOf(clock.GetUtcNow());

        var statements = entries
            .Select(entry => new Statement(entry, versions[entry.CurrentVersionId!.Value], ContributorOf(entry, profiles)))
            .OrderByDescending(s => s.Version.PublishedAt)
            .ThenBy(s => s.Entry.Id)
            .ToList();

        // One catalog read per release a report with assessed criteria is pinned to.
        var titles = new Dictionary<string, IReadOnlyList<CatalogCriterionTitle>>(StringComparer.Ordinal);
        foreach (var release in statements
            .Where(s => s.Entry.OriginKind == OriginKind.DirectContribution && s.Version.Assessments.Count > 0)
            .Select(s => s.Version.CatalogReleaseVersion)
            .Distinct(StringComparer.Ordinal))
        {
            titles[release] = await criterionTitles.GetAsync(release, cancellationToken)
                ?? throw new InvalidOperationException($"A published version is pinned to the catalog release {release}, which is not stored.");
        }

        var testResults = statements
            .Where(s => s.Entry.OriginKind != OriginKind.DirectContribution)
            .OrderBy(s => s.Entry.Channel == Channel.VendorOrAuditor ? 0 : 1)
            .ToList();
        var compared = new Dictionary<Guid, IReadOnlyList<ComparedCriterion>?>();
        foreach (var statement in testResults)
        {
            compared[statement.Version.Id] = await ComparedRowsAsync(statement.Version, list, cancellationToken);
        }

        return new ProductEntriesResponse(
            new ProductReference(product.Id, product.Name, product.VendorName),
            [.. testResults.Select(s => ToEntry(s, names, today, list, compared[s.Version.Id]))],
            [.. statements
                .Where(s => s.Entry.OriginKind == OriginKind.DirectContribution)
                .Select(s => ToReport(s, names, titles, today))],
            ComparisonOf(list));
    }

    /// <summary>
    /// One test-result entry in full (S42), or <c>null</c> when it has no page: unknown, hidden
    /// (<see cref="EntryVisibility"/>), an experience report (owner decision
    /// S7-27b 2 (a)), or without the version <paramref name="versionNumber"/>. Without a number the
    /// current version is shown; an earlier version of a visible entry stays readable (R-ENT-09) and
    /// is projected like the current one (decision 3 (a)).
    /// </summary>
    public async Task<EntryDetailResponse?> FindEntryAsync(
        Guid entryId, int? versionNumber, ComparisonList? list, CancellationToken cancellationToken)
    {
        var entry = await db.PublishedEntries.AsNoTracking()
            .Where(e => e.Id == entryId)
            .Where(EntryVisibility.IsVisible)
            .SingleOrDefaultAsync(cancellationToken);
        if (entry is null || entry.OriginKind == OriginKind.DirectContribution)
        {
            return null;
        }

        var product = await FindListedProductAsync(entry.SoftwareProductId, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var all = await db.PublishedEntryVersions.AsNoTracking()
            .Where(v => v.PublishedEntryId == entry.Id)
            .OrderByDescending(v => v.VersionNumber)
            .Select(v => new { v.Id, v.VersionNumber, v.PublishedAt })
            .ToListAsync(cancellationToken);
        var shown = versionNumber is { } number
            ? all.SingleOrDefault(v => v.VersionNumber == number)
            : all.SingleOrDefault(v => v.Id == entry.CurrentVersionId);
        if (shown is null)
        {
            return null;
        }

        var version = (await LoadVersionsAsync([shown.Id], cancellationToken))[shown.Id];
        var names = await valueNames.GetAsync(cancellationToken);
        var profiles = await contributors.GetAsync([entry.ContributorProfileId], cancellationToken);
        var statement = new Statement(entry, version, ContributorOf(entry, profiles));
        var compared = await ComparedRowsAsync(version, list, cancellationToken);

        return new EntryDetailResponse(
            new ProductReference(product.Id, product.Name, product.VendorName),
            ToEntry(statement, names, timeZone.DayOf(clock.GetUtcNow()), list, compared),
            shown.Id == entry.CurrentVersionId,
            [.. all.Select(v => new EntryVersionReference(v.VersionNumber, v.PublishedAt, v.Id == entry.CurrentVersionId))],
            list is null ? await OwnScopeTableAsync(version, cancellationToken) : TableOf(compared),
            ComparisonOf(list));
    }

    /// <summary>The versions with what a statement shows. The consent record is never loaded (PRV-08).</summary>
    private Task<Dictionary<Guid, PublishedEntryVersion>> LoadVersionsAsync(List<Guid> versionIds, CancellationToken cancellationToken) =>
        db.PublishedEntryVersions.AsNoTracking()
            .Where(v => versionIds.Contains(v.Id))
            .Include(v => v.AppTypes)
            .Include(v => v.UseCases)
            .Include(v => v.Assessments)
            .Include(v => v.TestEvidences)
            .Include(v => v.ExperienceReport)
            .AsSplitQuery()
            .ToDictionaryAsync(v => v.Id, cancellationToken);

    /// <summary>
    /// The list's requirement criteria with the version's statements; <c>null</c> in the public
    /// variant and for a version without assessments, which has nothing to compare (PUB-14).
    /// </summary>
    private async Task<IReadOnlyList<ComparedCriterion>?> ComparedRowsAsync(
        PublishedEntryVersion version, ComparisonList? list, CancellationToken cancellationToken) =>
        list is null || version.Assessments.Count == 0
            ? null
            : Comparison.Rows(list, await comparisons.MatchAsync(version.CatalogReleaseVersion, list, cancellationToken), version);

    private static ComparisonResponse? ComparisonOf(ComparisonList? list) =>
        list is null ? null : new ComparisonResponse(list.Id, list.Name, list.Release);

    private static List<EntryAssessmentResponse>? TableOf(IReadOnlyList<ComparedCriterion>? compared) =>
        compared is null
            ? null
            : [.. compared.Select(row => new EntryAssessmentResponse(
                row.Criterion.RevisionId,
                row.Criterion.Number,
                row.Criterion.Title,
                row.Criterion.PlainLanguageTitle,
                EntryWireNames.Of(row.Value),
                row.Note))];

    /// <summary>The version's own scope in the order of its catalog release; <c>null</c> without assessments.</summary>
    private async Task<List<EntryAssessmentResponse>?> OwnScopeTableAsync(PublishedEntryVersion version, CancellationToken cancellationToken)
    {
        if (version.Assessments.Count == 0)
        {
            return null;
        }

        var release = await criterionTitles.GetAsync(version.CatalogReleaseVersion, cancellationToken)
            ?? throw new InvalidOperationException(
                $"A published version is pinned to the catalog release {version.CatalogReleaseVersion}, which is not stored.");
        var assessed = version.Assessments.ToDictionary(a => a.CriterionRevisionId);
        var rows = release
            .Where(criterion => assessed.ContainsKey(criterion.RevisionId))
            .Select(criterion => new EntryAssessmentResponse(
                criterion.RevisionId,
                criterion.Number,
                criterion.Title,
                criterion.PlainLanguageTitle,
                EntryWireNames.Of(assessed[criterion.RevisionId].Fulfillment),
                assessed[criterion.RevisionId].EvidenceNote))
            .ToList();
        return rows.Count == assessed.Count
            ? rows
            : throw new InvalidOperationException(
                $"The version {version.Id} assesses a criterion that is not part of its catalog release {version.CatalogReleaseVersion}.");
    }

    /// <summary>The product the id means: itself, or the one it was merged into (PUB-07); <c>null</c> for an unknown id.</summary>
    private Task<SoftwareProduct?> FindListedProductAsync(Guid productId, CancellationToken cancellationToken) =>
        resolver.ResolveAsync(productId, cancellationToken);

    /// <summary>The visible entries of a product that is not merged: its own and those of its duplicates.</summary>
    private IQueryable<VisibleEntry> VisibleEntriesOf(Guid productId)
    {
        var products = MergedProducts.CountingAs(db, productId);
        return db.PublishedEntries.AsNoTracking()
            .Where(entry => products.Contains(entry.SoftwareProductId))
            .Where(EntryVisibility.IsVisible)
            .Join(
                db.PublishedEntryVersions.AsNoTracking(),
                entry => entry.CurrentVersionId,
                version => (Guid?)version.Id,
                (entry, version) => new VisibleEntry { Entry = entry, Version = version });
    }

    /// <summary>
    /// The entry card of a test result that is not stored (R-VEN-06; S8-17b): the projection every
    /// read of the product page uses, on an entry and a version the factory built for a preview.
    /// Nothing is read from the directory; the profile and the catalog names are looked up as for
    /// a stored entry.
    /// </summary>
    public async Task<EntryResponse> PreviewEntryAsync(PublishedEntry entry, PublishedEntryVersion version, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(version);
        var names = await valueNames.GetAsync(cancellationToken);
        var profiles = await contributors.GetAsync([entry.ContributorProfileId], cancellationToken);
        return ToEntry(
            new Statement(entry, version, ContributorOf(entry, profiles)), names, timeZone.DayOf(clock.GetUtcNow()), list: null, compared: null);
    }

    /// <summary>
    /// The card of an entry in whatever state for the moderator's case S83 (SPEC R-MOD-08, §8.34;
    /// S9-13a): the entry card of a test result or the report card of an experience report in its
    /// current version, projected like the product page does it against the entry's own scope —
    /// also for a restricted or withdrawn entry, which no public read shows. <c>null</c> for an
    /// unknown entry. Read only through <c>IEntryModeration.ReadCaseAsync</c>, behind the
    /// Moderator's policy; the consent record is never loaded (PRV-08).
    /// </summary>
    public async Task<object?> ModerationCardAsync(Guid entryId, CancellationToken cancellationToken)
    {
        var entry = await db.PublishedEntries.AsNoTracking().SingleOrDefaultAsync(e => e.Id == entryId, cancellationToken);
        if (entry?.CurrentVersionId is not { } versionId)
        {
            return null;
        }

        var version = (await LoadVersionsAsync([versionId], cancellationToken))[versionId];
        var names = await valueNames.GetAsync(cancellationToken);
        var profiles = await contributors.GetAsync([entry.ContributorProfileId], cancellationToken);
        var statement = new Statement(entry, version, ContributorOf(entry, profiles));
        var today = timeZone.DayOf(clock.GetUtcNow());
        if (entry.OriginKind != OriginKind.DirectContribution)
        {
            return ToEntry(statement, names, today, list: null, compared: null);
        }

        var titles = new Dictionary<string, IReadOnlyList<CatalogCriterionTitle>>(StringComparer.Ordinal);
        if (version.Assessments.Count > 0)
        {
            titles[version.CatalogReleaseVersion] = await criterionTitles.GetAsync(version.CatalogReleaseVersion, cancellationToken)
                ?? throw new InvalidOperationException(
                    $"A published version is pinned to the catalog release {version.CatalogReleaseVersion}, which is not stored.");
        }

        return ToReport(statement, names, titles, today);
    }

    private EntryResponse ToEntry(
        Statement statement,
        CatalogValueNames names,
        DateOnly today,
        ComparisonList? list,
        IReadOnlyList<ComparedCriterion>? compared)
    {
        var (entry, version, contributor) = statement;
        var published = timeZone.DayOf(version.PublishedAt);
        return new EntryResponse(
            entry.Id,
            EntryWireNames.Of(entry.Channel),
            EntryWireNames.Of(entry.OriginKind),
            contributor,
            version.VersionNumber,
            version.PublishedAt,
            version.CatalogReleaseVersion,
            version.WasTested ?? throw new InvalidOperationException($"The test-result entry {entry.Id} has no test status (SIG-03)."),
            EntryAge.Months(published, today),
            EntryAge.IsStale(published, today, settings.StaleAfterMonths),
            new DocumentationResponse(EvidencesOf(version, names)),
            // Eight counts in both variants, of the own scope or of the list's criteria; nothing else (SIG-07).
            list is null ? OwnScopeCounts(version) : compared is null ? null : FulfillmentCounts.Of(compared.Select(row => row.Value)),
            ContextOf(version, names),
            list is null ? null : Comparison.ProcedureAnswers(list, version));
    }

    private ExperienceReportResponse ToReport(
        Statement statement,
        CatalogValueNames names,
        Dictionary<string, IReadOnlyList<CatalogCriterionTitle>> titles,
        DateOnly today)
    {
        var (entry, version, contributor) = statement;
        var report = version.ExperienceReport
            ?? throw new InvalidOperationException($"The direct contribution {entry.Id} has no experience report.");
        var published = timeZone.DayOf(version.PublishedAt);
        return new ExperienceReportResponse(
            entry.Id,
            contributor,
            version.VersionNumber,
            version.PublishedAt,
            EntryAge.Months(published, today),
            EntryAge.IsStale(published, today, settings.StaleAfterMonths),
            report.AssistiveTechnologyContext,
            report.ProductVersionUsed,
            report.NarrativeDe,
            ContextOf(version, names),
            version.Assessments.Count == 0 ? [] : AssessedCriteria(version, titles[version.CatalogReleaseVersion]));
    }

    /// <summary>
    /// The counts against the version's own scope: its stored rows are the scope (one per criterion,
    /// <c>Unknown</c> where none was stated, PUB-12), so nothing is „not covered“. <c>null</c> for a
    /// version published without assessments (PUB-14) — never eight zeros, which would read as an
    /// assessment.
    /// </summary>
    internal static FulfillmentCounts? OwnScopeCounts(PublishedEntryVersion version) =>
        version.Assessments.Count == 0
            ? null
            : FulfillmentCounts.Of(version.Assessments.Select(a => CrossReleaseProjection.Of(a.Fulfillment)));

    private static List<ReportAssessmentResponse> AssessedCriteria(
        PublishedEntryVersion version, IReadOnlyList<CatalogCriterionTitle> release)
    {
        var assessed = version.Assessments.ToDictionary(a => a.CriterionRevisionId);
        var listed = release
            .Where(criterion => assessed.ContainsKey(criterion.RevisionId))
            .Select(criterion =>
            {
                var assessment = assessed[criterion.RevisionId];
                return new ReportAssessmentResponse(
                    criterion.RevisionId,
                    criterion.Number,
                    criterion.Title,
                    criterion.PlainLanguageTitle,
                    EntryWireNames.Of(assessment.Fulfillment),
                    assessment.EvidenceNote);
            })
            .ToList();
        if (listed.Count != assessed.Count)
        {
            throw new InvalidOperationException(
                $"The version {version.Id} assesses a criterion that is not part of its catalog release {version.CatalogReleaseVersion}.");
        }

        return listed;
    }

    /// <summary>The evidences of a procedure first, in catalog order, then other tests by name, then own tests.</summary>
    private static List<PublishedEvidenceResponse> EvidencesOf(PublishedEntryVersion version, CatalogValueNames names)
    {
        var procedures = Positions(names.TestTypes);
        return [.. version.TestEvidences
            .OrderBy(e => e.TestKind switch { TestKind.Procedure => 0, TestKind.Other => 1, _ => 2 })
            .ThenBy(e => e.TestTypeKey is { } key && procedures.TryGetValue(key, out var p) ? p.Index : int.MaxValue)
            .ThenBy(e => e.TestTypeKey ?? e.OtherTestTypeName, StringComparer.Ordinal)
            .ThenBy(e => e.Id)
            .Select(e => new PublishedEvidenceResponse(
                EntryWireNames.Of(e.TestKind),
                e.TestTypeKey is { } key ? (procedures.TryGetValue(key, out var p) ? p.Name : key) : e.OtherTestTypeName,
                e.TestedByName,
                e.TestDate,
                e.TestedVersion,
                e.EvidenceUrl))];
    }

    private static EntryContextResponse? ContextOf(PublishedEntryVersion version, CatalogValueNames names) =>
        version.ContextSource is not { } source
            ? null
            : new EntryContextResponse(
                EntryWireNames.Of(source),
                InCatalogOrder(version.AppTypes.Select(a => a.AppTypeKey), names.AppTypes),
                InCatalogOrder(version.UseCases.Select(u => u.UseCaseTemplateKey), names.UseCases));

    /// <summary>
    /// The values by their catalog name in catalog order. A key the catalog no longer knows keeps
    /// its key as its name, after the known ones — the stated fact is still shown.
    /// </summary>
    internal static List<DirectoryValueName> InCatalogOrder(IEnumerable<string> keys, IReadOnlyList<CatalogValueName> catalog)
    {
        var position = Positions(catalog);
        return [.. keys
            .OrderBy(k => position.TryGetValue(k, out var p) ? p.Index : int.MaxValue)
            .ThenBy(k => k, StringComparer.Ordinal)
            .Select(k => new DirectoryValueName(k, position.TryGetValue(k, out var p) ? p.Name : k))];
    }

    private static Dictionary<string, (int Index, string Name)> Positions(IReadOnlyList<CatalogValueName> catalog) =>
        catalog.Select((value, index) => (value, index))
            .ToDictionary(p => p.value.Key, p => (p.index, p.value.Name), StringComparer.Ordinal);

    /// <summary>
    /// The profile an entry was published under. Every write path publishes under a stored profile
    /// (the factory's caller checks it), and no foreign key can say so across two contexts
    /// (ADR-014) — a missing one is a broken row, not an anonymous statement.
    /// </summary>
    private static ContributorResponse ContributorOf(PublishedEntry entry, IReadOnlyDictionary<Guid, PublicContributor> profiles) =>
        profiles.TryGetValue(entry.ContributorProfileId, out var profile)
            ? new ContributorResponse(profile.DisplayName, EntryWireNames.Of(profile.Kind))
            : throw new InvalidOperationException($"The entry {entry.Id} names a contributor profile that is not stored.");

    private sealed record Statement(PublishedEntry Entry, PublishedEntryVersion Version, ContributorResponse Contributor);

    /// <summary>An entry with its current version; a class with an initializer so EF Core can translate access to its members.</summary>
    private sealed class VisibleEntry
    {
        public required PublishedEntry Entry { get; init; }

        public required PublishedEntryVersion Version { get; init; }
    }
}
