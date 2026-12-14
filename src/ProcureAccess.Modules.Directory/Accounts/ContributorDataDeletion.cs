// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Withdrawal;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;

namespace ProcureAccess.Modules.Directory.Accounts;

/// <summary>
/// The Directory part of the account deletion (<see cref="IContributorDataDeletion"/>; SPEC
/// R-AUTH-10, §8.13; ARCHITECTURE §9.3; PRV-06, PRV-10; S8-24; owner decisions S8-24 D1 (a),
/// D3 (a)).
/// </summary>
/// <remarks>
/// <para><b>Entries.</b> Every entry of the given profiles that is not withdrawn — a project
/// entry, a test result of the vendor side, an experience report, whatever its state — is
/// withdrawn through <see cref="EntryWithdrawal"/>, one transaction per entry: the same state
/// change, date, row lock and, for a report, the same content purge as the withdrawal the user
/// asks for (PRV-10). No row is deleted (MOD-04, ARCHITECTURE §9.3); the profile stays on the
/// tombstone. ⚖️ Whether more must be erased is the legal review's (ARCHITECTURE §16.2.1).</para>
/// <para><b>Product requests.</b> The requests the account sent are the only rows of the directory
/// that name an account as their subject; they are deleted in every state. The administration log
/// keeps what was decided, without the requester (owner decision D3 (a)).</para>
/// <para><b>Repeatable.</b> A second run finds the withdrawn entries withdrawn and no requests.</para>
/// <para><b>No log line of its own (PRV-04):</b> this class knows the user and the profiles
/// together; the withdrawal logs each entry by its id alone.</para>
/// </remarks>
internal sealed class ContributorDataDeletion(DirectoryDbContext db, EntryWithdrawal withdrawal) : IContributorDataDeletion
{
    public async Task<bool> WithdrawAndDeleteAsync(
        string userId, IReadOnlyCollection<Guid> contributorProfileIds, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentNullException.ThrowIfNull(contributorProfileIds);

        if (contributorProfileIds.Count > 0)
        {
            var entryIds = await db.PublishedEntries.AsNoTracking()
                .Where(e => contributorProfileIds.Contains(e.ContributorProfileId) && e.State != EntryState.Withdrawn)
                .OrderBy(e => e.Id)
                .Select(e => e.Id)
                .ToListAsync(cancellationToken);
            foreach (var entryId in entryIds)
            {
                if (await withdrawal.WithdrawAsync(entryId, cancellationToken) == WithdrawalOutcome.EntryBusy)
                {
                    return false;
                }
            }
        }

        // Through entities and SaveChanges, as every change of this module (CLAUDE §7).
        var requests = await db.ProductIdentityRequests.Where(r => r.RequestedByUserId == userId).ToListAsync(cancellationToken);
        if (requests.Count > 0)
        {
            db.ProductIdentityRequests.RemoveRange(requests);
            await db.SaveChangesAsync(cancellationToken);
        }

        return true;
    }
}
