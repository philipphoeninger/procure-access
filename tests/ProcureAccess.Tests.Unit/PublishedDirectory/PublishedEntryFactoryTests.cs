// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The rules of <see cref="PublishedEntryFactory"/> without the database (ARCHITECTURE §4.3 –
/// §4.6, §5.5; S7-22): what <see cref="PublishedEntryFactory.Check"/> refuses and what
/// <see cref="PublishedEntryFactory.Build"/> builds, for all three origin kinds at once (PUB-02).
/// Storing, replays and the sentinels are in the integration tests.
/// </summary>
public class PublishedEntryFactoryTests
{
    private static readonly SoftwareProduct Product = ASoftwareProduct();
    private static readonly DateTimeOffset Now = DefaultPublishedAt.AddDays(3);

    public static TheoryData<OriginKind> AllOrigins => [.. PublicationRequests.OriginKinds];

    public static TheoryData<OriginKind> TestResultOrigins => [OriginKind.WorkspacePublication, OriginKind.VendorPublication];

    [Theory(DisplayName = "INV:PUB-02 " + nameof(Build_ValidRequestOfEveryOrigin_HasChannelProfileReleaseAndCurrentVersion))]
    [Trait("Invariant", "PUB-02")]
    [MemberData(nameof(AllOrigins))]
    public void Build_ValidRequestOfEveryOrigin_HasChannelProfileReleaseAndCurrentVersion(OriginKind origin)
    {
        var request = PublicationRequests.Of(origin, Product.Id);
        PublishedEntryFactory.Check(request).ShouldBeEmpty();

        var (entry, version) = PublishedEntryFactory.Build(Product, null, 1, request, Now);

        entry.ShouldSatisfyAllConditions(
            e => e.SoftwareProductId.ShouldBe(Product.Id),
            e => e.OriginKind.ShouldBe(origin),
            e => e.Channel.ShouldBe(origin == OriginKind.VendorPublication ? Channel.VendorOrAuditor : Channel.Independent),
            e => e.ContributorProfileId.ShouldBe(request.ContributorProfileId),
            e => e.State.ShouldBe(EntryState.Published),
            e => e.FirstPublishedAt.ShouldBe(Now),
            e => e.SourceCandidateProductId.ShouldBe(request.SourceCandidateProductId),
            e => e.CurrentVersionId.ShouldBe(version.Id));
        version.ShouldSatisfyAllConditions(
            v => v.PublishedEntryId.ShouldBe(entry.Id),
            v => v.VersionNumber.ShouldBe(1),
            v => v.PublishedAt.ShouldBe(Now),
            v => v.CatalogReleaseVersion.ShouldBe("T.1"),
            v => v.ClientRequestId.ShouldBe(request.ClientRequestId),
            v => v.RequestHash.ShouldBe(request.RequestHash.ToArray()),
            v => (v.Consent is not null).ShouldBe(origin == OriginKind.VendorPublication),
            v => (v.ExperienceReport is not null).ShouldBe(origin == OriginKind.DirectContribution));
    }

    [Theory(DisplayName = "INV:PUB-02 " + nameof(Check_SharedFieldMissing_IsRefusedForEveryOrigin))]
    [Trait("Invariant", "PUB-02")]
    [MemberData(nameof(AllOrigins))]
    public void Check_SharedFieldMissing_IsRefusedForEveryOrigin(OriginKind origin)
    {
        var request = PublicationRequests.Of(origin, Product.Id);

        RulesOf(request with { ContributorProfileId = Guid.Empty }).ShouldBe([PublicationRule.ContributorProfileMissing]);
        RulesOf(request with { CatalogReleaseVersion = " " }).ShouldBe([PublicationRule.CatalogReleaseMissing]);
        RulesOf(request with { ClientRequestId = Guid.Empty }).ShouldBe([PublicationRule.ClientRequestIdMissing]);
        RulesOf(request with { OriginKind = (OriginKind)9 }).ShouldBe([PublicationRule.OriginKindUnknown]);
    }

    [Theory(DisplayName = "INV:SIG-03 INV:PUB-02 " + nameof(Check_TestResultRequestWithoutDefiniteTestStatus_IsRefused))]
    [Trait("Invariant", "SIG-03")]
    [Trait("Invariant", "PUB-02")]
    [MemberData(nameof(TestResultOrigins))]
    public void Check_TestResultRequestWithoutDefiniteTestStatus_IsRefused(OriginKind origin)
    {
        var request = PublicationRequests.Of(origin, Product.Id) with { WasTested = null, TestEvidences = [] };

        PublishedEntryFactory.Check(request).ShouldBe([new PublicationError(PublicationRule.TestStatusRequired, "wasTested")]);
        Should.Throw<InvalidOperationException>(() => PublishedEntryFactory.Build(Product, null, 1, request, Now));
    }

    [Theory(DisplayName = "INV:SIG-03 " + nameof(Build_TestResultRequest_StoresJaOrNeinAsStated))]
    [Trait("Invariant", "SIG-03")]
    [InlineData(OriginKind.WorkspacePublication, true)]
    [InlineData(OriginKind.WorkspacePublication, false)]
    [InlineData(OriginKind.VendorPublication, true)]
    [InlineData(OriginKind.VendorPublication, false)]
    public void Build_TestResultRequest_StoresJaOrNeinAsStated(OriginKind origin, bool wasTested)
    {
        var request = PublicationRequests.Of(origin, Product.Id);
        request = wasTested ? request : request with { WasTested = false, TestEvidences = [] };

        var (_, version) = PublishedEntryFactory.Build(Product, null, 1, request, Now);

        version.WasTested.ShouldBe(wasTested);
        version.TestEvidences.Count.ShouldBe(wasTested ? 1 : 0);
    }

    [Fact(DisplayName = "INV:SIG-12 INV:PUB-02 " + nameof(ExperienceReport_TestStatusOrEvidence_IsRefusedAndNeverBuilt))]
    [Trait("Invariant", "SIG-12")]
    [Trait("Invariant", "PUB-02")]
    public void ExperienceReport_TestStatusOrEvidence_IsRefusedAndNeverBuilt()
    {
        var request = PublicationRequests.ExperienceReport(Product.Id);

        var (_, version) = PublishedEntryFactory.Build(Product, null, 1, request, Now);
        version.WasTested.ShouldBeNull();
        version.TestEvidences.ShouldBeEmpty();

        RulesOf(request with { WasTested = false }).ShouldBe([PublicationRule.TestStatusNotAllowed]);
        RulesOf(request with { TestEvidences = [PublicationRequests.ProcedureEvidence] }).ShouldBe([PublicationRule.TestEvidenceNotAllowed]);
        RulesOf(request with { WasTested = true, TestEvidences = [PublicationRequests.ProcedureEvidence] })
            .ShouldBe([PublicationRule.TestStatusNotAllowed]);
    }

    [Fact(DisplayName = "INV:PUB-02 " + nameof(Check_TestEvidences_FollowTheTestStatusAndTheOrigin))]
    [Trait("Invariant", "PUB-02")]
    public void Check_TestEvidences_FollowTheTestStatusAndTheOrigin()
    {
        var vendor = PublicationRequests.VendorPublication(Product.Id);
        var workspace = PublicationRequests.WorkspacePublication(Product.Id);

        // Flow E with „Ja“ names at least one test; Flow B may be tested without a stored evidence.
        RulesOf(vendor with { TestEvidences = [] }).ShouldBe([PublicationRule.TestEvidenceRequired]);
        RulesOf(workspace with { TestEvidences = [] }).ShouldBeEmpty();
        foreach (var request in new[] { vendor, workspace })
        {
            RulesOf(request with { WasTested = false }).ShouldBe([PublicationRule.TestEvidenceNotAllowed]);
            PublishedEntryFactory.Check(request with { TestEvidences = [PublicationRequests.ProcedureEvidence, PublicationRequests.ProcedureEvidence] })
                .ShouldBe([new PublicationError(PublicationRule.TestEvidenceDuplicate, "testEvidences[1].testTypeKey")]);
            // „Andere“ and „Eigene Prüfung“ name no catalog procedure and may repeat.
            RulesOf(request with { TestEvidences = [new(TestKind.Own), new(TestKind.Own), new(TestKind.Other, OtherTestTypeName: "Hausverfahren")] })
                .ShouldBeEmpty();
        }
    }

    [Theory(DisplayName = "INV:PUB-02 " + nameof(Check_ConsentRecords_AreRequiredExactlyForTheirOrigin))]
    [Trait("Invariant", "PUB-02")]
    [MemberData(nameof(AllOrigins))]
    public void Check_ConsentRecords_AreRequiredExactlyForTheirOrigin(OriginKind origin)
    {
        var request = PublicationRequests.Of(origin, Product.Id);
        var consent = PublicationRequests.VendorPublication(Product.Id).Consent;
        var report = PublicationRequests.ExperienceReport(Product.Id).ExperienceReport;

        RulesOf(request with { Consent = null })
            .ShouldBe(origin == OriginKind.VendorPublication ? [PublicationRule.ConsentRequired] : []);
        RulesOf(request with { Consent = consent })
            .ShouldBe(origin == OriginKind.VendorPublication ? [] : [PublicationRule.ConsentNotAllowed]);
        RulesOf(request with { ExperienceReport = null })
            .ShouldBe(origin == OriginKind.DirectContribution ? [PublicationRule.ExperienceReportRequired] : []);
        RulesOf(request with { ExperienceReport = report })
            .ShouldBe(origin == OriginKind.DirectContribution ? [] : [PublicationRule.ExperienceReportNotAllowed]);
    }

    [Fact]
    public void Build_ConsentRecords_AreCopiedAndTheReportsConsentIsNow()
    {
        var vendor = PublicationRequests.VendorPublication(Product.Id);
        var report = PublicationRequests.ExperienceReport(Product.Id);

        var consent = PublishedEntryFactory.Build(Product, null, 1, vendor, Now).Version.Consent!;
        var stored = PublishedEntryFactory.Build(Product, null, 1, report, Now).Version.ExperienceReport!;

        consent.ShouldSatisfyAllConditions(
            c => c.ConsentGivenBy.ShouldBe(vendor.Consent!.ConsentGivenBy),
            c => c.OnBehalfOf.ShouldBe(vendor.Consent!.OnBehalfOf),
            c => c.ConsentedAt.ShouldBe(vendor.Consent!.ConsentedAt),
            c => c.EvidenceNote.ShouldBe(vendor.Consent!.EvidenceNote));
        stored.ShouldSatisfyAllConditions(
            r => r.NarrativeDe.ShouldBe(report.ExperienceReport!.NarrativeDe),
            r => r.AssistiveTechnologyContext.ShouldBe(report.ExperienceReport!.AssistiveTechnologyContext),
            r => r.ProductVersionUsed.ShouldBe(report.ExperienceReport!.ProductVersionUsed),
            r => r.ConsentTextVersion.ShouldBe(report.ExperienceReport!.ConsentTextVersion),
            r => r.ConsentedAt.ShouldBe(Now));
    }

    [Fact(DisplayName = "INV:PUB-11 " + nameof(Check_Context_FollowsTheOrigin))]
    [Trait("Invariant", "PUB-11")]
    public void Check_Context_FollowsTheOrigin()
    {
        var workspace = PublicationRequests.WorkspacePublication(Product.Id);
        var vendor = PublicationRequests.VendorPublication(Product.Id);
        var report = PublicationRequests.ExperienceReport(Product.Id);

        RulesOf(workspace with { UseCaseTemplateKeys = ["hr", "finance"] }).ShouldBe([PublicationRule.TooManyUseCases]);
        RulesOf(workspace with { UseCaseTemplateKeys = [] }).ShouldBeEmpty();
        RulesOf(vendor with { AppTypeKeys = [] }).ShouldBe([PublicationRule.AppTypeRequired]);
        RulesOf(vendor with { UseCaseTemplateKeys = [] }).ShouldBeEmpty();
        RulesOf(report with { UseCaseTemplateKeys = ["hr"] }).ShouldBe([PublicationRule.UseCaseNotAllowed]);
        RulesOf(report with { AppTypeKeys = [] }).ShouldBeEmpty();
        PublishedEntryFactory.Check(vendor with { AppTypeKeys = ["web", "web"], UseCaseTemplateKeys = ["hr", "finance", "hr"] }).ShouldBe(
        [
            new PublicationError(PublicationRule.ContextKeyDuplicate, "appTypeKeys[1]"),
            new PublicationError(PublicationRule.ContextKeyDuplicate, "useCaseTemplateKeys[2]"),
        ]);
    }

    [Theory(DisplayName = "INV:PUB-11 " + nameof(Build_Context_IsStatedByTheOriginAndOnlyWhenThereIsOne))]
    [Trait("Invariant", "PUB-11")]
    [InlineData(OriginKind.WorkspacePublication, ContextSource.ProjectSelection)]
    [InlineData(OriginKind.VendorPublication, ContextSource.VendorDeclared)]
    [InlineData(OriginKind.DirectContribution, ContextSource.ContributorDeclared)]
    internal void Build_Context_IsStatedByTheOriginAndOnlyWhenThereIsOne(OriginKind origin, ContextSource source)
    {
        var request = PublicationRequests.Of(origin, Product.Id);

        var (_, version) = PublishedEntryFactory.Build(Product, null, 1, request, Now);

        version.ContextSource.ShouldBe(source);
        version.AppTypes.Select(a => a.AppTypeKey).ShouldBe(request.AppTypeKeys);
        version.UseCases.Select(u => u.UseCaseTemplateKey).ShouldBe(request.UseCaseTemplateKeys);
        if (origin == OriginKind.DirectContribution)
        {
            var without = PublishedEntryFactory.Build(Product, null, 1, request with { AppTypeKeys = [] }, Now).Version;
            without.ContextSource.ShouldBeNull();
            without.AppTypes.ShouldBeEmpty();
        }
    }

    [Theory(DisplayName = "INV:PUB-12 " + nameof(Build_TestResultRequest_StoresOneRowPerCriterionInScopeUnknownWhereNotAssessed))]
    [Trait("Invariant", "PUB-12")]
    [MemberData(nameof(TestResultOrigins))]
    public void Build_TestResultRequest_StoresOneRowPerCriterionInScopeUnknownWhereNotAssessed(OriginKind origin)
    {
        var request = PublicationRequests.Of(origin, Product.Id) with
        {
            Assessments = [new PublicationAssessment(PublicationRequests.SecondCriterion, Fulfillment.Restriction, "Notiz")],
        };

        var rows = PublishedEntryFactory.Build(Product, null, 1, request, Now).Version.Assessments;

        rows.Select(a => (a.CriterionRevisionId, a.Fulfillment, a.EvidenceNote)).ShouldBe(
        [
            (PublicationRequests.FirstCriterion, Fulfillment.Unknown, null),
            (PublicationRequests.SecondCriterion, Fulfillment.Restriction, "Notiz"),
            (PublicationRequests.ThirdCriterion, Fulfillment.Unknown, null),
        ]);

        // A scope without any stated value is still stored in full.
        PublishedEntryFactory.Build(Product, null, 1, (request with { Assessments = [] }).AsNewRequest(), Now).Version.Assessments
            .ShouldAllBe(a => a.Fulfillment == Fulfillment.Unknown);
    }

    [Fact(DisplayName = "INV:PUB-12 INV:PUB-14 " + nameof(Scope_ByOrigin_IsRequiredForAWorkspacePublicationAndForAssessments))]
    [Trait("Invariant", "PUB-12")]
    [Trait("Invariant", "PUB-14")]
    public void Scope_ByOrigin_IsRequiredForAWorkspacePublicationAndForAssessments()
    {
        var workspace = PublicationRequests.WorkspacePublication(Product.Id);
        var vendor = PublicationRequests.VendorPublication(Product.Id);
        var report = PublicationRequests.ExperienceReport(Product.Id);

        // Flow B always has a scope (C54), also without a single value.
        RulesOf(workspace with { Scope = null, Assessments = [] }).ShouldBe([PublicationRule.ScopeRequired]);
        foreach (var request in new[] { vendor, report })
        {
            RulesOf(request with { Scope = null }).ShouldBe([PublicationRule.ScopeRequired]);
            // Without assessments and without a scope: no rows at all (C54).
            var bare = request with { Scope = null, Assessments = [] };
            RulesOf(bare).ShouldBeEmpty();
            PublishedEntryFactory.Build(Product, null, 1, bare, Now).Version.Assessments.ShouldBeEmpty();
        }

        // A report stores what was assessed, not its scope.
        PublishedEntryFactory.Build(Product, null, 1, report, Now).Version.Assessments
            .Select(a => a.CriterionRevisionId).ShouldBe([PublicationRequests.FirstCriterion]);
        RulesOf(report with { Assessments = [new(PublicationRequests.FirstCriterion, Fulfillment.Unknown, "nur eine Notiz")] })
            .ShouldBe([PublicationRule.AssessmentWithoutValue]);
    }

    [Theory(DisplayName = "INV:PUB-12 " + nameof(Check_AssessmentOutsideTheScopeOrTwice_IsRefusedForEveryOrigin))]
    [Trait("Invariant", "PUB-12")]
    [MemberData(nameof(AllOrigins))]
    public void Check_AssessmentOutsideTheScopeOrTwice_IsRefusedForEveryOrigin(OriginKind origin)
    {
        var request = PublicationRequests.Of(origin, Product.Id);
        PublicationAssessment first = new(PublicationRequests.FirstCriterion, Fulfillment.Fulfilled);

        PublishedEntryFactory.Check(request with { Assessments = [first, new(99, Fulfillment.Fulfilled)] })
            .ShouldBe([new PublicationError(PublicationRule.AssessmentOutsideScope, "assessments[1].criterionRevisionId")]);
        PublishedEntryFactory.Check(request with { Assessments = [first, first] })
            .ShouldBe([new PublicationError(PublicationRule.AssessmentDuplicate, "assessments[1].criterionRevisionId")]);
        PublishedEntryFactory.Check(request with { Scope = [.. PublicationRequests.DefaultScope, new(PublicationRequests.FirstCriterion, [])] })
            .ShouldBe([new PublicationError(PublicationRule.ScopeCriterionDuplicate, "scope[3]")]);
    }

    /// <summary>
    /// CAT-15, published part: the value against the union the write path resolved for the stated
    /// app types — the same table for all three paths, because the factory has one rule. The
    /// „Website + Mobile Anwendung“ row is a union of two procedures with differing levels.
    /// </summary>
    [Theory(DisplayName = "INV:CAT-15 " + nameof(Check_ValueAgainstAllowedRatings_FollowsTheTableForEveryOrigin))]
    [Trait("Invariant", "CAT-15")]
    [InlineData(Rating.All, Fulfillment.Blockade, true)]
    [InlineData(Rating.All, Fulfillment.NotApplicable, true)]
    [InlineData(Rating.Fulfilled | Rating.Blockade, Fulfillment.Fulfilled, true)]
    [InlineData(Rating.Fulfilled | Rating.Blockade, Fulfillment.Restriction, false)]
    [InlineData(Rating.Fulfilled | Rating.Blockade | Rating.SlightRestriction | Rating.NotApplicable, Fulfillment.SlightRestriction, true)]
    [InlineData(Rating.Fulfilled | Rating.Blockade | Rating.SlightRestriction | Rating.NotApplicable, Fulfillment.Barrier, false)]
    [InlineData(Rating.Fulfilled, Fulfillment.NotApplicable, false)]
    [InlineData(Rating.None, Fulfillment.Fulfilled, false)]
    [InlineData(Rating.None, Fulfillment.Unknown, true)]
    [InlineData(Rating.Fulfilled, Fulfillment.Unknown, true)]
    [InlineData(Rating.All, (Fulfillment)42, false)]
    public void Check_ValueAgainstAllowedRatings_FollowsTheTableForEveryOrigin(Rating allowed, Fulfillment value, bool accepted)
    {
        PublishedEntryFactory.IsAllowed(value, PublicationRequests.Allowing(allowed)).ShouldBe(accepted);
        foreach (var origin in PublicationRequests.OriginKinds)
        {
            // „Nicht eingeschätzt“ is no assessed criterion of a report; that rule has its own test.
            if (origin == OriginKind.DirectContribution && value == Fulfillment.Unknown)
            {
                continue;
            }

            var request = PublicationRequests.Of(origin, Product.Id) with
            {
                Scope =
                [
                    new(PublicationRequests.FirstCriterion, PublicationRequests.Allowing(Rating.All)),
                    new(PublicationRequests.SecondCriterion, PublicationRequests.Allowing(allowed)),
                ],
                Assessments = [new(PublicationRequests.FirstCriterion, Fulfillment.Fulfilled), new(PublicationRequests.SecondCriterion, value)],
            };

            PublishedEntryFactory.Check(request).ShouldBe(
                accepted ? [] : [new PublicationError(PublicationRule.RatingNotAllowed, "assessments[1].fulfillment")],
                $"{origin}: {value} against {allowed}");
        }
    }

    [Theory]
    [InlineData(OriginKind.DirectContribution)]
    [InlineData(OriginKind.VendorPublication)]
    public void Check_SourceCandidate_OnlyForAWorkspacePublication(OriginKind origin) =>
        RulesOf(PublicationRequests.Of(origin, Product.Id) with { SourceCandidateProductId = Guid.NewGuid() })
            .ShouldBe([PublicationRule.SourceCandidateNotAllowed]);

    [Theory]
    [MemberData(nameof(AllOrigins))]
    public void Build_Republication_IsTheNextVersionOfTheSameEntry(OriginKind origin)
    {
        var first = PublicationRequests.Of(origin, Product.Id);
        var (entry, firstVersion) = PublishedEntryFactory.Build(Product, null, 1, first, Now);
        var again = (first with { RepublishedEntryId = entry.Id, AppTypeKeys = ["web"] }).AsNewRequest();

        var (same, second) = PublishedEntryFactory.Build(Product, entry, 2, again, Now.AddDays(1));

        same.ShouldBeSameAs(entry);
        entry.CurrentVersionId.ShouldBe(second.Id);
        entry.FirstPublishedAt.ShouldBe(Now);
        second.ShouldSatisfyAllConditions(
            v => v.Id.ShouldNotBe(firstVersion.Id),
            v => v.PublishedEntryId.ShouldBe(entry.Id),
            v => v.VersionNumber.ShouldBe(2),
            v => v.PublishedAt.ShouldBe(Now.AddDays(1)),
            // Flow E: the consent is the new request's, on the new version (PUB-05).
            v => (v.Consent is not null).ShouldBe(origin == OriginKind.VendorPublication));
    }

    [Fact]
    public void CheckRepublication_AnotherProfileOriginProductOrAWithdrawnEntry_IsRefused()
    {
        var first = PublicationRequests.WorkspacePublication(Product.Id);
        var (entry, _) = PublishedEntryFactory.Build(Product, null, 1, first, Now);
        var again = (first with { RepublishedEntryId = entry.Id }).AsNewRequest();
        SoftwareProduct other = ASoftwareProduct().Named("Anderes Produkt");

        static PublicationRule[] Rules(PublishedEntry? e, PublicationRequest r) =>
            [.. PublishedEntryFactory.CheckRepublication(e, r).Select(b => b.Rule)];

        Rules(entry, again).ShouldBeEmpty();
        Rules(null, again).ShouldBe([PublicationRule.EntryUnknown]);
        Rules(entry, again with { ContributorProfileId = Guid.NewGuid() }).ShouldBe([PublicationRule.EntryOfAnotherProfile]);
        Rules(entry, again with { SoftwareProductId = other.Id }).ShouldBe([PublicationRule.EntryOfAnotherProduct]);
        Rules(entry, again with { SourceCandidateProductId = Guid.NewGuid() }).ShouldBe([PublicationRule.EntryOfAnotherProduct]);
        Rules(entry, PublicationRequests.VendorPublication(Product.Id, first.ContributorProfileId) with { RepublishedEntryId = entry.Id })
            .ShouldContain(PublicationRule.EntryOfAnotherOrigin);
        Should.Throw<InvalidOperationException>(() =>
            PublishedEntryFactory.Build(Product, entry, 2, again with { ContributorProfileId = Guid.NewGuid() }, Now));

        // No transition exists yet (the withdrawal comes with the write paths): the state is set around the entity.
        typeof(PublishedEntry).GetProperty(nameof(PublishedEntry.State))!.SetValue(entry, EntryState.Withdrawn);
        Rules(entry, again).ShouldBe([PublicationRule.EntryWithdrawn]);
    }

    [Fact]
    public void Build_RequestForAnotherProductThanTheOneGiven_Throws() =>
        Should.Throw<InvalidOperationException>(() =>
            PublishedEntryFactory.Build(Product, null, 1, PublicationRequests.WorkspacePublication(Guid.NewGuid()), Now));

    private static PublicationRule[] RulesOf(PublicationRequest request) =>
        [.. PublishedEntryFactory.Check(request).Select(b => b.Rule)];
}
