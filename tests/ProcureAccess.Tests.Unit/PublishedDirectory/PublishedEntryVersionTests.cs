// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The rules a version holds itself (ARCHITECTURE §5.5, C32, C43, C46, C64; S7-21), and what the
/// three builders build. The rules that need the entry's origin are the factory's (S7-22).
/// </summary>
public class PublishedEntryVersionTests
{
    private static readonly byte[] Hash = new byte[PublishedEntryVersion.RequestHashLength];

    [Fact]
    public void Builders_ThreeOriginKinds_BuildWhatTheirWritePathPublishes()
    {
        var workspace = APublishedEntry().Build();
        var vendor = AVendorPublication().Build();
        var report = AnExperienceReport().Build();

        workspace.ShouldSatisfyAllConditions(
            p => p.Entry.Channel.ShouldBe(Channel.Independent),
            p => p.Version.VersionNumber.ShouldBe(1),
            p => p.Version.WasTested.ShouldBe(true),
            p => p.Version.ContextSource.ShouldBe(ContextSource.ProjectSelection),
            p => p.Version.UseCases.Count.ShouldBe(1),
            p => p.Version.TestEvidences.Count.ShouldBe(1),
            p => p.Version.Assessments.Select(a => a.Fulfillment).ShouldBe([Fulfillment.Fulfilled, Fulfillment.Unknown]),
            p => p.Version.Consent.ShouldBeNull(),
            p => p.Version.ExperienceReport.ShouldBeNull());
        vendor.ShouldSatisfyAllConditions(
            p => p.Entry.Channel.ShouldBe(Channel.VendorOrAuditor),
            p => p.Version.WasTested.ShouldBe(true),
            p => p.Version.ContextSource.ShouldBe(ContextSource.VendorDeclared),
            p => p.Version.AppTypes.Count.ShouldBe(2),
            p => p.Version.Consent.ShouldNotBeNull(),
            p => p.Version.ExperienceReport.ShouldBeNull());
        report.ShouldSatisfyAllConditions(
            p => p.Entry.Channel.ShouldBe(Channel.Independent),
            p => p.Version.WasTested.ShouldBeNull(),
            p => p.Version.TestEvidences.ShouldBeEmpty(),
            p => p.Version.UseCases.ShouldBeEmpty(),
            p => p.Version.ContextSource.ShouldBe(ContextSource.ContributorDeclared),
            p => p.Version.ExperienceReport.ShouldNotBeNull(),
            p => p.Version.Consent.ShouldBeNull());
        APublishedEntry().NotTested().Build().Version.ShouldSatisfyAllConditions(
            v => v.WasTested.ShouldBe(false),
            v => v.TestEvidences.ShouldBeEmpty());
        AVendorPublication().WithoutAssessments().Build().Version.Assessments.ShouldBeEmpty();
    }

    [Fact]
    public void Create_InvalidNumberRequestIdHashOrRelease_Throws()
    {
        var entry = APublishedEntry().Build().Entry;
        var requestId = Guid.NewGuid();

        Should.Throw<ArgumentOutOfRangeException>(() => PublishedEntryVersion.Create(entry, 0, DefaultPublishedAt, "T.1", true, requestId, Hash));
        Should.Throw<ArgumentException>(() => PublishedEntryVersion.Create(entry, 1, DefaultPublishedAt, "T.1", true, Guid.Empty, Hash));
        Should.Throw<ArgumentException>(() => PublishedEntryVersion.Create(entry, 1, DefaultPublishedAt, "T.1", true, requestId, new byte[31]));
        Should.Throw<ArgumentException>(() => PublishedEntryVersion.Create(entry, 1, DefaultPublishedAt, " ", true, requestId, Hash));
        Should.Throw<ArgumentException>(() => PublishedEntryVersion.Create(
            entry, 1, DefaultPublishedAt, new string('1', PublishedEntryVersion.CatalogReleaseVersionMaxLength + 1), true, requestId, Hash));
    }

    [Fact]
    public void Create_RequestHash_IsCopied()
    {
        var hash = new byte[PublishedEntryVersion.RequestHashLength];
        var version = NewVersion(wasTested: true, hash);

        hash[0] = 1;

        version.RequestHash[0].ShouldBe((byte)0);
    }

    [Fact]
    public void StateContext_AppTypesAndUseCases_SetsTheSourceWithThem()
    {
        var version = NewVersion(wasTested: true);

        version.ContextSource.ShouldBeNull("a version without a context has no source (C32)");
        version.StateContext(ContextSource.VendorDeclared, ["web", "mobile"], ["hr"]);

        version.ContextSource.ShouldBe(ContextSource.VendorDeclared);
        version.AppTypes.Select(a => a.AppTypeKey).ShouldBe(["web", "mobile"]);
        version.UseCases.Select(u => u.UseCaseTemplateKey).ShouldBe(["hr"]);
        version.AppTypes.ShouldAllBe(a => a.PublishedEntryVersionId == version.Id);
    }

    [Fact]
    public void StateContext_EmptyDuplicateInvalidOrSecond_ThrowsAndLeavesTheVersionWithoutContext()
    {
        var version = NewVersion(wasTested: true);

        Should.Throw<ArgumentException>(() => version.StateContext(ContextSource.VendorDeclared, [], []));
        Should.Throw<ArgumentException>(() => version.StateContext(ContextSource.VendorDeclared, ["web", "web"], []));
        Should.Throw<ArgumentException>(() => version.StateContext(ContextSource.VendorDeclared, ["web"], ["hr", "hr"]));
        Should.Throw<ArgumentException>(() => version.StateContext(ContextSource.VendorDeclared, ["web"], [" "]));
        Should.Throw<ArgumentException>(() => version.StateContext(ContextSource.VendorDeclared, [new string('k', Text.ValueKeyMaxLength + 1)], []));
        Should.Throw<ArgumentOutOfRangeException>(() => version.StateContext((ContextSource)9, ["web"], []));
        version.ContextSource.ShouldBeNull();
        version.AppTypes.ShouldBeEmpty();
        version.UseCases.ShouldBeEmpty();

        version.StateContext(ContextSource.VendorDeclared, ["web"], []);
        Should.Throw<InvalidOperationException>(() => version.StateContext(ContextSource.VendorDeclared, ["mobile"], []));
    }

    [Fact]
    public void AddAssessment_OneRowPerCriterionWithValueAndNote()
    {
        var version = NewVersion(wasTested: true);

        version.AddAssessment(1, Fulfillment.Unknown);
        version.AddAssessment(2, Fulfillment.Blockade, new string('n', PublishedAssessment.EvidenceNoteMaxLength));

        version.Assessments.Count.ShouldBe(2);
        Should.Throw<ArgumentException>(() => version.AddAssessment(2, Fulfillment.Fulfilled));
        Should.Throw<ArgumentOutOfRangeException>(() => version.AddAssessment(0, Fulfillment.Fulfilled));
        Should.Throw<ArgumentOutOfRangeException>(() => version.AddAssessment(3, (Fulfillment)42));
        Should.Throw<ArgumentException>(() => version.AddAssessment(3, Fulfillment.Fulfilled, ""));
        Should.Throw<ArgumentException>(() =>
            version.AddAssessment(3, Fulfillment.Fulfilled, new string('n', PublishedAssessment.EvidenceNoteMaxLength + 1)));
        version.Assessments.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(null)]
    public void AddTestEvidence_VersionNotTestedOrWithoutTestStatus_Throws(bool? wasTested) =>
        Should.Throw<InvalidOperationException>(() =>
            NewVersion(wasTested).AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Own)));

    [Fact]
    public void AddTestEvidence_TestedVersion_HoldsSeveralKindsButOnePerProcedure()
    {
        var version = NewVersion(wasTested: true);

        version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Procedure, TestTypeKey: "bitv-software"));
        version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Procedure, TestTypeKey: "bitv-web"));
        version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Other, OtherTestTypeName: "Hausverfahren"));
        version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Other, OtherTestTypeName: "Hausverfahren"));
        version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Own));

        version.TestEvidences.Count.ShouldBe(5);
        Should.Throw<ArgumentException>(() =>
            version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Procedure, TestTypeKey: "bitv-web")));
    }

    [Fact]
    public void AddTestEvidence_NameThatDoesNotFitTheKindOrTextAboveItsLimit_Throws()
    {
        var version = NewVersion(wasTested: true);

        Should.Throw<ArgumentException>(() => version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Procedure)));
        Should.Throw<ArgumentException>(() => version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Other)));
        Should.Throw<ArgumentException>(() => version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Own, TestTypeKey: "bitv-web")));
        Should.Throw<ArgumentException>(() => version.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Own, OtherTestTypeName: "Name")));
        Should.Throw<ArgumentException>(() => version.AddTestEvidence(
            new PublishedTestEvidenceFacts(TestKind.Procedure, TestTypeKey: "bitv-web", OtherTestTypeName: "Name")));
        Should.Throw<ArgumentException>(() => version.AddTestEvidence(
            new PublishedTestEvidenceFacts(TestKind.Own, TestedByName: new string('t', PublishedTestEvidence.FactMaxLength + 1))));
        Should.Throw<ArgumentOutOfRangeException>(() => version.AddTestEvidence(new PublishedTestEvidenceFacts((TestKind)9)));
        version.TestEvidences.ShouldBeEmpty();
    }

    [Fact]
    public void AttachExperienceReport_OncePerVersionWithItsConsent()
    {
        var version = NewVersion(wasTested: null);

        Should.Throw<ArgumentException>(() => version.AttachExperienceReport(" ", null, null, DefaultPublishedAt, "2026-1"));
        Should.Throw<ArgumentException>(() => version.AttachExperienceReport("Bericht", null, null, DefaultPublishedAt, ""));
        Should.Throw<ArgumentException>(() => version.AttachExperienceReport(
            new string('b', ExperienceReport.NarrativeMaxLength + 1), null, null, DefaultPublishedAt, "2026-1"));
        var report = version.AttachExperienceReport(
            new string('b', ExperienceReport.NarrativeMaxLength), "Screenreader", null, DefaultPublishedAt, "2026-1");

        report.PublishedEntryVersionId.ShouldBe(version.Id);
        report.ConsentedAt.ShouldBe(DefaultPublishedAt);
        Should.Throw<InvalidOperationException>(() => version.AttachExperienceReport("Bericht", null, null, DefaultPublishedAt, "2026-1"));
    }

    [Fact]
    public void Purge_ReportAndNote_EmptyTheContentAndKeepConsentAndValue()
    {
        var published = AnExperienceReport().Build();
        var report = published.Version.ExperienceReport!;
        var assessment = published.Version.Assessments.Single();

        report.Purge();
        assessment.PurgeNote();

        report.ShouldSatisfyAllConditions(
            r => r.NarrativeDe.ShouldBeNull(),
            r => r.AssistiveTechnologyContext.ShouldBeNull(),
            r => r.ProductVersionUsed.ShouldBeNull(),
            r => r.ConsentedAt.ShouldBe(DefaultPublishedAt),
            r => r.ConsentTextVersion.ShouldBe("2026-1"));
        assessment.EvidenceNote.ShouldBeNull();
        assessment.Fulfillment.ShouldBe(Fulfillment.Barrier);
    }

    [Fact]
    public void AttachConsent_OncePerVersionWithWhoAgreed()
    {
        var version = NewVersion(wasTested: true);

        Should.Throw<ArgumentException>(() => version.AttachConsent(" ", "Beispiel GmbH", DefaultPublishedAt, null));
        Should.Throw<ArgumentException>(() => version.AttachConsent("Erika Beispiel", "", DefaultPublishedAt, null));
        Should.Throw<ArgumentException>(() => version.AttachConsent(
            "Erika Beispiel", "Beispiel GmbH", DefaultPublishedAt, new string('w', PublicationConsent.FieldMaxLength + 1)));
        var consent = version.AttachConsent("Erika Beispiel", "Beispiel GmbH", DefaultPublishedAt, null);

        consent.PublishedEntryVersionId.ShouldBe(version.Id);
        Should.Throw<InvalidOperationException>(() => version.AttachConsent("Erika Beispiel", "Beispiel GmbH", DefaultPublishedAt, null));
    }

    private static PublishedEntryVersion NewVersion(bool? wasTested, byte[]? hash = null) =>
        PublishedEntryVersion.Create(
            APublishedEntry().Build().Entry, 1, DefaultPublishedAt, "T.1", wasTested, Guid.NewGuid(), hash ?? Hash);
}
