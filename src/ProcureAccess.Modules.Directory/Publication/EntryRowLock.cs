// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Publication;

/// <summary>
/// The row lock of a published entry (S7-22 open point 1, sprint 08 risk R3; S8-10): whoever adds
/// a version to an entry or changes its state takes it inside a transaction first, so two
/// republications cannot compute the same version number, and a withdrawal cannot land between a
/// republication's read of the entry and its save.
/// </summary>
/// <remarks>
/// <para><b>The write paths do not wait.</b> <see cref="TryLockAsync"/> uses <c>NOWAIT</c>: the
/// second request is told at once that the entry is busy (409 on the write paths) instead of
/// queueing behind the first and then publishing a further version nobody saw. A state transition
/// of the moderation waits (<see cref="LockAsync"/>): it adds no version.</para>
/// <para><b>Raw SQL that reads and changes nothing</b>, so it passes neither a query filter (the
/// directory has none) nor the immutability interceptor, which guards <c>SaveChanges</c>: it is
/// the two raw statements of the module, both this lock (TEN-02 allow-list).</para>
/// </remarks>
internal static class EntryRowLock
{
    /// <summary>
    /// Locks the row of the entry <paramref name="entryId"/> until the current transaction ends.
    /// <c>false</c> when another transaction holds it — the current transaction is then aborted
    /// and can only be rolled back. An unknown entry locks nothing and answers <c>true</c>.
    /// </summary>
    public static async Task<bool> TryLockAsync(DirectoryDbContext db, Guid entryId, CancellationToken cancellationToken)
    {
        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("The row lock of an entry needs a transaction.");
        }

        try
        {
            await db.Database.ExecuteSqlAsync(
                $"""SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = {entryId} FOR UPDATE NOWAIT""", cancellationToken);
            return true;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.LockNotAvailable)
        {
            return false;
        }
    }

    /// <summary>
    /// Locks the row of the entry <paramref name="entryId"/> until the current transaction ends
    /// and <b>waits</b> for a lock another transaction holds (owner decision S9-12 D2): a state
    /// transition of the moderation is not refused because a republication is at work — a report
    /// then simply succeeds after it. An unknown entry locks nothing.
    /// </summary>
    public static async Task LockAsync(DirectoryDbContext db, Guid entryId, CancellationToken cancellationToken)
    {
        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("The row lock of an entry needs a transaction.");
        }

        await db.Database.ExecuteSqlAsync(
            $"""SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = {entryId} FOR UPDATE""", cancellationToken);
    }
}
