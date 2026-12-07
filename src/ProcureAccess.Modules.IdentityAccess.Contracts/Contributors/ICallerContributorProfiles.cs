// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;

namespace ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;

/// <summary>
/// Whether the caller of a request may publish under a contributor profile (SPEC R-PUB-05,
/// R-CTR-01; S8-12 open point 8, S8-10): the question the write paths ask before they hand a
/// profile id to the directory.
/// </summary>
/// <remarks>
/// <b>A yes or a no, never who (PRV-04).</b> The answer says nothing about a profile that is not
/// the caller's — not whether it exists, not whose it is — and no method here returns an account.
/// </remarks>
public interface ICallerContributorProfiles
{
    /// <summary>
    /// Whether <paramref name="profileId"/> is a profile of the signed-in <paramref name="caller"/>.
    /// <c>false</c> for an unknown profile, for one of somebody else and for an anonymous caller.
    /// </summary>
    Task<bool> IsOfCallerAsync(ClaimsPrincipal caller, Guid profileId, CancellationToken cancellationToken);
}
