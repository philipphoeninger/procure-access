// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;

namespace ProcureAccess.Modules.Directory.Moderation;

/// <summary>
/// The Directory's side of the moderation (<see cref="IEntryModeration"/>; ARC-04, MOD-01; SPEC
/// FA-18 „States“; S9-12): the one way the Moderation module reads an entry and moves it between
/// its states. A transition changes <see cref="PublishedEntry.State"/> — for a withdrawal also
/// <see cref="PublishedEntry.WithdrawnAt"/> — and nothing else: no version, no content, no product
/// (MOD-02, PUB-13). A moderator's withdrawal purges nothing (SPEC R-MOD-14), unlike
/// <c>EntryWithdrawal</c>.
/// </summary>
/// <remarks>
/// <para><b>In the caller's transaction (ADR-014 rule 7).</b> A transition runs on a
/// <see cref="DirectoryDbContext"/> of its own that is opened on the connection of the caller's
/// transaction, so the state commits or rolls back with what Moderation stores. The module's
/// context type, schema and immutability interceptor are the same as everywhere; the request's
/// scoped context is not touched and serves the reads.</para>
/// <para><b>One at a time per entry.</b> The transition takes <see cref="EntryRowLock"/> first and
/// waits for it, then reads the entry as it is under the lock: a republication or a withdrawal at
/// work ends first, and the lock is held until the caller's transaction ends.</para>
/// </remarks>
internal sealed class EntryModeration(DirectoryDbContext db, ProductPage productPage, TimeProvider clock) : IEntryModeration
{
    public async Task<ModeratedEntry?> FindAsync(Guid entryId, CancellationToken cancellationToken) =>
        (await GetAsync([entryId], cancellationToken)).GetValueOrDefault(entryId);

    public async Task<IReadOnlyDictionary<Guid, ModeratedEntry>> GetAsync(
        IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entryIds);
        if (entryIds.Count == 0)
        {
            return new Dictionary<Guid, ModeratedEntry>();
        }

        var entries = await ReadAsync(db.PublishedEntries.Where(e => entryIds.Contains(e.Id)), cancellationToken);
        return entries.ToDictionary(e => e.Id);
    }

    public async Task<IReadOnlyList<ModeratedEntry>> ListOpenCasesAsync(CancellationToken cancellationToken) =>
        await ReadAsync(
            db.PublishedEntries.Where(e => e.State == EntryState.Flagged || e.State == EntryState.UnderReview), cancellationToken);

    private async Task<List<ModeratedEntry>> ReadAsync(IQueryable<PublishedEntry> entries, CancellationToken cancellationToken)
    {
        // An entry without a shown version is left out: the factory never stores one.
        var rows = await entries.AsNoTracking()
            .Where(e => e.CurrentVersionId != null)
            .Join(db.PublishedEntryVersions, e => e.CurrentVersionId, v => v.Id, (e, v) => new { Entry = e, VersionId = v.Id, v.VersionNumber, v.PublishedAt })
            // The product the directory shows the entry under: its own, or the target of a merged duplicate (S8-22b).
            .Join(db.SoftwareProducts, x => x.Entry.SoftwareProductId, p => p.Id, (x, p) => new
            {
                x.Entry,
                x.VersionId,
                x.VersionNumber,
                x.PublishedAt,
                ProductId = p.MergedIntoId ?? p.Id,
            })
            .Join(db.SoftwareProducts, x => x.ProductId, p => p.Id, (x, p) => new
            {
                x.Entry.Id,
                x.Entry.State,
                x.ProductId,
                ProductName = p.Name,
                x.Entry.OriginKind,
                x.Entry.ContributorProfileId,
                x.VersionId,
                x.VersionNumber,
                x.PublishedAt,
            })
            .ToListAsync(cancellationToken);

        return [.. rows.Select(r => new ModeratedEntry(
            r.Id, StateOf(r.State), r.ProductId, r.ProductName, r.OriginKind, r.ContributorProfileId, r.VersionId, r.VersionNumber, r.PublishedAt))];
    }

    public async Task<Guid?> FindVersionIdAsync(Guid entryId, int versionNumber, CancellationToken cancellationToken)
    {
        var ids = await db.PublishedEntryVersions.AsNoTracking()
            .Where(v => v.PublishedEntryId == entryId && v.VersionNumber == versionNumber)
            .Select(v => v.Id)
            .ToListAsync(cancellationToken);
        return ids.Count == 1 ? ids[0] : null;
    }

    public async Task<ModeratedEntryCase?> ReadCaseAsync(Guid entryId, CancellationToken cancellationToken)
    {
        if (await FindAsync(entryId, cancellationToken) is not { } entry
            || await productPage.ModerationCardAsync(entryId, cancellationToken) is not { } card)
        {
            return null;
        }

        var versions = await db.PublishedEntryVersions.AsNoTracking()
            .Where(v => v.PublishedEntryId == entryId)
            .Select(v => new { v.Id, v.VersionNumber, v.PublishedAt })
            .ToDictionaryAsync(v => v.Id, v => new ModeratedVersion(v.VersionNumber, v.PublishedAt), cancellationToken);
        return new ModeratedEntryCase(entry, card, versions);
    }

    public Task<EntryTransition> FlagAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken) =>
        MoveAsync(entryId, transaction, EntryState.Flagged, entry => entry.Flag(), cancellationToken);

    public Task<EntryTransition> BeginReviewAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken) =>
        MoveAsync(entryId, transaction, EntryState.UnderReview, entry => entry.BeginReview(), cancellationToken);

    public Task<EntryTransition> RestoreAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken) =>
        MoveAsync(entryId, transaction, EntryState.Published, entry => entry.Restore(), cancellationToken);

    public Task<EntryTransition> RestrictAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken) =>
        MoveAsync(entryId, transaction, EntryState.Restricted, entry => entry.Restrict(), cancellationToken);

    public Task<EntryTransition> WithdrawAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken) =>
        MoveAsync(
            entryId,
            transaction,
            EntryState.Withdrawn,
            entry => entry.Withdraw(clock.GetUtcNow()),
            cancellationToken,
            // A moderator decides only from a review or a restriction (SPEC FA-18); the withdrawal
            // from every state is the author's and the account deletion's (EntryWithdrawal).
            from: state => state is EntryState.UnderReview or EntryState.Restricted);

    private static async Task<EntryTransition> MoveAsync(
        Guid entryId,
        DbTransaction transaction,
        EntryState to,
        Action<PublishedEntry> move,
        CancellationToken cancellationToken,
        Func<EntryState, bool>? from = null)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        var connection = transaction.Connection
            ?? throw new InvalidOperationException("The caller's transaction has ended.");

        // The context does not own the connection or the transaction: disposing it ends neither.
        await using var shared = new DirectoryDbContext(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(connection).Options);
        await shared.Database.UseTransactionAsync(transaction, cancellationToken);
        await EntryRowLock.LockAsync(shared, entryId, cancellationToken);

        var entry = await shared.PublishedEntries.SingleOrDefaultAsync(e => e.Id == entryId, cancellationToken);
        if (entry is null)
        {
            return new EntryTransition(EntryTransitionOutcome.NotFound, null, null);
        }

        var before = StateOf(entry.State);
        if (!PublishedEntry.Allows(entry.State, to) || from?.Invoke(entry.State) == false)
        {
            return new EntryTransition(EntryTransitionOutcome.NotInState, before, before);
        }

        move(entry);
        await shared.SaveChangesAsync(cancellationToken);
        return new EntryTransition(EntryTransitionOutcome.Done, StateOf(entry.State), before);
    }

    internal static ModeratedEntryState StateOf(EntryState state) => state switch
    {
        EntryState.Published => ModeratedEntryState.Published,
        EntryState.Flagged => ModeratedEntryState.Flagged,
        EntryState.UnderReview => ModeratedEntryState.UnderReview,
        EntryState.Restricted => ModeratedEntryState.Restricted,
        EntryState.Withdrawn => ModeratedEntryState.Withdrawn,
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown entry state."),
    };
}
