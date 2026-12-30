// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Moderation.Domain;

/// <summary>
/// A report of an item of the directory (ARCHITECTURE §5.6; SPEC R-MOD-03, §8.33; MOD-06; S9-12):
/// which entry, which of its versions was shown to the reporter, who reported, why, and when.
/// Private: only the moderator's screens read a report, and nothing ever names the reporter to
/// anybody (SPEC SD27; PRV-04).
/// </summary>
/// <remarks>
/// <para><b>Entry or counter-statement.</b> A report always names the entry (the stable identity,
/// ARCHITECTURE C42, so it survives a republication, PUB-13). <see cref="CounterStatementId"/> is
/// empty for the report of an entry; the report of a counter-statement (S9-16) fills it and names
/// no version.</para>
/// <para><b>States.</b> <c>Open → Closed</c> with an <see cref="Outcome"/>; a closed report never
/// opens again. A moderator's decision closes the open reports of its item (<see cref="Close"/>).</para>
/// <para><b>No keys across contexts (ADR-014).</b> The entry and its version are rows of the
/// Directory, the reporter one of IdentityAccess: ids without a constraint. The account deletion
/// empties <see cref="ReporterUserId"/> and keeps the report (SPEC R-MOD-16; S9-13b).</para>
/// </remarks>
internal sealed class ContentReport
{
    public const int DescriptionMaxLength = 2000;

    private ContentReport()
    {
    }

    public Guid Id { get; private set; }

    public Guid PublishedEntryId { get; private set; }

    /// <summary>The version that was shown to the reporter (MOD-06, ARCHITECTURE C63); empty only for the report of a counter-statement.</summary>
    public Guid? PublishedEntryVersionId { get; private set; }

    /// <summary>The reported counter-statement; empty for the report of an entry. Filled from S9-16 on.</summary>
    public Guid? CounterStatementId { get; private set; }

    /// <summary>The reporting account; empty once that account is deleted. Never in an answer, an e-mail or a log line.</summary>
    public string? ReporterUserId { get; private set; }

    public ReportReason Reason { get; private set; }

    /// <summary>The reporter's own words, trimmed, 1 – 2 000 characters. Only the moderator's screens show it.</summary>
    public string Description { get; private set; } = string.Empty;

    public ReportState State { get; private set; }

    /// <summary>Set exactly while <see cref="State"/> is <see cref="ReportState.Closed"/> (a CHECK constraint says so too).</summary>
    public ReportOutcome? Outcome { get; private set; }

    public DateTimeOffset? ClosedAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>An open report of the version <paramref name="versionId"/> of the entry <paramref name="entryId"/>.</summary>
    public static ContentReport OfEntry(
        Guid entryId, Guid versionId, string reporterUserId, ReportReason reason, string description, DateTimeOffset createdAt)
    {
        if (entryId == Guid.Empty)
        {
            throw new ArgumentException("A report names its entry.", nameof(entryId));
        }

        if (versionId == Guid.Empty)
        {
            throw new ArgumentException("The report of an entry names the version that was shown.", nameof(versionId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(reporterUserId);
        if (!Enum.IsDefined(reason))
        {
            throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unknown reason.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        if (description.Length > DescriptionMaxLength)
        {
            throw new ArgumentException($"A description has at most {DescriptionMaxLength} characters.", nameof(description));
        }

        return new ContentReport
        {
            Id = Guid.NewGuid(),
            PublishedEntryId = entryId,
            PublishedEntryVersionId = versionId,
            ReporterUserId = reporterUserId,
            Reason = reason,
            Description = description,
            State = ReportState.Open,
            CreatedAt = createdAt,
        };
    }

    /// <summary>
    /// <c>Open → Closed</c> with <paramref name="outcome"/> at <paramref name="at"/>: the decision
    /// about the item (SPEC FA-18 „States of a report“, R-MOD-09; S9-13a). A closed report never
    /// opens again and is never closed twice.
    /// </summary>
    public void Close(ReportOutcome outcome, DateTimeOffset at)
    {
        if (State != ReportState.Open)
        {
            throw new InvalidOperationException("Only an open report can be closed.");
        }

        if (!Enum.IsDefined(outcome))
        {
            throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown outcome.");
        }

        State = ReportState.Closed;
        Outcome = outcome;
        ClosedAt = at;
    }
}

/// <summary>The reasons a reporter chooses from, in the order of S90 (SPEC R-MOD-02, §8.33). Stored by name.</summary>
internal enum ReportReason
{
    FalseClaim,
    RightsViolation,
    MissingConsent,
    WrongProductOrSpam,
    Other,
}

/// <summary>The states of a report (SPEC FA-18). Stored by name.</summary>
internal enum ReportState
{
    Open,
    Closed,
}

/// <summary>How a report was closed (SPEC FA-18 „States of a report“). Stored by name.</summary>
internal enum ReportOutcome
{
    /// <summary>The item stays as it is.</summary>
    Kept,

    /// <summary>The entry was restricted or withdrawn by a moderator, the statement removed.</summary>
    Hidden,

    /// <summary>The author withdrew the item first.</summary>
    WithdrawnByAuthor,
}
