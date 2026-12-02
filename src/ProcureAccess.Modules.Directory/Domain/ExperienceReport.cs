// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The experience report of a direct contribution (Flow D; ARCHITECTURE §4.5, §5.5): one person's
/// account of using the product, with the assistive technology it was used with. It is no test:
/// its version has no test status and no test evidence (C28), and reports are never aggregated
/// (SIG-06).
/// </summary>
/// <remarks>
/// <para><b>Consent (C48, PRV-09).</b> The narrative itself can reveal a disability (Art. 9 GDPR),
/// so every report records when consent was given and to which wording. Both stay when the
/// content is purged, and neither is ever public.</para>
/// <para><b>Purge (C56, PRV-10).</b> Immutable with its version (PUB-13), except <see cref="Purge"/>
/// inside a content purge when consent is withdrawn: the three content fields become <c>null</c>
/// and the row stays as a tombstone.</para>
/// </remarks>
internal sealed class ExperienceReport
{
    /// <summary>Longest narrative (SPEC §7.2).</summary>
    public const int NarrativeMaxLength = 5000;

    /// <summary>Longest assistive-technology context and longest product version (SPEC §7.2).</summary>
    public const int ContextMaxLength = 200;

    /// <summary>Longest name of a version of the consent text.</summary>
    public const int ConsentTextVersionMaxLength = 32;

    private ExperienceReport()
    {
    }

    internal ExperienceReport(
        Guid versionId,
        string narrativeDe,
        string? assistiveTechnologyContext,
        string? productVersionUsed,
        DateTimeOffset consentedAt,
        string consentTextVersion)
    {
        PublishedEntryVersionId = versionId;
        NarrativeDe = Text.Required(narrativeDe, NarrativeMaxLength, nameof(narrativeDe));
        AssistiveTechnologyContext = Text.Optional(assistiveTechnologyContext, ContextMaxLength, nameof(assistiveTechnologyContext));
        ProductVersionUsed = Text.Optional(productVersionUsed, ContextMaxLength, nameof(productVersionUsed));
        ConsentedAt = consentedAt;
        ConsentTextVersion = Text.Required(consentTextVersion, ConsentTextVersionMaxLength, nameof(consentTextVersion));
    }

    /// <summary>The key: a version has at most one report.</summary>
    public Guid PublishedEntryVersionId { get; private set; }

    /// <summary>The report; <c>null</c> only after a purge.</summary>
    public string? NarrativeDe { get; private set; }

    public string? AssistiveTechnologyContext { get; private set; }

    public string? ProductVersionUsed { get; private set; }

    public DateTimeOffset ConsentedAt { get; private set; }

    public string ConsentTextVersion { get; private set; } = null!;

    /// <summary>Removes the personal content; saved only inside a content purge (PRV-10).</summary>
    public void Purge()
    {
        NarrativeDe = null;
        AssistiveTechnologyContext = null;
        ProductVersionUsed = null;
    }
}
