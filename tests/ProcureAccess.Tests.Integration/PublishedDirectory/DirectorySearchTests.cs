// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Tests.Integration.Api;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <c>GET /api/v1/directory/products</c> against PostgreSQL (S7-25; ARCHITECTURE §5.5, §7.2, C32;
/// SPEC R-DIR-01 – R-DIR-06): the filters work on the context of one visible entry (DIR-01), only
/// the three sorts exist and an excluded combination is refused (DIR-02), the answer is public,
/// cached and holds facts only (TEN-04, API-06). The catalog filter values are the seeded ones,
/// the exclusion rules those of the test release <c>T.1</c>.
/// </summary>
public sealed class DirectorySearchTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string SearchPath = "/api/v1/directory/products";

    private static readonly DateTimeOffset Day1 = new(2026, 3, 2, 9, 0, 0, TimeSpan.Zero);

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- DIR-01: filters on the entry context --------------------------------------------------

    [Fact(DisplayName = "INV:DIR-01 " + nameof(AppTypeFilter_ProductWithAVisibleEntryInThatContext_IsListedAnyOfSeveral))]
    [Trait("Invariant", "DIR-01")]
    public async Task AppTypeFilter_ProductWithAVisibleEntryInThatContext_IsListedAnyOfSeveral()
    {
        var web = await PublishAsync(APublishedEntry().InContext(["web"], ["hr"]), "Web Produkt");
        var software = await PublishAsync(AVendorPublication().InContext(["softwareOpen"], []), "Software Produkt");

        (await IdsAsync("appTypeIds[]=web")).ShouldBe([web]);
        (await IdsAsync("appTypeIds[]=softwareOpen")).ShouldBe([software]);
        (await IdsAsync("appTypeIds[]=web&appTypeIds[]=softwareOpen")).ShouldBe([software, web]);
        (await IdsAsync("appTypeIds[]=document")).ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(UseCaseFilter_EntriesWithoutAUseCase_DoNotMatchButCountWithoutTheFilter))]
    [Trait("Invariant", "DIR-01")]
    public async Task UseCaseFilter_EntriesWithoutAUseCase_DoNotMatchButCountWithoutTheFilter()
    {
        var withUseCase = await PublishAsync(APublishedEntry().InContext(["web"], ["hr"]), "A mit HR");
        var vendorWithout = await PublishAsync(AVendorPublication().InContext(["web"], []), "B ohne Verwendungszweck");
        var report = await PublishAsync(AnExperienceReport().InContext(["web"], []), "C Erfahrungsbericht");
        var otherUseCase = await PublishAsync(APublishedEntry().InContext(["web"], ["payroll"]), "D Gehalt");

        (await IdsAsync("useCase=hr")).ShouldBe([withUseCase]);
        (await IdsAsync("")).ShouldBe([withUseCase, vendorWithout, report, otherUseCase]);
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(ExperienceReport_CountsForTheAppTypeFilter_NeverForUseCaseOrTestFilters))]
    [Trait("Invariant", "DIR-01")]
    public async Task ExperienceReport_CountsForTheAppTypeFilter_NeverForUseCaseOrTestFilters()
    {
        var report = await PublishAsync(AnExperienceReport().InContext(["web"], []), "Nur Erfahrungsbericht");

        (await IdsAsync("appTypeIds[]=web")).ShouldBe([report]);
        (await IdsAsync("channel=independent")).ShouldBe([report]);
        (await IdsAsync("useCase=hr")).ShouldBeEmpty();
        (await IdsAsync("testTypeIds[]=softwareTest")).ShouldBeEmpty();
        (await IdsAsync("testKinds[]=other&testKinds[]=own")).ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(TestTypeFilter_MatchesAPublishedEvidenceOfTheProcedure_NotAnUntestedEntry))]
    [Trait("Invariant", "DIR-01")]
    public async Task TestTypeFilter_MatchesAPublishedEvidenceOfTheProcedure_NotAnUntestedEntry()
    {
        var softwareTest = await PublishAsync(APublishedEntry().WithProcedureEvidence("softwareTest"), "A Softwaretest");
        var bikWeb = await PublishAsync(AVendorPublication().WithProcedureEvidence("bikWeb"), "B BIK");
        await PublishAsync(APublishedEntry().NotTested(), "C nicht geprüft");

        (await IdsAsync("testTypeIds[]=softwareTest")).ShouldBe([softwareTest]);
        (await IdsAsync("testTypeIds[]=softwareTest&testTypeIds[]=bikWeb")).ShouldBe([softwareTest, bikWeb]);
        (await IdsAsync("testTypeIds[]=pdfTest")).ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(TestKinds_OtherAndOwn_MatchEvidenceOutsideTheProceduresAsAlternatives))]
    [Trait("Invariant", "DIR-01")]
    public async Task TestKinds_OtherAndOwn_MatchEvidenceOutsideTheProceduresAsAlternatives()
    {
        var other = await PublishAsync(APublishedEntry().WithEvidenceOfKind(TestKind.Other), "A andere Prüfung");
        var own = await PublishAsync(AVendorPublication().WithEvidenceOfKind(TestKind.Own), "B eigene Prüfung");
        var procedure = await PublishAsync(APublishedEntry().WithProcedureEvidence("softwareTest"), "C Softwaretest");

        (await IdsAsync("testKinds[]=other")).ShouldBe([other]);
        (await IdsAsync("testKinds[]=own")).ShouldBe([own]);
        (await IdsAsync("testKinds[]=own&testTypeIds[]=softwareTest")).ShouldBe([own, procedure]);
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(Filters_MetOnlyByDifferentEntriesOfAProduct_DoNotListIt))]
    [Trait("Invariant", "DIR-01")]
    public async Task Filters_MetOnlyByDifferentEntriesOfAProduct_DoNotListIt()
    {
        // Owner decision S7-25 6 (a): one visible entry meets every filter that is set.
        var product = ASoftwareProduct().Named("Zwei Einträge").Build();
        await StoreAsync(product);
        await StoreAsync(APublishedEntry().About(product).InContext(["web"], ["hr"]).WithProcedureEvidence("softwareTest").Build().RowsWithoutProduct);
        await StoreAsync(AVendorPublication().About(product).InContext(["softwareOpen"], []).WithProcedureEvidence("bikWeb").Build().RowsWithoutProduct);

        (await IdsAsync("appTypeIds[]=softwareOpen&testTypeIds[]=softwareTest")).ShouldBeEmpty();
        (await IdsAsync("useCase=hr&channel=vendorOrAuditor")).ShouldBeEmpty();
        (await IdsAsync("appTypeIds[]=softwareOpen&testTypeIds[]=bikWeb")).ShouldBe([product.Id]);
        (await IdsAsync("useCase=hr&testTypeIds[]=softwareTest&channel=independent")).ShouldBe([product.Id]);
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(ChannelFilter_EachChannel_ListsTheProductsWithAnEntryInIt))]
    [Trait("Invariant", "DIR-01")]
    public async Task ChannelFilter_EachChannel_ListsTheProductsWithAnEntryInIt()
    {
        var vendor = await PublishAsync(AVendorPublication(), "A Anbieter");
        var independent = await PublishAsync(APublishedEntry(), "B unabhängig");
        var report = await PublishAsync(AnExperienceReport(), "C Bericht");

        (await IdsAsync("channel=vendorOrAuditor")).ShouldBe([vendor]);
        (await IdsAsync("channel=independent")).ShouldBe([independent, report]);
        (await IdsAsync("channel=")).ShouldBe([vendor, independent, report]);
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(HiddenEntries_RestrictedOrWithdrawn_NeitherListNorCount_ReportedOnesStay))]
    [Trait("Invariant", "DIR-01")]
    public async Task HiddenEntries_RestrictedOrWithdrawn_NeitherListNorCount_ReportedOnesStay()
    {
        // Owner decision S7-25 3 (a): flagged and under review stay visible, restricted and withdrawn are hidden.
        var withdrawnOnly = ASoftwareProduct().Named("Nur zurückgezogen").Build();
        var mixed = ASoftwareProduct().Named("Gemischt").Build();
        await StoreAsync(withdrawnOnly, mixed);
        var withdrawn = APublishedEntry().About(withdrawnOnly).Build();
        var restricted = APublishedEntry().About(mixed).Build();
        var flagged = APublishedEntry().About(mixed).Build();
        var underReview = AVendorPublication().About(mixed).Build();
        await StoreAsync([.. withdrawn.RowsWithoutProduct, .. restricted.RowsWithoutProduct, .. flagged.RowsWithoutProduct, .. underReview.RowsWithoutProduct]);
        await SetStateAsync(withdrawn.Entry.Id, EntryState.Withdrawn);
        await SetStateAsync(restricted.Entry.Id, EntryState.Restricted);
        await SetStateAsync(flagged.Entry.Id, EntryState.Flagged);
        await SetStateAsync(underReview.Entry.Id, EntryState.UnderReview);

        var result = await SearchAsync("");

        result.Items.Select(i => i.Id).ShouldBe([mixed.Id]);
        result.Items[0].IndependentEntryCount.ShouldBe(1);
        result.Items[0].VendorEntryCount.ShouldBe(1);
        result.Total.ShouldBe(1);
    }

    [Fact(DisplayName = "INV:DIR-01 INV:PUB-07 " + nameof(MergedProduct_IsNeverListed_AndItsEntriesCountForItsTarget))]
    [Trait("Invariant", "DIR-01")]
    [Trait("Invariant", "PUB-07")]
    public async Task MergedProduct_IsNeverListed_AndItsEntriesCountForItsTarget()
    {
        // Owner decision S7-25 4 (b), S8-22b: a duplicate is not listed; its entries are the target's for every count and filter.
        var target = ASoftwareProduct().Named("Ziel").Build();
        var duplicate = ASoftwareProduct().Named("Ziel Duplikat").Build();
        var onlyThroughDuplicate = ASoftwareProduct().Named("Zielscheibe").Build();
        var itsDuplicate = ASoftwareProduct().Named("Doppelt").Build();
        duplicate.MergeInto(target);
        itsDuplicate.MergeInto(onlyThroughDuplicate);
        await StoreAsync(target, duplicate, onlyThroughDuplicate, itsDuplicate);
        await StoreAsync(APublishedEntry().About(target).InContext(["web"], []).PublishedAt(Day1).Build().RowsWithoutProduct);
        await StoreAsync(AVendorPublication().About(duplicate).InContext(["mobileOpen"], ["hr"]).PublishedAt(Day1.AddDays(3)).Build().RowsWithoutProduct);
        await StoreAsync(AnExperienceReport().About(itsDuplicate).PublishedAt(Day1.AddDays(1)).Build().RowsWithoutProduct);

        var listed = (await SearchAsync("q=ziel")).Items;
        listed.Select(i => i.Id).ShouldBe([target.Id, onlyThroughDuplicate.Id]);
        listed[0].ShouldSatisfyAllConditions(
            i => i.Name.ShouldBe("Ziel"),
            i => i.VendorEntryCount.ShouldBe(1),
            i => i.IndependentEntryCount.ShouldBe(1),
            i => i.LastPublishedAt.ShouldBe(Day1.AddDays(3)),
            i => i.AppTypes.Select(a => a.Id).ShouldBe(["web", "mobileOpen"], ignoreOrder: true));

        // A product whose only visible entry is its duplicate's is listed, with that entry.
        listed[1].ReportCount.ShouldBe(1);
        // A filter only the duplicate's entry meets finds the target, and counts the entry for the use case.
        var byUseCase = (await SearchAsync("useCase=hr")).Items.ShouldHaveSingleItem();
        byUseCase.Id.ShouldBe(target.Id);
        byUseCase.UseCaseEntryCount.ShouldBe(1);
        // The name of a duplicate is not searched: the directory knows the product by its target's name.
        (await IdsAsync("q=doppelt")).ShouldBeEmpty();
        (await SearchAsync("sort=entries")).Items.Select(i => i.Id).ShouldBe([target.Id, onlyThroughDuplicate.Id]);
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(ResultItem_CountsEveryVisibleEntry_AndNamesItsAppTypesInCatalogOrder))]
    [Trait("Invariant", "DIR-01")]
    public async Task ResultItem_CountsEveryVisibleEntry_AndNamesItsAppTypesInCatalogOrder()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH").Build();
        await StoreAsync(product);
        await StoreAsync(APublishedEntry().About(product).InContext(["web"], ["hr"]).PublishedAt(Day1).Build().RowsWithoutProduct);
        await StoreAsync(APublishedEntry().About(product).InContext(["web"], []).PublishedAt(Day1.AddDays(1)).Build().RowsWithoutProduct);
        await StoreAsync(AVendorPublication().About(product).InContext(["softwareOpen", "web"], []).PublishedAt(Day1.AddDays(9)).Build().RowsWithoutProduct);
        await StoreAsync(AnExperienceReport().About(product).InContext(["mobileOpen"], []).PublishedAt(Day1.AddDays(3)).Build().RowsWithoutProduct);

        var withUseCase = (await SearchAsync("useCase=hr")).Items.ShouldHaveSingleItem();
        var without = (await SearchAsync("")).Items.ShouldHaveSingleItem();

        IReadOnlyList<DirectoryValueName> same = [];
        (withUseCase with { AppTypes = same }).ShouldBe(
            without with { AppTypes = same, UseCaseEntryCount = 1 }, "the counts cover every visible entry, not only the matching one");
        withUseCase.AppTypes.ShouldBe(without.AppTypes);
        without.ShouldSatisfyAllConditions(
            i => i.Name.ShouldBe("Beispiel Office"),
            i => i.Vendor.ShouldBe("Beispiel GmbH"),
            i => i.VendorEntryCount.ShouldBe(1),
            i => i.IndependentEntryCount.ShouldBe(2),
            i => i.ReportCount.ShouldBe(1),
            i => i.LastPublishedAt.ShouldBe(Day1.AddDays(9)),
            i => i.UseCaseEntryCount.ShouldBeNull(),
            i => i.AppTypes.ShouldBe([
                new DirectoryValueName("web", "Website oder Webanwendung"),
                new DirectoryValueName("softwareOpen", "Software (offen)"),
                new DirectoryValueName("mobileOpen", "Mobile Anwendung (offen)")]));
    }

    [Fact(DisplayName = "INV:DIR-01 " + nameof(ResultItem_Republished_CountsOnceWithTheDateOfTheCurrentVersion))]
    [Trait("Invariant", "DIR-01")]
    public async Task ResultItem_Republished_CountsOnceWithTheDateOfTheCurrentVersion()
    {
        var builder = APublishedEntry().InContext(["web"], ["hr"]).PublishedAt(Day1);
        var first = builder.Build();
        var second = APublishedEntry().InContext(["softwareOpen"], []).BuildNextVersion(first, 2, Day1.AddDays(5));
        first.Entry.ShowVersion(second);
        await StoreAsync([.. first.Rows, second]);

        var item = (await SearchAsync("")).Items.ShouldHaveSingleItem();

        item.IndependentEntryCount.ShouldBe(1);
        item.LastPublishedAt.ShouldBe(Day1.AddDays(5));
        item.AppTypes.Select(a => a.Id).ShouldBe(["softwareOpen"]);
        (await IdsAsync("useCase=hr")).ShouldBeEmpty("only the current version's context counts");
    }

    // ---- Search text and paging (R-DIR-01, R-DIR-06) ------------------------------------------

    [Fact]
    public async Task Search_NameOrVendor_IsFoundWithoutCaseAndWhiteSpaceDifferences()
    {
        var office = await PublishAsync(APublishedEntry(), "Beispiel Office", "Beispiel GmbH");
        var other = await PublishAsync(APublishedEntry(), "Zeiterfassung Kontor", "Andere Software AG");

        (await IdsAsync("q=BEISPIEL")).ShouldBe([office]);
        (await IdsAsync("q=" + Uri.EscapeDataString("  andere   SOFTWARE "))).ShouldBe([other]);
        (await IdsAsync("q=kontor")).ShouldBe([other]);
        (await IdsAsync("q=gibt es nicht")).ShouldBeEmpty();
        (await IdsAsync("q=" + Uri.EscapeDataString("   "))).ShouldBe([office, other]);
    }

    [Fact]
    public async Task Search_LikeWildcards_AreTakenLiterally()
    {
        var percent = await PublishAsync(APublishedEntry(), "100% Office");
        var underscore = await PublishAsync(APublishedEntry(), "Akte_Plus");
        await PublishAsync(APublishedEntry(), "Akte Plus 100");

        (await IdsAsync("q=" + Uri.EscapeDataString("%"))).ShouldBe([percent]);
        (await IdsAsync("q=" + Uri.EscapeDataString("e_p"))).ShouldBe([underscore]);
        (await IdsAsync("q=" + Uri.EscapeDataString("\\"))).ShouldBeEmpty();
    }

    [Fact]
    public async Task Paging_TwentyThreeProducts_GivesTwentyThenThreeThenNone()
    {
        for (var i = 0; i < 23; i++)
        {
            await StoreAsync(APublishedEntry().About(ASoftwareProduct().Named($"Produkt {i:00}").Build()).Build().Rows);
        }

        var first = await SearchAsync("");
        var second = await SearchAsync("page=2");
        var third = await SearchAsync("page=3&pageSize=20");
        var small = await SearchAsync("page=2&pageSize=5");

        first.ShouldSatisfyAllConditions(r => r.Total.ShouldBe(23), r => r.Page.ShouldBe(1), r => r.PageSize.ShouldBe(20), r => r.Items.Count.ShouldBe(20));
        second.Items.Select(i => i.Name).ShouldBe(["Produkt 20", "Produkt 21", "Produkt 22"]);
        third.ShouldSatisfyAllConditions(r => r.Total.ShouldBe(23), r => r.Items.ShouldBeEmpty());
        small.Items.Select(i => i.Name).ShouldBe(["Produkt 05", "Produkt 06", "Produkt 07", "Produkt 08", "Produkt 09"]);
    }

    // ---- DIR-02: the three sorts, refused values and exclusions -------------------------------

    [Fact(DisplayName = "INV:DIR-02 " + nameof(Sort_NameRecentEntries_OrderAsNamed))]
    [Trait("Invariant", "DIR-02")]
    public async Task Sort_NameRecentEntries_OrderAsNamed()
    {
        // „Alpha“: one entry, oldest. „Beta“: three entries, middle. „Gamma“: two entries, newest.
        var alpha = await PublishAsync(APublishedEntry().PublishedAt(Day1), "Alpha");
        var beta = ASoftwareProduct().Named("Beta").Build();
        var gamma = ASoftwareProduct().Named("gamma").Build();
        await StoreAsync(beta, gamma);
        await StoreAsync(APublishedEntry().About(beta).PublishedAt(Day1.AddDays(2)).Build().RowsWithoutProduct);
        await StoreAsync(AVendorPublication().About(beta).PublishedAt(Day1.AddDays(3)).Build().RowsWithoutProduct);
        await StoreAsync(AnExperienceReport().About(beta).PublishedAt(Day1.AddDays(1)).Build().RowsWithoutProduct);
        await StoreAsync(APublishedEntry().About(gamma).PublishedAt(Day1.AddDays(5)).Build().RowsWithoutProduct);
        await StoreAsync(AnExperienceReport().About(gamma).PublishedAt(Day1.AddDays(4)).Build().RowsWithoutProduct);

        (await IdsAsync("")).ShouldBe([alpha, beta.Id, gamma.Id]);
        (await IdsAsync("sort=name")).ShouldBe([alpha, beta.Id, gamma.Id]);
        (await IdsAsync("sort=recent")).ShouldBe([gamma.Id, beta.Id, alpha]);
        (await IdsAsync("sort=entries")).ShouldBe([beta.Id, gamma.Id, alpha]);
    }

    [Theory(DisplayName = "INV:DIR-02 " + nameof(Sort_AnyOtherValue_Returns400))]
    [Trait("Invariant", "DIR-02")]
    [InlineData("fulfillment")]
    [InlineData("fulfilment")]
    [InlineData("matching")]
    [InlineData("score")]
    [InlineData("rating")]
    [InlineData("documentation")]
    [InlineData("Name")]
    [InlineData("name,recent")]
    [InlineData("-recent")]
    public async Task Sort_AnyOtherValue_Returns400(string sort)
    {
        await PublishAsync(APublishedEntry(), "Ein Produkt");
        using var client = CreateClient();

        using var response = await client.GetAsync($"{SearchPath}?sort={Uri.EscapeDataString(sort)}", Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.Deviations(HttpStatusCode.BadRequest, TypeUri(ProblemTypes.Validation), requireErrors: true).ShouldBeEmpty();
        problem.ErrorKeys.ShouldBe(["sort"]);
    }

    [Theory(DisplayName = "INV:DIR-02 " + nameof(ExcludedCombination_Returns400SelectionExcluded))]
    [Trait("Invariant", "DIR-02")]
    [InlineData("useCase=hr&appTypeIds[]=hardware", "appTypeIds[0]")]
    [InlineData("appTypeIds[]=softwareOpen&appTypeIds[]=web&testTypeIds[]=appTest", "testTypeIds[0]")]
    [InlineData("useCase=databaseApplication&testTypeIds[]=softwareTest&testTypeIds[]=appTest", "testTypeIds[1]")]
    public async Task ExcludedCombination_Returns400SelectionExcluded(string query, string errorKey)
    {
        using var client = CreateClient();

        using var response = await client.GetAsync($"{SearchPath}?{query}", Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.Deviations(HttpStatusCode.BadRequest, TypeUri(ProblemTypes.SelectionExcluded), requireErrors: true).ShouldBeEmpty();
        problem.ErrorKeys.ShouldBe([errorKey]);
    }

    [Theory]
    [InlineData("useCase=gibtEsNicht", "useCase")]
    [InlineData("appTypeIds[]=web&appTypeIds[]=gibtEsNicht", "appTypeIds[1]")]
    [InlineData("testTypeIds[]=gibtEsNicht", "testTypeIds[0]")]
    [InlineData("testKinds[]=procedure", "testKinds[0]")]
    [InlineData("channel=both", "channel")]
    [InlineData("hasReport=true&channel=Independent", "channel")]
    [InlineData("page=0", "page")]
    [InlineData("page=eins", "page")]
    [InlineData("pageSize=21", "pageSize")]
    [InlineData("pageSize=0", "pageSize")]
    [InlineData("sort=name&sort=recent", "sort")]
    [InlineData("useCase=hr&useCase=payroll", "useCase")]
    [InlineData("q=Beispiel%00Office", "q")] // #528: PostgreSQL stores no U+0000, so never a 500
    public async Task UnreadableParameter_Returns400WithItsField(string query, string errorKey)
    {
        using var client = CreateClient();

        using var response = await client.GetAsync($"{SearchPath}?{query}", Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.Deviations(HttpStatusCode.BadRequest, TypeUri(ProblemTypes.Validation), requireErrors: true).ShouldBeEmpty();
        problem.ErrorKeys.ShouldBe([errorKey]);
    }

    [Fact]
    public async Task SearchText_LongerThanAProductName_Returns400()
    {
        using var client = CreateClient();

        using var tooLong = await client.GetAsync($"{SearchPath}?q={new string('a', 201)}", Cancellation);
        using var longest = await client.GetAsync($"{SearchPath}?q={new string('a', 200)}", Cancellation);

        (await ProblemResponse.ReadAsync(tooLong, Cancellation)).ErrorKeys.ShouldBe(["q"]);
        longest.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    // ---- TEN-04, API-06 and the facts-only answer ----------------------------------------------

    [Fact(DisplayName = "INV:TEN-04 " + nameof(Search_Anonymous_IsPublicAndCachedWithAnETagThatChangesWithTheData))]
    [Trait("Invariant", "TEN-04")]
    public async Task Search_Anonymous_IsPublicAndCachedWithAnETagThatChangesWithTheData()
    {
        await PublishAsync(APublishedEntry(), "Ein Produkt");
        using var client = CreateClient();

        using var first = await client.GetAsync($"{SearchPath}?appTypeIds[]=web", Cancellation);
        var etag = first.Headers.ETag.ShouldNotBeNull();
        using var revalidated = await SendAsync(client, $"{SearchPath}?appTypeIds[]=web", etag.Tag);
        await PublishAsync(APublishedEntry(), "Noch ein Produkt");
        using var changed = await SendAsync(client, $"{SearchPath}?appTypeIds[]=web", etag.Tag);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        first.Headers.CacheControl.ShouldNotBeNull().ShouldSatisfyAllConditions(
            c => c.Public.ShouldBeTrue(),
            c => c.MaxAge.ShouldBe(TimeSpan.FromHours(1)),
            c => c.MustRevalidate.ShouldBeTrue(),
            c => c.NoStore.ShouldBeFalse());
        first.Headers.Contains("Set-Cookie").ShouldBeFalse();
        revalidated.StatusCode.ShouldBe(HttpStatusCode.NotModified);
        changed.StatusCode.ShouldBe(HttpStatusCode.OK);
        changed.Headers.ETag.ShouldNotBeNull().ShouldNotBe(etag);
    }

    [Fact(DisplayName = "INV:TEN-04 " + nameof(Search_Refused_CarriesNoStore))]
    [Trait("Invariant", "TEN-04")]
    public async Task Search_Refused_CarriesNoStore()
    {
        using var client = CreateClient();

        using var response = await client.GetAsync($"{SearchPath}?sort=fulfillment", Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue();
    }

    [Theory(DisplayName = "INV:API-06 " + nameof(Search_AnyAcceptLanguage_AnswersInGermanAndVariesByIt))]
    [Trait("Invariant", "API-06")]
    [InlineData(null)]
    [InlineData("de")]
    [InlineData("en")]
    [InlineData("en-US,en;q=0.9")]
    [InlineData("fr")]
    public async Task Search_AnyAcceptLanguage_AnswersInGermanAndVariesByIt(string? acceptLanguage)
    {
        await PublishAsync(APublishedEntry().InContext(["web"], []), "Ein Produkt");
        using var client = CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, SearchPath);
        if (acceptLanguage is not null)
        {
            request.Headers.TryAddWithoutValidation("Accept-Language", acceptLanguage);
        }

        using var response = await client.SendAsync(request, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentLanguage.ShouldBe(["de"]);
        response.Headers.Vary.ShouldContain("Accept-Language");
        var item = (await ReadAsync(response)).Items.ShouldHaveSingleItem();
        item.AppTypes.ShouldBe([new DirectoryValueName("web", "Website oder Webanwendung")]);
    }

    [Fact]
    public async Task ResultItem_Serialised_HoldsTheAgreedFactsAndNothingElse()
    {
        // SPEC R-DIR-05, Handoff §4.9: no tested ratio, no fulfilment number, no organisation or user.
        await PublishAsync(APublishedEntry().InContext(["web"], ["hr"]), "Ein Produkt", "Ein Anbieter");
        using var client = CreateClient();

        using var response = await client.GetAsync($"{SearchPath}?useCase=hr", Cancellation);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));

        json.RootElement.EnumerateObject().Select(p => p.Name).ShouldBe(["total", "page", "pageSize", "items"]);
        var item = json.RootElement.GetProperty("items").EnumerateArray().ShouldHaveSingleItem();
        item.EnumerateObject().Select(p => p.Name).ShouldBe([
            "id", "name", "vendor", "appTypes", "vendorEntryCount", "independentEntryCount", "reportCount",
            "lastPublishedAt", "useCaseEntryCount"]);
        item.GetProperty("appTypes").EnumerateArray().ShouldHaveSingleItem()
            .EnumerateObject().Select(p => p.Name).ShouldBe(["id", "name"]);
    }

    [Fact]
    public async Task Search_EmptyDirectory_AnswersNoProduct()
    {
        var result = await SearchAsync("");

        result.ShouldSatisfyAllConditions(r => r.Total.ShouldBe(0), r => r.Items.ShouldBeEmpty());
    }

    // ---- Helpers -----------------------------------------------------------------------------

    /// <summary>Stores <paramref name="entry"/> about a new product named <paramref name="name"/> and returns the product id.</summary>
    private async Task<Guid> PublishAsync(PublishedEntryBuilder entry, string name, string? vendor = null)
    {
        var product = ASoftwareProduct().Named(name).ByVendor(vendor).Build();
        await StoreAsync(entry.About(product).Build().Rows);
        return product.Id;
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

    private async Task<IReadOnlyList<Guid>> IdsAsync(string query) =>
        [.. (await SearchAsync(query)).Items.Select(i => i.Id)];

    private async Task<DirectorySearchResponse> SearchAsync(string query)
    {
        using var client = CreateClient();
        using var response = await client.GetAsync($"{SearchPath}?{query}", Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        return await ReadAsync(response);
    }

    private static async Task<DirectorySearchResponse> ReadAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<DirectorySearchResponse>(JsonSerializerOptions.Web, Cancellation)).ShouldNotBeNull();

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string path, string ifNoneMatch)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.TryAddWithoutValidation("If-None-Match", ifNoneMatch);
        return await client.SendAsync(request, Cancellation);
    }

    private string TypeUri(string name) =>
        $"{Api.Factory.Services.GetRequiredService<IConfiguration>()["ProblemTypes:BaseUri"]}/problems/{name}";
}
