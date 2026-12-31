// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Data.Common;

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// The designated API through which the Moderation module reads and state-transitions published
/// entries (ARCHITECTURE §4.3, §5.5; ARC-04; SPEC R-MOD-03, §8.33, §8.34; S9-12). Declared here,
/// implemented by the Directory and called only by Moderation. It moves an entry between the
/// states of MOD-01 and reads what a report, the moderator's queue and the case need — it has no
/// member that changes content, a version or a product (MOD-02, PUB-13). One read,
/// <see cref="ReadCaseAsync"/>, hands over the entry's card for the moderator's screen as an
/// opaque object (S9-13a, owner decision D1 (a)).
/// </summary>
/// <remarks>
/// <para><b>The caller's transaction (ADR-014 rule 7).</b> Every changing method takes the open
/// transaction of the Moderation context and works on its connection, so the state change commits
/// or rolls back together with the report or the log row the caller stores (SPEC §8.33, §8.34
/// „one transaction“). The Directory still uses its own context type and its own schema; no table
/// is shared and no key crosses the two contexts. The method first takes the entry's row lock and
/// waits for it: a republication or a withdrawal at work finishes first.</para>
/// <para><b>Never serialised.</b> <see cref="ModeratedEntry.ContributorProfileId"/> is for the
/// caller's checks (own content) and the publisher's display name; no answer holds it (PRV-04).</para>
/// </remarks>
public interface IEntryModeration
{
    /// <summary>The entry <paramref name="entryId"/> in whatever state it is; <c>null</c> for an unknown one.</summary>
    Task<ModeratedEntry?> FindAsync(Guid entryId, CancellationToken cancellationToken);

    /// <summary>The entries of <paramref name="entryIds"/> by id, in one query; an unknown id is missing.</summary>
    Task<IReadOnlyDictionary<Guid, ModeratedEntry>> GetAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);

    /// <summary>
    /// Every entry in the state <see cref="ModeratedEntryState.Flagged"/> or
    /// <see cref="ModeratedEntryState.UnderReview"/>: the entries a moderator has to look at
    /// (SPEC FA-18 „case“, R-MOD-07). The state alone says so, whoever caused it.
    /// </summary>
    Task<IReadOnlyList<ModeratedEntry>> ListOpenCasesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// The id of version <paramref name="versionNumber"/> of the entry, so a report can store the
    /// wording that was shown (MOD-06); <c>null</c> for a version the entry does not have.
    /// </summary>
    Task<Guid?> FindVersionIdAsync(Guid entryId, int versionNumber, CancellationToken cancellationToken);

    /// <summary>
    /// What the moderator's case S83 shows of the entry <paramref name="entryId"/> in whatever
    /// state it is (SPEC R-MOD-08, §8.34): the entry, its card in the current version and the
    /// numbers of its versions; <c>null</c> for an unknown entry.
    /// </summary>
    Task<ModeratedEntryCase?> ReadCaseAsync(Guid entryId, CancellationToken cancellationToken);

    /// <summary><c>Published → Flagged</c>: the first open report (SPEC R-MOD-03).</summary>
    Task<EntryTransition> FlagAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken);

    /// <summary><c>Flagged → UnderReview</c> or <c>Published → UnderReview</c>: a moderator begins the review.</summary>
    Task<EntryTransition> BeginReviewAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken);

    /// <summary><c>UnderReview → Published</c> („Sichtbar lassen“) or <c>Restricted → Published</c> (reinstate).</summary>
    Task<EntryTransition> RestoreAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken);

    /// <summary><c>UnderReview → Restricted</c>.</summary>
    Task<EntryTransition> RestrictAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken);

    /// <summary>
    /// <c>UnderReview → Withdrawn</c> or <c>Restricted → Withdrawn</c>: a moderator's withdrawal.
    /// Final, and unlike the author's withdrawal it purges nothing (SPEC R-MOD-14).
    /// </summary>
    Task<EntryTransition> WithdrawAsync(Guid entryId, DbTransaction transaction, CancellationToken cancellationToken);
}

/// <summary>What the Moderation module may know of an entry.</summary>
/// <param name="Id">The entry.</param>
/// <param name="State">Its state now.</param>
/// <param name="SoftwareProductId">The product the directory shows it under (the target of a merged duplicate).</param>
/// <param name="ProductName">That product's name.</param>
/// <param name="OriginKind">How it was published: the kind of item a case names.</param>
/// <param name="ContributorProfileId">The profile it was published under. Never serialised (PRV-04).</param>
/// <param name="CurrentVersionId">The version the directory shows.</param>
/// <param name="CurrentVersionNumber">Its number.</param>
/// <param name="CurrentVersionPublishedAt">When it was published: the day of a new version of a restricted entry (SPEC R-MOD-07).</param>
public sealed record ModeratedEntry(
    Guid Id,
    ModeratedEntryState State,
    Guid SoftwareProductId,
    string ProductName,
    OriginKind OriginKind,
    Guid ContributorProfileId,
    Guid CurrentVersionId,
    int CurrentVersionNumber,
    DateTimeOffset CurrentVersionPublishedAt)
{
    /// <summary>Whether the public directory shows the entry: every state but restricted and withdrawn (SPEC FA-18).</summary>
    public bool IsVisible => State is ModeratedEntryState.Published or ModeratedEntryState.Flagged or ModeratedEntryState.UnderReview;
}

/// <summary>The entry of a moderator's case (SPEC §8.34).</summary>
/// <param name="Entry">The entry.</param>
/// <param name="Card">
/// The entry card or the report card of the current version, as the product page answers it
/// (SPEC §8.15) — also for an entry the directory hides. Opaque: the Moderation module puts it
/// into its answer and never reads it; the Directory alone decides what a card holds (no consent
/// record, no candidate, no profile id; PRV-03, PRV-04, PRV-08).
/// </param>
/// <param name="Versions">Every version of the entry by its id: a report and an action name the version shown (MOD-06).</param>
public sealed record ModeratedEntryCase(ModeratedEntry Entry, object Card, IReadOnlyDictionary<Guid, ModeratedVersion> Versions);

/// <summary>A version of an entry as a moderator's case names it: no content.</summary>
/// <param name="Number">Its number.</param>
/// <param name="PublishedAt">When it was published — the day S83 names the version by.</param>
public sealed record ModeratedVersion(int Number, DateTimeOffset PublishedAt);

/// <summary>The states of an entry as the Moderation module sees them (SPEC FA-18 „States“).</summary>
public enum ModeratedEntryState
{
    Published,
    Flagged,
    UnderReview,
    Restricted,
    Withdrawn,
}

/// <summary>How a state transition ended.</summary>
/// <param name="Outcome">Whether the state allowed it.</param>
/// <param name="State">The entry's state after the call; <c>null</c> for an unknown entry.</param>
/// <param name="From">
/// The state the entry was in under its row lock, before the call; <c>null</c> for an unknown
/// entry. A decision that starts from one state only („Sichtbar lassen“ from a review,
/// „Wieder sichtbar machen“ from a restriction) checks it and rolls back otherwise (S9-13a).
/// </param>
public sealed record EntryTransition(EntryTransitionOutcome Outcome, ModeratedEntryState? State, ModeratedEntryState? From);

/// <summary>The outcomes of a state transition.</summary>
public enum EntryTransitionOutcome
{
    /// <summary>The entry is in the new state; the change commits with the caller's transaction.</summary>
    Done,

    /// <summary>The entry is not in a state the transition starts from; nothing changed.</summary>
    NotInState,

    /// <summary>No such entry.</summary>
    NotFound,
}
