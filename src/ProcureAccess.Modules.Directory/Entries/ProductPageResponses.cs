// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Search;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// The header of the product page S41 (SPEC R-ENT-01): the identity and how many visible
/// statements exist of each kind — facts only, as a search result (SPEC R-DIR-05). A product
/// carries no accessibility claim of its own (ADR-005): never add a count of tested entries, a
/// fulfilment number or anything derived from the entries' content (SIG-01, D3).
/// </summary>
/// <param name="VendorEntryCount">Visible entries of Kanal 1 (Flow E).</param>
/// <param name="IndependentEntryCount">Visible test-result entries of Kanal 2 (Flow B); experience reports apart.</param>
/// <param name="ReportCount">Visible experience reports (Flow D, Kanal 2).</param>
/// <param name="LastPublishedAt">When the newest current version of a visible entry was published.</param>
internal sealed record DirectoryProductResponse(
    Guid Id,
    string Name,
    string? Vendor,
    string? WebsiteUrl,
    int VendorEntryCount,
    int IndependentEntryCount,
    int ReportCount,
    DateTimeOffset LastPublishedAt);

/// <summary>
/// The statements about one product (ARCHITECTURE §7.3, „the contract that carries the most product
/// weight“; SPEC R-ENT-01 – R-ENT-08): the test-result entries of both channels in
/// <see cref="Entries"/> — each names its channel, Kanal 1 first, and no entry is ever merged with
/// one of the other channel (SIG-04, PRD §7) — and the experience reports apart in
/// <see cref="ExperienceReports"/>, as individual contributions (SIG-06, E13).
/// </summary>
/// <remarks>
/// <b>A new field is a decision.</b> Contract tests compare the serialised names of every type
/// below with a list. No type may gain a score, a rating, a percentage, a total, an average, an
/// overall status (SIG-02), an organisation, a user, a candidate, a consent record (PRV-03,
/// PRV-04, PRV-08) or a contributor profile id.
/// </remarks>
/// <param name="Comparison">The criteria list the entries are compared with; <c>null</c> in the public variant.</param>
internal sealed record ProductEntriesResponse(
    ProductReference Product,
    IReadOnlyList<EntryResponse> Entries,
    IReadOnlyList<ExperienceReportResponse> ExperienceReports,
    ComparisonResponse? Comparison);

/// <summary>
/// The criteria list of the compared variant (SPEC R-ENT-04; owner decision S7-27b 1 (a)): named
/// beside the entries, **not inside** <see cref="EntryResponse.Fulfillment"/>, which holds the
/// eight counts and nothing else in both variants (SIG-07). An answer that carries it was asked by
/// a signed-in member of the list's organisation and is never cached (TEN-03).
/// </summary>
/// <param name="Release">The catalog release of the list; K1 shows it when it differs from an entry's.</param>
internal sealed record ComparisonResponse(Guid ConfigurationId, string Name, string Release);

/// <summary>The product the statements are about.</summary>
internal sealed record ProductReference(Guid Id, string Name, string? Vendor);

/// <summary>
/// A test-result entry (Flow B or Flow E) with its current version. The two signals are the
/// separate branches <see cref="Documentation"/> (stored) and <see cref="Fulfillment"/> (computed
/// per request); no field of one may appear in the other (SIG-04, ADR-003).
/// </summary>
/// <param name="Channel"><c>vendorOrAuditor</c> (Kanal 1) or <c>independent</c> (Kanal 2).</param>
/// <param name="OriginKind"><c>vendorPublication</c> or <c>workspacePublication</c>.</param>
/// <param name="Version">The number of the current version (C42).</param>
/// <param name="CatalogRelease">The catalog release the version is pinned to (ADR-002).</param>
/// <param name="WasTested">„Auf Barrierefreiheit geprüft“: always present, always Ja or Nein (SIG-03, K4).</param>
/// <param name="AgeInMonths">Full months since the current version was published (<c>directory.entry.stale</c>).</param>
/// <param name="IsStale">The version is older than the 🔧 threshold (SPEC SD7); it never orders or hides the entry.</param>
/// <param name="Fulfillment"><c>null</c> only for a version published without criterion assessments (Flow E, PUB-14).</param>
/// <param name="Context"><c>null</c> when the version states none.</param>
/// <param name="ProcedureAnswers">
/// Only in the compared variant, for the procedure criteria of the list („Geprüft nach …“, C67):
/// derived from the evidences, never assessed, never part of the counts (CAT-17). <c>null</c> in
/// the public variant.
/// </param>
internal sealed record EntryResponse(
    Guid Id,
    string Channel,
    string OriginKind,
    ContributorResponse Contributor,
    int Version,
    DateTimeOffset PublishedAt,
    string CatalogRelease,
    bool WasTested,
    int AgeInMonths,
    bool IsStale,
    DocumentationResponse Documentation,
    FulfillmentCounts? Fulfillment,
    EntryContextResponse? Context,
    IReadOnlyList<EntryProcedureAnswerResponse>? ProcedureAnswers);

/// <summary>The derived answer of one procedure criterion of the compared list.</summary>
/// <param name="TestTypeId">The key of the test procedure, as an evidence names it.</param>
/// <param name="Title">The criterion's title, „Geprüft nach …“.</param>
/// <param name="Answer"><c>yes</c> with an evidence of the procedure, <c>no</c> when the product was not tested, else <c>notStated</c>.</param>
internal sealed record EntryProcedureAnswerResponse(int CriterionRevisionId, string TestTypeId, string Title, string Answer);

/// <summary>Who published a statement (K3): the pseudonym and the self-declared kind of the profile — no id (PRV-04).</summary>
/// <param name="Kind"><c>individual</c>, <c>institution</c>, <c>vendor</c> or <c>auditor</c>.</param>
internal sealed record ContributorResponse(string DisplayName, string Kind);

/// <summary>
/// Signal 1 of a test-result entry, „Nachweise“ (K2): what evidence the version states. The
/// conformance report joins it when <c>ConformanceReport</c> exists (P1, O-33; owner decision
/// S7-27 2 (a)) — until then no field says whether a report exists.
/// </summary>
/// <param name="TestEvidences">0..n; empty when the version was not tested, possibly empty for a workspace publication.</param>
internal sealed record DocumentationResponse(IReadOnlyList<PublishedEvidenceResponse> TestEvidences);

/// <summary>One published test evidence (C46, C67), redacted when it was published.</summary>
/// <param name="Kind"><c>procedure</c>, <c>other</c> („Andere Prüfung“) or <c>own</c> („Eigene Prüfung“).</param>
/// <param name="TestType">The catalog name of the procedure, or the stated name of another test; <c>null</c> for an own test.</param>
internal sealed record PublishedEvidenceResponse(
    string Kind,
    string? TestType,
    string? TestedBy,
    DateOnly? TestDate,
    string? TestedVersion,
    string? EvidenceUrl);

/// <summary>The context a version states (C32): where it comes from and its app types and use cases in catalog order.</summary>
/// <param name="Source"><c>projectSelection</c> (Flow B), <c>vendorDeclared</c> (Flow E) or <c>contributorDeclared</c> (Flow D).</param>
internal sealed record EntryContextResponse(
    string Source,
    IReadOnlyList<DirectoryValueName> AppTypes,
    IReadOnlyList<DirectoryValueName> UseCases);

/// <summary>
/// An experience report (Flow D, Kanal 2) with its current version: one person's account with its
/// own assistive-technology context. **It has no test status, no documentation signal and no
/// counts** (SIG-12, SIG-14, C33) — never add <c>wasTested</c>, a documentation or a fulfilment
/// branch; the assessed criteria are a plain list.
/// </summary>
/// <param name="Narrative">Null once the consent was withdrawn and the content purged (C56).</param>
/// <param name="Context">App types only (D5); <c>null</c> when the report states none.</param>
/// <param name="Assessments">The criteria the report assessed, in catalog order; possibly empty.</param>
internal sealed record ExperienceReportResponse(
    Guid Id,
    ContributorResponse Contributor,
    int Version,
    DateTimeOffset PublishedAt,
    int AgeInMonths,
    bool IsStale,
    string? AssistiveTechnologyContext,
    string? ProductVersionUsed,
    string? Narrative,
    EntryContextResponse? Context,
    IReadOnlyList<ReportAssessmentResponse> Assessments);

/// <summary>One criterion an experience report assessed, named as the catalog release of the report names it.</summary>
/// <param name="Value">A level of the scale (<c>assessment.value.*</c>); never <c>unknown</c> — a report lists only what it assessed.</param>
internal sealed record ReportAssessmentResponse(
    int CriterionRevisionId,
    string? Number,
    string Title,
    string? PlainLanguageTitle,
    string Value,
    string? Note);

/// <summary>
/// One entry in full, S42 (ARCHITECTURE §7.2; SPEC R-ENT-09; S7-27b): the entry as on the product
/// page — with the version that is shown —, the table „Einschätzung je Kriterium“ and the versions
/// the entry has. Test-result entries only (owner decision S7-27b 2 (a)).
/// </summary>
/// <param name="IsCurrentVersion">False for an earlier version (<c>directory.entry.olderVersion</c>).</param>
/// <param name="Versions">Every version of the entry, the highest number first; one of them is the current one.</param>
/// <param name="Assessments">
/// Public variant: the criteria of the version's own scope in catalog order. Compared variant: the
/// requirement criteria of the list in list order, with <c>notCovered</c> where the version's
/// release did not have the criterion. <c>null</c> for a version without assessments (PUB-14): the
/// section is omitted.
/// </param>
/// <param name="Comparison">The criteria list of the compared variant; <c>null</c> in the public one.</param>
internal sealed record EntryDetailResponse(
    ProductReference Product,
    EntryResponse Entry,
    bool IsCurrentVersion,
    IReadOnlyList<EntryVersionReference> Versions,
    IReadOnlyList<EntryAssessmentResponse>? Assessments,
    ComparisonResponse? Comparison);

/// <summary>A version of an entry by number and publication time (<c>directory.entry.previousVersion</c>).</summary>
/// <param name="IsCurrent">The version the directory shows for the entry (C42).</param>
internal sealed record EntryVersionReference(int Version, DateTimeOffset PublishedAt, bool IsCurrent);

/// <summary>One row of „Einschätzung je Kriterium“.</summary>
/// <param name="Value">
/// A level of the scale, <c>unknown</c> („Nicht eingeschätzt“) or — only in the compared variant —
/// <c>notCovered</c> („Damals nicht im Katalog“), which is neither (CAT-04).
/// </param>
/// <param name="Note">The published rationale; none for <c>notCovered</c>, whose text is the client's.</param>
internal sealed record EntryAssessmentResponse(
    int CriterionRevisionId,
    string? Number,
    string Title,
    string? PlainLanguageTitle,
    string Value,
    string? Note);
