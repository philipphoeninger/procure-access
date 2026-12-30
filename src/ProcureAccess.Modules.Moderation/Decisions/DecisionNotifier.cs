// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Logging;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Platform.Contracts.Email;

namespace ProcureAccess.Modules.Moderation.Decisions;

/// <summary>
/// The e-mails of a decision (SPEC R-MOD-13, SD31, §7.6, §8.34; MOD-09; S9-13a), sent after the
/// decision is stored. To the author — the account of the entry's contributor profile at this
/// moment — for a restriction, a moderator's withdrawal and a reinstatement, each with the
/// reason; nothing for „Prüfung beginnen“ and „Sichtbar lassen“. To each reporter of a report the
/// decision closed: the outcome and the product, never the reason. ⚖️ All texts are the marker
/// texts of the UX copy (R-MOD-17).
/// </summary>
/// <remarks>
/// <para><b>A failure never undoes the decision</b> and is not repeated (the sender tries twice):
/// it is logged and named in the answer (<c>authorNotified</c>, <c>reportersNotified</c>).</para>
/// <para><b>Who gets none.</b> An entry whose profile has no account (detached by the account
/// deletion) has no author to tell: <c>authorNotified</c> is <c>false</c>. A report without a
/// reporter, or whose reporter's account is gone, gets none and counts as no failure.</para>
/// <para><b>Privacy (PRV-04, MOD-09).</b> The author's address is asked for by profile, so this
/// module never holds an account beside a profile. No e-mail names a reporter, an account or
/// another profile; no log line names a recipient.</para>
/// </remarks>
internal sealed class DecisionNotifier(
    ModerationSettings settings, IEmailSender emails, IAccountContact contact, ILogger<DecisionNotifier> logger)
{
    /// <summary>The author's own view of a restricted entry (S54, SPEC R-MOD-10).</summary>
    internal static string AuthorEntryPagePath(Guid entryId) => $"/beitragen/eintraege/{entryId}";

    /// <summary>The product page S41, which shows a reinstated entry again.</summary>
    internal static string ProductPagePath(Guid productId) => $"/produkte/{productId}";

    public async Task<(bool AuthorNotified, bool ReportersNotified)> NotifyAsync(
        ModeratedEntry entry,
        ModerationActionKind action,
        string? reason,
        ReportOutcome? outcome,
        IReadOnlyList<string> reporterUserIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(reporterUserIds);

        var authorNotified = true;
        if (action is ModerationActionKind.Restrict or ModerationActionKind.Withdraw or ModerationActionKind.Reinstate)
        {
            var address = await contact.FindEmailAddressOfProfileAsync(entry.ContributorProfileId, cancellationToken);
            if (address is null)
            {
                logger.LogInformation("The entry {EntryId} has no author with an account; no e-mail about the decision was sent.", entry.Id);
                authorNotified = false;
            }
            else
            {
                authorNotified = await SendAsync(AuthorEmail(address, entry, action, reason!), entry.Id, cancellationToken);
            }
        }

        var reportersNotified = true;
        if (outcome is { } closedAs)
        {
            foreach (var reporterUserId in reporterUserIds)
            {
                // A deleted account gets none; that is no failed send (R-MOD-13, R-MOD-16).
                if (await contact.FindEmailAddressAsync(reporterUserId, cancellationToken) is { } address)
                {
                    reportersNotified &= await SendAsync(
                        new ModerationReportClosedEmail(address, ClosedOutcomeOf(closedAs), entry.ProductName), entry.Id, cancellationToken);
                }
            }
        }

        return (authorNotified, reportersNotified);
    }

    private EmailMessage AuthorEmail(string address, ModeratedEntry entry, ModerationActionKind action, string reason)
    {
        var contactAddress = settings.ContactAddress ?? string.Empty;
        return action switch
        {
            ModerationActionKind.Restrict => new ModerationEntryRestrictedEmail(
                address, entry.ProductName, reason, contactAddress, contact.ClientPage(AuthorEntryPagePath(entry.Id))),
            ModerationActionKind.Withdraw => new ModerationEntryWithdrawnEmail(address, entry.ProductName, reason, contactAddress),
            ModerationActionKind.Reinstate => new ModerationEntryReinstatedEmail(
                address, entry.ProductName, reason, contact.ClientPage(ProductPagePath(entry.SoftwareProductId))),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "No e-mail to the author for this action."),
        };
    }

    private async Task<bool> SendAsync(EmailMessage message, Guid entryId, CancellationToken cancellationToken)
    {
        try
        {
            await emails.SendAsync(message, cancellationToken);
            return true;
        }
        catch (EmailDeliveryException)
        {
            // The message type says which e-mail; the recipient is never logged (PRV-11).
            logger.LogWarning("The e-mail {MessageType} about the decision on entry {EntryId} could not be sent.", message.MessageType, entryId);
            return false;
        }
    }

    internal static ReportClosedOutcome ClosedOutcomeOf(ReportOutcome outcome) => outcome switch
    {
        ReportOutcome.Kept => ReportClosedOutcome.Kept,
        ReportOutcome.Hidden => ReportClosedOutcome.Hidden,
        ReportOutcome.WithdrawnByAuthor => ReportClosedOutcome.WithdrawnByAuthor,
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown outcome."),
    };
}
