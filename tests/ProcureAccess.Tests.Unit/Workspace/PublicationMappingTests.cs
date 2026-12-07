// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Workspace.Assessments;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Modules.Workspace.Publication;
using Shouldly;
using Xunit;
using Fulfillment = ProcureAccess.Modules.Workspace.Domain.Fulfillment;
using PublishedFulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;
using PublishedTestKind = ProcureAccess.Modules.Directory.Contracts.TestKind;
using TestKind = ProcureAccess.Modules.Workspace.Domain.TestKind;

namespace ProcureAccess.Tests.Unit.Workspace;

/// <summary>
/// The redaction of Flow B as a pure rule (S8-10; ARCHITECTURE §4.4 steps 2 – 6):
/// <see cref="PublicationMapping"/> turns a candidate into the request the directory stores, and
/// the gateway's refusals into the outcomes of the endpoint. The same request through the real
/// endpoint and database: <c>CandidatePublicationTests</c>.
/// </summary>
public sealed class PublicationMappingTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 7, 9, 0, 0, TimeSpan.Zero);
    private static readonly Guid Profile = Guid.NewGuid();
    private static readonly Guid RequestId = Guid.NewGuid();

    [Theory(DisplayName = "INV:SIG-10 " + nameof(StatementOf_DefiniteTestStatus_IsGeprueftJaOrNein))]
    [Trait("Invariant", "SIG-10")]
    [InlineData(nameof(TestStatus.Tested), true)]
    [InlineData(nameof(TestStatus.NotTested), false)]
    public void StatementOf_DefiniteTestStatus_IsGeprueftJaOrNein(string status, bool wasTested)
    {
        var candidate = Candidate(Enum.Parse<TestStatus>(status));

        Statement(candidate, Scope(Requirement(1))).WasTested.ShouldBe(wasTested);
    }

    [Fact(DisplayName = "INV:SIG-10 " + nameof(StatementOf_TestStatusUnknown_Throws))]
    [Trait("Invariant", "SIG-10")]
    public void StatementOf_TestStatusUnknown_Throws()
    {
        // No request exists for „Nicht bekannt“: the service answers it before, and nothing can build one around it.
        Should.Throw<InvalidOperationException>(() => Statement(Candidate(TestStatus.Unknown), Scope(Requirement(1))));
    }

    [Fact(DisplayName = "INV:PUB-12 INV:CAT-15 " + nameof(StatementOf_ScopeAndRows_PublishesTheListsRequirementsWithTheirLevelsAndOnlyRowsInside))]
    [Trait("Invariant", "PUB-12")]
    [Trait("Invariant", "CAT-15")]
    public void StatementOf_ScopeAndRows_PublishesTheListsRequirementsWithTheirLevelsAndOnlyRowsInside()
    {
        var candidate = Candidate(TestStatus.NotTested);
        var requirements = Scope(Requirement(1, Rating.Fulfilled | Rating.Barrier), Requirement(2), Requirement(3));
        var scope = requirements with { Procedures = [Procedure(9, "softwareTest")] };
        CandidateAssessment[] rows =
        [
            Row(candidate, 2, Fulfillment.Blockade, "Hinweis"),
            // A note without a value is published as „Nicht eingeschätzt“ with its note.
            Row(candidate, 1, Fulfillment.Unknown, "Nur ein Hinweis"),
            // Outside the list: excluded since it was assessed (C51), and a procedure criterion (CAT-17).
            Row(candidate, 7, Fulfillment.Fulfilled, "Ausgeschlossen"),
            Row(candidate, 9, Fulfillment.Fulfilled, null),
        ];

        var statement = PublicationMapping.StatementOf(candidate, scope, rows, Profile, RequestId, new byte[32]);

        statement.Scope.ShouldNotBeNull().Select(c => c.CriterionRevisionId).ShouldBe([1, 2, 3]);
        statement.Scope[0].AllowedRatings.ShouldBe([PublishedFulfillment.Fulfilled, PublishedFulfillment.Barrier]);
        statement.Scope[1].AllowedRatings.Count.ShouldBe(6);
        statement.Assessments.ShouldBe(
        [
            new PublicationAssessment(1, PublishedFulfillment.Unknown, "Nur ein Hinweis"),
            new PublicationAssessment(2, PublishedFulfillment.Blockade, "Hinweis"),
        ]);
        // What the factory makes of it: accepted as it is.
        PublishedEntryFactory.Check(statement with { SoftwareProductId = Guid.NewGuid() }).ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:PUB-11 INV:PUB-09 " + nameof(StatementOf_ListContext_IsCopiedAndTheRequestIsAWorkspacePublicationOfTheCandidate))]
    [Trait("Invariant", "PUB-11")]
    [Trait("Invariant", "PUB-09")]
    public void StatementOf_ListContext_IsCopiedAndTheRequestIsAWorkspacePublicationOfTheCandidate()
    {
        var candidate = Candidate(TestStatus.NotTested);
        var withUseCase = Scope(Requirement(1)) with { AppTypeKeys = ["web", "mobileOpen"], UseCaseKey = "hr" };
        var withoutUseCase = withUseCase with { UseCaseKey = null };

        var statement = Statement(candidate, withUseCase);

        statement.ShouldSatisfyAllConditions(
            s => s.OriginKind.ShouldBe(OriginKind.WorkspacePublication),
            s => s.SourceCandidateProductId.ShouldBe(candidate.Id),
            s => s.ContributorProfileId.ShouldBe(Profile),
            s => s.ClientRequestId.ShouldBe(RequestId),
            s => s.CatalogReleaseVersion.ShouldBe("T.1"),
            s => s.AppTypeKeys.ShouldBe(["web", "mobileOpen"]),
            s => s.UseCaseTemplateKeys.ShouldBe(["hr"]),
            // Never part of a workspace publication (D16): the consent record and the report.
            s => s.Consent.ShouldBeNull(),
            s => s.ExperienceReport.ShouldBeNull());
        Statement(candidate, withoutUseCase).UseCaseTemplateKeys.ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:PRV-02 " + nameof(StatementOf_Evidences_CopiesThePublicFactsOnlyWhileTested))]
    [Trait("Invariant", "PRV-02")]
    public void StatementOf_Evidences_CopiesThePublicFactsOnlyWhileTested()
    {
        var candidate = Candidate(TestStatus.Tested);
        candidate.AddEvidence(
            new TestEvidenceFacts(TestKind.Procedure, "softwareTest", null, "Prüfstelle", new DateOnly(2026, 1, 15), "4.2", "https://bericht.example"), Now);
        candidate.AddEvidence(new TestEvidenceFacts(TestKind.Other, null, "Eigenes Verfahren", "Intern", new DateOnly(2026, 2, 1), null, null), Now.AddMinutes(1));

        var statement = Statement(candidate, Scope(Requirement(1)));

        statement.TestEvidences.ShouldBe(
        [
            new PublicationTestEvidence(
                PublishedTestKind.Procedure, "softwareTest", null, "Prüfstelle", new DateOnly(2026, 1, 15), "4.2", "https://bericht.example"),
            new PublicationTestEvidence(PublishedTestKind.Other, null, "Eigenes Verfahren", "Intern", new DateOnly(2026, 2, 1)),
        ]);
    }

    /// <summary>
    /// The Workspace lists the allowed levels through its own CAT-15 rule, the Directory through
    /// <see cref="ScopeRatings"/> (Flows D and E): for every set of ratings both say the same.
    /// </summary>
    [Fact(DisplayName = "INV:CAT-15 " + nameof(AllowedLevelsOf_EveryRatingSet_IsWhatTheDirectoryConverterSays))]
    [Trait("Invariant", "CAT-15")]
    public void AllowedLevelsOf_EveryRatingSet_IsWhatTheDirectoryConverterSays()
    {
        for (var flags = 0; flags <= (int)Rating.All; flags++)
        {
            var rating = (Rating)flags;
            PublicationMapping.AllowedLevelsOf(rating).ShouldBe(ScopeRatings.Of(rating), $"{rating}");
        }

        PublicationMapping.AllowedLevelsOf(Rating.All).Count.ShouldBe(6);
        PublicationMapping.AllowedLevelsOf(Rating.None).ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:PUB-06 " + nameof(RequestHashOf_SameAndOtherRequests_IsTheSameOnlyForTheSameRequest))]
    [Trait("Invariant", "PUB-06")]
    public void RequestHashOf_SameAndOtherRequests_IsTheSameOnlyForTheSameRequest()
    {
        var candidate = Guid.NewGuid();
        var product = Guid.NewGuid();
        var hash = PublicationMapping.RequestHashOf(candidate, Profile, product, createNew: false);

        hash.Length.ShouldBe(32);
        PublicationMapping.RequestHashOf(candidate, Profile, product, createNew: false).ShouldBe(hash);
        byte[][] others =
        [
            PublicationMapping.RequestHashOf(Guid.NewGuid(), Profile, product, createNew: false),
            PublicationMapping.RequestHashOf(candidate, Guid.NewGuid(), product, createNew: false),
            PublicationMapping.RequestHashOf(candidate, Profile, Guid.NewGuid(), createNew: false),
            PublicationMapping.RequestHashOf(candidate, Profile, null, createNew: false),
            PublicationMapping.RequestHashOf(candidate, Profile, null, createNew: true),
        ];
        others.ShouldAllBe(other => !other.SequenceEqual(hash));
        others.Select(Convert.ToHexString).Distinct().Count().ShouldBe(others.Length);
    }

    [Theory]
    [InlineData(nameof(PublicationRule.TestStatusRequired), nameof(CandidatePublicationOutcome.TestStatusUnknown))]
    [InlineData(nameof(PublicationRule.ScopeRequired), nameof(CandidatePublicationOutcome.NoCriteriaList))]
    [InlineData(nameof(PublicationRule.EntryBusy), nameof(CandidatePublicationOutcome.EntryBusy))]
    [InlineData(nameof(PublicationRule.EntryOfAnotherProfile), nameof(CandidatePublicationOutcome.ProfileMismatch))]
    [InlineData(nameof(PublicationRule.ProductUnknown), nameof(CandidatePublicationOutcome.ProductUnknown))]
    public void OutcomeOf_RuleTheEndpointAnswers_IsItsOutcome(string rule, string outcome)
    {
        PublicationMapping.OutcomeOf([new PublicationError(Enum.Parse<PublicationRule>(rule), "path")])
            .ShouldBe(Enum.Parse<CandidatePublicationOutcome>(outcome));
    }

    [Fact]
    public void OutcomeOf_RuleTheRequestShouldKeep_ThrowsInsteadOfBlamingTheClient()
    {
        // Every rule without an outcome of its own is one a request built from stored rows cannot break.
        string[] answered =
        [
            nameof(PublicationRule.TestStatusRequired), nameof(PublicationRule.ScopeRequired), nameof(PublicationRule.EntryBusy),
            nameof(PublicationRule.EntryOfAnotherProfile), nameof(PublicationRule.ProductUnknown),
        ];
        foreach (var rule in Enum.GetValues<PublicationRule>().Where(r => !answered.Contains(r.ToString())))
        {
            Should.Throw<InvalidOperationException>(() => PublicationMapping.OutcomeOf([new PublicationError(rule, "path")]), $"{rule}")
                  .Message.ShouldContain(rule.ToString());
        }
    }

    private static PublicationRequest Statement(CandidateProduct candidate, ProjectCriteriaScope scope) =>
        PublicationMapping.StatementOf(candidate, scope, [], Profile, RequestId, new byte[32]);

    private static CandidateProduct Candidate(TestStatus status)
    {
        var project = ProcurementProject.Create(Guid.NewGuid(), "Projekt", "user-1", Now);
        var candidate = CandidateProduct.Create(project, new CandidateFacts("Produkt", "Anbieter", null, "Zusammenfassung"), Now);
        candidate.ChangeTestStatus(status, removeEvidences: false, Now);
        return candidate;
    }

    private static CandidateAssessment Row(CandidateProduct candidate, int revision, Fulfillment value, string? note)
    {
        var row = CandidateAssessment.Of(candidate, revision);
        row.Change(value, note, Now);
        return row;
    }

    private static ProjectCriteriaScope Scope(params ResolvedCatalogCriterion[] requirements) =>
        new("T.1", requirements, [], RatingsFromSeveralProcedures: false) { AppTypeKeys = ["web"] };

    private static ResolvedCatalogCriterion Requirement(int revisionId, Rating allowed = Rating.All) => new(
        revisionId, $"99.{revisionId}", CriterionKind.Requirement, $"99.{revisionId}", $"Titel {revisionId}", null, null, null, null,
        new CatalogPriority(PriorityLevel.B, 1, "Begründung"), null, allowed, null);

    private static ResolvedCatalogCriterion Procedure(int revisionId, string testType) => new(
        revisionId, $"PROC-{testType}", CriterionKind.TestProcedure, null, $"Geprüft nach {testType}", null, null, null, null,
        new CatalogPriority(PriorityLevel.B, 1, "Begründung"), null, Rating.None, testType);
}
