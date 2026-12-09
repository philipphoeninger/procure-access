// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;

namespace ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;

/// <summary>
/// The contributor profiles of the caller of a request (SPEC R-PUB-05, R-CTR-01, R-CTR-05; S8-12
/// open point 8, S8-10, S8-18a): whether the caller may publish under a profile — the question the
/// write paths ask before they hand a profile id to the directory — and which profiles are the
/// caller's own, for the list „Meine Beiträge“.
/// </summary>
/// <remarks>
/// <b>Only the caller's own, never who (PRV-04).</b> No answer says anything about a profile that
/// is not the caller's — not whether it exists, not whose it is — and no method here returns an
/// account. Several profiles of one user appear together only for that user (SPEC §8.18).
/// </remarks>
public interface ICallerContributorProfiles
{
    /// <summary>
    /// Whether <paramref name="profileId"/> is a profile of the signed-in <paramref name="caller"/>.
    /// <c>false</c> for an unknown profile, for one of somebody else and for an anonymous caller.
    /// </summary>
    Task<bool> IsOfCallerAsync(ClaimsPrincipal caller, Guid profileId, CancellationToken cancellationToken);

    /// <summary>
    /// The profiles of the signed-in <paramref name="caller"/> by id, with what the directory shows
    /// of them. Empty for an anonymous caller and for one without a profile.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, PublicContributor>> OfCallerAsync(ClaimsPrincipal caller, CancellationToken cancellationToken);
}
