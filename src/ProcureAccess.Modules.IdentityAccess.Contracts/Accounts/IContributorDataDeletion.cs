// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;

/// <summary>
/// The directory's part of the account deletion (SPEC R-AUTH-10, §8.13; ARCHITECTURE §9.3; PRV-06,
/// PRV-10; S8-24): what was published under the contributor profiles of the account is withdrawn,
/// and what the directory holds by the account's id is deleted. Declared here and implemented by
/// the Directory module, because <c>DELETE /api/v1/account</c> belongs to IdentityAccess, which
/// depends on no module (ARCHITECTURE §4.3).
/// </summary>
/// <remarks>
/// The implementation asks nothing about the caller: IdentityAccess alone knows which profiles a
/// user holds, and passes them (PRV-04). It must be repeatable — the modules share no transaction
/// (ADR-014), so the deletion may run again after a failure in a later step.
/// </remarks>
public interface IContributorDataDeletion
{
    /// <summary>
    /// Withdraws every entry published under <paramref name="contributorProfileIds"/> that is not
    /// withdrawn yet — an experience report with the purge of its personal content — and deletes
    /// the product requests of <paramref name="userId"/>. No row of an entry is deleted.
    /// </summary>
    /// <returns>
    /// <c>false</c> when another request publishes or withdraws one of the entries at this moment:
    /// the deletion must stop and can be asked for again. <c>true</c> when nothing is left to do.
    /// </returns>
    Task<bool> WithdrawAndDeleteAsync(
        string userId, IReadOnlyCollection<Guid> contributorProfileIds, CancellationToken cancellationToken);
}
