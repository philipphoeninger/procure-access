// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Contribution;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The field checks of an experience report (SPEC R-CTR-02, R-CTR-03, §7.2, §8.23; S8-13), its
/// request hash (PUB-06), the setting of the consent text and what a refusal of the factory means
/// for the body. The path through the endpoint is in <c>ContributionEndpointTests</c>.
/// </summary>
public class ContributionBodyReaderTests
{
    private const string TextVersion = "2026-1";

    private static readonly ContributionSettings Settings = new(TextVersion);
    private static readonly Guid Profile = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid RequestId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Product = Guid.Parse("33333333-3333-3333-3333-333333333333");

    [Fact]
    public void Read_CompleteBody_TrimsTextsAndKeepsTheOrderOfTheAssessments()
    {
        var reading = ContributionBodyReader.Read(
            Body() with
            {
                Narrative = "  Das Formular lässt sich nur mit der Maus absenden.  ",
                AssistiveTechnologyContext = " Screenreader ",
                ProductVersionUsed = "   ",
                Context = new ContributionContextBody(["web", null, "web"]),
                Assessments =
                [
                    new ContributionAssessmentBody(7, "blockade", " Kein Fokus. "),
                    new ContributionAssessmentBody(3, "fulfilled", ""),
                ],
            },
            Settings);

        reading.Errors.ShouldBeEmpty();
        reading.ConsentGiven.ShouldBeTrue();
        var input = reading.Input.ShouldNotBeNull();
        input.ContributorProfileId.ShouldBe(Profile);
        input.ClientRequestId.ShouldBe(RequestId);
        input.Narrative.ShouldBe("Das Formular lässt sich nur mit der Maus absenden.");
        input.AssistiveTechnologyContext.ShouldBe("Screenreader");
        input.ProductVersionUsed.ShouldBeNull();
        input.AppTypeIds.ShouldBe(["web", null, "web"]);
        input.ConsentTextVersion.ShouldBe(TextVersion);
        input.Assessments.ShouldBe(
        [
            new PublicationAssessment(7, Fulfillment.Blockade, "Kein Fokus."),
            new PublicationAssessment(3, Fulfillment.Fulfilled, null),
        ]);
    }

    [Fact]
    public void Read_OnlyTheRequiredFields_IsAReportWithoutContextAndAssessments()
    {
        var input = ContributionBodyReader.Read(Body(), Settings).Input.ShouldNotBeNull();

        input.AssistiveTechnologyContext.ShouldBeNull();
        input.ProductVersionUsed.ShouldBeNull();
        input.AppTypeIds.ShouldBeEmpty();
        input.Assessments.ShouldBeEmpty();
    }

    [Fact]
    public void Read_FieldsAtTheirLimits_AreAccepted_OneMoreCharacterIsNot()
    {
        var atLimit = Body() with
        {
            Narrative = new string('n', 5000),
            AssistiveTechnologyContext = new string('a', 200),
            ProductVersionUsed = new string('v', 200),
            Assessments = [new ContributionAssessmentBody(1, "barrier", new string('x', 1000))],
        };
        var tooLong = atLimit with
        {
            Narrative = new string('n', 5001),
            AssistiveTechnologyContext = new string('a', 201),
            ProductVersionUsed = new string('v', 201),
            Assessments = [new ContributionAssessmentBody(1, "barrier", new string('x', 1001))],
        };

        ContributionBodyReader.Read(atLimit, Settings).Errors.ShouldBeEmpty();
        ContributionBodyReader.Read(tooLong, Settings).Errors.Keys.ShouldBe(
            ["narrative", "assistiveTechnologyContext", "productVersionUsed", "assessments[0].note"], ignoreOrder: true);
        ContributionBodyReader.Read(tooLong, Settings).Input.ShouldBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   \n ")]
    public void Read_NoNarrative_IsAFieldError(string? narrative)
    {
        var reading = ContributionBodyReader.Read(Body() with { Narrative = narrative }, Settings);

        reading.Errors.Keys.ShouldBe(["narrative"]);
        reading.Input.ShouldBeNull();
    }

    [Fact]
    public void Read_NoProfileAndNoRequestId_AreFieldErrors()
    {
        var missing = ContributionBodyReader.Read(Body() with { ContributorProfileId = null, ClientRequestId = null }, Settings);
        var empty = ContributionBodyReader.Read(Body() with { ContributorProfileId = Guid.Empty, ClientRequestId = Guid.Empty }, Settings);

        missing.Errors.Keys.ShouldBe(["contributorProfileId", "clientRequestId"], ignoreOrder: true);
        empty.Errors.Keys.ShouldBe(["contributorProfileId", "clientRequestId"], ignoreOrder: true);
    }

    /// <summary>
    /// PRV-09: without consent there is no input, whatever else the body holds. It is no entry of
    /// the errors: the endpoint answers it on its own (422) or adds it to the others.
    /// </summary>
    [Theory(DisplayName = "INV:PRV-09 " + nameof(Read_ConsentMissingOrNotGiven_IsNoInput))]
    [Trait("Invariant", "PRV-09")]
    [InlineData("missing")]
    [InlineData("null")]
    [InlineData("false")]
    public void Read_ConsentMissingOrNotGiven_IsNoInput(string consent)
    {
        var body = Body() with
        {
            Consent = consent switch
            {
                "missing" => null,
                "null" => new ContributionConsentBody(null, TextVersion),
                _ => new ContributionConsentBody(false, TextVersion),
            },
        };

        var reading = ContributionBodyReader.Read(body, Settings);

        reading.ConsentGiven.ShouldBeFalse();
        reading.Input.ShouldBeNull();
        reading.Errors.ShouldBeEmpty();
    }

    /// <summary>The consent is stored with the wording that is shown now, and with no other (owner decision S8-13 3 (a)).</summary>
    [Theory(DisplayName = "INV:PRV-09 " + nameof(Read_ConsentToAnotherTextVersion_IsAFieldError))]
    [Trait("Invariant", "PRV-09")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2025-1")]
    [InlineData("2026-1 ")]
    public void Read_ConsentToAnotherTextVersion_IsAFieldError(string? textVersion)
    {
        var reading = ContributionBodyReader.Read(Body() with { Consent = new ContributionConsentBody(true, textVersion) }, Settings);

        reading.ConsentGiven.ShouldBeTrue();
        reading.Errors.Keys.ShouldBe(["consent.textVersion"]);
        reading.Input.ShouldBeNull();
    }

    [Fact]
    public void Read_AssessmentWithoutCriterionOrLevel_IsAFieldErrorAtItsPosition()
    {
        var reading = ContributionBodyReader.Read(
            Body() with
            {
                Assessments =
                [
                    new ContributionAssessmentBody(1, "fulfilled", null),
                    null,
                    new ContributionAssessmentBody(null, "fulfilled", null),
                    new ContributionAssessmentBody(4, null, null),
                    new ContributionAssessmentBody(5, "Fulfilled", null),
                    new ContributionAssessmentBody(6, "notCovered", null),
                ],
            },
            Settings);

        reading.Errors.Keys.ShouldBe(
            ["assessments[1]", "assessments[2].criterionRevisionId", "assessments[3].value", "assessments[4].value", "assessments[5].value"],
            ignoreOrder: true);
    }

    /// <summary>A report lists what it assessed: „Nicht eingeschätzt“ is left out, never sent (C33).</summary>
    [Fact(DisplayName = "INV:CAT-15 " + nameof(Read_AssessmentUnknown_IsRefused_TheSixLevelsAreRead))]
    [Trait("Invariant", "CAT-15")]
    public void Read_AssessmentUnknown_IsRefused_TheSixLevelsAreRead()
    {
        var levels = ContributionBodyReader.LevelNames.ToList();
        var all = ContributionBodyReader.Read(
            Body() with { Assessments = [.. levels.Select((name, index) => new ContributionAssessmentBody(index + 1, name, null))] },
            Settings);
        var unknown = ContributionBodyReader.Read(
            Body() with { Assessments = [new ContributionAssessmentBody(1, "unknown", null)] }, Settings);

        levels.ShouldBe(["fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable"]);
        all.Input.ShouldNotBeNull().Assessments.Select(a => a.Fulfillment).ShouldBe(
        [
            Fulfillment.Fulfilled, Fulfillment.SlightRestriction, Fulfillment.Restriction,
            Fulfillment.Barrier, Fulfillment.Blockade, Fulfillment.NotApplicable,
        ]);
        unknown.Errors.Keys.ShouldBe(["assessments[0].value"]);
    }

    // ---- PUB-06: the request hash --------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-06 " + nameof(RequestHashOf_SameChoicesInAnotherOrder_IsTheSameRequest))]
    [Trait("Invariant", "PUB-06")]
    public void RequestHashOf_SameChoicesInAnotherOrder_IsTheSameRequest()
    {
        var first = Input() with
        {
            Assessments = [new PublicationAssessment(1, Fulfillment.Barrier, "a"), new PublicationAssessment(2, Fulfillment.Fulfilled)],
        };
        var second = first with { Assessments = [.. first.Assessments.Reverse()] };

        ContributionBodyReader.RequestHashOf(Product, first, ["web", "mobileOpen"])
            .ShouldBe(ContributionBodyReader.RequestHashOf(Product, second, ["mobileOpen", "web", "web"]));
        ContributionBodyReader.RequestHashOf(Product, first, ["web"]).Length.ShouldBe(32);
    }

    public static TheoryData<string> ChangedRequests =>
        ["product", "profile", "narrative", "assistiveTechnology", "productVersion", "consentText", "appTypes", "level", "note", "criterion", "moreAssessments"];

    [Theory(DisplayName = "INV:PUB-06 " + nameof(RequestHashOf_AnyPublishedFieldChanged_IsAnotherRequest))]
    [Trait("Invariant", "PUB-06")]
    [MemberData(nameof(ChangedRequests))]
    public void RequestHashOf_AnyPublishedFieldChanged_IsAnotherRequest(string change)
    {
        var input = Input() with { Assessments = [new PublicationAssessment(1, Fulfillment.Barrier, "a")] };
        var product = Product;
        IReadOnlyList<string> appTypes = ["web"];
        var changed = input;
        switch (change)
        {
            case "product": product = Guid.NewGuid(); break;
            case "profile": changed = input with { ContributorProfileId = Guid.NewGuid() }; break;
            case "narrative": changed = input with { Narrative = input.Narrative + "!" }; break;
            case "assistiveTechnology": changed = input with { AssistiveTechnologyContext = null }; break;
            case "productVersion": changed = input with { ProductVersionUsed = "2" }; break;
            case "consentText": changed = input with { ConsentTextVersion = "2027-1" }; break;
            case "appTypes": appTypes = ["web", "mobileOpen"]; break;
            case "level": changed = input with { Assessments = [new PublicationAssessment(1, Fulfillment.Blockade, "a")] }; break;
            case "note": changed = input with { Assessments = [new PublicationAssessment(1, Fulfillment.Barrier)] }; break;
            case "criterion": changed = input with { Assessments = [new PublicationAssessment(2, Fulfillment.Barrier, "a")] }; break;
            default: changed = input with { Assessments = [.. input.Assessments, new PublicationAssessment(2, Fulfillment.Fulfilled)] }; break;
        }

        ContributionBodyReader.RequestHashOf(product, changed, appTypes)
            .ShouldNotBe(ContributionBodyReader.RequestHashOf(Product, input, ["web"]));
    }

    [Fact]
    public void RequestHashOf_TextThatLooksLikeAFieldBoundary_IsNotAnotherFieldsContent()
    {
        // Each text is written with its length: moving characters between two fields is another request.
        var first = Input() with { Narrative = "a|1:b", AssistiveTechnologyContext = "c" };
        var second = Input() with { Narrative = "a", AssistiveTechnologyContext = "b|1:c" };

        ContributionBodyReader.RequestHashOf(Product, first, []).ShouldNotBe(ContributionBodyReader.RequestHashOf(Product, second, []));
    }

    // ---- The refusals of the factory ------------------------------------------------------------

    [Fact]
    public void FieldErrorsOf_AssessmentRules_AreFieldErrorsOfTheBody()
    {
        var errors = ContributionService.FieldErrorsOf(
        [
            new PublicationError(PublicationRule.AssessmentOutsideScope, "assessments[0].criterionRevisionId"),
            new PublicationError(PublicationRule.AssessmentDuplicate, "assessments[2].criterionRevisionId"),
            new PublicationError(PublicationRule.RatingNotAllowed, "assessments[3].fulfillment"),
        ]);

        errors.Keys.ShouldBe(
            ["assessments[0].criterionRevisionId", "assessments[2].criterionRevisionId", "assessments[3].value"], ignoreOrder: true);
    }

    /// <summary>
    /// A rule the request of this path should keep is a defect, never the client's mistake — also
    /// the ones a report must never break: a test status, a test evidence, a use case, no report.
    /// </summary>
    [Theory]
    [InlineData(PublicationRule.TestStatusNotAllowed)]
    [InlineData(PublicationRule.TestEvidenceNotAllowed)]
    [InlineData(PublicationRule.UseCaseNotAllowed)]
    [InlineData(PublicationRule.ExperienceReportRequired)]
    [InlineData(PublicationRule.AssessmentWithoutValue)]
    [InlineData(PublicationRule.ScopeRequired)]
    [InlineData(PublicationRule.EntryOfAnotherProfile)]
    public void FieldErrorsOf_AnyOtherRule_Throws(PublicationRule rule)
    {
        Should.Throw<InvalidOperationException>(() => ContributionService.FieldErrorsOf([new PublicationError(rule, "x")]))
            .Message.ShouldContain(rule.ToString());
    }

    // ---- The 🔧 setting --------------------------------------------------------------------------

    [Fact]
    public void Settings_ConfiguredVersion_IsRead()
    {
        ContributionSettings.From(Configuration("2026-1")).ConsentTextVersion.ShouldBe("2026-1");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(" 2026-1")]
    [InlineData("123456789012345678901234567890123")]
    public void Settings_MissingOrUnusableVersion_StopsTheStart(string? value)
    {
        Should.Throw<InvalidOperationException>(() => ContributionSettings.From(Configuration(value)))
            .Message.ShouldContain("Directory:Contribution:ConsentTextVersion");
    }

    [Fact]
    public void Settings_Default_IsTheVersionOfTheSeededReports()
    {
        // appsettings.json carries the 🔧 default; the seeded reports of the test directory name the same wording.
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        ContributionSettings.From(configuration).ConsentTextVersion
            .ShouldBe(ProcureAccess.Modules.Directory.Seeding.TestDirectoryData.ReportConsentTextVersion);
    }

    private static IConfiguration Configuration(string? version) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Directory:Contribution:ConsentTextVersion"] = version })
            .Build();

    private static ContributionBody Body() => new(
        Profile, RequestId, "Ein Bericht.", null, null, null, new ContributionConsentBody(true, TextVersion), null);

    private static ContributionInput Input() => new(
        Profile, RequestId, "Ein Bericht.", "Screenreader", "1", [], TextVersion, []);
}
