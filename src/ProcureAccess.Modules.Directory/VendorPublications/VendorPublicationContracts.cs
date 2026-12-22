// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json.Serialization;
using ProcureAccess.Modules.Directory.Entries;

namespace ProcureAccess.Modules.Directory.VendorPublications;

// Body and answer of the vendor publication endpoints (SPEC §8.26; S8-17). Internal like the
// endpoints. An unknown member of the body is refused — also `channel`: a test result on this
// path is always „Angaben der Anbieterseite“, and nothing a client sends can say otherwise
// (PUB-08). There is no member for an organisation, a project or a candidate (PUB-04).

/// <summary>The body of <c>POST /api/v1/directory/vendor-publications</c> and of <c>PUT …/{entryId}</c>.</summary>
/// <param name="ContributorProfileId">One of the caller's profiles of the kind vendor or auditor.</param>
/// <param name="ClientRequestId">A new id per form instance (PUB-06).</param>
/// <param name="ProductIdentity">Which product the result is about; not read by the <c>PUT</c>, whose entry has its product.</param>
/// <param name="Context">App types (at least one) and use cases, published as the vendor's own statement (PUB-11).</param>
/// <param name="WasTested">„Auf Barrierefreiheit geprüft: Ja/Nein“; required (SIG-03).</param>
/// <param name="TestEvidences">With <c>wasTested: true</c> at least one, one per procedure; none otherwise (PUB-02).</param>
/// <param name="Scope">The product parts; required with assessments and refused without (PUB-14).</param>
/// <param name="Assessments">Optional; only the assessed criteria — the others of the scope are stored as „Nicht eingeschätzt“ (PUB-12).</param>
/// <param name="Consent">The consent of the commissioning party ⚖️, required for every publication (PUB-05, PUB-08).</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorPublicationBody(
    Guid? ContributorProfileId,
    Guid? ClientRequestId,
    VendorProductIdentityBody? ProductIdentity,
    VendorContextBody? Context,
    bool? WasTested,
    IReadOnlyList<VendorTestEvidenceBody?>? TestEvidences,
    VendorScopeBody? Scope,
    IReadOnlyList<VendorAssessmentBody?>? Assessments,
    VendorConsentBody? Consent);

/// <summary>
/// Either a product of the directory (<paramref name="SoftwareProductId"/>, as the identity matches
/// offer it) or a new one (<paramref name="Name"/>, <paramref name="Vendor"/>, optional
/// <paramref name="Website"/>) — never both (owner decision S8-17 1 (a)).
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorProductIdentityBody(Guid? SoftwareProductId, string? Name, string? Vendor, string? Website);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorContextBody(IReadOnlyList<string?>? AppTypeIds, IReadOnlyList<string?>? UseCaseTemplateIds);

/// <summary>A test evidence with the members of the Workspace's evidence, without its private note.</summary>
/// <param name="TestKind"><c>procedure</c>, <c>other</c> or <c>own</c>.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorTestEvidenceBody(
    string? TestKind,
    string? TestTypeId,
    string? OtherTestTypeName,
    string? TestedBy,
    DateOnly? TestDate,
    string? TestedVersion,
    string? EvidenceUrl);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorScopeBody(IReadOnlyList<string?>? ProductPartIds);

/// <param name="Value">One of the six levels; a criterion that is not assessed is left out.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorAssessmentBody(int? CriterionRevisionId, string? Value, string? Note);

/// <summary>The consent record ⚖️. It is stored with the version and is part of no answer (PRV-08).</summary>
/// <param name="GivenBy">Who gave the consent (person or function).</param>
/// <param name="OnBehalfOf">The commissioning party.</param>
/// <param name="ConsentedAt">The day of the consent, not in the future.</param>
/// <param name="EvidenceNote">How the consent was given; optional.</param>
/// <param name="Confirmed">The publisher's confirmation; must be <c>true</c> and is not stored — a consent record exists only with it (owner decision S8-17 3 (a)).</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorConsentBody(string? GivenBy, string? OnBehalfOf, DateOnly? ConsentedAt, string? EvidenceNote, bool? Confirmed);

/// <summary>
/// The body of the two preview endpoints (SPEC §8.27; S8-17b): the publication body without
/// <c>consent</c> and <c>clientRequestId</c>. Both are unknown members here and refused — the
/// consent is not sent to an endpoint that stores nothing (owner decision S8-17 6 (a)).
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record VendorPublicationPreviewBody(
    Guid? ContributorProfileId,
    VendorProductIdentityBody? ProductIdentity,
    VendorContextBody? Context,
    bool? WasTested,
    IReadOnlyList<VendorTestEvidenceBody?>? TestEvidences,
    VendorScopeBody? Scope,
    IReadOnlyList<VendorAssessmentBody?>? Assessments);

/// <summary>
/// The entry card as the product page would show it after the publication, and the product it
/// would stand under — the types of the product page's own answer (SPEC §8.15), nothing else.
/// </summary>
/// <param name="Product">Id, name and vendor; the id is all zeros for a product the publication would create.</param>
/// <param name="Entry">The card; its id is the entry's for a republication and all zeros for a new entry.</param>
internal sealed record VendorPublicationPreviewResponse(ProductReference Product, EntryResponse Entry);

/// <summary>What was published: the product, the entry, the number of its new version and its moment. Nothing of the profile or the consent.</summary>
internal sealed record VendorPublicationResponse(Guid SoftwareProductId, Guid EntryId, int VersionNumber, DateTimeOffset PublishedAt);

/// <summary>The settings the client of S55 takes from the server (SPEC §8.26; S9-06, TD-122).</summary>
/// <param name="MaxTestEvidences">🔧 <c>Directory:VendorPublication:MaxTestEvidences</c>: the most test evidences of one body (SPEC §7.2).</param>
internal sealed record VendorPublicationSettingsResponse(int MaxTestEvidences);
