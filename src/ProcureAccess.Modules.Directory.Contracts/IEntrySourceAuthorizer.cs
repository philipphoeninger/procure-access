// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// What the caller may do with the entry published from a candidate product, as a member of the
/// candidate's organisation (ARCHITECTURE §4.3 C44, §7.2 <c>CanWithdrawEntry</c>; TEN-10; S8-11).
/// Declared here and implemented by the Workspace, which alone knows candidates, organisations
/// and roles: the directory stores only the candidate's id (PRV-03) and may not reference the
/// Workspace. The same inversion as <c>IProjectStatusReader</c>.
/// </summary>
/// <remarks>
/// The directory asks only for an entry that still names its candidate, and only when the caller
/// is not the user of the entry's contributor profile. The answer is about the caller alone: it
/// never says which organisation the candidate belongs to.
/// </remarks>
public interface IEntrySourceAuthorizer
{
    /// <summary>The caller's standing towards the candidate product <paramref name="candidateProductId"/>.</summary>
    Task<EntrySourceAccess> AccessOfAsync(ClaimsPrincipal caller, Guid candidateProductId, CancellationToken cancellationToken);
}

/// <summary>The answer of <see cref="IEntrySourceAuthorizer"/>.</summary>
public enum EntrySourceAccess
{
    /// <summary>The candidate does not exist for the caller: unknown, removed, or of an organisation the caller is no member of (404).</summary>
    None,

    /// <summary>The caller is a member of the candidate's organisation below Editor (403).</summary>
    Member,

    /// <summary>The caller is an Editor or Owner of the candidate's organisation and may withdraw its entry.</summary>
    MayWithdraw,
}
