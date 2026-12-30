// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Moderation.Persistence;

namespace ProcureAccess.Modules.Moderation.Decisions;

/// <summary>
/// A moderator's action on an entry (SPEC R-MOD-09, R-MOD-14, R-MOD-15, §8.34; MOD-01, MOD-02,
/// MOD-03, MOD-06; S9-13a): begin the review, leave visible, restrict, withdraw, reinstate. In one
/// transaction the entry's state changes through <see cref="IEntryModeration"/> (ARC-04), exactly
/// one <see cref="ModerationAction"/> is appended with the version the directory shows, and — for
/// a decision — every open report of the entry is closed with its outcome. Nothing else changes:
/// no content, no version, no product. Afterwards the e-mails of R-MOD-13 are sent.
/// </summary>
/// <remarks>
/// <para><b>One transaction across two contexts (ADR-014 rule 7).</b> The transaction is opened on
/// this module's context and handed to the transition, which takes the entry's row lock and waits
/// for it (S8-10, S8-11; owner decision S9-12 D2). Everything after it — the version shown, the
/// open reports — is read while the lock is held, so no publication, withdrawal, report or second
/// decision of the same entry runs beside it.</para>
/// <para><b>The state an action starts from.</b> The Directory refuses a transition its table does
/// not list. „Sichtbar lassen“ and „Wieder sichtbar machen“ are the same transition to
/// <c>Published</c> from two states, so the state the entry was in under the lock
/// (<see cref="EntryTransition.From"/>) is checked here and the transaction rolled back when it is
/// not the action's: 409 <c>conflict</c>.</para>
/// <para><b>Log (PRV-04, MOD-09).</b> The line names the action and the entry — never the
/// moderator's account beside the entry, never a reporter, a reason or a description.</para>
/// </remarks>
internal sealed class ModerationDecisions(
    ModerationDbContext db,
    IEntryModeration entries,
    DecisionNotifier notifier,
    TimeProvider clock,
    ILogger<ModerationDecisions> logger)
{
    /// <param name="moderatorUserId">The moderator's account, stored in the log.</param>
    /// <param name="entryId">The entry.</param>
    /// <param name="action">One of the five actions on an entry.</param>
    /// <param name="reason">The reason, validated by the caller; <c>null</c> exactly for <see cref="ModerationActionKind.BeginReview"/>.</param>
    public async Task<DecisionResult> DecideAsync(
        string moderatorUserId, Guid entryId, ModerationActionKind action, string? reason, CancellationToken cancellationToken)
    {
        // The execution strategy retries a transient failure from the start: nothing of a failed
        // attempt may stay tracked.
        var strategy = db.Database.CreateExecutionStrategy();
        var stored = await strategy.ExecuteAsync(
            async ct =>
            {
                db.ChangeTracker.Clear();
                await using var transaction = await db.Database.BeginTransactionAsync(ct);

                // From here on the entry's row is locked until the transaction ends.
                var transition = await MoveAsync(action, entryId, transaction.GetDbTransaction(), ct);
                if (transition.Outcome == EntryTransitionOutcome.NotFound)
                {
                    return new Stored(DecisionOutcome.NotFound);
                }

                if (transition.Outcome != EntryTransitionOutcome.Done || !StartsFrom(action, transition.From))
                {
                    // Decided meanwhile, or withdrawn by its author. Disposing the transaction
                    // takes back a transition that started from the other state.
                    return new Stored(DecisionOutcome.NotInState);
                }

                // The version the directory shows now: no publication adds one while the row is locked.
                var entry = await entries.FindAsync(entryId, ct)
                    ?? throw new InvalidOperationException($"The entry {entryId} vanished under its row lock.");
                var now = clock.GetUtcNow();
                db.ModerationActions.Add(ModerationAction.OfEntry(entryId, entry.CurrentVersionId, moderatorUserId, action, reason, now));

                var reporters = new List<string>();
                if (OutcomeOf(action) is { } outcome)
                {
                    var open = await db.ContentReports
                        .Where(r => r.PublishedEntryId == entryId && r.CounterStatementId == null && r.State == ReportState.Open)
                        .ToListAsync(ct);
                    foreach (var report in open)
                    {
                        report.Close(outcome, now);
                        if (report.ReporterUserId is { } reporter)
                        {
                            reporters.Add(reporter);
                        }
                    }
                }

                await db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return new Stored(DecisionOutcome.Done, transition.State, entry, reporters);
            },
            cancellationToken);

        if (stored.Outcome != DecisionOutcome.Done)
        {
            return new DecisionResult(stored.Outcome);
        }

        // After the commit, so the line never names an action that was not stored.
        logger.LogInformation("Moderation action {Action} stored for published entry {EntryId}", action, entryId);
        var (authorNotified, reportersNotified) = await notifier.NotifyAsync(
            stored.Entry!, action, reason, OutcomeOf(action), stored.Reporters!, cancellationToken);
        return new DecisionResult(DecisionOutcome.Done, stored.State, authorNotified, reportersNotified);
    }

    private Task<EntryTransition> MoveAsync(
        ModerationActionKind action, Guid entryId, System.Data.Common.DbTransaction transaction, CancellationToken cancellationToken) =>
        action switch
        {
            ModerationActionKind.BeginReview => entries.BeginReviewAsync(entryId, transaction, cancellationToken),
            ModerationActionKind.Keep or ModerationActionKind.Reinstate => entries.RestoreAsync(entryId, transaction, cancellationToken),
            ModerationActionKind.Restrict => entries.RestrictAsync(entryId, transaction, cancellationToken),
            ModerationActionKind.Withdraw => entries.WithdrawAsync(entryId, transaction, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Not an action on an entry."),
        };

    /// <summary>The states an action starts from (SPEC FA-18 „States“, §8.34 „Actions“).</summary>
    internal static bool StartsFrom(ModerationActionKind action, ModeratedEntryState? from) => action switch
    {
        ModerationActionKind.BeginReview => from is ModeratedEntryState.Published or ModeratedEntryState.Flagged,
        ModerationActionKind.Keep or ModerationActionKind.Restrict => from is ModeratedEntryState.UnderReview,
        ModerationActionKind.Withdraw => from is ModeratedEntryState.UnderReview or ModeratedEntryState.Restricted,
        ModerationActionKind.Reinstate => from is ModeratedEntryState.Restricted,
        _ => false,
    };

    /// <summary>
    /// How an action closes the open reports of its entry (SPEC §8.34): <c>kept</c> after „Sichtbar
    /// lassen“, <c>hidden</c> after a restriction or a withdrawal. Beginning a review closes none,
    /// and a restricted entry has no open report a reinstatement could close.
    /// </summary>
    internal static ReportOutcome? OutcomeOf(ModerationActionKind action) => action switch
    {
        ModerationActionKind.Keep => ReportOutcome.Kept,
        ModerationActionKind.Restrict or ModerationActionKind.Withdraw => ReportOutcome.Hidden,
        _ => null,
    };

    private sealed record Stored(
        DecisionOutcome Outcome, ModeratedEntryState? State = null, ModeratedEntry? Entry = null, IReadOnlyList<string>? Reporters = null);
}

/// <summary>How an action ended.</summary>
/// <param name="Outcome">Whether it was stored.</param>
/// <param name="State">The entry's state afterwards; set for <see cref="DecisionOutcome.Done"/>.</param>
/// <param name="AuthorNotified"><c>false</c> when the author's e-mail was due and could not be sent, or the entry has no author.</param>
/// <param name="ReportersNotified"><c>false</c> when at least one reporter's e-mail could not be sent.</param>
internal sealed record DecisionResult(
    DecisionOutcome Outcome, ModeratedEntryState? State = null, bool AuthorNotified = true, bool ReportersNotified = true);

/// <summary>The outcomes of an action.</summary>
internal enum DecisionOutcome
{
    Done,

    /// <summary>No such entry.</summary>
    NotFound,

    /// <summary>The entry is not in a state the action starts from: decided meanwhile, or withdrawn by its author.</summary>
    NotInState,
}
