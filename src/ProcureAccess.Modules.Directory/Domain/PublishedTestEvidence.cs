// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The redacted copy of one test evidence in a version (ARCHITECTURE §5.5, C46, C67): which
/// procedure, by whom, when, which product version, and a link. It is the single source of
/// „Geprüft nach …“ — the answers of the procedure criteria are derived from these rows per
/// request (§7.3), never stored and never counted (CAT-17).
/// </summary>
/// <remarks>
/// <b>Structural redaction (PRV-01):</b> the type has no field for the tester's qualification note
/// or any other private text of the workspace. Immutable with its version (PUB-13).
/// </remarks>
internal sealed class PublishedTestEvidence
{
    /// <summary>Longest name of a procedure outside the catalog (SPEC §7.2).</summary>
    public const int OtherTestTypeNameMaxLength = 120;

    /// <summary>Longest tester name and longest tested version (SPEC §7.2).</summary>
    public const int FactMaxLength = 200;

    private PublishedTestEvidence()
    {
    }

    internal PublishedTestEvidence(Guid versionId, PublishedTestEvidenceFacts facts)
    {
        if (!Enum.IsDefined(facts.TestKind))
        {
            throw new ArgumentOutOfRangeException(nameof(facts), facts.TestKind, "Unknown test kind.");
        }

        // The kind decides which of the two names exists (C46).
        if ((facts.TestKind == TestKind.Procedure) != (facts.TestTypeKey is not null)
            || (facts.TestKind == TestKind.Other) != (facts.OtherTestTypeName is not null))
        {
            throw new ArgumentException(
                "A procedure evidence names its test type, „Andere Prüfung“ its name, „Eigene Prüfung“ neither.", nameof(facts));
        }

        Id = Guid.NewGuid();
        PublishedEntryVersionId = versionId;
        TestKind = facts.TestKind;
        TestTypeKey = Text.Optional(facts.TestTypeKey, Text.ValueKeyMaxLength, nameof(facts));
        OtherTestTypeName = Text.Optional(facts.OtherTestTypeName, OtherTestTypeNameMaxLength, nameof(facts));
        TestedByName = Text.Optional(facts.TestedByName, FactMaxLength, nameof(facts));
        TestDate = facts.TestDate;
        TestedVersion = Text.Optional(facts.TestedVersion, FactMaxLength, nameof(facts));
        EvidenceUrl = Text.Optional(facts.EvidenceUrl, Text.UrlMaxLength, nameof(facts));
    }

    public Guid Id { get; private set; }

    public Guid PublishedEntryVersionId { get; private set; }

    public TestKind TestKind { get; private set; }

    /// <summary>The catalog procedure by its key; only with <see cref="TestKind.Procedure"/>.</summary>
    public string? TestTypeKey { get; private set; }

    /// <summary>The name of the procedure; only with <see cref="TestKind.Other"/>.</summary>
    public string? OtherTestTypeName { get; private set; }

    public string? TestedByName { get; private set; }

    public DateOnly? TestDate { get; private set; }

    public string? TestedVersion { get; private set; }

    public string? EvidenceUrl { get; private set; }
}

/// <summary>What a published test evidence says; every text is optional except the name its kind requires.</summary>
internal sealed record PublishedTestEvidenceFacts(
    TestKind TestKind,
    string? TestTypeKey = null,
    string? OtherTestTypeName = null,
    string? TestedByName = null,
    DateOnly? TestDate = null,
    string? TestedVersion = null,
    string? EvidenceUrl = null);
