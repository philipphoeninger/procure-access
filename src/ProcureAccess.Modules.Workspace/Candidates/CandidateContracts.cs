// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json.Serialization;
using ProcureAccess.Modules.Workspace.Assessments;

namespace ProcureAccess.Modules.Workspace.Candidates;

// Bodies and answers of the candidate and evidence endpoints (SPEC R-CAN-01, R-CAN-02, R-CAN-05;
// S6-15, S8-21a). Internal like the endpoints. Unknown members of a body are refused, as the
// projects do.

/// <summary>
/// Body of <c>POST /api/v1/projects/{id}/candidates</c> and of <c>PATCH /api/v1/candidates/{id}</c>.
/// Only the name is required to create (owner decision S6-15 2 (a)), and not even the name when
/// <paramref name="SoftwareProductId"/> names a product. On a change, what is missing or <c>null</c>
/// stays, an empty text clears an optional field (the name cannot be cleared).
/// </summary>
/// <param name="Name">At most 200 characters after trimming (SPEC §7.2).</param>
/// <param name="Vendor">At most 200 characters.</param>
/// <param name="Website">An <c>https://</c> address of at most 2 048 characters.</param>
/// <param name="FunctionalSummary">At most 2 000 characters.</param>
/// <param name="ContactNotes">Private: at most 2 000 characters.</param>
/// <param name="InternalNotes">Private: at most 2 000 characters.</param>
/// <param name="SoftwareProductId">
/// A product of the directory (SPEC §8.22's <c>id</c>, or the product page's). Adding: the candidate
/// is linked to it („Merken“, R-CAN-01), and name, vendor and website the body leaves out are the
/// product's. Changing: an unlinked candidate is linked to it (the hint of S33, R-CAN-02); a linked
/// one keeps its product. A product is in a project once (409 <c>candidate-duplicate</c>).
/// </param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record CandidateBody(
    string? Name,
    string? Vendor,
    string? Website,
    string? FunctionalSummary,
    string? ContactNotes,
    string? InternalNotes,
    Guid? SoftwareProductId = null);

/// <summary>Body of <c>PUT /api/v1/candidates/{id}/test-status</c>.</summary>
/// <param name="TestStatus"><c>tested</c>, <c>notTested</c> or <c>unknown</c>; required.</param>
/// <param name="RemoveEvidences">
/// <c>true</c> removes the evidences together with leaving <c>tested</c>, after the client asked
/// <c>candidate.evidence.list.statusChange</c> (owner decision S6-15 3 (a)); without it, leaving
/// <c>tested</c> with evidences answers 409 <c>test-status-conflict</c>.
/// </param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record TestStatusBody(string? TestStatus, bool? RemoveEvidences);

/// <summary>
/// Body of <c>POST /api/v1/candidates/{id}/test-evidences</c> and <c>PUT /api/v1/test-evidences/{id}</c>
/// — every field of the card, in the order of S34a (owner decision S6-15 2 (a)).
/// </summary>
/// <param name="TestKind"><c>procedure</c>, <c>other</c> („Andere Prüfung“) or <c>own</c> („Eigene Prüfung ohne festes Verfahren“); required.</param>
/// <param name="TestTypeId">The key of a catalog procedure, e.g. <c>softwareTest</c>: required with <c>procedure</c>, refused otherwise.</param>
/// <param name="OtherTestTypeName">Required with <c>other</c> (at most 120 characters), refused otherwise.</param>
/// <param name="TestedBy">„Wer hat geprüft?“, required, at most 200 characters.</param>
/// <param name="TestDate">Required, <c>yyyy-MM-dd</c>, not after today in Europe/Berlin.</param>
/// <param name="TestedVersion">At most 200 characters.</param>
/// <param name="EvidenceUrl">An <c>https://</c> address of at most 2 048 characters.</param>
/// <param name="QualificationNote">Private: at most 2 000 characters.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record TestEvidenceBody(
    string? TestKind,
    string? TestTypeId,
    string? OtherTestTypeName,
    string? TestedBy,
    DateOnly? TestDate,
    string? TestedVersion,
    string? EvidenceUrl,
    string? QualificationNote);

/// <summary>
/// A candidate as S33, S34 and S34a read it. The private section is its own branch, as the pages
/// show it apart („Nur für Ihre Organisation“); every member of the organisation reads it.
/// </summary>
/// <param name="TestStatus"><c>tested</c>, <c>notTested</c> or <c>unknown</c> (<c>candidate.evidence.tested.*</c>).</param>
/// <param name="TestEvidences">In the order they were added; empty unless <c>tested</c>.</param>
/// <param name="ModifiedAt">The last change of the facts, the private section, the test status, an evidence or an assessment.</param>
/// <param name="Progress">How many requirement criteria of the project's list are assessed (S6-18); <c>null</c> while the project has no list.</param>
/// <param name="Fulfillment">The seven counts (C34, SIG-13); <c>null</c> while the project has no list.</param>
/// <param name="Etag">The <c>ETag</c> header of the answer (API-03; S6-20); not a member of the body.</param>
internal sealed record CandidateResponse(
    Guid Id,
    Guid ProjectId,
    Guid OrganizationId,
    string Name,
    string? Vendor,
    string? Website,
    string? FunctionalSummary,
    string TestStatus,
    CandidatePrivateSectionResponse PrivateSection,
    IReadOnlyList<TestEvidenceResponse> TestEvidences,
    DateTimeOffset CreatedAt,
    DateTimeOffset ModifiedAt,
    AssessmentProgressResponse? Progress,
    FulfillmentCountsResponse? Fulfillment,
    [property: JsonIgnore] string Etag)
{
    /// <summary>
    /// The entry the candidate was published as, as the caller may see it; <c>null</c> while it has
    /// none that is not withdrawn (R-PUB-07, R-PUB-09; S8-10b). Set by the endpoints, which know the caller.
    /// </summary>
    public CandidatePublicationResponse? Publication { get; init; }

    /// <summary>When what the candidate would publish last changed; compared with the entry, never sent.</summary>
    [JsonIgnore]
    public DateTimeOffset StatementChangedAt { get; init; }

    /// <summary>
    /// The product of the directory the candidate is linked to — added from the directory, linked
    /// on S33 or by its first publication —; <c>null</c> while it has none (R-CAN-01, R-CAN-02; S8-21a).
    /// </summary>
    public CandidateDirectoryProductResponse? DirectoryProduct { get; init; }
}

/// <summary>The product of the directory a candidate is linked to: its id (a merged one's target) and name.</summary>
internal sealed record CandidateDirectoryProductResponse(Guid Id, string Name);

/// <summary>The published state of a candidate on S34 (SPEC §8.20).</summary>
/// <param name="FirstPublishedAt">Since when the entry is in the directory.</param>
/// <param name="PublishedAt">When the version the directory shows was published (<c>candidate.published.status</c>).</param>
/// <param name="ProfileDisplayName">The contributor profile it was published under; <c>null</c> when the profile is gone.</param>
/// <param name="OwnProfile">Whether that profile is the caller's: only then can the caller publish it again (PUB-15).</param>
/// <param name="ContributorProfileId">The profile's id for the caller's next publication; only with <paramref name="OwnProfile"/> (PRV-04).</param>
/// <param name="ChangedSince">Whether name, vendor, test status, an evidence or an assessment changed after <paramref name="PublishedAt"/> (R-PUB-09).</param>
internal sealed record CandidatePublicationResponse(
    Guid SoftwareProductId,
    Guid EntryId,
    DateTimeOffset FirstPublishedAt,
    DateTimeOffset PublishedAt,
    int VersionNumber,
    string? ProfileDisplayName,
    bool OwnProfile,
    Guid? ContributorProfileId,
    bool ChangedSince);

/// <summary>The published state of a candidate on S32: where to look it up and since when.</summary>
internal sealed record CandidatePublicationSummaryResponse(Guid SoftwareProductId, DateTimeOffset FirstPublishedAt);

/// <summary>The private section of a candidate; never published (PRV-01, PRV-02).</summary>
internal sealed record CandidatePrivateSectionResponse(string? ContactNotes, string? InternalNotes);

/// <summary>A test evidence as its card in S34a shows it, with its private note.</summary>
/// <param name="TestKind"><c>procedure</c>, <c>other</c> or <c>own</c>.</param>
/// <param name="TestTypeId">The key of the catalog procedure; <c>null</c> unless <c>procedure</c>.</param>
/// <param name="Etag">
/// The <c>ETag</c> of the evidence, for <c>If-Match</c> when it is changed or removed (API-03;
/// S6-20). A member of the body, because an evidence is read only inside its candidate, whose
/// header is the candidate's tag.
/// </param>
internal sealed record TestEvidenceResponse(
    Guid Id,
    string TestKind,
    string? TestTypeId,
    string? OtherTestTypeName,
    string TestedBy,
    DateOnly TestDate,
    string? TestedVersion,
    string? EvidenceUrl,
    string? QualificationNote,
    string Etag);

/// <summary>
/// A candidate in the product list of a project (S32), in the order they were added, with its
/// assessment against the project's list (C34, C67; S6-18).
/// </summary>
/// <param name="Progress"><c>null</c> while the project has no list, as the two members below.</param>
/// <param name="Fulfillment">The seven counts, never <c>notCovered</c> (SIG-13).</param>
/// <param name="TestEvidences">
/// The kind of each test evidence, in the order they were added, for the line „Ja – 2 Prüfnachweise:
/// …“ of S32 (<c>projects.detail.row.tested.evidences</c>; S6-14); empty unless <c>tested</c>.
/// </param>
/// <param name="ProcedureAnswers">The derived answers of the list's procedure criteria (CAT-17).</param>
internal sealed record CandidateSummaryResponse(
    Guid Id,
    string Name,
    string? Vendor,
    string TestStatus,
    IReadOnlyList<TestEvidenceTypeResponse> TestEvidences,
    AssessmentProgressResponse? Progress,
    FulfillmentCountsResponse? Fulfillment,
    IReadOnlyList<ProcedureAnswerResponse>? ProcedureAnswers,
    CandidatePublicationSummaryResponse? Publication = null);

/// <summary>
/// What S32 names of a test evidence: its kind and, for a catalog procedure, its key or, for another
/// test, the name entered (S6-14). Who tested, when and the private note stay on S34a.
/// </summary>
/// <param name="TestKind"><c>procedure</c>, <c>other</c> or <c>own</c>.</param>
/// <param name="TestTypeId">The key of the catalog procedure; <c>null</c> unless <c>procedure</c>.</param>
/// <param name="OtherTestTypeName">The name of the other test; <c>null</c> unless <c>other</c>.</param>
internal sealed record TestEvidenceTypeResponse(string TestKind, string? TestTypeId, string? OtherTestTypeName);
