// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;

/// <summary>
/// The directory's section of the personal data export (SPEC R-AUTH-09, §8.4 <c>contributions</c>;
/// PRV-07; S8-24): what was published under a set of contributor profiles, with every version and
/// its content. Declared here and implemented by the Directory module, because the export belongs
/// to IdentityAccess, which depends on no module (ARCHITECTURE §4.3).
/// </summary>
/// <remarks>
/// Whose profiles these are is the caller's question: the export endpoint passes the profiles of
/// the signed-in user and nothing else, so the answer holds only the user's own statements
/// (PRV-04, PRV-07). The answer carries the profile id only so that the endpoint can name the
/// profile; the file has no ids.
/// </remarks>
public interface IContributionDataExport
{
    /// <summary>
    /// The entries published under <paramref name="contributorProfileIds"/>, the oldest first, in
    /// every state, each with all its versions in the order of their numbers.
    /// </summary>
    Task<IReadOnlyList<ExportedContribution>> GetOfProfilesAsync(
        IReadOnlyCollection<Guid> contributorProfileIds, CancellationToken cancellationToken);
}

/// <summary>One published entry.</summary>
/// <param name="ContributorProfileId">The profile it was published under; one of the ids asked for.</param>
/// <param name="Product">The name of the product the directory shows the entry under.</param>
/// <param name="Kind"><c>projectEntry</c>, <c>testResult</c> or <c>experienceReport</c> (SPEC §8.28).</param>
/// <param name="State"><c>published</c>, <c>restricted</c> or <c>withdrawn</c> (SPEC §8.28).</param>
/// <param name="WithdrawnAt">When it was withdrawn; <c>null</c> otherwise.</param>
public sealed record ExportedContribution(
    Guid ContributorProfileId,
    string Product,
    string Kind,
    string State,
    DateTimeOffset? WithdrawnAt,
    IReadOnlyList<ExportedContributionVersion> Versions);

/// <summary>One version of an entry. Exactly one of the two contents is set, by the kind of the entry.</summary>
public sealed record ExportedContributionVersion(
    int VersionNumber,
    DateTimeOffset PublishedAt,
    ExportedTestResultContent? TestResult,
    ExportedReportContent? Report);

/// <summary>What a version of a project entry or of a test result states.</summary>
/// <param name="Release">The catalog release the version is pinned to; its assessments name criteria of it.</param>
/// <param name="Tested">„Auf Barrierefreiheit geprüft“: yes or no.</param>
/// <param name="AppTypes">By their catalog names, in catalog order.</param>
/// <param name="UseCases">By their catalog names, in catalog order.</param>
/// <param name="Assessments">The stored assessments in the order of the release; no counts or sums (SIG-01).</param>
/// <param name="Consent">The consent record of a test result of the vendor side; <c>null</c> for a project entry.</param>
public sealed record ExportedTestResultContent(
    string Release,
    bool Tested,
    IReadOnlyList<ExportedPublishedEvidence> TestEvidences,
    IReadOnlyList<string> AppTypes,
    IReadOnlyList<string> UseCases,
    IReadOnlyList<ExportedAssessment> Assessments,
    ExportedPublicationConsent? Consent);

/// <summary>A published test evidence, spelled as the evidences of a project in the same file.</summary>
/// <param name="TestKind"><c>procedure</c>, <c>other</c> or <c>own</c>.</param>
/// <param name="TestType">The catalog key of the procedure; <c>null</c> for the other kinds.</param>
public sealed record ExportedPublishedEvidence(
    string TestKind,
    string? TestType,
    string? OtherTestTypeName,
    string? TestedBy,
    DateOnly? TestDate,
    string? TestedVersion,
    string? EvidenceUrl);

/// <summary>The consent a vendor or an auditor declared with a test result (Flow E): the user's own statement.</summary>
public sealed record ExportedPublicationConsent(string GivenBy, string OnBehalfOf, DateTimeOffset ConsentedAt, string? Note);

/// <summary>What a version of an experience report states.</summary>
/// <param name="Release">The catalog release the version is pinned to; its assessments name criteria of it.</param>
/// <param name="Narrative"><c>null</c> once the report was withdrawn and its personal content purged (PRV-10).</param>
/// <param name="AssistiveTechnologyContext"><c>null</c> when none was stated or after the purge.</param>
/// <param name="ProductVersionUsed"><c>null</c> when none was stated or after the purge.</param>
/// <param name="AppTypes">By their catalog names, in catalog order.</param>
/// <param name="Assessments">The assessed criteria in the order of the release; their notes are <c>null</c> after the purge.</param>
public sealed record ExportedReportContent(
    string Release,
    string? Narrative,
    string? AssistiveTechnologyContext,
    string? ProductVersionUsed,
    IReadOnlyList<string> AppTypes,
    IReadOnlyList<ExportedAssessment> Assessments,
    ExportedReportConsent Consent);

/// <summary>When the author consented to the publication of a report, and to which version of the consent text.</summary>
public sealed record ExportedReportConsent(DateTimeOffset ConsentedAt, string TextVersion);
