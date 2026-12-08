// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;

namespace ProcureAccess.Modules.Directory.Withdrawal;

/// <summary>
/// Withdraws a published entry of any kind (ARCHITECTURE §5.5, §7.2; SPEC R-PUB-08, R-CTR-06;
/// MOD-04, MOD-06, PRV-10; S8-11): the entry's state becomes <see cref="EntryState.Withdrawn"/>
/// with its date, and no row is deleted. Who may withdraw is the endpoint's question
/// (<see cref="WithdrawalEndpoint"/>, TEN-10); this service asks nothing about the caller, which
/// is why the test directory's seeder can use it for profiles that have no user.
/// </summary>
/// <remarks>
/// <para><b>Withdrawing a report withdraws its consent (C56, PRV-10).</b> For an experience report
/// the same save, in the same transaction, sets the narrative, the assistive-technology context
/// and the product version of the report and the notes of its assessments to <c>null</c> on
/// <b>every</b> version, inside <see cref="DirectoryDbContext.BeginContentPurge"/> — the one change
/// of stored versions the immutability interceptor allows. What stays is the tombstone: entry and
/// versions with their ids and dates, the state and <see cref="PublishedEntry.WithdrawnAt"/>, the
/// consent's moment and text version, the assessed values without their notes. The timing is 🔧 ⚖️
/// (SPEC R-CTR-06): „immediately“ is the default and the only timing built; a later purge would
/// need a job, which the legal review has to ask for (owner decision S8-11 3 (a)).</para>
/// <para><b>A test-result entry keeps its content.</b> No purge scope is opened for it, so the
/// interceptor would refuse any change of its versions.</para>
/// <para><b>One at a time per entry.</b> <see cref="EntryRowLock"/> first, then the entry as it is
/// under the lock — the lock a republication holds from before its read until its commit. A
/// withdrawal therefore lands before a republication (which then finds no entry of the candidate
/// and creates a new one) or after it (the entry with its new version is withdrawn), never in
/// between; whoever comes second while the first is at work gets <see cref="WithdrawalOutcome.EntryBusy"/>.</para>
/// <para><b>Log (PRV-03, PRV-04).</b> The line names the entry, never a user or a profile.</para>
/// </remarks>
internal sealed class EntryWithdrawal(DirectoryDbContext db, TimeProvider clock, ILogger<EntryWithdrawal> logger)
{
    public async Task<WithdrawalOutcome> WithdrawAsync(Guid entryId, CancellationToken cancellationToken)
    {
        // The execution strategy retries a transient failure from the start: nothing of a failed
        // attempt may stay tracked.
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(
            async ct =>
            {
                db.ChangeTracker.Clear();
                await using var transaction = await db.Database.BeginTransactionAsync(ct);
                var outcome = await WithdrawOnceAsync(entryId, ct);
                if (outcome == WithdrawalOutcome.Withdrawn)
                {
                    await transaction.CommitAsync(ct);
                    // After the commit, so the line never names a withdrawal that did not happen.
                    logger.LogInformation("Published entry {EntryId} withdrawn", entryId);
                }

                return outcome;
            },
            cancellationToken);
    }

    private async Task<WithdrawalOutcome> WithdrawOnceAsync(Guid entryId, CancellationToken cancellationToken)
    {
        if (!await EntryRowLock.TryLockAsync(db, entryId, cancellationToken))
        {
            return WithdrawalOutcome.EntryBusy;
        }

        var entry = await db.PublishedEntries.SingleOrDefaultAsync(e => e.Id == entryId, cancellationToken);
        if (entry is null)
        {
            return WithdrawalOutcome.NotFound;
        }

        if (entry.State == EntryState.Withdrawn)
        {
            return WithdrawalOutcome.AlreadyWithdrawn;
        }

        entry.Withdraw(clock.GetUtcNow());
        if (entry.OriginKind == OriginKind.DirectContribution)
        {
            // Every version, not only the current one: the consent covers all of them.
            var versions = await db.PublishedEntryVersions
                .Where(v => v.PublishedEntryId == entryId)
                .Include(v => v.ExperienceReport)
                .Include(v => v.Assessments)
                .ToListAsync(cancellationToken);
            foreach (var version in versions)
            {
                version.ExperienceReport?.Purge();
                foreach (var assessment in version.Assessments)
                {
                    assessment.PurgeNote();
                }
            }

            using (db.BeginContentPurge())
            {
                await db.SaveChangesAsync(cancellationToken);
            }
        }
        else
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        return WithdrawalOutcome.Withdrawn;
    }
}

/// <summary>How a withdrawal ended.</summary>
internal enum WithdrawalOutcome
{
    /// <summary>The entry is withdrawn now.</summary>
    Withdrawn,

    /// <summary>It was withdrawn before; nothing changed.</summary>
    AlreadyWithdrawn,

    /// <summary>Another request publishes or withdraws the entry at this moment; nothing changed.</summary>
    EntryBusy,

    /// <summary>No entry has this id.</summary>
    NotFound,
}
