// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.VendorPublications;
using ProcureAccess.Modules.Platform.Contracts.Time;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The field checks of a vendor publication (SPEC R-VEN-02 – R-VEN-05, §7.2, §8.26; S8-17), its
/// request hash (PUB-06) and what a refusal of the factory means for the body. The path through
/// the endpoints is in <c>VendorPublicationTests</c>.
/// </summary>
public class VendorPublicationBodyReaderTests
{
    private static readonly Guid Profile = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid RequestId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Product = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid Entry = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private static readonly DateOnly Today = new(2026, 12, 9);
    private static readonly AppTimeZone Berlin = new(TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin"));

    /// <summary>The limit on the evidences of a body in these tests; the default is 20 🔧.</summary>
    private const int MaxEvidences = 4;

    [Fact]
    public void Read_CompleteBody_TrimsTextsAndKeepsWhatWasSent()
    {
        var reading = Read(Body() with
        {
            ProductIdentity = new VendorProductIdentityBody(null, "  Fiktiva Zeit ", " Fiktiva GmbH ", "  "),
            Context = new VendorContextBody(["web", null, "web"], ["hr", "", "hr"]),
            WasTested = true,
            TestEvidences =
            [
                new VendorTestEvidenceBody("procedure", " bikWeb ", null, " Prüfstelle Nord ", Today, " 4.2 ", " https://fiktiva.example/bericht "),
                new VendorTestEvidenceBody("other", null, " Hausprüfung ", "Eigene Prüfung", Today.AddDays(-1), "", null),
                new VendorTestEvidenceBody("own", "", "  ", "Eigene Prüfung", Today.AddDays(-2), null, null),
            ],
            Scope = new VendorScopeBody(["base", "audio"]),
            Assessments = [new VendorAssessmentBody(7, "blockade", " Kein Fokus. "), new VendorAssessmentBody(3, "fulfilled", "")],
        });

        reading.Errors.ShouldBeEmpty();
        reading.ProductPartsMissing.ShouldBeFalse();
        var input = reading.Input.ShouldNotBeNull();
        input.ContributorProfileId.ShouldBe(Profile);
        input.ClientRequestId.ShouldBe(RequestId);
        input.SoftwareProductId.ShouldBeNull();
        input.NewProduct.ShouldBe(new NewProductIdentity("Fiktiva Zeit", "Fiktiva GmbH", null));
        input.AppTypeIds.ShouldBe(["web", null, "web"]);
        input.UseCaseTemplateIds.ShouldBe(["hr", "", "hr"]);
        input.WasTested.ShouldBeTrue();
        input.TestEvidences.ShouldBe(
        [
            new PublicationTestEvidence(TestKind.Procedure, "bikWeb", null, "Prüfstelle Nord", Today, "4.2", "https://fiktiva.example/bericht"),
            new PublicationTestEvidence(TestKind.Other, null, "Hausprüfung", "Eigene Prüfung", Today.AddDays(-1)),
            new PublicationTestEvidence(TestKind.Own, null, null, "Eigene Prüfung", Today.AddDays(-2)),
        ]);
        input.ProductPartIds.ShouldBe(["base", "audio"]);
        input.Assessments.ShouldBe(
        [
            new PublicationAssessment(7, Fulfillment.Blockade, "Kein Fokus."),
            new PublicationAssessment(3, Fulfillment.Fulfilled, null),
        ]);
    }

    /// <summary>The day of the consent is a day of 🔧 <c>App:TimeZone</c>: stored is its start there, in winter and in summer time.</summary>
    [Theory(DisplayName = "INV:PUB-08 " + nameof(Read_ConsentDay_IsStoredAsTheStartOfThatDayInTheAppTimeZone))]
    [Trait("Invariant", "PUB-08")]
    [InlineData("2026-12-09", "2026-12-08T23:00:00+00:00")]
    [InlineData("2026-07-01", "2026-06-30T22:00:00+00:00")]
    public void Read_ConsentDay_IsStoredAsTheStartOfThatDayInTheAppTimeZone(string day, string moment)
    {
        var reading = Read(Body() with
        {
            Consent = new VendorConsentBody(" Leitung IT ", " Fiktiva GmbH ", DateOnly.Parse(day), " per E-Mail ", true),
        });

        reading.Input.ShouldNotBeNull().Consent.ShouldBe(
            new PublicationConsentRecord("Leitung IT", "Fiktiva GmbH", DateTimeOffset.Parse(moment), "per E-Mail"));
    }

    [Fact(DisplayName = "INV:PUB-08 " + nameof(Read_NoConsent_NamesEachRequiredFieldOfIt))]
    [Trait("Invariant", "PUB-08")]
    public void Read_NoConsent_NamesEachRequiredFieldOfIt()
    {
        var reading = Read(Body() with { Consent = null });

        reading.Input.ShouldBeNull();
        reading.Errors.Keys.ShouldBe(
            ["consent.givenBy", "consent.onBehalfOf", "consent.consentedAt", "consent.confirmed"], ignoreOrder: true);
    }

    [Fact(DisplayName = "INV:PUB-02 " + nameof(Read_DatesOfTomorrow_AreRefusedAndThoseOfTodayAccepted))]
    [Trait("Invariant", "PUB-02")]
    public void Read_DatesOfTomorrow_AreRefusedAndThoseOfTodayAccepted()
    {
        VendorPublicationBody On(DateOnly day) => Body() with
        {
            WasTested = true,
            TestEvidences = [new VendorTestEvidenceBody("own", null, null, "Eigene Prüfung", day, null, null)],
            Consent = new VendorConsentBody("Leitung IT", "Fiktiva GmbH", day, null, true),
        };

        Read(On(Today)).Errors.ShouldBeEmpty();
        Read(On(Today.AddDays(1))).Errors.Keys.ShouldBe(["testEvidences[0].testDate", "consent.consentedAt"], ignoreOrder: true);
    }

    /// <summary>The first day of the calendar has no start in a zone east of UTC: a field error, not a failure.</summary>
    [Fact]
    public void Read_ConsentOnTheFirstDayOfTheCalendar_IsAFieldError()
    {
        var reading = Read(Body() with { Consent = new VendorConsentBody("Leitung IT", "Fiktiva GmbH", DateOnly.MinValue, null, true) });

        reading.Input.ShouldBeNull();
        reading.Errors.Keys.ShouldBe(["consent.consentedAt"]);
    }

    [Fact(DisplayName = "INV:PUB-14 " + nameof(Read_AssessmentsWithoutProductParts_AreMarkedAndGiveNoInput))]
    [Trait("Invariant", "PUB-14")]
    public void Read_AssessmentsWithoutProductParts_AreMarkedAndGiveNoInput()
    {
        var assessed = Body() with { Assessments = [new VendorAssessmentBody(7, "fulfilled", null)] };

        foreach (var scope in new[] { null, new VendorScopeBody(null), new VendorScopeBody([]), new VendorScopeBody(["", null]) })
        {
            var reading = Read(assessed with { Scope = scope });

            reading.ProductPartsMissing.ShouldBeTrue();
            reading.Input.ShouldBeNull();
            reading.Errors.ShouldBeEmpty("the endpoint answers 422 when nothing else is wrong");
        }

        // Without an assessment nothing is missing, and product parts alone are refused.
        Read(Body()).ProductPartsMissing.ShouldBeFalse();
        Read(Body() with { Scope = new VendorScopeBody(["base"]) }).Errors.Keys.ShouldBe(["scope"]);
        Read(Body() with { Scope = new VendorScopeBody(["base"]), Assessments = [] }).Errors.Keys.ShouldBe(["scope"]);
    }

    [Fact]
    public void Read_Republishing_DoesNotReadTheProductIdentity()
    {
        var withoutProduct = Read(Body() with { ProductIdentity = null }, republishing: true);
        var withProduct = Read(Body() with { ProductIdentity = new VendorProductIdentityBody(Product, "Neu", null, null) }, republishing: true);

        foreach (var reading in new[] { withoutProduct, withProduct })
        {
            reading.Errors.ShouldBeEmpty();
            reading.Input.ShouldNotBeNull().ShouldSatisfyAllConditions(
                i => i.SoftwareProductId.ShouldBeNull(),
                i => i.NewProduct.ShouldBeNull());
        }
    }

    [Fact]
    public void Read_ControlCharacters_AreRefusedInEveryTextOfOneLineAndANullCharacterInANote()
    {
        var reading = Read(Body() with
        {
            ProductIdentity = new VendorProductIdentityBody(null, "Neu\u0000", "Fiktiva\tGmbH", null),
            WasTested = true,
            TestEvidences = [new VendorTestEvidenceBody("other", null, "Haus\nprüfung", "Prüf\u0000stelle", Today, "4\u0007", null)],
            Scope = new VendorScopeBody(["base"]),
            Assessments = [new VendorAssessmentBody(7, "fulfilled", "Zeile 1\nZeile 2"), new VendorAssessmentBody(8, "fulfilled", "Zeile\u0000")],
            Consent = new VendorConsentBody("Leitung\u0000", "Fiktiva\u0001GmbH", Today, "per\u0000Mail", true),
        });

        reading.Errors.Keys.ShouldBe(
            [
                "productIdentity.name", "productIdentity.vendor", "testEvidences[0].otherTestTypeName", "testEvidences[0].testedBy",
                "testEvidences[0].testedVersion", "assessments[1].note", "consent.givenBy", "consent.onBehalfOf", "consent.evidenceNote",
            ],
            ignoreOrder: true);
    }

    // ---- PUB-06: the request hash ---------------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-06 " + nameof(RequestHashOf_SameChoicesInAnotherOrder_IsTheSameRequest))]
    [Trait("Invariant", "PUB-06")]
    public void RequestHashOf_SameChoicesInAnotherOrder_IsTheSameRequest()
    {
        var input = Input();
        var reordered = input with
        {
            UseCaseTemplateIds = [.. input.UseCaseTemplateIds.Reverse(), "hr", null],
            TestEvidences = [.. input.TestEvidences.Reverse()],
            Assessments = [.. input.Assessments.Reverse()],
        };

        VendorPublicationBodyReader.RequestHashOf(null, reordered, ["mobileOpen", "web"], ["audio", "base"])
            .ShouldBe(VendorPublicationBodyReader.RequestHashOf(null, input, ["web", "mobileOpen"], ["base", "audio"]));
    }

    /// <summary>Every stored field is part of the hash — the consent too —, and so are the entry, the profile and the product.</summary>
    [Fact(DisplayName = "INV:PUB-06 " + nameof(RequestHashOf_AnyChangedField_IsAnotherRequest))]
    [Trait("Invariant", "PUB-06")]
    public void RequestHashOf_AnyChangedField_IsAnotherRequest()
    {
        var input = Input();
        string[] appTypes = ["web"];
        string[] parts = ["base"];
        var original = Convert.ToHexString(VendorPublicationBodyReader.RequestHashOf(null, input, appTypes, parts));
        var evidence = input.TestEvidences[0];
        var consent = input.Consent;
        VendorPublicationInput[] changed =
        [
            input with { ContributorProfileId = Guid.NewGuid() },
            input with { SoftwareProductId = Guid.NewGuid() },
            input with { SoftwareProductId = null, NewProduct = new NewProductIdentity("Neu", "Fiktiva GmbH", null) },
            input with { UseCaseTemplateIds = ["hr"] },
            input with { WasTested = false, TestEvidences = [] },
            input with { TestEvidences = [evidence with { TestTypeKey = "bikApp" }, input.TestEvidences[1]] },
            input with { TestEvidences = [evidence with { TestedByName = "Andere Stelle" }, input.TestEvidences[1]] },
            input with { TestEvidences = [evidence with { TestDate = Today.AddDays(-9) }, input.TestEvidences[1]] },
            input with { TestEvidences = [evidence with { TestedVersion = "5" }, input.TestEvidences[1]] },
            input with { TestEvidences = [evidence with { EvidenceUrl = "https://fiktiva.example/neu" }, input.TestEvidences[1]] },
            input with { TestEvidences = [evidence] },
            input with { Assessments = [input.Assessments[0]] },
            input with { Assessments = [input.Assessments[0] with { Fulfillment = Fulfillment.Barrier }, input.Assessments[1]] },
            input with { Assessments = [input.Assessments[0] with { EvidenceNote = "Anders." }, input.Assessments[1]] },
            input with { Consent = consent with { ConsentGivenBy = "Jemand anderes" } },
            input with { Consent = consent with { OnBehalfOf = "Andere Stelle" } },
            input with { Consent = consent with { ConsentedAt = consent.ConsentedAt.AddDays(-1) } },
            input with { Consent = consent with { EvidenceNote = "mündlich" } },
        ];

        var hashes = changed.Select(c => Convert.ToHexString(VendorPublicationBodyReader.RequestHashOf(null, c, appTypes, parts))).ToList();
        hashes.Add(Convert.ToHexString(VendorPublicationBodyReader.RequestHashOf(Entry, input, appTypes, parts)));
        hashes.Add(Convert.ToHexString(VendorPublicationBodyReader.RequestHashOf(null, input, ["web", "mobileOpen"], parts)));
        hashes.Add(Convert.ToHexString(VendorPublicationBodyReader.RequestHashOf(null, input, appTypes, ["base", "audio"])));

        hashes.ShouldNotContain(original);
        hashes.Distinct().Count().ShouldBe(hashes.Count);
    }

    /// <summary>Two texts cannot run into each other: every field is length-prefixed.</summary>
    [Fact(DisplayName = "INV:PUB-06 " + nameof(RequestHashOf_TextMovedBetweenTwoFields_IsAnotherRequest))]
    [Trait("Invariant", "PUB-06")]
    public void RequestHashOf_TextMovedBetweenTwoFields_IsAnotherRequest()
    {
        var input = Input();
        var first = input with { Consent = input.Consent with { ConsentGivenBy = "A|1:B", OnBehalfOf = "C" } };
        var second = input with { Consent = input.Consent with { ConsentGivenBy = "A", OnBehalfOf = "B|1:C" } };

        VendorPublicationBodyReader.RequestHashOf(null, first, ["web"], [])
            .ShouldNotBe(VendorPublicationBodyReader.RequestHashOf(null, second, ["web"], []));
    }

    // ---- What a refusal of the factory means ----------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-15 INV:MOD-06 " + nameof(OutcomeOf_RefusedRepublication_TellsTheProfileTheWithdrawalAndHidesATombstoneFromOthers))]
    [Trait("Invariant", "PUB-15")]
    [Trait("Invariant", "MOD-06")]
    public void OutcomeOf_RefusedRepublication_TellsTheProfileTheWithdrawalAndHidesATombstoneFromOthers()
    {
        var otherProfile = new PublicationError(PublicationRule.EntryOfAnotherProfile, "contributorProfileId");
        var withdrawn = new PublicationError(PublicationRule.EntryWithdrawn, "republishedEntryId");

        VendorPublicationService.OutcomeOf([otherProfile]).Outcome.ShouldBe(VendorPublicationOutcome.ProfileMismatch);
        VendorPublicationService.OutcomeOf([withdrawn]).Outcome.ShouldBe(VendorPublicationOutcome.EntryWithdrawn);
        VendorPublicationService.OutcomeOf([otherProfile, withdrawn]).Outcome.ShouldBe(VendorPublicationOutcome.EntryNotFound);
    }

    [Fact(DisplayName = "INV:CAT-15 " + nameof(OutcomeOf_RefusedAssessments_NamesTheFieldsOfTheBody))]
    [Trait("Invariant", "CAT-15")]
    public void OutcomeOf_RefusedAssessments_NamesTheFieldsOfTheBody()
    {
        var result = VendorPublicationService.OutcomeOf(
        [
            new PublicationError(PublicationRule.AssessmentOutsideScope, "assessments[0].criterionRevisionId"),
            new PublicationError(PublicationRule.AssessmentDuplicate, "assessments[2].criterionRevisionId"),
            new PublicationError(PublicationRule.RatingNotAllowed, "assessments[1].fulfillment"),
            new PublicationError(PublicationRule.ProductUnknown, "softwareProductId"),
        ]);

        result.Outcome.ShouldBe(VendorPublicationOutcome.Invalid);
        result.Errors.Keys.ShouldBe(
            ["assessments[0].criterionRevisionId", "assessments[2].criterionRevisionId", "assessments[1].value", "productIdentity.softwareProductId"],
            ignoreOrder: true);
    }

    /// <summary>A rule the request of this path keeps by construction is a defect, not an answer for the client.</summary>
    [Theory]
    [InlineData(PublicationRule.ConsentRequired)]
    [InlineData(PublicationRule.TestStatusRequired)]
    [InlineData(PublicationRule.AppTypeRequired)]
    [InlineData(PublicationRule.TestEvidenceRequired)]
    [InlineData(PublicationRule.ScopeRequired)]
    [InlineData(PublicationRule.EntryOfAnotherOrigin)]
    [InlineData(PublicationRule.EntryOfAnotherProduct)]
    public void OutcomeOf_RuleTheRequestShouldKeep_Throws(PublicationRule rule)
    {
        Should.Throw<InvalidOperationException>(() => VendorPublicationService.OutcomeOf([new PublicationError(rule, "x")]))
            .Message.ShouldContain(rule.ToString());
    }

    // SPEC §7.2 (S9-06, TD-122): the 🔧 limit on the evidences of one body.
    [Fact]
    public void Read_MoreEvidencesThanTheSetting_ReportsTheListOnceAndNoEntry()
    {
        VendorPublicationBody With(int evidences) => Body() with
        {
            WasTested = true,
            // No tester: each entry would be an error of its own.
            TestEvidences = [.. Enumerable.Range(0, evidences).Select(_ => new VendorTestEvidenceBody("own", null, null, " ", Today, null, null))],
        };

        Read(With(MaxEvidences + 1)).Errors.Keys.ShouldBe(["testEvidences"]);
        Read(With(MaxEvidences + 1)).Errors["testEvidences"].ShouldBe([$"At most {MaxEvidences} test evidences; the request lists {MaxEvidences + 1}."]);
        Read(With(MaxEvidences)).Errors.Keys.ShouldBe([.. Enumerable.Range(0, MaxEvidences).Select(i => $"testEvidences[{i}].testedBy")], ignoreOrder: true);
    }

    private static VendorPublicationReading Read(VendorPublicationBody body, bool republishing = false) =>
        VendorPublicationBodyReader.Read(body, republishing, Today, Berlin, new VendorPublicationSettings(MaxEvidences));

    /// <summary>The smallest body: the stored product, Web, not tested, no assessments, a complete consent of a week ago.</summary>
    private static VendorPublicationBody Body() => new(
        Profile,
        RequestId,
        new VendorProductIdentityBody(Product, null, null, null),
        new VendorContextBody(["web"], null),
        false,
        null,
        null,
        null,
        new VendorConsentBody("Leitung IT", "Fiktiva GmbH", Today.AddDays(-7), "schriftlich per E-Mail", true));

    /// <summary>A publication with two of everything that has an order.</summary>
    private static VendorPublicationInput Input() => new(
        Profile,
        RequestId,
        Product,
        null,
        ["web", "mobileOpen"],
        ["hr", "databaseApplication"],
        true,
        [
            new PublicationTestEvidence(TestKind.Procedure, "bikWeb", null, "Prüfstelle Nord", Today.AddDays(-30), "4.2", "https://fiktiva.example/bericht"),
            new PublicationTestEvidence(TestKind.Other, null, "Hausprüfung", "Eigene Prüfung", Today.AddDays(-20)),
        ],
        ["base", "audio"],
        [new PublicationAssessment(7, Fulfillment.Blockade, "Kein Fokus."), new PublicationAssessment(3, Fulfillment.Fulfilled)],
        new PublicationConsentRecord("Leitung IT", "Fiktiva GmbH", new DateTimeOffset(2026, 12, 1, 23, 0, 0, TimeSpan.Zero), "schriftlich per E-Mail"));
}
