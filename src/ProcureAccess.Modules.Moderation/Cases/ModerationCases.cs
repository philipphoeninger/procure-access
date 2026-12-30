// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Moderation.Persistence;

namespace ProcureAccess.Modules.Moderation.Cases;

/// <summary>
/// The moderator's queue S82 (SPEC R-MOD-07, §8.34; S9-12, S9-13a). <b>Open cases:</b> every entry
/// that is flagged or under review, read through <see cref="IEntryModeration"/>, and every
/// restricted entry that got a newer version since its restriction — the one with the oldest first
/// open report first, a new version of a restricted entry by its day, a case nobody reported
/// last. <b>Restricted entries:</b> every restricted entry with the moment of its restriction,
/// the newest first. Each names kind, product and the display name of the publishing profile.
/// </summary>
/// <remarks>
/// <para><b>Nothing of a reporter (PRV-04, SPEC SD27)</b>, no description, no account and no
/// profile id: the queue counts reports, it does not show them.</para>
/// <para><b>Two contexts, no join (ADR-014):</b> the entries come from the Directory, the counts
/// and the restrictions from this module's reports and log, matched in memory. The numbers are
/// small; only <see cref="ListedAtMost"/> of each list are answered, the totals name the rest.</para>
/// <para><b>Which entries are restricted</b> is asked of the log — the entries with a
/// <c>Restrict</c> action — and then of the Directory, whose state decides: a reinstated or
/// withdrawn entry is not listed. The last restriction of an entry gives the moment and the
/// version that was restricted.</para>
/// <para><b>Not yet:</b> the cases of counter-statements come with S9-16.</para>
/// </remarks>
internal sealed class ModerationCases(ModerationDbContext db, IEntryModeration entries, IContributorProfiles profiles)
{
    /// <summary>At most this many cases per list, as the administration's list (SPEC R-MOD-07, §8.29).</summary>
    public const int ListedAtMost = 50;

    public async Task<ModerationCasesResponse> ListAsync(CancellationToken cancellationToken)
    {
        var cases = await entries.ListOpenCasesAsync(cancellationToken);
        var entryIds = cases.Select(c => c.Id).ToList();
        var reports = await db.ContentReports.AsNoTracking()
            .Where(r => entryIds.Contains(r.PublishedEntryId) && r.CounterStatementId == null && r.State == ReportState.Open)
            .GroupBy(r => r.PublishedEntryId)
            .Select(g => new { EntryId = g.Key, Count = g.Count(), First = g.Min(r => r.CreatedAt) })
            .ToDictionaryAsync(g => g.EntryId, cancellationToken);

        var restricted = await RestrictedAsync(cancellationToken);

        var open = cases
            .Select(c => (Entry: c, Reports: reports.GetValueOrDefault(c.Id)))
            .Select(c => (c.Entry, State: StateOf(c.Entry.State), Count: c.Reports?.Count ?? 0, First: c.Reports?.First, Day: c.Reports?.First))
            // A restricted entry with a newer version is an open case again, placed by the day of that version.
            .Concat(restricted.Where(r => r.HasNewVersion).Select(r => (
                r.Entry, State: "restrictedNewVersion", Count: 0, First: (DateTimeOffset?)null, Day: (DateTimeOffset?)r.Entry.CurrentVersionPublishedAt)))
            // A case nobody reported after the others. The id makes the order stable.
            .OrderBy(c => c.Day is null)
            .ThenBy(c => c.Day)
            .ThenBy(c => c.Entry.Id)
            .ToList();
        var listedOpen = open.Take(ListedAtMost).ToList();
        var listedRestricted = restricted
            .OrderByDescending(r => r.RestrictedAt)
            .ThenBy(r => r.Entry.Id)
            .Take(ListedAtMost)
            .ToList();

        var publishers = await profiles.GetAsync(
            [.. listedOpen.Select(c => c.Entry).Concat(listedRestricted.Select(r => r.Entry)).Select(e => e.ContributorProfileId).Distinct()],
            cancellationToken);
        return new ModerationCasesResponse(
            open.Count,
            restricted.Count,
            [.. listedOpen.Select(c => new OpenCaseResponse(
                "entry", c.Entry.Id, KindOf(c.Entry.OriginKind), c.Entry.ProductName, PublisherOf(c.Entry, publishers), c.State, c.Count, c.First))],
            [.. listedRestricted.Select(r => new RestrictedCaseResponse(
                r.Entry.Id, KindOf(r.Entry.OriginKind), r.Entry.ProductName, PublisherOf(r.Entry, publishers), r.RestrictedAt, r.HasNewVersion))]);
    }

    /// <summary>Every entry that is restricted now, with the moment of its last restriction and whether its current version is a newer one.</summary>
    private async Task<List<(ModeratedEntry Entry, DateTimeOffset RestrictedAt, bool HasNewVersion)>> RestrictedAsync(CancellationToken cancellationToken)
    {
        var restrictions = await db.ModerationActions.AsNoTracking()
            .Where(a => a.Action == ModerationActionKind.Restrict && a.CounterStatementId == null)
            .Select(a => new { a.PublishedEntryId, a.PublishedEntryVersionId, a.CreatedAt })
            .ToListAsync(cancellationToken);
        var last = restrictions
            .GroupBy(a => a.PublishedEntryId)
            .ToDictionary(g => g.Key, g => g.MaxBy(a => a.CreatedAt)!);
        var states = await entries.GetAsync([.. last.Keys], cancellationToken);
        return [.. states.Values
            .Where(e => e.State == ModeratedEntryState.Restricted)
            .Select(e => (e, last[e.Id].CreatedAt, last[e.Id].PublishedEntryVersionId != e.CurrentVersionId))];
    }

    /// <summary>The kind of an entry, as „Meine Beiträge“ names it (<c>contribute.mine.kind.*</c>).</summary>
    internal static string KindOf(OriginKind originKind) => originKind switch
    {
        OriginKind.WorkspacePublication => "projectEntry",
        OriginKind.VendorPublication => "testResult",
        OriginKind.DirectContribution => "experienceReport",
        _ => throw new ArgumentOutOfRangeException(nameof(originKind), originKind, "Unknown origin kind."),
    };

    private static string StateOf(ModeratedEntryState state) => state switch
    {
        ModeratedEntryState.Flagged => "flagged",
        ModeratedEntryState.UnderReview => "underReview",
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Not the state of an open case."),
    };

    /// <summary>
    /// The profile an entry was published under, as K3 names it. Every write path publishes under
    /// a stored profile; a missing one is a broken row (as the product page says).
    /// </summary>
    private static CasePublisherResponse PublisherOf(ModeratedEntry entry, IReadOnlyDictionary<Guid, PublicContributor> publishers) =>
        publishers.TryGetValue(entry.ContributorProfileId, out var profile)
            ? new CasePublisherResponse(profile.DisplayName, KindOf(profile.Kind))
            : throw new InvalidOperationException($"The entry {entry.Id} names a contributor profile that is not stored.");

    private static string KindOf(PublicContributorKind kind) => kind switch
    {
        PublicContributorKind.Individual => "individual",
        PublicContributorKind.Institution => "institution",
        PublicContributorKind.Vendor => "vendor",
        PublicContributorKind.Auditor => "auditor",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown contributor kind."),
    };
}

/// <summary>The queue of SPEC §8.34: at most 50 of each list, the totals count all.</summary>
/// <param name="OpenTotal">How many cases are open.</param>
/// <param name="RestrictedTotal">How many entries are restricted.</param>
/// <param name="Open">The open cases, the oldest first open report first.</param>
/// <param name="Restricted">The restricted entries, the newest restriction first.</param>
internal sealed record ModerationCasesResponse(
    int OpenTotal, int RestrictedTotal, IReadOnlyList<OpenCaseResponse> Open, IReadOnlyList<RestrictedCaseResponse> Restricted);

/// <summary>One open case. Nothing of a reporter, no account, no profile id.</summary>
/// <param name="Kind"><c>entry</c>; <c>statement</c> with S9-16.</param>
/// <param name="Id">The entry: the address of S83.</param>
/// <param name="EntryKind"><c>projectEntry</c>, <c>testResult</c> or <c>experienceReport</c>.</param>
/// <param name="ProductName">The product the directory shows the entry under.</param>
/// <param name="Publisher">The profile of the entry, as K3 names it.</param>
/// <param name="State"><c>flagged</c>, <c>underReview</c> or <c>restrictedNewVersion</c>.</param>
/// <param name="OpenReports">How many reports of the entry are open.</param>
/// <param name="FirstReportAt">The moment of the first open report; <c>null</c> for a case nobody reported.</param>
internal sealed record OpenCaseResponse(
    string Kind,
    Guid Id,
    string? EntryKind,
    string ProductName,
    CasePublisherResponse Publisher,
    string State,
    int OpenReports,
    DateTimeOffset? FirstReportAt);

/// <summary>The publishing profile: display name and self-declared kind, both public by design.</summary>
internal sealed record CasePublisherResponse(string DisplayName, string Kind);

/// <summary>One restricted entry of the second list (SPEC §8.34), with the moment of its restriction from the log.</summary>
internal sealed record RestrictedCaseResponse(
    Guid Id, string EntryKind, string ProductName, CasePublisherResponse Publisher, DateTimeOffset RestrictedAt, bool HasNewVersion);
