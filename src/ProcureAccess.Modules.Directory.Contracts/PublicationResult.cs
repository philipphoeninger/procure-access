// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// What became of a <see cref="PublicationRequest"/> (S7-22). The ids are set for
/// <see cref="PublicationOutcome.Published"/> and <see cref="PublicationOutcome.Replayed"/>, the
/// errors for <see cref="PublicationOutcome.Rejected"/>. Which status code and which field an
/// outcome becomes is the write path's decision.
/// </summary>
public sealed record PublicationResult(
    PublicationOutcome Outcome,
    Guid? PublishedEntryId = null,
    Guid? PublishedEntryVersionId = null,
    int? VersionNumber = null)
{
    /// <summary>Every rule the request breaks, in the order of the request's fields.</summary>
    public IReadOnlyList<PublicationError> Errors { get; init; } = [];
}

/// <summary>The four ends of a publication.</summary>
public enum PublicationOutcome
{
    /// <summary>A new version is stored: the first of a new entry, or the next of the republished one.</summary>
    Published = 1,

    /// <summary>The request was stored before, with the same id and hash; the result names what it stored then (PUB-06).</summary>
    Replayed = 2,

    /// <summary>The request id was used before for another request (another hash): 409 on every path (C64).</summary>
    RequestConflict = 3,

    /// <summary>The request breaks a rule; nothing is stored.</summary>
    Rejected = 4,
}

/// <summary>One broken rule.</summary>
/// <param name="Path">
/// The property of the <see cref="PublicationRequest"/> the rule is about, in camel case with the
/// index of a list item (<c>wasTested</c>, <c>assessments[2].fulfillment</c>); a write path maps
/// it to the field of its own request.
/// </param>
public sealed record PublicationError(PublicationRule Rule, string Path);

/// <summary>The rules <c>PublishedEntryFactory</c> enforces for every write path (ARCHITECTURE §4.3; PUB-02).</summary>
public enum PublicationRule
{
    /// <summary>The origin kind is none of the three write paths.</summary>
    OriginKindUnknown = 1,

    /// <summary>No client request id (PUB-06).</summary>
    ClientRequestIdMissing,

    /// <summary>No contributor profile (PUB-02).</summary>
    ContributorProfileMissing,

    /// <summary>No catalog release (PUB-02, ADR-002).</summary>
    CatalogReleaseMissing,

    /// <summary>A candidate product is named by another origin than the workspace publication.</summary>
    SourceCandidateNotAllowed,

    /// <summary>A test-result statement (Flows B and E) without a definite „geprüft: Ja/Nein“ (SIG-03).</summary>
    TestStatusRequired,

    /// <summary>An experience report with a test status (SIG-12).</summary>
    TestStatusNotAllowed,

    /// <summary>Flow E says „geprüft: Ja“ and names no test (PUB-02).</summary>
    TestEvidenceRequired,

    /// <summary>A test evidence without „geprüft: Ja“, or for an experience report (C46, SIG-12).</summary>
    TestEvidenceNotAllowed,

    /// <summary>A second evidence of the same catalog procedure (C46).</summary>
    TestEvidenceDuplicate,

    /// <summary>A vendor publication without its consent record (PUB-02, PUB-08).</summary>
    ConsentRequired,

    /// <summary>A consent record for another origin than the vendor publication (C67).</summary>
    ConsentNotAllowed,

    /// <summary>A direct contribution without its report (C48).</summary>
    ExperienceReportRequired,

    /// <summary>A report for a test-result origin.</summary>
    ExperienceReportNotAllowed,

    /// <summary>Flow E without an app type (C32).</summary>
    AppTypeRequired,

    /// <summary>A use case on an experience report (C57).</summary>
    UseCaseNotAllowed,

    /// <summary>More than one use case on a workspace publication (C32).</summary>
    TooManyUseCases,

    /// <summary>An app type or use case named twice.</summary>
    ContextKeyDuplicate,

    /// <summary>A workspace publication without a scope (C54), or assessments without a scope.</summary>
    ScopeRequired,

    /// <summary>A criterion named twice in the scope.</summary>
    ScopeCriterionDuplicate,

    /// <summary>An assessment of a criterion that is not in the scope (PUB-12).</summary>
    AssessmentOutsideScope,

    /// <summary>A criterion assessed twice.</summary>
    AssessmentDuplicate,

    /// <summary>A value its criterion does not allow under the stated app types (CAT-15).</summary>
    RatingNotAllowed,

    /// <summary>An experience report lists a criterion as „Nicht eingeschätzt“: it stores assessed criteria only.</summary>
    AssessmentWithoutValue,

    /// <summary>The product identity does not exist.</summary>
    ProductUnknown,

    /// <summary>The entry to republish does not exist.</summary>
    EntryUnknown,

    /// <summary>The entry to republish was published by another write path.</summary>
    EntryOfAnotherOrigin,

    /// <summary>The entry to republish was published under another contributor profile (C55, PUB-15).</summary>
    EntryOfAnotherProfile,

    /// <summary>The entry to republish is about another product, or was published from another candidate.</summary>
    EntryOfAnotherProduct,

    /// <summary>A withdrawn entry is never republished (C55).</summary>
    EntryWithdrawn,

    /// <summary>
    /// Another request republishes or withdraws the entry at this moment (S8-10): the row lock of
    /// the entry is taken, and this request does not wait for it.
    /// </summary>
    EntryBusy,
}
