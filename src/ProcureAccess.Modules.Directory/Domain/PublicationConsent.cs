// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The record that whoever commissioned a test agreed to its publication (Flow E, Kanal 1 only;
/// ARCHITECTURE §4.6, §5.5): one per version, required again for every republication.
/// </summary>
/// <remarks>
/// <b>Never public (PRV-08):</b> an evidence record for disputes and moderation, part of no read
/// DTO. Immutable with its version (PUB-13).
/// </remarks>
internal sealed class PublicationConsent
{
    /// <summary>Longest text of each consent field (SPEC §7.2).</summary>
    public const int FieldMaxLength = 200;

    private PublicationConsent()
    {
    }

    internal PublicationConsent(Guid versionId, string consentGivenBy, string onBehalfOf, DateTimeOffset consentedAt, string? evidenceNote)
    {
        PublishedEntryVersionId = versionId;
        ConsentGivenBy = Text.Required(consentGivenBy, FieldMaxLength, nameof(consentGivenBy));
        OnBehalfOf = Text.Required(onBehalfOf, FieldMaxLength, nameof(onBehalfOf));
        ConsentedAt = consentedAt;
        EvidenceNote = Text.Optional(evidenceNote, FieldMaxLength, nameof(evidenceNote));
    }

    /// <summary>The key: a version has at most one consent record.</summary>
    public Guid PublishedEntryVersionId { get; private set; }

    public string ConsentGivenBy { get; private set; } = null!;

    public string OnBehalfOf { get; private set; } = null!;

    public DateTimeOffset ConsentedAt { get; private set; }

    /// <summary>How the consent was given („wie“), if stated.</summary>
    public string? EvidenceNote { get; private set; }
}
