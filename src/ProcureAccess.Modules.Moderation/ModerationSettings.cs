// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ProcureAccess.Modules.Moderation;

/// <summary>
/// The settings of the moderation, from the section <see cref="SectionName"/> (SPEC R-MOD-05,
/// R-MOD-10, R-MOD-13, O-45): <c>NotificationAddress</c> 🔧 — the mailbox that learns of a new
/// case; empty by default: then no e-mail is sent and the queue S82 is the only signal — and
/// <c>ContactAddress</c> 🔧 — the address a decision names to the author as the one to write to
/// (<c>{{contact}}</c> of the decision e-mails; S9-13a, owner decision D3 (a)); empty by default:
/// then the e-mail names none. A value that is not one e-mail address stops the start.
/// </summary>
internal sealed record ModerationSettings(string? NotificationAddress, string? ContactAddress = null)
{
    public const string SectionName = "Moderation";

    public static ModerationSettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new ModerationSettings(
            AddressOf(configuration, nameof(NotificationAddress)), AddressOf(configuration, nameof(ContactAddress)));
    }

    private static string? AddressOf(IConfiguration configuration, string name)
    {
        var setting = $"{SectionName}:{name}";
        var address = configuration[setting]?.Trim();
        if (string.IsNullOrEmpty(address))
        {
            return null;
        }

        // The value itself is not quoted: an address is personal data also in a start-up error (PRV-11).
        if (address.Any(char.IsWhiteSpace) || !MailAddress.TryCreate(address, out var parsed) || parsed.Address != address)
        {
            throw new InvalidOperationException($"The setting '{setting}' must be one e-mail address or empty.");
        }

        return address;
    }
}
