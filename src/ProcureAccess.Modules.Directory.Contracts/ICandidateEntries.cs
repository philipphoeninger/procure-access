// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// What the Workspace may know and say about the entries its candidate products were published
/// as (ARCHITECTURE §4.3, §5.5; SPEC R-PUB-07, R-PUB-09, R-CAN-09; S8-10b). The directory is the
/// one place that knows whether a candidate has an entry: the Workspace stores no copy of that
/// state, so a withdrawal by the publishing profile shows there without any hand-over.
/// </summary>
/// <remarks>
/// The caller names candidates it has read through its organisation filter; the directory cannot
/// check that, and it answers nothing but what the organisation published itself.
/// </remarks>
public interface ICandidateEntries
{
    /// <summary>
    /// The entry of each of <paramref name="candidateProductIds"/> that has one which is not
    /// withdrawn, by candidate id, in one query. A candidate without such an entry is missing
    /// from the answer.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, CandidateEntry>> FindAsync(
        IReadOnlyCollection<Guid> candidateProductIds, CancellationToken cancellationToken);

    /// <summary>
    /// Makes every entry published from <paramref name="candidateProductIds"/> forget its
    /// candidate, because the candidates are removed (WSP-04, PRV-03): the entries stay as they
    /// are, withdrawn ones too, and no longer name anything of a workspace.
    /// </summary>
    Task ForgetAsync(IReadOnlyCollection<Guid> candidateProductIds, CancellationToken cancellationToken);
}

/// <summary>The entry a candidate product was published as, with the version the directory shows.</summary>
/// <param name="ContributorProfileId">The profile it was published under — the only one that may publish it again (PUB-15).</param>
/// <param name="FirstPublishedAt">When the entry appeared in the directory.</param>
/// <param name="VersionNumber">The number of the current version.</param>
/// <param name="PublishedAt">When the current version was published.</param>
public sealed record CandidateEntry(
    Guid EntryId,
    Guid SoftwareProductId,
    Guid ContributorProfileId,
    DateTimeOffset FirstPublishedAt,
    int VersionNumber,
    DateTimeOffset PublishedAt);
