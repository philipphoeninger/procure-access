// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;

namespace ProcureAccess.Modules.Directory.MyContributions;

/// <summary>
/// The entries published under a set of contributor profiles, for the list „Meine Beiträge“ S53
/// (SPEC R-CTR-05, §8.28; S8-18a): every origin kind and every state — a withdrawn entry stays in
/// the list with its date —, the newest publication first.
/// </summary>
/// <remarks>
/// <para><b>Whose profiles</b> is the endpoint's question, asked of IdentityAccess for the caller
/// (<see cref="ICallerContributorProfiles.OfCallerAsync"/>); this class reads what it is given and
/// knows no user (PRV-04).</para>
/// <para><b>What it reads:</b> the entry, the version the directory shows (its number and date)
/// and the product's name — never the content of a version, so a purged report (PRV-10) reads the
/// same as any other. An entry without a shown version is left out: the factory never stores
/// one.</para>
/// </remarks>
internal sealed class MyContributionList(DirectoryDbContext db)
{
    public async Task<IReadOnlyList<MyContributionResponse>> ReadAsync(
        IReadOnlyDictionary<Guid, PublicContributor> profiles, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profiles);
        if (profiles.Count == 0)
        {
            return [];
        }

        var profileIds = profiles.Keys.ToList();
        var rows = await db.PublishedEntries.AsNoTracking()
            .Where(e => profileIds.Contains(e.ContributorProfileId) && e.CurrentVersionId != null)
            .Join(db.PublishedEntryVersions, e => e.CurrentVersionId, v => v.Id, (e, v) => new { Entry = e, v.VersionNumber, v.PublishedAt })
            // The product the directory shows the entry under: its own, or the target of a merged duplicate (S8-22b).
            .Join(db.SoftwareProducts, x => x.Entry.SoftwareProductId, p => p.Id, (x, p) => new
            {
                x.Entry,
                x.VersionNumber,
                x.PublishedAt,
                ProductId = p.MergedIntoId ?? p.Id,
            })
            .Join(db.SoftwareProducts, x => x.ProductId, p => p.Id, (x, p) => new
            {
                x.Entry.Id,
                SoftwareProductId = x.ProductId,
                ProductName = p.Name,
                x.Entry.OriginKind,
                x.Entry.ContributorProfileId,
                x.Entry.State,
                x.Entry.WithdrawnAt,
                x.VersionNumber,
                x.PublishedAt,
            })
            .OrderByDescending(r => r.PublishedAt)
            .ThenBy(r => r.Id)
            .ToListAsync(cancellationToken);

        return [.. rows.Select(r => new MyContributionResponse(
            r.Id,
            r.SoftwareProductId,
            r.ProductName,
            KindOf(r.OriginKind),
            ProfileOf(profiles[r.ContributorProfileId]),
            r.PublishedAt,
            r.VersionNumber,
            StateOf(r.State),
            r.WithdrawnAt))];
    }

    /// <summary>The kind of a contribution, as „{{product}} – {{kind}}“ names it (UX copy §5.12).</summary>
    internal static string KindOf(OriginKind originKind) => originKind switch
    {
        OriginKind.WorkspacePublication => "projectEntry",
        OriginKind.VendorPublication => "testResult",
        OriginKind.DirectContribution => "experienceReport",
        _ => throw new ArgumentOutOfRangeException(nameof(originKind), originKind, "Unknown origin kind."),
    };

    /// <summary>
    /// The status the list shows (<c>contribute.mine.state.*</c>): an entry the directory shows is
    /// „Sichtbar“ — also while it is flagged or under review (<see cref="Search.EntryVisibility"/>) —,
    /// a restricted one „Eingeschränkt“, a withdrawn one „Zurückgezogen“.
    /// </summary>
    internal static string StateOf(EntryState state) => state switch
    {
        EntryState.Published or EntryState.Flagged or EntryState.UnderReview => "published",
        EntryState.Restricted => "restricted",
        EntryState.Withdrawn => "withdrawn",
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown entry state."),
    };

    private static ContributorResponse ProfileOf(PublicContributor profile) =>
        new(profile.DisplayName, EntryWireNames.Of(profile.Kind));
}

/// <summary>
/// One contribution of the caller (SPEC §8.28): the entry's id — for S42, which shows project
/// entries and test results, and for the withdrawal —, the product's id and name — for S41, where a
/// report is shown —, the kind, the profile it was published under, the date and number of the
/// version the directory shows, the status and, once withdrawn, the date of the withdrawal. The
/// profile is named as K3 names it — display name and kind, no id (PRV-04).
/// </summary>
internal sealed record MyContributionResponse(
    Guid EntryId,
    Guid SoftwareProductId,
    string ProductName,
    string Kind,
    ContributorResponse Profile,
    DateTimeOffset PublishedAt,
    int VersionNumber,
    string State,
    DateTimeOffset? WithdrawnAt);
