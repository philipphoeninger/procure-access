// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Moderation.Decisions;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Moderation.Persistence;
using ProcureAccess.Modules.Moderation.Reports;

namespace ProcureAccess.Modules.Moderation.Cases;

/// <summary>
/// The case S83 of an entry (SPEC R-MOD-08, R-MOD-14, R-MOD-15, §8.34; MOD-06; S9-13a): everything
/// a moderator needs for the decision in one answer — the entry as the directory shows it (its
/// card in the current version, from the Directory through <see cref="IEntryModeration.ReadCaseAsync"/>,
/// also for a hidden entry), the reports and the log, the oldest first, each with the version it
/// names, and the actions the state allows. Any entry has a case, also one nobody reported.
/// </summary>
/// <remarks>
/// <b>What the answer never holds (PRV-04, PRV-08; SPEC §8.34):</b> a reporter, an account — the
/// log names no moderator —, an address, a profile id, a consent record. The description of a
/// report is shown here and nowhere else (MOD-09). Counter-statements join with S9-16; until then
/// <c>statements</c> is empty and <c>statement</c> is <c>null</c>.
/// </remarks>
internal sealed class ModerationCase(ModerationDbContext db, IEntryModeration entries)
{
    public async Task<EntryCaseResponse?> FindAsync(Guid entryId, CancellationToken cancellationToken)
    {
        if (await entries.ReadCaseAsync(entryId, cancellationToken) is not { } read)
        {
            return null;
        }

        var entry = read.Entry;
        var reports = await db.ContentReports.AsNoTracking()
            .Where(r => r.PublishedEntryId == entryId && r.CounterStatementId == null)
            .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
            .ToListAsync(cancellationToken);
        var log = await db.ModerationActions.AsNoTracking()
            .Where(a => a.PublishedEntryId == entryId && a.CounterStatementId == null)
            .OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
            .ToListAsync(cancellationToken);

        // A restricted entry whose current version is not the one that was restricted (R-MOD-07, R-MOD-08).
        var restrictedVersion = entry.State == ModeratedEntryState.Restricted
            ? log.LastOrDefault(a => a.Action == ModerationActionKind.Restrict)?.PublishedEntryVersionId
            : null;

        return new EntryCaseResponse(
            "entry",
            entry.Id,
            StateOf(entry.State),
            entry.SoftwareProductId,
            entry.ProductName,
            read.Card,
            entry.CurrentVersionNumber,
            restrictedVersion is { } restricted && restricted != entry.CurrentVersionId ? entry.CurrentVersionNumber : null,
            [],
            null,
            [.. reports.Select(r => new CaseReportResponse(
                ReasonNames[r.Reason],
                r.Description,
                r.CreatedAt,
                VersionOf(read, r.PublishedEntryVersionId)?.Number,
                VersionOf(read, r.PublishedEntryVersionId)?.PublishedAt,
                r.State == ReportState.Open))],
            [.. log.Select(a => new CaseLogResponse(
                ActionNames[a.Action],
                a.CreatedAt,
                a.ReasonDe,
                VersionOf(read, a.PublishedEntryVersionId)?.Number,
                VersionOf(read, a.PublishedEntryVersionId)?.PublishedAt))],
            ActionsFrom(entry.State));
    }

    private static readonly Dictionary<ReportReason, string> ReasonNames = ReportEndpoint.Reasons.ToDictionary(r => r.Value, r => r.Key);

    private static readonly Dictionary<ModerationActionKind, string> ActionNames = DecisionEndpoint.Actions.ToDictionary(a => a.Value, a => a.Key);

    /// <summary>The version a report or an action names; <c>null</c> when it names none the entry has.</summary>
    private static ModeratedVersion? VersionOf(ModeratedEntryCase read, Guid? versionId) =>
        versionId is { } id && read.Versions.TryGetValue(id, out var version) ? version : null;

    /// <summary>What the state allows now (SPEC §8.34 „Actions“); nothing for a withdrawn entry.</summary>
    internal static IReadOnlyList<string> ActionsFrom(ModeratedEntryState state) =>
        [.. DecisionEndpoint.Actions.Where(a => ModerationDecisions.StartsFrom(a.Value, state)).Select(a => a.Key)];

    /// <summary>The state of an entry as the moderation's answers name it.</summary>
    internal static string StateOf(ModeratedEntryState state) => state switch
    {
        ModeratedEntryState.Published => "published",
        ModeratedEntryState.Flagged => "flagged",
        ModeratedEntryState.UnderReview => "underReview",
        ModeratedEntryState.Restricted => "restricted",
        ModeratedEntryState.Withdrawn => "withdrawn",
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown entry state."),
    };
}

/// <summary>The case of an entry (SPEC §8.34). No reporter, no account, no profile id, no consent record.</summary>
/// <param name="Kind"><c>entry</c>; <c>statement</c> with S9-16.</param>
/// <param name="Id">The entry.</param>
/// <param name="State"><c>published</c>, <c>flagged</c>, <c>underReview</c>, <c>restricted</c> or <c>withdrawn</c>.</param>
/// <param name="SoftwareProductId">The product the directory shows the entry under.</param>
/// <param name="ProductName">Its name.</param>
/// <param name="Entry">The entry card or the report card of the current version, as the product page answers it (SPEC §8.15).</param>
/// <param name="CurrentVersion">The number of the version the directory shows.</param>
/// <param name="VersionSinceRestriction">For a restricted entry with a version newer than the restricted one: that version's number; else <c>null</c>.</param>
/// <param name="Statements">The published counter-statements of the entry; empty until S9-16.</param>
/// <param name="Statement">For the case of a statement; <c>null</c> for an entry.</param>
/// <param name="Reports">The reports of the entry, open and closed, the oldest first.</param>
/// <param name="Log">The moderation log of the entry, the oldest first.</param>
/// <param name="Actions">What the state allows now.</param>
internal sealed record EntryCaseResponse(
    string Kind,
    Guid Id,
    string State,
    Guid SoftwareProductId,
    string ProductName,
    object Entry,
    int CurrentVersion,
    int? VersionSinceRestriction,
    IReadOnlyList<object> Statements,
    object? Statement,
    IReadOnlyList<CaseReportResponse> Reports,
    IReadOnlyList<CaseLogResponse> Log,
    IReadOnlyList<string> Actions);

/// <summary>One report as the case shows it: never the reporter.</summary>
/// <param name="Reason">One of the reasons of SPEC §8.33.</param>
/// <param name="Description">The reporter's own words.</param>
/// <param name="CreatedAt">When it was sent.</param>
/// <param name="Version">The number of the version that was shown to the reporter.</param>
/// <param name="VersionPublishedAt">When that version was published: S83 names a version by its day (owner decision of 2026-12-30).</param>
/// <param name="Open">Whether it is undecided.</param>
internal sealed record CaseReportResponse(
    string Reason, string Description, DateTimeOffset CreatedAt, int? Version, DateTimeOffset? VersionPublishedAt, bool Open);

/// <summary>One row of the log as the case shows it: never the moderator.</summary>
/// <param name="Action"><c>beginReview</c>, <c>keep</c>, <c>restrict</c>, <c>withdraw</c> or <c>reinstate</c>.</param>
/// <param name="CreatedAt">When.</param>
/// <param name="Reason">The moderator's reason; <c>null</c> for <c>beginReview</c>.</param>
/// <param name="Version">The number of the version the directory showed then.</param>
/// <param name="VersionPublishedAt">When that version was published.</param>
internal sealed record CaseLogResponse(string Action, DateTimeOffset CreatedAt, string? Reason, int? Version, DateTimeOffset? VersionPublishedAt);
