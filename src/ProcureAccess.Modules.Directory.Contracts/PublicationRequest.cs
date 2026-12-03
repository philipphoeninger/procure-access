// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// Everything one publication states: the one input of <c>PublishedEntryFactory</c>, filled by all
/// three write paths — the publication from a workspace (Flow B), the experience report (Flow D)
/// and the vendor publication (Flow E) (ARCHITECTURE §4.3 – §4.6; S7-22). A request is already the
/// public form of what it describes.
/// </summary>
/// <remarks>
/// <para><b>Structural redaction (PRV-01, PRV-03).</b> The request has no field for anything that
/// must not be published: no organisation, no user, no project, no contacts, no internal notes, no
/// qualification note of a tester. A write path cannot pass them on by mistake, and an
/// architecture test fails for a property that would name one. The two ids that lead elsewhere —
/// <see cref="ContributorProfileId"/> and <see cref="SourceCandidateProductId"/> — are stored on
/// the entry and never shown.</para>
/// <para><b>Nothing to get wrong twice.</b> There is no channel and no context source: both follow
/// from <see cref="OriginKind"/> (PUB-10, C32), so a request cannot state a pair that does not
/// belong together.</para>
/// <para><b>Limits.</b> The write path checks what a client may send (SPEC §7.2) and answers its
/// field errors; a text that is empty or too long here is a programming error and throws.</para>
/// </remarks>
public sealed record PublicationRequest
{
    /// <summary>Which write path fills the request; decides every rule below.</summary>
    public required OriginKind OriginKind { get; init; }

    /// <summary>The product identity the statement is about, as the identity resolver or the search returned it.</summary>
    public required Guid SoftwareProductId { get; init; }

    /// <summary>The pseudonym the statement is published under.</summary>
    public required Guid ContributorProfileId { get; init; }

    /// <summary>The catalog release the statement is pinned to (ADR-002), by its version.</summary>
    public required string CatalogReleaseVersion { get; init; }

    /// <summary>The id the client generated for the form instance (C64, PUB-06).</summary>
    public required Guid ClientRequestId { get; init; }

    /// <summary>
    /// SHA-256 of the normalised request body, computed by the write path (ARCHITECTURE §7.1): the
    /// same <see cref="ClientRequestId"/> with another hash is a conflict.
    /// </summary>
    public required ReadOnlyMemory<byte> RequestHash { get; init; }

    /// <summary>
    /// The entry this request republishes as a new version; <c>null</c> for a new entry. Only the
    /// profile and the origin the entry was published with may republish it (C55).
    /// </summary>
    public Guid? RepublishedEntryId { get; init; }

    /// <summary>The candidate product of a workspace publication; only with <see cref="OriginKind.WorkspacePublication"/>.</summary>
    public Guid? SourceCandidateProductId { get; init; }

    /// <summary>
    /// „Auf Barrierefreiheit geprüft“: definite for the test-result origins (Flows B and E),
    /// <c>null</c> for an experience report (SIG-03, SIG-12).
    /// </summary>
    public bool? WasTested { get; init; }

    /// <summary>The app types of the context, by catalog key: at least one for Flow E, optional for Flow D.</summary>
    public IReadOnlyList<string> AppTypeKeys { get; init; } = [];

    /// <summary>The use cases of the context, by catalog key: at most one for Flow B, any number for Flow E, none for Flow D (C57).</summary>
    public IReadOnlyList<string> UseCaseTemplateKeys { get; init; } = [];

    /// <summary>
    /// The requirement criteria the statement is about, each with the ratings it allows, resolved
    /// by the write path from the catalog: for Flow B the included criteria of the project's list,
    /// for Flow E those that apply to the stated app types and product parts, for Flow D those
    /// offered for the report. <c>null</c> for a statement without assessments (C54).
    /// </summary>
    public IReadOnlyList<PublicationScopeCriterion>? Scope { get; init; }

    /// <summary>
    /// The assessed criteria; each must be in <see cref="Scope"/>. A test-result version stores
    /// every criterion of the scope, „Nicht eingeschätzt“ where this list names none (C43, PUB-12);
    /// an experience report stores exactly these.
    /// </summary>
    public IReadOnlyList<PublicationAssessment> Assessments { get; init; } = [];

    /// <summary>The test evidences; only with <see cref="WasTested"/> <c>true</c>, at least one for Flow E (C46).</summary>
    public IReadOnlyList<PublicationTestEvidence> TestEvidences { get; init; } = [];

    /// <summary>The report with its consent; exactly for <see cref="OriginKind.DirectContribution"/> (C48).</summary>
    public PublicationExperienceReport? ExperienceReport { get; init; }

    /// <summary>The consent of whoever commissioned the test; exactly for <see cref="OriginKind.VendorPublication"/>, for every version again.</summary>
    public PublicationConsentRecord? Consent { get; init; }
}

/// <summary>A requirement criterion in the scope of a statement, by its revision in the pinned release.</summary>
/// <param name="AllowedRatings">
/// The levels an assessment of it may have (CAT-15): the union over the procedures of the stated
/// app types, all six without a procedure text — the catalog's <c>Rating</c> flags as values of
/// <see cref="Fulfillment"/>, because these contracts reference no other module.
/// <see cref="Fulfillment.Unknown"/> („Nicht eingeschätzt“) is always allowed and need not be listed.
/// </param>
public sealed record PublicationScopeCriterion(int CriterionRevisionId, IReadOnlyCollection<Fulfillment> AllowedRatings);

/// <summary>The published value of one criterion with its optional note („Worauf stützt sich Ihre Einschätzung?“).</summary>
public sealed record PublicationAssessment(int CriterionRevisionId, Fulfillment Fulfillment, string? EvidenceNote = null);

/// <summary>
/// What is published about one test (C46, C67). There is no field for the tester's qualification
/// note, which stays in the workspace (PRV-01).
/// </summary>
/// <param name="TestTypeKey">The catalog procedure; exactly with <see cref="TestKind.Procedure"/>.</param>
/// <param name="OtherTestTypeName">The name of the procedure; exactly with <see cref="TestKind.Other"/>.</param>
public sealed record PublicationTestEvidence(
    TestKind TestKind,
    string? TestTypeKey = null,
    string? OtherTestTypeName = null,
    string? TestedByName = null,
    DateOnly? TestDate = null,
    string? TestedVersion = null,
    string? EvidenceUrl = null);

/// <summary>
/// An experience report (Flow D). Sending it is the consent (C48): the factory records the moment,
/// and <paramref name="ConsentTextVersion"/> says which wording was agreed to.
/// </summary>
public sealed record PublicationExperienceReport(
    string NarrativeDe,
    string? AssistiveTechnologyContext,
    string? ProductVersionUsed,
    string ConsentTextVersion);

/// <summary>
/// The record that whoever commissioned a test agreed to its publication (Flow E). Stored with the
/// version, never shown (PRV-08).
/// </summary>
/// <param name="EvidenceNote">How the consent was given („wie“), if stated.</param>
public sealed record PublicationConsentRecord(
    string ConsentGivenBy,
    string OnBehalfOf,
    DateTimeOffset ConsentedAt,
    string? EvidenceNote = null);
