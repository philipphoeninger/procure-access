// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Moderation.Domain;

/// <summary>
/// One row of the moderation log (ARCHITECTURE §5.6; SPEC R-MOD-14, §8.34; MOD-02, MOD-03, MOD-06;
/// S9-13a): which item a moderator acted on, which of its versions the directory showed, who
/// acted, what was done, why, and when. The log is the record that explains a decision later.
/// </summary>
/// <remarks>
/// <para><b>Append-only (MOD-03).</b> A row is built once by <see cref="OfEntry"/> and never
/// changed or deleted: the type has no setter and no method that changes it, the context refuses
/// to save a changed or removed row (<c>ModerationDbContext</c>), and the database refuses an
/// <c>UPDATE</c> or <c>DELETE</c> with a trigger. The account deletion keeps a moderator's rows
/// with the account id (SPEC R-MOD-16).</para>
/// <para><b>Entry or counter-statement.</b> A row always names the entry (the stable identity,
/// ARCHITECTURE C42). <see cref="CounterStatementId"/> is empty for the action on an entry; the
/// two statement actions (S9-16) fill it.</para>
/// <para><b>No keys across contexts (ADR-014).</b> The entry and its version are rows of the
/// Directory, the moderator one of IdentityAccess: ids without a constraint.</para>
/// </remarks>
internal sealed class ModerationAction
{
    public const int ReasonMaxLength = 2000;

    private ModerationAction()
    {
    }

    public Guid Id { get; private init; }

    public Guid PublishedEntryId { get; private init; }

    /// <summary>The version the directory showed when the moderator acted (MOD-06, ARCHITECTURE C63).</summary>
    public Guid? PublishedEntryVersionId { get; private init; }

    /// <summary>The counter-statement the action is about; empty for the action on an entry. Filled from S9-16 on.</summary>
    public Guid? CounterStatementId { get; private init; }

    /// <summary>The moderator's account. Never in an answer: one role, one screen (SPEC §8.34).</summary>
    public string ModeratorUserId { get; private init; } = string.Empty;

    public ModerationActionKind Action { get; private init; }

    /// <summary>
    /// The moderator's reason, one paragraph of 1 – 2 000 characters; empty exactly for
    /// <see cref="ModerationActionKind.BeginReview"/> (a CHECK constraint says so too).
    /// </summary>
    public string? ReasonDe { get; private init; }

    public DateTimeOffset CreatedAt { get; private init; }

    /// <summary>The action <paramref name="action"/> of <paramref name="moderatorUserId"/> on the entry <paramref name="entryId"/>, shown in the version <paramref name="versionId"/>.</summary>
    public static ModerationAction OfEntry(
        Guid entryId, Guid versionId, string moderatorUserId, ModerationActionKind action, string? reason, DateTimeOffset createdAt)
    {
        if (entryId == Guid.Empty)
        {
            throw new ArgumentException("An action names its entry.", nameof(entryId));
        }

        if (versionId == Guid.Empty)
        {
            throw new ArgumentException("The action on an entry names the version that was shown.", nameof(versionId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(moderatorUserId);
        if (action is not (ModerationActionKind.BeginReview or ModerationActionKind.Keep or ModerationActionKind.Restrict
            or ModerationActionKind.Withdraw or ModerationActionKind.Reinstate))
        {
            throw new ArgumentOutOfRangeException(nameof(action), action, "Not an action on an entry.");
        }

        if (action == ModerationActionKind.BeginReview)
        {
            if (reason is not null)
            {
                throw new ArgumentException("Beginning a review has no reason.", nameof(reason));
            }
        }
        else
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reason);
            if (reason.Length > ReasonMaxLength)
            {
                throw new ArgumentException($"A reason has at most {ReasonMaxLength} characters.", nameof(reason));
            }
        }

        return new ModerationAction
        {
            Id = Guid.NewGuid(),
            PublishedEntryId = entryId,
            PublishedEntryVersionId = versionId,
            ModeratorUserId = moderatorUserId,
            Action = action,
            ReasonDe = reason,
            CreatedAt = createdAt,
        };
    }
}

/// <summary>
/// What a moderator can do (SPEC R-MOD-09, §8.34; S9-11 §11 A6). Stored by name. The two statement
/// actions are decided with S9-16; they are listed so the log has room for them.
/// </summary>
internal enum ModerationActionKind
{
    /// <summary>„Prüfung beginnen“: no reason.</summary>
    BeginReview,

    /// <summary>„Sichtbar lassen“: the entry under review stays public.</summary>
    Keep,

    /// <summary>„Einschränken“: the entry under review is hidden from the public.</summary>
    Restrict,

    /// <summary>„Eintrag zurückziehen“: final.</summary>
    Withdraw,

    /// <summary>„Wieder sichtbar machen“: a restricted entry is public again.</summary>
    Reinstate,

    /// <summary>„Stellungnahme stehen lassen“ (S9-16).</summary>
    KeepStatement,

    /// <summary>„Stellungnahme entfernen“ (S9-16).</summary>
    RemoveStatement,
}
