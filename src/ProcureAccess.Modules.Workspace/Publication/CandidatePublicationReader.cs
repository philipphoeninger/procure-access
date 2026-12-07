// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.Workspace.Candidates;

namespace ProcureAccess.Modules.Workspace.Publication;

/// <summary>
/// The published state of candidate products for the candidate and project views (SPEC R-PUB-07,
/// R-PUB-09, §8.20; S8-10b). The directory says whether a candidate has an entry
/// (<see cref="ICandidateEntries"/>) — nothing of it is stored in the workspace —, IdentityAccess
/// names the profile and says whether it is the caller's own.
/// </summary>
/// <remarks>
/// <b>What a member learns about the profile (PRV-04):</b> its display name — which the directory
/// shows to everyone — and whether it is their own. The profile's id is given to its own user
/// only; nothing says whose profile another one is.
/// </remarks>
internal sealed class CandidatePublicationReader(
    ICandidateEntries entries, IContributorProfiles profiles, ICallerContributorProfiles callerProfiles)
{
    /// <summary><paramref name="candidate"/> with its published state as <paramref name="caller"/> may see it.</summary>
    public async Task<CandidateResponse> WithPublicationAsync(
        CandidateResponse candidate, ClaimsPrincipal caller, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        if (!(await entries.FindAsync([candidate.Id], cancellationToken)).TryGetValue(candidate.Id, out var entry))
        {
            return candidate;
        }

        var named = await profiles.GetAsync([entry.ContributorProfileId], cancellationToken);
        var own = await callerProfiles.IsOfCallerAsync(caller, entry.ContributorProfileId, cancellationToken);
        return candidate with
        {
            Publication = new CandidatePublicationResponse(
                entry.SoftwareProductId,
                entry.EntryId,
                entry.FirstPublishedAt,
                entry.PublishedAt,
                entry.VersionNumber,
                // A profile that is gone has no name; the entry is still there.
                named.TryGetValue(entry.ContributorProfileId, out var profile) ? profile.DisplayName : null,
                own,
                own ? entry.ContributorProfileId : null,
                ChangedSince(candidate.StatementChangedAt, entry.PublishedAt)),
        };
    }

    /// <summary>As <see cref="WithPublicationAsync(CandidateResponse, ClaimsPrincipal, CancellationToken)"/>, for the answer of a change.</summary>
    public async Task<CandidateResult<CandidateResponse>> WithPublicationAsync(
        CandidateResult<CandidateResponse> result, ClaimsPrincipal caller, CancellationToken cancellationToken) =>
        result is { Outcome: CandidateOutcome.Done, Value: { } candidate }
            ? result with { Value = await WithPublicationAsync(candidate, caller, cancellationToken) }
            : result;

    /// <summary>What the project view says of each published candidate of <paramref name="candidateIds"/>, in one query.</summary>
    public async Task<IReadOnlyDictionary<Guid, CandidatePublicationSummaryResponse>> SummariesAsync(
        IReadOnlyCollection<Guid> candidateIds, CancellationToken cancellationToken) =>
        (await entries.FindAsync(candidateIds, cancellationToken)).ToDictionary(
            pair => pair.Key, pair => new CandidatePublicationSummaryResponse(pair.Value.SoftwareProductId, pair.Value.FirstPublishedAt));

    /// <summary>
    /// Whether something the candidate would publish changed after its current version was
    /// published (R-PUB-09). A change that was taken back still counts: the stamp says when, not what.
    /// </summary>
    internal static bool ChangedSince(DateTimeOffset statementChangedAt, DateTimeOffset publishedAt) =>
        statementChangedAt > publishedAt;
}
