// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Moderation.Persistence;

namespace ProcureAccess.Modules.Moderation.Reports;

/// <summary>
/// Stores the report of an entry (SPEC R-MOD-03 – R-MOD-05, §8.33; MOD-01, MOD-06, ARC-04; S9-12):
/// the report with the version that was shown, and — for the first open report of a published
/// entry — the entry's state <c>Flagged</c>, in one transaction. Nothing of the entry's content
/// changes (PUB-13), and nothing anybody sees changes with the report (MOD-07).
/// </summary>
/// <remarks>
/// <para><b>One transaction across two contexts (ADR-014 rule 7).</b> The transaction is opened on
/// this module's context and handed to <see cref="IEntryModeration.FlagAsync"/>, which changes the
/// state on the same connection. That call also takes the entry's row lock, so everything after
/// it — „has the caller an open report“, „is this the first open report“ — is decided one request
/// at a time per entry.</para>
/// <para><b>Log (PRV-04, MOD-09).</b> The line names the entry, never the reporter and never the
/// description.</para>
/// </remarks>
internal sealed class ContentReports(
    ModerationDbContext db,
    IEntryModeration entries,
    ICallerContributorProfiles callerProfiles,
    NewCaseNotifier notifier,
    TimeProvider clock,
    ILogger<ContentReports> logger)
{
    /// <param name="caller">The signed-in reporter.</param>
    /// <param name="reporterUserId">The reporter's account.</param>
    /// <param name="entryId">The reported entry.</param>
    /// <param name="versionNumber">The version that was shown; the current one when empty.</param>
    /// <param name="reason">Why.</param>
    /// <param name="description">The reporter's words, validated by the caller.</param>
    public async Task<ReportResult> ReportEntryAsync(
        ClaimsPrincipal caller,
        string reporterUserId,
        Guid entryId,
        int? versionNumber,
        ReportReason reason,
        string description,
        CancellationToken cancellationToken)
    {
        var entry = await entries.FindAsync(entryId, cancellationToken);
        if (entry is null || !entry.IsVisible)
        {
            // A hidden entry and an unknown one answer the same (SPEC §8.33).
            return ReportResult.NotFound;
        }

        var versionId = entry.CurrentVersionId;
        if (versionNumber is { } number && number != entry.CurrentVersionNumber)
        {
            if (await entries.FindVersionIdAsync(entryId, number, cancellationToken) is not { } named)
            {
                return ReportResult.UnknownVersion;
            }

            versionId = named;
        }

        if (await callerProfiles.IsOfCallerAsync(caller, entry.ContributorProfileId, cancellationToken))
        {
            return ReportResult.OwnContent;
        }

        // The execution strategy retries a transient failure from the start: nothing of a failed
        // attempt may stay tracked.
        var strategy = db.Database.CreateExecutionStrategy();
        var (result, isFirst) = await strategy.ExecuteAsync(
            async ct =>
            {
                db.ChangeTracker.Clear();
                await using var transaction = await db.Database.BeginTransactionAsync(ct);

                // Published → Flagged for the first report; a flagged entry or one under review
                // stays as it is. From here on the entry's row is locked until the commit.
                var flag = await entries.FlagAsync(entryId, transaction.GetDbTransaction(), ct);
                if (flag.State is not (ModeratedEntryState.Flagged or ModeratedEntryState.UnderReview))
                {
                    // Restricted or withdrawn since the read above.
                    return (ReportResult.NotFound, false);
                }

                var open = db.ContentReports.Where(
                    r => r.PublishedEntryId == entryId && r.CounterStatementId == null && r.State == ReportState.Open);
                if (await open.AnyAsync(r => r.ReporterUserId == reporterUserId, ct))
                {
                    return (ReportResult.ReportExists, false);
                }

                var first = !await open.AnyAsync(ct);
                db.ContentReports.Add(ContentReport.OfEntry(entryId, versionId, reporterUserId, reason, description, clock.GetUtcNow()));
                await db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return (ReportResult.Stored, first);
            },
            cancellationToken);

        if (result == ReportResult.Stored)
        {
            // After the commit, so the line never names a report that was not stored.
            logger.LogInformation("Content report stored for published entry {EntryId}", entryId);
            if (isFirst)
            {
                await notifier.NotifyAsync(entry, cancellationToken);
            }
        }

        return result;
    }
}

/// <summary>How a report ended.</summary>
internal enum ReportResult
{
    Stored,

    /// <summary>No such entry, or one the directory does not show.</summary>
    NotFound,

    /// <summary>The entry has no version of the number named.</summary>
    UnknownVersion,

    /// <summary>The entry was published under a contributor profile of the caller.</summary>
    OwnContent,

    /// <summary>The caller has an open report of the entry.</summary>
    ReportExists,
}
