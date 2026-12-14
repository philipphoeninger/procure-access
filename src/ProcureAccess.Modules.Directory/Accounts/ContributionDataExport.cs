// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.MyContributions;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;

namespace ProcureAccess.Modules.Directory.Accounts;

/// <summary>
/// The Directory section of the personal data export (<see cref="IContributionDataExport"/>; SPEC
/// R-AUTH-09, §8.4 <c>contributions</c>; PRV-07; S8-24): the entries published under the given
/// profiles with every version and what it states.
/// </summary>
/// <remarks>
/// <para><b>Whose profiles</b> is the caller's question (PRV-04); this class reads what it is given
/// and knows no user.</para>
/// <para><b>The one read of a consent record.</b> No answer of the directory carries a consent
/// (PRV-08, PRV-09); the export does, because it is the author's own statement and goes to the
/// author alone (SPEC §8.4).</para>
/// <para><b>Purged content is <c>null</c></b> (PRV-10): the columns are read as they are stored.</para>
/// <para><b>Named as the rest of the file:</b> kind and state as „Meine Beiträge“ (SPEC §8.28),
/// a criterion by number and title (<c>PlainLanguageTitle ?? Title</c>) of the version's release,
/// an assessment by the name of its level, an evidence as the evidences of a project. No ids, no
/// counts or sums of the levels (SIG-01).</para>
/// </remarks>
internal sealed class ContributionDataExport(
    DirectoryDbContext db, ICatalogValueNames valueNames, ICatalogCriterionTitles criterionTitles) : IContributionDataExport
{
    public async Task<IReadOnlyList<ExportedContribution>> GetOfProfilesAsync(
        IReadOnlyCollection<Guid> contributorProfileIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contributorProfileIds);
        if (contributorProfileIds.Count == 0)
        {
            return [];
        }

        // The product the directory shows the entry under: its own, or the target of a merged duplicate (S8-22b).
        var entries = await (from e in db.PublishedEntries.AsNoTracking()
                             join own in db.SoftwareProducts.AsNoTracking() on e.SoftwareProductId equals own.Id
                             join shown in db.SoftwareProducts.AsNoTracking() on own.MergedIntoId ?? own.Id equals shown.Id
                             where contributorProfileIds.Contains(e.ContributorProfileId)
                             orderby e.FirstPublishedAt, e.Id
                             select new { Entry = e, Product = shown.Name })
                            .ToListAsync(cancellationToken);
        if (entries.Count == 0)
        {
            return [];
        }

        var entryIds = entries.Select(e => e.Entry.Id).ToList();
        var versions = await db.PublishedEntryVersions.AsNoTracking()
            .Where(v => entryIds.Contains(v.PublishedEntryId))
            .Include(v => v.AppTypes)
            .Include(v => v.UseCases)
            .Include(v => v.Assessments)
            .Include(v => v.TestEvidences)
            .Include(v => v.ExperienceReport)
            .Include(v => v.Consent)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        var versionsOf = versions.ToLookup(v => v.PublishedEntryId);

        var names = await valueNames.GetAsync(cancellationToken);
        var titles = new Dictionary<string, IReadOnlyList<CatalogCriterionTitle>>(StringComparer.Ordinal);
        foreach (var release in versions.Where(v => v.Assessments.Count > 0).Select(v => v.CatalogReleaseVersion).Distinct(StringComparer.Ordinal))
        {
            titles[release] = await criterionTitles.GetAsync(release, cancellationToken)
                ?? throw new InvalidOperationException(
                    $"A published version is pinned to the catalog release {release}, which is not stored.");
        }

        return [.. entries.Select(e => new ExportedContribution(
            e.Entry.ContributorProfileId,
            e.Product,
            MyContributionList.KindOf(e.Entry.OriginKind),
            MyContributionList.StateOf(e.Entry.State),
            e.Entry.WithdrawnAt,
            [.. versionsOf[e.Entry.Id].OrderBy(v => v.VersionNumber).Select(v => VersionOf(e.Entry, v, names, titles))]))];
    }

    private static ExportedContributionVersion VersionOf(
        PublishedEntry entry,
        PublishedEntryVersion version,
        CatalogValueNames names,
        Dictionary<string, IReadOnlyList<CatalogCriterionTitle>> titles)
    {
        var appTypes = NamesOf(version.AppTypes.Select(a => a.AppTypeKey), names.AppTypes);
        var assessments = version.Assessments.Count == 0 ? [] : AssessmentsOf(version, titles[version.CatalogReleaseVersion]);
        if (entry.OriginKind == OriginKind.DirectContribution)
        {
            var report = version.ExperienceReport
                ?? throw new InvalidOperationException($"The direct contribution {entry.Id} has no experience report.");
            return new ExportedContributionVersion(
                version.VersionNumber,
                version.PublishedAt,
                TestResult: null,
                new ExportedReportContent(
                    version.CatalogReleaseVersion,
                    report.NarrativeDe,
                    report.AssistiveTechnologyContext,
                    report.ProductVersionUsed,
                    appTypes,
                    assessments,
                    new ExportedReportConsent(report.ConsentedAt, report.ConsentTextVersion)));
        }

        return new ExportedContributionVersion(
            version.VersionNumber,
            version.PublishedAt,
            new ExportedTestResultContent(
                version.CatalogReleaseVersion,
                version.WasTested ?? throw new InvalidOperationException($"The test-result entry {entry.Id} has no test status (SIG-03)."),
                [.. version.TestEvidences
                    .OrderBy(t => t.TestKind)
                    .ThenBy(t => t.TestTypeKey ?? t.OtherTestTypeName, StringComparer.Ordinal)
                    .ThenBy(t => t.Id)
                    .Select(t => new ExportedPublishedEvidence(
                        EntryWireNames.Of(t.TestKind), t.TestTypeKey, t.OtherTestTypeName, t.TestedByName, t.TestDate, t.TestedVersion, t.EvidenceUrl))],
                appTypes,
                NamesOf(version.UseCases.Select(u => u.UseCaseTemplateKey), names.UseCases),
                assessments,
                version.Consent is { } consent
                    ? new ExportedPublicationConsent(consent.ConsentGivenBy, consent.OnBehalfOf, consent.ConsentedAt, consent.EvidenceNote)
                    : null),
            Report: null);
    }

    private static List<string> NamesOf(IEnumerable<string> keys, IReadOnlyList<CatalogValueName> catalog) =>
        [.. ProductPage.InCatalogOrder(keys, catalog).Select(value => value.Name)];

    /// <summary>The stored assessments in the order of the version's release.</summary>
    private static List<ExportedAssessment> AssessmentsOf(PublishedEntryVersion version, IReadOnlyList<CatalogCriterionTitle> release)
    {
        var assessed = version.Assessments.ToDictionary(a => a.CriterionRevisionId);
        var listed = release
            .Where(criterion => assessed.ContainsKey(criterion.RevisionId))
            .Select(criterion => new ExportedAssessment(
                criterion.Number,
                criterion.PlainLanguageTitle ?? criterion.Title,
                EntryWireNames.Of(assessed[criterion.RevisionId].Fulfillment),
                assessed[criterion.RevisionId].EvidenceNote))
            .ToList();
        return listed.Count == assessed.Count
            ? listed
            : throw new InvalidOperationException(
                $"The version {version.Id} assesses a criterion that is not part of its catalog release {version.CatalogReleaseVersion}.");
    }
}
