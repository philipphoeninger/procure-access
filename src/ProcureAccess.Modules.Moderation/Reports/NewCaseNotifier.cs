// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Logging;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.Platform.Contracts.Email;

namespace ProcureAccess.Modules.Moderation.Reports;

/// <summary>
/// Tells the moderation that an item got its first open report (SPEC R-MOD-05, SD29; S9-12): one
/// e-mail <c>email.moderation.newCase.*</c> to 🔧 <c>Moderation:NotificationAddress</c> with the
/// kind of item, the product and the link to the case (S83) — no reason, no description, nothing
/// of the reporter. Without an address nothing is sent. A failed send is logged and changes
/// nothing: the report is stored and its answer is 201.
/// </summary>
internal sealed class NewCaseNotifier(
    ModerationSettings settings, IEmailSender emails, IAccountContact contact, ILogger<NewCaseNotifier> logger)
{
    /// <summary>The page of the client that shows the case of an entry (S83, SPEC R-MOD-08).</summary>
    internal static string EntryCasePagePath(Guid entryId) => $"/verwaltung/meldungen/eintraege/{entryId}";

    public async Task NotifyAsync(ModeratedEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (settings.NotificationAddress is not { } address)
        {
            return;
        }

        try
        {
            await emails.SendAsync(
                new ModerationNewCaseEmail(address, KindOf(entry.OriginKind), entry.ProductName, contact.ClientPage(EntryCasePagePath(entry.Id))),
                cancellationToken);
        }
        catch (EmailDeliveryException)
        {
            logger.LogWarning("The e-mail about the new moderation case of entry {EntryId} could not be sent.", entry.Id);
        }
    }

    private static ReportedItemKind KindOf(OriginKind originKind) => originKind switch
    {
        OriginKind.WorkspacePublication => ReportedItemKind.ProjectEntry,
        OriginKind.VendorPublication => ReportedItemKind.TestResult,
        OriginKind.DirectContribution => ReportedItemKind.ExperienceReport,
        _ => throw new ArgumentOutOfRangeException(nameof(originKind), originKind, "Unknown origin kind."),
    };
}
