// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Time;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <c>GET /api/v1/directory/products/{id}</c> and <c>…/{id}/entries</c> against PostgreSQL
/// (S7-27a; ARCHITECTURE §4.4 Flow C, §7.3, ADR-003; SPEC R-ENT-01 – R-ENT-08): the contract tests
/// of the two-signal principle (TESTING §4.1) for the public variant. The answers are read as JSON
/// where the names and the presence of a field are the point, and as the response types elsewhere.
/// </summary>
public sealed partial class ProductPageTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string ProductsPath = "/api/v1/directory/products";

    /// <summary>The eight counts of K1 in their fixed order (SIG-07).</summary>
    internal static readonly string[] CountNames =
        ["fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable", "unknown", "notCovered"];

    internal static readonly string[] EntryFields =
    [
        "id", "channel", "originKind", "contributor", "version", "publishedAt", "catalogRelease", "wasTested",
        "ageInMonths", "isStale", "documentation", "fulfillment", "context", "procedureAnswers",
    ];

    internal static readonly string[] ReportFields =
    [
        "id", "contributor", "version", "publishedAt", "ageInMonths", "isStale", "assistiveTechnologyContext",
        "productVersionUsed", "narrative", "context", "assessments",
    ];

    private ContributorProfile _institution = null!;
    private ContributorProfile _individual = null!;
    private ContributorProfile _vendor = null!;
    private ContributorProfile _auditor = null!;
    private IReadOnlyList<CatalogCriterionTitle> _requirements = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);

        var now = Clock.GetUtcNow();
        _institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        _individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        _vendor = ContributorProfile.Create("Beispiel Software", ContributorKind.Vendor, now);
        _auditor = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        await StoreAsync(_institution, _individual, _vendor, _auditor);

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>()
            .GetAsync(MiniCatalog.T1Version, Cancellation);
        _requirements = [.. titles.ShouldNotBeNull().Where(c => c.Kind == CriterionKind.Requirement)];
        _requirements.Count.ShouldBeGreaterThanOrEqualTo(4);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- SIG-03: the test status ---------------------------------------------------------------

    [Fact(DisplayName = "INV:SIG-03 " + nameof(Entries_BothChannelsAndBothTestResultOrigins_AlwaysCarryABooleanWasTested))]
    [Trait("Invariant", "SIG-03")]
    public async Task Entries_BothChannelsAndBothTestResultOrigins_AlwaysCarryABooleanWasTested()
    {
        var product = await AProductAsync();
        await StoreAsync(Vendor().About(product).Build().RowsWithoutProduct);
        await StoreAsync(Vendor().About(product).NotTested().Build().RowsWithoutProduct);
        await StoreAsync(Workspace().About(product).Build().RowsWithoutProduct);
        await StoreAsync(Workspace().About(product).NotTested().Build().RowsWithoutProduct);
        await StoreAsync(Report().About(product).WithoutAssessments().Build().RowsWithoutProduct);

        using var json = await EntriesJsonAsync(product.Id);

        var entries = json.RootElement.GetProperty("entries").EnumerateArray().ToList();
        entries.Count.ShouldBe(4);
        foreach (var entry in entries)
        {
            entry.GetProperty("wasTested").ValueKind.ShouldBeOneOf(JsonValueKind.True, JsonValueKind.False);
        }

        entries.Select(e => (e.GetProperty("channel").GetString(), e.GetProperty("wasTested").GetBoolean()))
            .ShouldBe(
                [("vendorOrAuditor", true), ("vendorOrAuditor", false), ("independent", true), ("independent", false)],
                ignoreOrder: true);
    }

    // ---- SIG-04, SIG-07: two branches, eight counts ---------------------------------------------

    [Fact(DisplayName = "INV:SIG-04 " + nameof(Entry_DocumentationAndFulfillment_AreSeparateBranchesThatShareNoField))]
    [Trait("Invariant", "SIG-04")]
    public async Task Entry_DocumentationAndFulfillment_AreSeparateBranchesThatShareNoField()
    {
        var product = await AProductAsync();
        await StoreAsync(Vendor().About(product).WithProcedureEvidence("softwareTest").Build().RowsWithoutProduct);

        using var json = await EntriesJsonAsync(product.Id);

        var entry = json.RootElement.GetProperty("entries").EnumerateArray().ShouldHaveSingleItem();
        var documentation = AllNames(entry.GetProperty("documentation"));
        var fulfillment = AllNames(entry.GetProperty("fulfillment"));
        documentation.ShouldBe(
            ["testEvidences", "kind", "testType", "testedBy", "testDate", "testedVersion", "evidenceUrl"], ignoreOrder: true);
        fulfillment.ShouldBe(CountNames, ignoreOrder: true);
        documentation.Intersect(fulfillment).ShouldBeEmpty();

        // Nothing of either signal sits beside the branches, where a client could read them as one.
        Names(entry).ShouldBe(EntryFields);
        Names(entry).Intersect(documentation.Concat(fulfillment)).ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:SIG-07 " + nameof(Fulfillment_OwnScope_HasExactlyTheEightCountsInFixedOrderAndNoTotal))]
    [Trait("Invariant", "SIG-07")]
    public async Task Fulfillment_OwnScope_HasExactlyTheEightCountsInFixedOrderAndNoTotal()
    {
        var product = await AProductAsync();
        await StoreAsync(Workspace().About(product)
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Fulfilled)
            .WithAssessment(_requirements[1].RevisionId, Fulfillment.Fulfilled)
            .WithAssessment(_requirements[2].RevisionId, Fulfillment.Blockade)
            .WithAssessment(_requirements[3].RevisionId, Fulfillment.Unknown)
            .Build().RowsWithoutProduct);

        using var json = await EntriesJsonAsync(product.Id);

        var fulfillment = json.RootElement.GetProperty("entries").EnumerateArray().ShouldHaveSingleItem().GetProperty("fulfillment");
        Names(fulfillment).ShouldBe(CountNames);
        fulfillment.EnumerateObject().Select(p => p.Value.GetInt32()).ShouldBe([2, 0, 0, 0, 1, 0, 1, 0]);
    }

    [Fact(DisplayName = "INV:CAT-04 " + nameof(Fulfillment_OwnScope_NotCoveredIsItsOwnCountAndNeverHoldsUnknownOrBlockade))]
    [Trait("Invariant", "CAT-04")]
    public async Task Fulfillment_OwnScope_NotCoveredIsItsOwnCountAndNeverHoldsUnknownOrBlockade()
    {
        var product = await AProductAsync();
        await StoreAsync(Vendor().About(product)
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Unknown)
            .WithAssessment(_requirements[1].RevisionId, Fulfillment.Blockade)
            .Build().RowsWithoutProduct);

        var counts = (await EntriesAsync(product.Id)).Entries.ShouldHaveSingleItem().Fulfillment.ShouldNotBeNull();

        counts.ShouldBe(new FulfillmentCounts(0, 0, 0, 0, Blockade: 1, 0, Unknown: 1, NotCovered: 0));
    }

    // ---- PUB-14: a vendor entry without assessments ---------------------------------------------

    [Fact(DisplayName = "INV:PUB-14 " + nameof(Fulfillment_VendorEntryWithoutAssessments_IsNullAndNeverEightZeros))]
    [Trait("Invariant", "PUB-14")]
    public async Task Fulfillment_VendorEntryWithoutAssessments_IsNullAndNeverEightZeros()
    {
        var product = await AProductAsync();
        var without = Vendor().About(product).WithoutAssessments().Build();
        var with = Vendor().About(product).PublishedBy(_auditor.Id).Build();
        await StoreAsync([.. without.RowsWithoutProduct, .. with.RowsWithoutProduct]);

        using var json = await EntriesJsonAsync(product.Id);

        var entries = json.RootElement.GetProperty("entries").EnumerateArray().ToDictionary(e => e.GetProperty("id").GetGuid());
        entries[without.Entry.Id].GetProperty("fulfillment").ValueKind.ShouldBe(JsonValueKind.Null);
        entries[without.Entry.Id].GetProperty("wasTested").GetBoolean().ShouldBeTrue();
        entries[without.Entry.Id].GetProperty("documentation").GetProperty("testEvidences").GetArrayLength().ShouldBe(1);
        Names(entries[with.Entry.Id].GetProperty("fulfillment")).ShouldBe(CountNames);
    }

    // ---- SIG-06, SIG-12, SIG-14: experience reports ----------------------------------------------

    [Fact(DisplayName = "INV:SIG-06 " + nameof(ExperienceReports_SeveralOfOneProduct_AreIndividualItemsNewestFirstWithoutAnyAggregate))]
    [Trait("Invariant", "SIG-06")]
    public async Task ExperienceReports_SeveralOfOneProduct_AreIndividualItemsNewestFirstWithoutAnyAggregate()
    {
        var product = await AProductAsync();
        var day = Clock.GetUtcNow().AddDays(-30);
        var older = Report().About(product).PublishedAt(day).WithAssessment(_requirements[1].RevisionId, Fulfillment.Barrier, "Dialog nicht erreichbar.")
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Fulfilled).Build();
        var newer = Report().About(product).PublishedAt(day.AddDays(3)).WithoutAssessments().Build();
        await StoreAsync([.. older.RowsWithoutProduct, .. newer.RowsWithoutProduct]);

        using var json = await EntriesJsonAsync(product.Id);
        var typed = await EntriesAsync(product.Id);

        Names(json.RootElement).ShouldBe(["product", "entries", "experienceReports", "comparison"]);
        json.RootElement.GetProperty("comparison").ValueKind.ShouldBe(JsonValueKind.Null, "the public variant names no list");
        Names(json.RootElement.GetProperty("product")).ShouldBe(["id", "name", "vendor"]);
        typed.Entries.ShouldBeEmpty();
        typed.ExperienceReports.Select(r => r.Id).ShouldBe([newer.Entry.Id, older.Entry.Id]);
        typed.ExperienceReports.ShouldAllBe(r => r.AssistiveTechnologyContext == "Screenreader" && r.Narrative != null);
        typed.ExperienceReports[0].Assessments.ShouldBeEmpty();
        typed.ExperienceReports[1].Assessments.ShouldBe(
        [
            new ReportAssessmentResponse(
                _requirements[0].RevisionId, _requirements[0].Number, _requirements[0].Title, _requirements[0].PlainLanguageTitle, "fulfilled", null),
            new ReportAssessmentResponse(
                _requirements[1].RevisionId, _requirements[1].Number, _requirements[1].Title, _requirements[1].PlainLanguageTitle, "barrier",
                "Dialog nicht erreichbar."),
        ]);
    }

    [Fact(DisplayName = "INV:SIG-12 INV:SIG-14 " + nameof(ExperienceReport_Serialised_HasNoTestStatusNoDocumentationAndNoCounts))]
    [Trait("Invariant", "SIG-12")]
    [Trait("Invariant", "SIG-14")]
    public async Task ExperienceReport_Serialised_HasNoTestStatusNoDocumentationAndNoCounts()
    {
        var product = await AProductAsync();
        await StoreAsync(Report().About(product).WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier).Build().RowsWithoutProduct);
        await StoreAsync(Workspace().About(product).Build().RowsWithoutProduct);

        using var json = await EntriesJsonAsync(product.Id);

        // The report is only in its own list, never among the test-result entries.
        json.RootElement.GetProperty("entries").EnumerateArray().ShouldHaveSingleItem()
            .GetProperty("originKind").GetString().ShouldBe("workspacePublication");
        var report = json.RootElement.GetProperty("experienceReports").EnumerateArray().ShouldHaveSingleItem();
        Names(report).ShouldBe(ReportFields);
        var names = AllNames(report);
        names.ShouldNotContain("wasTested");
        names.ShouldNotContain("documentation");
        names.ShouldNotContain("testEvidences");
        names.ShouldNotContain("fulfillment");
        names.Intersect(CountNames).ShouldBeEmpty();
        Names(report.GetProperty("assessments").EnumerateArray().ShouldHaveSingleItem())
            .ShouldBe(["criterionRevisionId", "number", "title", "plainLanguageTitle", "value", "note"]);
    }

    // ---- SIG-02: nothing that reads as a verdict --------------------------------------------------

    [Fact(DisplayName = "INV:SIG-02 " + nameof(DirectoryAnswers_EveryPublicEndpoint_SerialiseNoScoreRatingPercentageOrTotal))]
    [Trait("Invariant", "SIG-02")]
    public async Task DirectoryAnswers_EveryPublicEndpoint_SerialiseNoScoreRatingPercentageOrTotal()
    {
        var product = await AProductAsync();
        await StoreAsync(Vendor().About(product).WithProcedureEvidence("softwareTest").Build().RowsWithoutProduct);
        await StoreAsync(Vendor().About(product).WithoutAssessments().Build().RowsWithoutProduct);
        await StoreAsync(Workspace().About(product).NotTested().Build().RowsWithoutProduct);
        await StoreAsync(Report().About(product).WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier).Build().RowsWithoutProduct);
        using var client = CreateClient();

        foreach (var path in new[] { ProductsPath, $"{ProductsPath}/{product.Id}", $"{ProductsPath}/{product.Id}/entries" })
        {
            using var response = await client.GetAsync(path, Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, path);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));

            var names = AllNames(json.RootElement);
            names.Where(name => Verdict().IsMatch(name)).ShouldBeEmpty(path);
            // No sum of the counts either (SIG-07); „total“ of the search is the number of products of a page list.
            if (path != ProductsPath)
            {
                names.Where(name => name.Contains("total", StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty(path);
            }
        }

        // The pattern finds what it is meant to find.
        new[] { "score", "accessibilityRating", "percentFulfilled", "overallStatus", "averageLevel" }.ShouldAllBe(n => Verdict().IsMatch(n));
    }

    // ---- PUB-11: the context line with its source ------------------------------------------------

    [Fact(DisplayName = "INV:PUB-11 " + nameof(Context_EachOrigin_NamesItsSourceAndItsValuesInCatalogOrder_NoneWithoutAContext))]
    [Trait("Invariant", "PUB-11")]
    public async Task Context_EachOrigin_NamesItsSourceAndItsValuesInCatalogOrder_NoneWithoutAContext()
    {
        var product = await AProductAsync();
        var vendor = Vendor().About(product).InContext(["softwareOpen", "web"], ["hr"]).Build();
        var workspace = Workspace().About(product).InContext(["web"], ["hr"]).Build();
        var bare = Workspace().About(product).WithoutContext().Build();
        var report = Report().About(product).InContext(["web"], []).WithoutAssessments().Build();
        await StoreAsync([.. vendor.RowsWithoutProduct, .. workspace.RowsWithoutProduct, .. bare.RowsWithoutProduct, .. report.RowsWithoutProduct]);
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var names = await scope.ServiceProvider.GetRequiredService<ICatalogValueNames>().GetAsync(Cancellation);
        var hr = new DirectoryValueName("hr", names.UseCases.Single(u => u.Key == "hr").Name);
        var web = new DirectoryValueName("web", "Website oder Webanwendung");

        var answer = await EntriesAsync(product.Id);
        using var json = await EntriesJsonAsync(product.Id);

        var entries = answer.Entries.ToDictionary(e => e.Id);
        entries[vendor.Entry.Id].Context.ShouldNotBeNull().ShouldSatisfyAllConditions(
            c => c.Source.ShouldBe("vendorDeclared"),
            c => c.AppTypes.ShouldBe([web, new DirectoryValueName("softwareOpen", "Software (offen)")]),
            c => c.UseCases.ShouldBe([hr]));
        entries[workspace.Entry.Id].Context.ShouldNotBeNull().ShouldSatisfyAllConditions(
            c => c.Source.ShouldBe("projectSelection"),
            c => c.AppTypes.ShouldBe([web]),
            c => c.UseCases.ShouldBe([hr]));
        entries[bare.Entry.Id].Context.ShouldBeNull();
        answer.ExperienceReports.ShouldHaveSingleItem().Context.ShouldNotBeNull().ShouldSatisfyAllConditions(
            c => c.Source.ShouldBe("contributorDeclared"),
            c => c.AppTypes.ShouldBe([web]),
            c => c.UseCases.ShouldBeEmpty());
        Names(json.RootElement.GetProperty("experienceReports")[0].GetProperty("context")).ShouldBe(["source", "appTypes", "useCases"]);
    }

    // ---- The two channels, the contributor, the documentation ------------------------------------

    [Fact]
    public async Task Entries_BothChannels_NameTheirChannelKanal1FirstThenNewestFirst()
    {
        var product = await AProductAsync();
        var day = Clock.GetUtcNow().AddDays(-20);
        var independentNew = Workspace().About(product).PublishedAt(day.AddDays(9)).Build();
        var vendorOld = Vendor().About(product).PublishedAt(day).Build();
        var independentOld = Workspace().About(product).PublishedAt(day.AddDays(1)).Build();
        var auditorNew = Vendor().About(product).PublishedBy(_auditor.Id).PublishedAt(day.AddDays(5)).Build();
        await StoreAsync([
            .. independentNew.RowsWithoutProduct, .. vendorOld.RowsWithoutProduct,
            .. independentOld.RowsWithoutProduct, .. auditorNew.RowsWithoutProduct]);

        var entries = (await EntriesAsync(product.Id)).Entries;

        entries.Select(e => (e.Id, e.Channel, e.OriginKind)).ShouldBe(
        [
            (auditorNew.Entry.Id, "vendorOrAuditor", "vendorPublication"),
            (vendorOld.Entry.Id, "vendorOrAuditor", "vendorPublication"),
            (independentNew.Entry.Id, "independent", "workspacePublication"),
            (independentOld.Entry.Id, "independent", "workspacePublication"),
        ]);
        entries.Select(e => e.Contributor).ShouldBe(
        [
            new ContributorResponse("Prüfstelle Nord", "auditor"),
            new ContributorResponse("Beispiel Software", "vendor"),
            new ContributorResponse("Stadt Beispielhausen", "institution"),
            new ContributorResponse("Stadt Beispielhausen", "institution"),
        ]);
    }

    [Fact]
    public async Task Documentation_SeveralEvidences_ProceduresInCatalogOrderByNameThenOtherThenOwn()
    {
        var product = await AProductAsync();
        var day = new DateOnly(2026, 2, 10);
        await StoreAsync(Vendor().About(product)
            .WithEvidenceOfKind(TestKind.Own)
            .WithEvidence(new PublishedTestEvidenceFacts(TestKind.Other, OtherTestTypeName: "Prüfung nach Hausstandard"))
            .WithEvidence(new PublishedTestEvidenceFacts(TestKind.Procedure, "bikWeb"))
            .WithEvidence(new PublishedTestEvidenceFacts(
                TestKind.Procedure, "softwareTest", TestedByName: "Prüfstelle Beispiel", TestDate: day, TestedVersion: "4.2",
                EvidenceUrl: "https://pruefstelle.example/bericht"))
            .Build().RowsWithoutProduct);
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var testTypes = (await scope.ServiceProvider.GetRequiredService<ICatalogValueNames>().GetAsync(Cancellation)).TestTypes;
        var inCatalogOrder = testTypes.Where(t => t.Key is "softwareTest" or "bikWeb").ToList();

        var evidences = (await EntriesAsync(product.Id)).Entries.ShouldHaveSingleItem().Documentation.TestEvidences;

        evidences.Select(e => (e.Kind, e.TestType)).ShouldBe(
        [
            ("procedure", inCatalogOrder[0].Name),
            ("procedure", inCatalogOrder[1].Name),
            ("other", "Prüfung nach Hausstandard"),
            ("own", null),
        ]);
        evidences.Single(e => e.TestedBy is not null).ShouldBe(new PublishedEvidenceResponse(
            "procedure", testTypes.Single(t => t.Key == "softwareTest").Name, "Prüfstelle Beispiel", day, "4.2",
            "https://pruefstelle.example/bericht"));
    }

    [Fact]
    public async Task Entry_Republished_ShowsItsCurrentVersionOnce()
    {
        var product = await AProductAsync();
        var day = Clock.GetUtcNow().AddDays(-10);
        var first = Vendor().About(product).PublishedAt(day).WithoutAssessments().Build();
        var second = Vendor().NotTested().WithAssessment(_requirements[0].RevisionId, Fulfillment.Restriction)
            .BuildNextVersion(first, 2, day.AddDays(4));
        first.Entry.ShowVersion(second);
        await StoreAsync([.. first.RowsWithoutProduct, second]);

        var entry = (await EntriesAsync(product.Id)).Entries.ShouldHaveSingleItem();

        entry.ShouldSatisfyAllConditions(
            e => e.Id.ShouldBe(first.Entry.Id),
            e => e.Version.ShouldBe(2),
            e => e.PublishedAt.ShouldBe(day.AddDays(4)),
            e => e.CatalogRelease.ShouldBe(MiniCatalog.T1Version),
            e => e.WasTested.ShouldBeFalse(),
            e => e.Documentation.TestEvidences.ShouldBeEmpty(),
            e => e.Fulfillment.ShouldBe(new FulfillmentCounts(0, 0, Restriction: 1, 0, 0, 0, 0, 0)));
    }

    // ---- Staleness (SPEC R-ENT-07; DIR-03 is the note on S41) --------------------------------------

    [Fact]
    public async Task Staleness_AtTheThreshold_IsDecidedAtTheDayInTheApplicationsTimeZone()
    {
        var zone = Api.Factory.Services.GetRequiredService<AppTimeZone>();
        var months = Api.Factory.Services.GetRequiredService<DirectoryEntrySettings>().StaleAfterMonths;
        var today = zone.DayOf(Clock.GetUtcNow());
        var product = await AProductAsync();
        var onTheDay = Workspace().About(product).PublishedAt(zone.StartOf(today.AddMonths(-months)).AddHours(12)).Build();
        var theDayBefore = Vendor().About(product).PublishedAt(zone.StartOf(today.AddMonths(-months).AddDays(-1)).AddHours(12)).Build();
        var report = Report().About(product).WithoutAssessments()
            .PublishedAt(zone.StartOf(today.AddMonths(-months - 2)).AddHours(12)).Build();
        var fresh = Workspace().About(product).PublishedAt(Clock.GetUtcNow().AddDays(-1)).Build();
        await StoreAsync([
            .. onTheDay.RowsWithoutProduct, .. theDayBefore.RowsWithoutProduct, .. report.RowsWithoutProduct, .. fresh.RowsWithoutProduct]);

        var answer = await EntriesAsync(product.Id);

        months.ShouldBe(18, "SPEC SD7");
        var entries = answer.Entries.ToDictionary(e => e.Id);
        (entries[onTheDay.Entry.Id].AgeInMonths, entries[onTheDay.Entry.Id].IsStale).ShouldBe((months, false));
        (entries[theDayBefore.Entry.Id].AgeInMonths, entries[theDayBefore.Entry.Id].IsStale).ShouldBe((months, true));
        (entries[fresh.Entry.Id].AgeInMonths, entries[fresh.Entry.Id].IsStale).ShouldBe((0, false));
        answer.ExperienceReports.ShouldHaveSingleItem().ShouldSatisfyAllConditions(
            r => r.AgeInMonths.ShouldBe(months + 2),
            r => r.IsStale.ShouldBeTrue());

        // Age never orders anything: the stale vendor entry is still first, the entries newest first (C82, D3).
        answer.Entries.Select(e => e.Id).ShouldBe([theDayBefore.Entry.Id, fresh.Entry.Id, onTheDay.Entry.Id]);
    }

    // ---- Which product has a page (owner decision S7-27 5 (a)) -------------------------------------

    [Fact]
    public async Task Product_Header_HoldsTheIdentityAndTheCountsOfVisibleStatementsAndNothingElse()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").ByVendor("Muster AG").WithWebsite("https://office.example").Build();
        await StoreAsync(product);
        var day = Clock.GetUtcNow().AddDays(-9);
        await StoreAsync(Vendor().About(product).PublishedAt(day).Build().RowsWithoutProduct);
        await StoreAsync(Workspace().About(product).PublishedAt(day.AddDays(2)).Build().RowsWithoutProduct);
        await StoreAsync(Workspace().About(product).PublishedAt(day.AddDays(1)).Build().RowsWithoutProduct);
        await StoreAsync(Report().About(product).PublishedAt(day.AddDays(1)).Build().RowsWithoutProduct);
        var hidden = Report().About(product).PublishedAt(day.AddDays(5)).Build();
        await StoreAsync(hidden.RowsWithoutProduct);
        await SetStateAsync(hidden.Entry.Id, EntryState.Withdrawn);
        using var client = CreateClient();

        using var response = await client.GetAsync($"{ProductsPath}/{product.Id}", Cancellation);
        var body = await response.Content.ReadAsStringAsync(Cancellation);
        using var json = JsonDocument.Parse(body);

        response.StatusCode.ShouldBe(HttpStatusCode.OK, body);
        Names(json.RootElement).ShouldBe(
            ["id", "name", "vendor", "websiteUrl", "vendorEntryCount", "independentEntryCount", "reportCount", "lastPublishedAt"]);
        JsonSerializer.Deserialize<DirectoryProductResponse>(body, JsonSerializerOptions.Web).ShouldBe(new DirectoryProductResponse(
            product.Id, "Beispiel Office", "Muster AG", "https://office.example", 1, 2, 1, day.AddDays(2)));
    }

    [Fact]
    public async Task Product_UnknownOrWithoutAVisibleEntry_Answers404OnBothPathsAndIsNotStored_AMergedOneAnswersItsTarget()
    {
        var target = ASoftwareProduct().Named("Ziel").Build();
        var duplicate = ASoftwareProduct().Named("Ziel Duplikat").Build();
        duplicate.MergeInto(target);
        var hiddenOnly = ASoftwareProduct().Named("Nur zurückgezogen").Build();
        var neverPublished = ASoftwareProduct().Named("Ohne Eintrag").Build();
        await StoreAsync(target, duplicate, hiddenOnly, neverPublished);
        await StoreAsync(Workspace().About(target).Build().RowsWithoutProduct);
        await StoreAsync(Workspace().About(duplicate).Build().RowsWithoutProduct);
        var withdrawn = Workspace().About(hiddenOnly).Build();
        var restricted = Vendor().About(hiddenOnly).Build();
        await StoreAsync([.. withdrawn.RowsWithoutProduct, .. restricted.RowsWithoutProduct]);
        await SetStateAsync(withdrawn.Entry.Id, EntryState.Withdrawn);
        await SetStateAsync(restricted.Entry.Id, EntryState.Restricted);
        using var client = CreateClient();

        foreach (var id in new[] { Guid.NewGuid(), hiddenOnly.Id, neverPublished.Id })
        {
            foreach (var path in new[] { $"{ProductsPath}/{id}", $"{ProductsPath}/{id}/entries" })
            {
                using var response = await client.GetAsync(path, Cancellation);

                response.StatusCode.ShouldBe(HttpStatusCode.NotFound, path);
                response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue(path);
                using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
                problem.RootElement.GetProperty("type").GetString().ShouldBe(TypeUri("not-found"));
            }
        }

        // PUB-07, owner decision S8-22 4 (a): the duplicate's address answers its target — the target's id and
        // name, and the statements of both; the client replaces the address by the id it gets.
        foreach (var id in new[] { target.Id, duplicate.Id })
        {
            using var header = await client.GetAsync($"{ProductsPath}/{id}", Cancellation);
            var product = JsonSerializer.Deserialize<DirectoryProductResponse>(
                await header.Content.ReadAsStringAsync(Cancellation), JsonSerializerOptions.Web).ShouldNotBeNull();
            product.Id.ShouldBe(target.Id);
            product.Name.ShouldBe("Ziel");
            product.IndependentEntryCount.ShouldBe(2);

            var entries = await EntriesAsync(id);
            entries.Product.Id.ShouldBe(target.Id);
            entries.Entries.Count.ShouldBe(2);
        }
    }

    [Fact]
    public async Task Entries_HiddenOnesOfAVisibleProduct_AreLeftOut_ReportedOnesStay()
    {
        var product = await AProductAsync();
        var flagged = Workspace().About(product).Build();
        var underReview = Vendor().About(product).Build();
        var restricted = Workspace().About(product).Build();
        var withdrawnReport = Report().About(product).Build();
        await StoreAsync([
            .. flagged.RowsWithoutProduct, .. underReview.RowsWithoutProduct,
            .. restricted.RowsWithoutProduct, .. withdrawnReport.RowsWithoutProduct]);
        await SetStateAsync(flagged.Entry.Id, EntryState.Flagged);
        await SetStateAsync(underReview.Entry.Id, EntryState.UnderReview);
        await SetStateAsync(restricted.Entry.Id, EntryState.Restricted);
        await SetStateAsync(withdrawnReport.Entry.Id, EntryState.Withdrawn);

        var answer = await EntriesAsync(product.Id);

        answer.Entries.Select(e => e.Id).ShouldBe([underReview.Entry.Id, flagged.Entry.Id]);
        answer.ExperienceReports.ShouldBeEmpty();
    }

    // ---- PRV-03, PRV-08: what never leaves ---------------------------------------------------------

    [Fact(DisplayName = "INV:PRV-03 INV:PRV-08 " + nameof(Answers_EntriesWithCandidateConsentAndProfile_ContainNoneOfTheirPrivateValues))]
    [Trait("Invariant", "PRV-03")]
    [Trait("Invariant", "PRV-08")]
    public async Task Answers_EntriesWithCandidateConsentAndProfile_ContainNoneOfTheirPrivateValues()
    {
        var product = ASoftwareProduct().Named("Sentinel Produkt").ByVendor("Muster AG").Build();
        await StoreAsync(product);
        var candidateId = Guid.NewGuid();
        var workspace = Workspace().About(product).FromCandidate(candidateId).Build();
        var vendor = Vendor().About(product).Build();
        var report = Report().About(product).WithoutAssessments().Build();
        await StoreAsync([.. workspace.RowsWithoutProduct, .. vendor.RowsWithoutProduct, .. report.RowsWithoutProduct]);
        var consent = vendor.Version.Consent.ShouldNotBeNull();
        using var client = CreateClient();

        var bodies = new List<string>();
        foreach (var path in new[] { ProductsPath, $"{ProductsPath}/{product.Id}", $"{ProductsPath}/{product.Id}/entries" })
        {
            using var response = await client.GetAsync(path, Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, path);
            bodies.Add(await response.Content.ReadAsStringAsync(Cancellation));
        }

        var all = string.Join('\n', bodies);
        // The candidate and the ids of the profiles (PRV-03, PRV-04): a profile is named, never identified.
        all.ShouldNotContain(candidateId.ToString(), Case.Insensitive);
        foreach (var profile in new[] { _institution, _individual, _vendor, _auditor })
        {
            all.ShouldNotContain(profile.Id.ToString(), Case.Insensitive);
        }

        // The consent record of Flow E and the consent of the report (PRV-08, PRV-09).
        all.ShouldNotContain(consent.ConsentGivenBy);
        all.ShouldNotContain(consent.OnBehalfOf);
        all.ShouldNotContain(consent.EvidenceNote.ShouldNotBeNull());
        all.ShouldNotContain(report.Version.ExperienceReport.ShouldNotBeNull().ConsentTextVersion);
        AllNames(JsonDocument.Parse(bodies[2]).RootElement)
            .Where(name => Provenance().IsMatch(name))
            .ShouldBeEmpty();
        // The request ids and hashes of the versions are write-side data.
        all.ShouldNotContain(vendor.Version.ClientRequestId.ToString(), Case.Insensitive);
    }

    // ---- TEN-04, API-06 and the comparison parameter ------------------------------------------------

    [Theory(DisplayName = "INV:TEN-04 " + nameof(ProductPage_Anonymous_IsPublicAndCachedWithAnETagThatChangesWithTheData))]
    [Trait("Invariant", "TEN-04")]
    [InlineData("")]
    [InlineData("/entries")]
    public async Task ProductPage_Anonymous_IsPublicAndCachedWithAnETagThatChangesWithTheData(string suffix)
    {
        var product = await AProductAsync();
        await StoreAsync(Workspace().About(product).Build().RowsWithoutProduct);
        var path = $"{ProductsPath}/{product.Id}{suffix}";
        using var client = CreateClient();

        using var first = await client.GetAsync(path, Cancellation);
        var etag = first.Headers.ETag.ShouldNotBeNull();
        using var revalidated = await SendAsync(client, path, etag.Tag);
        await StoreAsync(Vendor().About(product).Build().RowsWithoutProduct);
        using var changed = await SendAsync(client, path, etag.Tag);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        first.Headers.CacheControl.ShouldNotBeNull().ShouldSatisfyAllConditions(
            c => c.Public.ShouldBeTrue(),
            // The 🔧 age of the entry reads (O-S8-4); its default is checked in CacheHeaderTests.
            c => c.MaxAge.ShouldBe(Api.Factory.Services.GetRequiredService<DirectoryEntrySettings>().CacheAge),
            c => c.MustRevalidate.ShouldBeTrue(),
            c => c.NoStore.ShouldBeFalse());
        first.Headers.Contains("Set-Cookie").ShouldBeFalse();
        revalidated.StatusCode.ShouldBe(HttpStatusCode.NotModified);
        changed.StatusCode.ShouldBe(HttpStatusCode.OK);
        changed.Headers.ETag.ShouldNotBeNull().ShouldNotBe(etag);
    }

    [Theory(DisplayName = "INV:API-06 " + nameof(ProductPage_AnyAcceptLanguage_AnswersInGermanAndVariesByIt))]
    [Trait("Invariant", "API-06")]
    [InlineData(null)]
    [InlineData("de")]
    [InlineData("en-US,en;q=0.9")]
    [InlineData("fr")]
    public async Task ProductPage_AnyAcceptLanguage_AnswersInGermanAndVariesByIt(string? acceptLanguage)
    {
        var product = await AProductAsync();
        await StoreAsync(Workspace().About(product).InContext(["web"], []).Build().RowsWithoutProduct);
        using var client = CreateClient();

        foreach (var suffix in new[] { "", "/entries" })
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{ProductsPath}/{product.Id}{suffix}");
            if (acceptLanguage is not null)
            {
                request.Headers.TryAddWithoutValidation("Accept-Language", acceptLanguage);
            }

            using var response = await client.SendAsync(request, Cancellation);

            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            response.Content.Headers.ContentLanguage.ShouldBe(["de"]);
            response.Headers.Vary.ShouldContain("Accept-Language");
        }

        (await EntriesAsync(product.Id)).Entries.ShouldHaveSingleItem().Context.ShouldNotBeNull()
            .AppTypes.ShouldBe([new DirectoryValueName("web", "Website oder Webanwendung")]);
    }

    // ---- Helpers -----------------------------------------------------------------------------------

    private PublishedEntryBuilder Workspace() => APublishedEntry().PublishedBy(_institution.Id);

    private PublishedEntryBuilder Vendor() => AVendorPublication().PublishedBy(_vendor.Id).InContext(["web"], []);

    private PublishedEntryBuilder Report() => AnExperienceReport().PublishedBy(_individual.Id);

    private async Task<SoftwareProduct> AProductAsync()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").ByVendor("Muster AG").Build();
        await StoreAsync(product);
        return product;
    }

    /// <summary>A state the moderation of step 7 will set; no transition method exists yet (MOD-01).</summary>
    private async Task SetStateAsync(Guid entryId, EntryState state)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        var entry = await db.PublishedEntries.SingleAsync(e => e.Id == entryId, Cancellation);
        // Through the entity's transitions: the interceptor refuses any other change of the state (MOD-01, S9-12).
        switch (state)
        {
            case EntryState.Withdrawn:
                // As the withdrawal does it: the state with its date (a CHECK constraint keeps them together, S8-11).
                entry.Withdraw(Clock.GetUtcNow());
                break;
            case EntryState.Flagged:
                entry.Flag();
                break;
            case EntryState.UnderReview:
                entry.BeginReview();
                break;
            case EntryState.Restricted:
                // Only from a review, and each step is a save of its own, as in the moderation.
                entry.BeginReview();
                await db.SaveChangesAsync(Cancellation);
                entry.Restrict();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state, "Not a state a test moves a published entry to.");
        }

        await db.SaveChangesAsync(Cancellation);
    }

    private async Task<ProductEntriesResponse> EntriesAsync(Guid productId)
    {
        using var client = CreateClient();
        using var response = await client.GetAsync($"{ProductsPath}/{productId}/entries", Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        return (await response.Content.ReadFromJsonAsync<ProductEntriesResponse>(JsonSerializerOptions.Web, Cancellation)).ShouldNotBeNull();
    }

    private async Task<JsonDocument> EntriesJsonAsync(Guid productId)
    {
        using var client = CreateClient();
        using var response = await client.GetAsync($"{ProductsPath}/{productId}/entries", Cancellation);
        var body = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, body);
        return JsonDocument.Parse(body);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string path, string ifNoneMatch)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.TryAddWithoutValidation("If-None-Match", ifNoneMatch);
        return await client.SendAsync(request, Cancellation);
    }

    /// <summary>The property names of an object, in the order they are serialised.</summary>
    private static List<string> Names(JsonElement element) => [.. element.EnumerateObject().Select(p => p.Name)];

    /// <summary>Every property name below <paramref name="element"/>, once.</summary>
    private static List<string> AllNames(JsonElement element)
    {
        HashSet<string> names = new(StringComparer.Ordinal);
        Collect(element);
        return [.. names];

        void Collect(JsonElement current)
        {
            switch (current.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var property in current.EnumerateObject())
                    {
                        names.Add(property.Name);
                        Collect(property.Value);
                    }

                    break;
                case JsonValueKind.Array:
                    foreach (var item in current.EnumerateArray())
                    {
                        Collect(item);
                    }

                    break;
            }
        }
    }

    private string TypeUri(string name) =>
        $"{Api.Factory.Services.GetRequiredService<IConfiguration>()["ProblemTypes:BaseUri"]}/problems/{name}";

    /// <summary>The pattern of SIG-01 and SIG-02 (TESTING §4.1).</summary>
    [GeneratedRegex("score|rating|percent|overall|average", RegexOptions.IgnoreCase)]
    private static partial Regex Verdict();

    /// <summary>What would lead from a statement to an organisation, an account or a consent (PRV-03, PRV-04, PRV-08).</summary>
    [GeneratedRegex("organi[sz]ation|tenant|member|user|account|email|candidate|consent|profile|project|requestId|hash", RegexOptions.IgnoreCase)]
    private static partial Regex Provenance();
}
