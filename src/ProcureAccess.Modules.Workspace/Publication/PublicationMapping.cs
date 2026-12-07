// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Cryptography;
using System.Text;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Workspace.Assessments;
using ProcureAccess.Modules.Workspace.Domain;
using PublishedFulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;
using PublishedTestKind = ProcureAccess.Modules.Directory.Contracts.TestKind;

namespace ProcureAccess.Modules.Workspace.Publication;

/// <summary>
/// The redaction of Flow B (ARCHITECTURE §4.4 steps 2 – 6; PRV-01, PRV-02, PUB-11, PUB-12, SIG-10;
/// S8-10): what a candidate states, as the <see cref="PublicationRequest"/> the directory stores.
/// Pure, so the rules are unit-tested without a database.
/// </summary>
/// <remarks>
/// <b>What is copied is named here, field by field.</b> The candidate's contacts and internal
/// notes and the qualification note of a tester are not members of the types this reads
/// (<see cref="CandidateProduct"/>, <see cref="TestEvidence"/>, <see cref="CandidateAssessment"/>),
/// and the request has no field for them. The functional summary stays in the workspace too.
/// </remarks>
internal static class PublicationMapping
{
    private static readonly PublishedFulfillment[] Levels =
    [
        PublishedFulfillment.Fulfilled,
        PublishedFulfillment.SlightRestriction,
        PublishedFulfillment.Restriction,
        PublishedFulfillment.Barrier,
        PublishedFulfillment.Blockade,
        PublishedFulfillment.NotApplicable,
    ];

    /// <summary>
    /// The statement of <paramref name="candidate"/> against <paramref name="scope"/>, the list of
    /// its project. The product and the entry are the gateway's to set.
    /// </summary>
    /// <param name="assessments">The candidate's rows; one outside the scope is not published (C51).</param>
    /// <exception cref="InvalidOperationException">The test status is „Nicht bekannt“ — the caller answers that before (SIG-10).</exception>
    public static PublicationRequest StatementOf(
        CandidateProduct candidate,
        ProjectCriteriaScope scope,
        IReadOnlyCollection<CandidateAssessment> assessments,
        Guid contributorProfileId,
        Guid clientRequestId,
        ReadOnlyMemory<byte> requestHash)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(assessments);
        var wasTested = candidate.TestStatus switch
        {
            TestStatus.Tested => true,
            TestStatus.NotTested => false,
            _ => throw new InvalidOperationException("A candidate with the test status „Nicht bekannt“ is never published (SIG-10)."),
        };

        var inScope = scope.Requirements.Select(c => c.RevisionId).ToHashSet();
        return new PublicationRequest
        {
            OriginKind = OriginKind.WorkspacePublication,
            SoftwareProductId = Guid.Empty,
            SourceCandidateProductId = candidate.Id,
            ContributorProfileId = contributorProfileId,
            CatalogReleaseVersion = scope.ReleaseVersion,
            ClientRequestId = clientRequestId,
            RequestHash = requestHash,
            WasTested = wasTested,
            AppTypeKeys = scope.AppTypeKeys,
            UseCaseTemplateKeys = scope.UseCaseKey is { } useCase ? [useCase] : [],
            Scope = [.. scope.Requirements.Select(c => new PublicationScopeCriterion(c.RevisionId, AllowedLevelsOf(c.AllowedRatings)))],
            Assessments =
            [
                .. assessments
                    .Where(a => inScope.Contains(a.CriterionRevisionId) && !a.SaysNothing)
                    .OrderBy(a => a.CriterionRevisionId)
                    .Select(a => new PublicationAssessment(a.CriterionRevisionId, Published(a.Fulfillment), a.EvidenceNote)),
            ],
            TestEvidences = wasTested
                ?
                [
                    .. candidate.TestEvidences
                        .OrderBy(e => e.CreatedAt)
                        .ThenBy(e => e.Id)
                        .Select(e => new PublicationTestEvidence(
                            Published(e.TestKind), e.TestTypeKey, e.OtherTestTypeName, e.TestedByName, e.TestDate, e.TestedVersion, e.EvidenceUrl)),
                ]
                : [],
        };
    }

    /// <summary>
    /// The levels a criterion with <paramref name="allowed"/> may be published with: those the
    /// assessment tab accepts for it (<see cref="AssessmentProjection.IsAllowed"/>, CAT-15), in the
    /// order of the scale. „Nicht eingeschätzt“ is always allowed and not listed.
    /// </summary>
    public static IReadOnlyList<PublishedFulfillment> AllowedLevelsOf(Catalog.Contracts.Rating allowed) =>
        [.. Levels.Where(level => AssessmentProjection.IsAllowed(Workspace(level), allowed))];

    /// <summary>
    /// SHA-256 of what the request asks for (ARCHITECTURE §7.1, C64): the candidate, the profile
    /// and the product choice of the body. The same <c>clientRequestId</c> with another of these is
    /// a conflict; what the candidate states at that moment is not part of it, so a request sent
    /// again after an assessment was saved in between still answers with what it stored first.
    /// </summary>
    public static byte[] RequestHashOf(Guid candidateId, Guid contributorProfileId, Guid? softwareProductId, bool createNew) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(
            $"workspace-publication/1|{candidateId:D}|{contributorProfileId:D}|{softwareProductId:D}|{(createNew ? "new" : "-")}"));

    /// <summary>
    /// What a refusal of the gateway means for this endpoint (S7-22 open point 4). A rule that is
    /// not listed cannot be broken by a request <see cref="StatementOf"/> built from stored,
    /// checked rows: it throws, because answering it as the client's mistake would hide a defect.
    /// </summary>
    public static CandidatePublicationOutcome OutcomeOf(IReadOnlyList<PublicationError> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        var rules = errors.Select(e => e.Rule).ToHashSet();
        foreach (var (rule, outcome) in RefusalsByRule)
        {
            if (rules.Contains(rule))
            {
                return outcome;
            }
        }

        throw new InvalidOperationException(
            $"The directory refused a workspace publication for a rule its request should keep: {string.Join(", ", errors.Select(e => $"{e.Rule} ({e.Path})"))}.");
    }

    /// <summary>In the order in which they are answered when several rules are broken.</summary>
    private static readonly (PublicationRule Rule, CandidatePublicationOutcome Outcome)[] RefusalsByRule =
    [
        (PublicationRule.TestStatusRequired, CandidatePublicationOutcome.TestStatusUnknown),
        (PublicationRule.ScopeRequired, CandidatePublicationOutcome.NoCriteriaList),
        (PublicationRule.EntryBusy, CandidatePublicationOutcome.EntryBusy),
        (PublicationRule.EntryOfAnotherProfile, CandidatePublicationOutcome.ProfileMismatch),
        (PublicationRule.ProductUnknown, CandidatePublicationOutcome.ProductUnknown),
    ];

    private static PublishedFulfillment Published(Domain.Fulfillment value) => value switch
    {
        Domain.Fulfillment.Unknown => PublishedFulfillment.Unknown,
        Domain.Fulfillment.Fulfilled => PublishedFulfillment.Fulfilled,
        Domain.Fulfillment.SlightRestriction => PublishedFulfillment.SlightRestriction,
        Domain.Fulfillment.Restriction => PublishedFulfillment.Restriction,
        Domain.Fulfillment.Barrier => PublishedFulfillment.Barrier,
        Domain.Fulfillment.Blockade => PublishedFulfillment.Blockade,
        Domain.Fulfillment.NotApplicable => PublishedFulfillment.NotApplicable,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown fulfilment."),
    };

    private static Domain.Fulfillment Workspace(PublishedFulfillment value) => value switch
    {
        PublishedFulfillment.Fulfilled => Domain.Fulfillment.Fulfilled,
        PublishedFulfillment.SlightRestriction => Domain.Fulfillment.SlightRestriction,
        PublishedFulfillment.Restriction => Domain.Fulfillment.Restriction,
        PublishedFulfillment.Barrier => Domain.Fulfillment.Barrier,
        PublishedFulfillment.Blockade => Domain.Fulfillment.Blockade,
        PublishedFulfillment.NotApplicable => Domain.Fulfillment.NotApplicable,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Not a level of the scale."),
    };

    private static PublishedTestKind Published(Domain.TestKind kind) => kind switch
    {
        Domain.TestKind.Procedure => PublishedTestKind.Procedure,
        Domain.TestKind.Other => PublishedTestKind.Other,
        Domain.TestKind.Own => PublishedTestKind.Own,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown test kind."),
    };
}
