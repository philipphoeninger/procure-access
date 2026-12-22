// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Configurator.Domain;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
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
/// The entry detail <c>GET /api/v1/directory/entries/{id}</c> and the comparison of published
/// statements with a criteria list of the caller's organisation (<c>?configurationId=</c> on the
/// entries of a product and on the entry detail) against PostgreSQL (S7-27b; ARCHITECTURE §4.4
/// Flow C, §7.2, §7.3; SPEC R-ENT-04, R-ENT-09): the comparison is authenticated, never cached and
/// answers 404 for another organisation's list (TEN-03); the two-signal contracts hold in the
/// compared variant; „Damals nicht im Katalog“ is its own value across catalog releases (CAT-04);
/// procedure criteria are answered from the evidences and never counted (CAT-17).
/// </summary>
public sealed partial class DirectoryComparisonTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string ProductsPath = "/api/v1/directory/products";

    private const string EntriesPath = "/api/v1/directory/entries";

    private static readonly string[] CountNames =
        ["fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable", "unknown", "notCovered"];

    private static readonly string[] EntryFields =
    [
        "id", "channel", "originKind", "contributor", "version", "publishedAt", "catalogRelease", "wasTested",
        "ageInMonths", "isStale", "documentation", "fulfillment", "context", "procedureAnswers",
    ];

    private static readonly string[] DetailFields = ["product", "entry", "isCurrentVersion", "versions", "assessments", "comparison"];

    private static readonly string[] AssessmentFields = ["criterionRevisionId", "number", "title", "plainLanguageTitle", "value", "note"];

    private Tenants _tenants = null!;
    private ContributorProfile _institution = null!;
    private ContributorProfile _individual = null!;
    private ContributorProfile _vendor = null!;
    private Dictionary<string, CatalogCriterionTitle> _t1 = null!;
    private Dictionary<string, CatalogCriterionTitle> _t2 = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);

        var now = Clock.GetUtcNow();
        _tenants = Tenants.Build(now);
        // The accounts first: organisations and memberships reference them (foreign keys, S6-10b).
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: true))]);
        _institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        _individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        _vendor = ContributorProfile.Create("Beispiel Software", ContributorKind.Vendor, now);
        await StoreAsync([.. _tenants.Entities, _institution, _individual, _vendor]);

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>();
        _t1 = (await titles.GetAsync(MiniCatalog.T1Version, Cancellation)).ShouldNotBeNull().ToDictionary(c => c.Key);
        _t2 = (await titles.GetAsync(MiniCatalog.T2Version, Cancellation)).ShouldNotBeNull().ToDictionary(c => c.Key);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- TEN-03: who gets the comparison ----------------------------------------------------------

    public static TheoryData<string?, HttpStatusCode> Callers => new()
    {
        { TestUsers.OwnerA.Name, HttpStatusCode.OK },
        { TestUsers.EditorA.Name, HttpStatusCode.OK },
        { TestUsers.ReaderA.Name, HttpStatusCode.OK },
        { TestUsers.OwnerB.Name, HttpStatusCode.NotFound },
        { TestUsers.Member.Name, HttpStatusCode.NotFound },
        { null, HttpStatusCode.Unauthorized },
    };

    [Theory(DisplayName = "INV:TEN-03 " + nameof(Comparison_ListOfOrganisationA_OnlyItsMembersGetItAndNobodyGetsItCached))]
    [Trait("Invariant", "TEN-03")]
    [MemberData(nameof(Callers))]
    public async Task Comparison_ListOfOrganisationA_OnlyItsMembersGetItAndNobodyGetsItCached(string? user, HttpStatusCode expected)
    {
        var entry = await AnEntryAsync();
        var list = await AListAsync(_tenants.A.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels);
        using var client = CreateClient(user is null ? null : TestUsers.ByName[user]);

        foreach (var path in new[]
        {
            $"{ProductsPath}/{entry.Product.Id}/entries?configurationId={list.Id}",
            $"{EntriesPath}/{entry.Entry.Id}?configurationId={list.Id}",
        })
        {
            using var response = await client.GetAsync(path, Cancellation);
            var body = await response.Content.ReadAsStringAsync(Cancellation);

            response.StatusCode.ShouldBe(expected, $"{path} {body}");
            response.Headers.CacheControl.ShouldNotBeNull().ShouldSatisfyAllConditions(
                c => c.NoStore.ShouldBeTrue(path),
                c => c.Public.ShouldBeFalse(path));
            response.Headers.ETag.ShouldBeNull(path);
            if (expected != HttpStatusCode.OK)
            {
                // A refusal says nothing about the list: not its name, not that it exists.
                body.ShouldNotContain(list.Name);
                body.ShouldNotContain("fulfillment");
            }
        }
    }

    [Fact(DisplayName = "INV:TEN-03 " + nameof(Comparison_ListOfAnotherOrganisation_AnswersExactlyLikeAListThatDoesNotExist))]
    [Trait("Invariant", "TEN-03")]
    public async Task Comparison_ListOfAnotherOrganisation_AnswersExactlyLikeAListThatDoesNotExist()
    {
        // The IDOR case of the architecture review: a member of B names a list of A.
        var entry = await AnEntryAsync();
        var listOfA = await AListAsync(_tenants.A.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels);
        var listOfB = await AListAsync(_tenants.B.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels);
        using var ownerB = CreateClient(TestUsers.OwnerB);

        foreach (var path in new[] { $"{ProductsPath}/{entry.Product.Id}/entries", $"{EntriesPath}/{entry.Entry.Id}" })
        {
            using var foreign = await ownerB.GetAsync($"{path}?configurationId={listOfA.Id}", Cancellation);
            using var missing = await ownerB.GetAsync($"{path}?configurationId={Guid.NewGuid()}", Cancellation);
            using var own = await ownerB.GetAsync($"{path}?configurationId={listOfB.Id}", Cancellation);

            foreign.StatusCode.ShouldBe(HttpStatusCode.NotFound, "404, not 403: the list does not exist for the caller");
            missing.StatusCode.ShouldBe(HttpStatusCode.NotFound);
            (await ProblemWithoutTraceAsync(foreign)).ShouldBe(await ProblemWithoutTraceAsync(missing));
            own.StatusCode.ShouldBe(HttpStatusCode.OK, "the control: B compares with its own list");
        }
    }

    [Fact(DisplayName = "INV:TEN-03 " + nameof(Comparison_ParameterPresent_IsNeverThePublicAnswerWhateverItsValue))]
    [Trait("Invariant", "TEN-03")]
    public async Task Comparison_ParameterPresent_IsNeverThePublicAnswerWhateverItsValue()
    {
        var entry = await AnEntryAsync();
        var list = await AListAsync(_tenants.A.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels);
        using var anonymous = CreateClient();
        using var owner = CreateClient(TestUsers.OwnerA);

        foreach (var path in new[] { $"{ProductsPath}/{entry.Product.Id}/entries", $"{EntriesPath}/{entry.Entry.Id}" })
        {
            foreach (var query in new[] { "configurationId=", "configurationId=nope", $"CONFIGURATIONID={list.Id}", $"configurationId={list.Id}&configurationId={list.Id}" })
            {
                using var refused = await anonymous.GetAsync($"{path}?{query}", Cancellation);

                refused.StatusCode.ShouldBe(HttpStatusCode.Unauthorized, query);
                refused.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue(query);
                refused.Headers.ETag.ShouldBeNull(query);
            }

            foreach (var query in new[] { "configurationId=", "configurationId=nope", $"configurationId={list.Id}&configurationId={list.Id}" })
            {
                using var invalid = await owner.GetAsync($"{path}?{query}", Cancellation);

                invalid.StatusCode.ShouldBe(HttpStatusCode.BadRequest, query);
                invalid.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue(query);
                using var problem = JsonDocument.Parse(await invalid.Content.ReadAsStringAsync(Cancellation));
                problem.RootElement.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(["configurationId"]);
            }

            // The control: without the parameter the same path is the public, cached answer.
            using var open = await anonymous.GetAsync(path, Cancellation);
            open.StatusCode.ShouldBe(HttpStatusCode.OK);
            open.Headers.CacheControl.ShouldNotBeNull().Public.ShouldBeTrue();
        }
    }

    // ---- The compared variant: two signals, eight counts ------------------------------------------

    [Fact(DisplayName = "INV:SIG-02 INV:SIG-04 INV:SIG-07 " + nameof(ComparedAnswers_Serialised_KeepTheEightCountsAndNameTheListBesideThem))]
    [Trait("Invariant", "SIG-02")]
    [Trait("Invariant", "SIG-04")]
    [Trait("Invariant", "SIG-07")]
    public async Task ComparedAnswers_Serialised_KeepTheEightCountsAndNameTheListBesideThem()
    {
        var entry = await AnEntryAsync(e => e.WithProcedureEvidence("softwareTest")
            .WithAssessment(_t1[MiniCatalog.Keys.PriorityAllLevels].RevisionId, Fulfillment.Fulfilled, "Laut Prüfbericht."));
        var list = await AListAsync(
            _tenants.A.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels, MiniCatalog.Keys.ProcedureSoftwareTest);
        using var owner = CreateClient(TestUsers.OwnerA);

        using var entries = await JsonAsync(owner, $"{ProductsPath}/{entry.Product.Id}/entries?configurationId={list.Id}");
        using var detail = await JsonAsync(owner, $"{EntriesPath}/{entry.Entry.Id}?configurationId={list.Id}");

        Names(entries.RootElement).ShouldBe(["product", "entries", "experienceReports", "comparison"]);
        Names(detail.RootElement).ShouldBe(DetailFields);
        foreach (var (root, item) in new[]
        {
            (entries.RootElement, entries.RootElement.GetProperty("entries").EnumerateArray().ShouldHaveSingleItem()),
            (detail.RootElement, detail.RootElement.GetProperty("entry")),
        })
        {
            // Owner decision S7-27b 1 (a): the list is named beside the entries, never inside the counts.
            Names(root.GetProperty("comparison")).ShouldBe(["configurationId", "name", "release"]);
            root.GetProperty("comparison").GetProperty("configurationId").GetGuid().ShouldBe(list.Id);
            root.GetProperty("comparison").GetProperty("name").GetString().ShouldBe(list.Name);
            root.GetProperty("comparison").GetProperty("release").GetString().ShouldBe(MiniCatalog.T1Version);

            Names(item).ShouldBe(EntryFields);
            Names(item.GetProperty("fulfillment")).ShouldBe(CountNames);
            var documentation = AllNames(item.GetProperty("documentation"));
            documentation.Intersect(CountNames).ShouldBeEmpty();
            documentation.ShouldNotContain("configurationId");
            Names(item.GetProperty("procedureAnswers").EnumerateArray().ShouldHaveSingleItem())
                .ShouldBe(["criterionRevisionId", "testTypeId", "title", "answer"]);

            var names = AllNames(root);
            names.Where(name => Verdict().IsMatch(name)).ShouldBeEmpty();
            names.Where(name => name.Contains("total", StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty();
        }

        Names(detail.RootElement.GetProperty("assessments").EnumerateArray().ShouldHaveSingleItem()).ShouldBe(AssessmentFields);
    }

    [Fact(DisplayName = "INV:CAT-04 " + nameof(Comparison_ListOfANewerRelease_CountsNotCoveredApartFromUnknownAndBlockade))]
    [Trait("Invariant", "CAT-04")]
    public async Task Comparison_ListOfANewerRelease_CountsNotCoveredApartFromUnknownAndBlockade()
    {
        // The entry is pinned to T.1; the list to T.2, which changed one criterion, renamed one and added one.
        var entry = await AnEntryAsync(e => e
            .WithAssessment(_t1[MiniCatalog.Keys.PriorityAllLevels].RevisionId, Fulfillment.Fulfilled, "Laut Prüfbericht.")
            .WithAssessment(_t1[MiniCatalog.Keys.Changed].RevisionId, Fulfillment.Blockade, "Dialog nicht bedienbar.")
            .WithAssessment(_t1[MiniCatalog.Keys.RenamedOld].RevisionId, Fulfillment.Barrier, "Unter altem Namen eingeschätzt.")
            .WithAssessment(_t1[MiniCatalog.Keys.DefaultOnly].RevisionId, Fulfillment.Unknown)
            // In the entry's scope, but excluded from the list: never counted.
            .WithAssessment(_t1[MiniCatalog.Keys.AudioOnly].RevisionId, Fulfillment.SlightRestriction));
        var list = await AListAsync(
            _tenants.A.Id,
            MiniCatalog.T2Version,
            [
                MiniCatalog.Keys.PriorityAllLevels, MiniCatalog.Keys.PriorityAppTypes, MiniCatalog.Keys.DefaultOnly,
                MiniCatalog.Keys.Changed, MiniCatalog.Keys.RenamedNew, MiniCatalog.Keys.Added,
            ],
            excluded: [MiniCatalog.Keys.AudioOnly]);
        using var reader = CreateClient(TestUsers.ReaderA);

        var entries = await ReadAsync<ProductEntriesResponse>(reader, $"{ProductsPath}/{entry.Product.Id}/entries?configurationId={list.Id}");
        var detail = await ReadAsync<EntryDetailResponse>(reader, $"{EntriesPath}/{entry.Entry.Id}?configurationId={list.Id}");
        var open = await ReadAsync<EntryDetailResponse>(CreateClient(), $"{EntriesPath}/{entry.Entry.Id}");

        // Six criteria of the list: one unknown by a stored row, one unknown because the entry has no
        // row for a criterion its release had, one not covered — three different facts, two counts.
        var expected = new FulfillmentCounts(Fulfilled: 1, 0, 0, Barrier: 1, Blockade: 1, 0, Unknown: 2, NotCovered: 1);
        entries.Entries.ShouldHaveSingleItem().Fulfillment.ShouldBe(expected);
        detail.Entry.Fulfillment.ShouldBe(expected);
        detail.Comparison.ShouldBe(new ComparisonResponse(list.Id, list.Name, MiniCatalog.T2Version));
        detail.Entry.CatalogRelease.ShouldBe(MiniCatalog.T1Version);

        // The table lists the list's criteria in the order of its release, named as that release names them.
        var inListOrder = _t2.Values.Where(c => detail.Assessments!.Any(a => a.CriterionRevisionId == c.RevisionId)).ToList();
        detail.Assessments.ShouldNotBeNull().Select(a => a.CriterionRevisionId).ShouldBe(_t2.Values
            .Where(c => inListOrder.Contains(c)).Select(c => c.RevisionId));
        var rows = detail.Assessments.ToDictionary(a => a.Number!);
        rows.Keys.ShouldBe(
            [
                MiniCatalog.Keys.PriorityAllLevels, MiniCatalog.Keys.PriorityAppTypes, MiniCatalog.Keys.DefaultOnly,
                MiniCatalog.Keys.Changed, MiniCatalog.Keys.RenamedNew, MiniCatalog.Keys.Added,
            ],
            ignoreOrder: true);
        (rows[MiniCatalog.Keys.PriorityAllLevels].Value, rows[MiniCatalog.Keys.PriorityAllLevels].Note).ShouldBe(("fulfilled", "Laut Prüfbericht."));
        (rows[MiniCatalog.Keys.Changed].Value, rows[MiniCatalog.Keys.Changed].Note).ShouldBe(("blockade", "Dialog nicht bedienbar."));
        rows[MiniCatalog.Keys.Changed].CriterionRevisionId.ShouldBe(_t2[MiniCatalog.Keys.Changed].RevisionId);
        (rows[MiniCatalog.Keys.RenamedNew].Value, rows[MiniCatalog.Keys.RenamedNew].Note).ShouldBe(("barrier", "Unter altem Namen eingeschätzt."));
        rows[MiniCatalog.Keys.RenamedNew].Title.ShouldBe(_t2[MiniCatalog.Keys.RenamedNew].Title);
        (rows[MiniCatalog.Keys.DefaultOnly].Value, rows[MiniCatalog.Keys.DefaultOnly].Note).ShouldBe(("unknown", null));
        (rows[MiniCatalog.Keys.PriorityAppTypes].Value, rows[MiniCatalog.Keys.PriorityAppTypes].Note).ShouldBe(("unknown", null));
        (rows[MiniCatalog.Keys.Added].Value, rows[MiniCatalog.Keys.Added].Note).ShouldBe(("notCovered", null));

        // The public view of the same entry: its own five rows, nothing „not covered“.
        open.Comparison.ShouldBeNull();
        open.Entry.Fulfillment.ShouldBe(new FulfillmentCounts(1, SlightRestriction: 1, 0, Barrier: 1, Blockade: 1, 0, Unknown: 1, NotCovered: 0));
        open.Assessments.ShouldNotBeNull().Select(a => a.Value).ShouldNotContain("notCovered");
        open.Assessments.Count.ShouldBe(5);
    }

    // ---- CAT-17: procedure criteria -----------------------------------------------------------------

    [Fact(DisplayName = "INV:CAT-17 " + nameof(Comparison_ProcedureCriteriaOfTheList_AreAnsweredFromTheEvidencesAndNeverCounted))]
    [Trait("Invariant", "CAT-17")]
    public async Task Comparison_ProcedureCriteriaOfTheList_AreAnsweredFromTheEvidencesAndNeverCounted()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        await StoreAsync(product);
        var requirement = _t1[MiniCatalog.Keys.PriorityAllLevels];
        var tested = AVendorPublication().PublishedBy(_vendor.Id).About(product).InContext(["web"], [])
            .WithProcedureEvidence("softwareTest").WithEvidenceOfKind(TestKind.Own)
            .WithAssessment(requirement.RevisionId, Fulfillment.Fulfilled).Build();
        var untested = APublishedEntry().PublishedBy(_institution.Id).About(product).NotTested()
            .WithAssessment(requirement.RevisionId, Fulfillment.Barrier).Build();
        await StoreAsync([.. tested.RowsWithoutProduct, .. untested.RowsWithoutProduct]);
        var list = await AListAsync(
            _tenants.A.Id, MiniCatalog.T1Version,
            MiniCatalog.Keys.PriorityAllLevels, MiniCatalog.Keys.ProcedureSoftwareTest, MiniCatalog.Keys.ProcedureBikWeb);
        using var editor = CreateClient(TestUsers.EditorA);
        var softwareTest = _t1[MiniCatalog.Keys.ProcedureSoftwareTest];
        var bikWeb = _t1[MiniCatalog.Keys.ProcedureBikWeb];

        var compared = await ReadAsync<ProductEntriesResponse>(editor, $"{ProductsPath}/{product.Id}/entries?configurationId={list.Id}");
        var detail = await ReadAsync<EntryDetailResponse>(editor, $"{EntriesPath}/{tested.Entry.Id}?configurationId={list.Id}");
        var open = await ReadAsync<ProductEntriesResponse>(CreateClient(), $"{ProductsPath}/{product.Id}/entries");

        var entries = compared.Entries.ToDictionary(e => e.Id);
        entries[tested.Entry.Id].ProcedureAnswers.ShouldBe(
        [
            new EntryProcedureAnswerResponse(softwareTest.RevisionId, "softwareTest", softwareTest.Title, "yes"),
            // Tested, but not by this procedure: nothing is stated about it.
            new EntryProcedureAnswerResponse(bikWeb.RevisionId, "bikWeb", bikWeb.Title, "notStated"),
        ]);
        entries[untested.Entry.Id].ProcedureAnswers.ShouldNotBeNull().Select(a => a.Answer).ShouldBe(["no", "no"]);
        detail.Entry.ProcedureAnswers.ShouldBe(entries[tested.Entry.Id].ProcedureAnswers);

        // Three criteria in the list, one of them counted: the two procedure criteria appear in no count and in no row.
        entries[tested.Entry.Id].Fulfillment.ShouldBe(new FulfillmentCounts(Fulfilled: 1, 0, 0, 0, 0, 0, 0, 0));
        entries[untested.Entry.Id].Fulfillment.ShouldBe(new FulfillmentCounts(0, 0, 0, Barrier: 1, 0, 0, 0, 0));
        detail.Assessments.ShouldNotBeNull().Select(a => a.CriterionRevisionId).ShouldBe([requirement.RevisionId]);

        // The public variant derives nothing: it has no list whose procedure criteria it could answer.
        open.Entries.ShouldAllBe(e => e.ProcedureAnswers == null);
    }

    [Fact(DisplayName = "INV:PUB-14 " + nameof(Comparison_VendorEntryWithoutAssessments_HasNoCountsAndNoTableInBothVariants))]
    [Trait("Invariant", "PUB-14")]
    public async Task Comparison_VendorEntryWithoutAssessments_HasNoCountsAndNoTableInBothVariants()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        await StoreAsync(product);
        var bare = AVendorPublication().PublishedBy(_vendor.Id).About(product).InContext(["web"], [])
            .WithProcedureEvidence("softwareTest").WithoutAssessments().Build();
        await StoreAsync(bare.RowsWithoutProduct);
        var list = await AListAsync(
            _tenants.A.Id, MiniCatalog.T2Version, MiniCatalog.Keys.PriorityAllLevels, MiniCatalog.Keys.Added, MiniCatalog.Keys.ProcedureSoftwareTest);
        using var owner = CreateClient(TestUsers.OwnerA);

        using var compared = await JsonAsync(owner, $"{EntriesPath}/{bare.Entry.Id}?configurationId={list.Id}");
        using var entries = await JsonAsync(owner, $"{ProductsPath}/{product.Id}/entries?configurationId={list.Id}");
        using var open = await JsonAsync(CreateClient(), $"{EntriesPath}/{bare.Entry.Id}");

        foreach (var detail in new[] { compared, open })
        {
            // Null, never zeros or a column of „Nicht eingeschätzt“ / „Damals nicht im Katalog“.
            detail.RootElement.GetProperty("entry").GetProperty("fulfillment").ValueKind.ShouldBe(JsonValueKind.Null);
            detail.RootElement.GetProperty("assessments").ValueKind.ShouldBe(JsonValueKind.Null);
            detail.RootElement.GetProperty("entry").GetProperty("wasTested").GetBoolean().ShouldBeTrue();
        }

        entries.RootElement.GetProperty("entries")[0].GetProperty("fulfillment").ValueKind.ShouldBe(JsonValueKind.Null);
        // What the evidences say is still derived.
        compared.RootElement.GetProperty("entry").GetProperty("procedureAnswers")[0].GetProperty("answer").GetString().ShouldBe("yes");
    }

    [Fact(DisplayName = "INV:SIG-14 " + nameof(Comparison_ExperienceReports_AreTheSameAsInThePublicVariant))]
    [Trait("Invariant", "SIG-14")]
    public async Task Comparison_ExperienceReports_AreTheSameAsInThePublicVariant()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        await StoreAsync(product);
        await StoreAsync(AnExperienceReport().PublishedBy(_individual.Id).About(product)
            .WithAssessment(_t1[MiniCatalog.Keys.PriorityAllLevels].RevisionId, Fulfillment.Barrier, "Dialog nicht erreichbar.")
            .Build().RowsWithoutProduct);
        var list = await AListAsync(_tenants.A.Id, MiniCatalog.T2Version, MiniCatalog.Keys.PriorityAllLevels, MiniCatalog.Keys.Added);

        using var compared = await JsonAsync(CreateClient(TestUsers.OwnerA), $"{ProductsPath}/{product.Id}/entries?configurationId={list.Id}");
        using var open = await JsonAsync(CreateClient(), $"{ProductsPath}/{product.Id}/entries");

        // A report is never projected against a list (C33): no counts, no „not covered“, the same item.
        var report = compared.RootElement.GetProperty("experienceReports");
        report.GetRawText().ShouldBe(open.RootElement.GetProperty("experienceReports").GetRawText());
        AllNames(report).Intersect([.. CountNames, "fulfillment", "procedureAnswers", "wasTested"]).ShouldBeEmpty();
        compared.RootElement.GetProperty("entries").GetArrayLength().ShouldBe(0);
    }

    // ---- The entry detail, public --------------------------------------------------------------------

    [Fact(DisplayName = "INV:SIG-03 INV:SIG-04 INV:SIG-07 " + nameof(EntryDetail_Public_ShowsTheEntryItsOwnScopeInCatalogOrderAndItsVersions))]
    [Trait("Invariant", "SIG-03")]
    [Trait("Invariant", "SIG-04")]
    [Trait("Invariant", "SIG-07")]
    public async Task EntryDetail_Public_ShowsTheEntryItsOwnScopeInCatalogOrderAndItsVersions()
    {
        // Stored against the catalog order, to see that the table follows the catalog.
        var entry = await AnEntryAsync(e => e.NotTested()
            .WithAssessment(_t1[MiniCatalog.Keys.DefaultOnly].RevisionId, Fulfillment.Unknown)
            .WithAssessment(_t1[MiniCatalog.Keys.PriorityAllLevels].RevisionId, Fulfillment.Restriction, "Kontrast zu gering."));

        using var json = await JsonAsync(CreateClient(), $"{EntriesPath}/{entry.Entry.Id}");
        var detail = await ReadAsync<EntryDetailResponse>(CreateClient(), $"{EntriesPath}/{entry.Entry.Id}");

        Names(json.RootElement).ShouldBe(DetailFields);
        Names(json.RootElement.GetProperty("product")).ShouldBe(["id", "name", "vendor"]);
        var item = json.RootElement.GetProperty("entry");
        Names(item).ShouldBe(EntryFields);
        item.GetProperty("wasTested").ValueKind.ShouldBe(JsonValueKind.False);
        Names(item.GetProperty("fulfillment")).ShouldBe(CountNames);
        AllNames(item.GetProperty("documentation")).Intersect(CountNames).ShouldBeEmpty();
        item.GetProperty("procedureAnswers").ValueKind.ShouldBe(JsonValueKind.Null);
        json.RootElement.GetProperty("comparison").ValueKind.ShouldBe(JsonValueKind.Null);
        Names(json.RootElement.GetProperty("versions").EnumerateArray().ShouldHaveSingleItem()).ShouldBe(["version", "publishedAt", "isCurrent"]);
        Names(json.RootElement.GetProperty("assessments")[0]).ShouldBe(AssessmentFields);
        AllNames(json.RootElement).Where(name => Verdict().IsMatch(name) || name.Contains("total", StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty();

        var first = _t1[MiniCatalog.Keys.PriorityAllLevels];
        var second = _t1[MiniCatalog.Keys.DefaultOnly];
        detail.ShouldSatisfyAllConditions(
            d => d.Product.ShouldBe(new ProductReference(entry.Product.Id, entry.Product.Name, entry.Product.VendorName)),
            d => d.Entry.Id.ShouldBe(entry.Entry.Id),
            d => d.Entry.Contributor.ShouldBe(new ContributorResponse("Stadt Beispielhausen", "institution")),
            d => d.Entry.Fulfillment.ShouldBe(new FulfillmentCounts(0, 0, Restriction: 1, 0, 0, 0, Unknown: 1, NotCovered: 0)),
            d => d.IsCurrentVersion.ShouldBeTrue(),
            d => d.Versions.ShouldBe([new EntryVersionReference(1, entry.Version.PublishedAt, IsCurrent: true)]),
            d => d.Assessments.ShouldBe(
            [
                new EntryAssessmentResponse(first.RevisionId, first.Number, first.Title, first.PlainLanguageTitle, "restriction", "Kontrast zu gering."),
                new EntryAssessmentResponse(second.RevisionId, second.Number, second.Title, second.PlainLanguageTitle, "unknown", null),
            ]));
    }

    [Fact]
    public async Task EntryDetail_EarlierVersion_StaysReadableIsMarkedAndCanBeCompared()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        await StoreAsync(product);
        var day = Clock.GetUtcNow().AddDays(-40);
        var requirement = _t1[MiniCatalog.Keys.PriorityAllLevels];
        var first = AVendorPublication().PublishedBy(_vendor.Id).About(product).InContext(["web"], []).PublishedAt(day)
            .WithProcedureEvidence("softwareTest").WithAssessment(requirement.RevisionId, Fulfillment.Blockade, "Fassung 1").Build();
        var second = AVendorPublication().NotTested().InContext(["softwareOpen"], [])
            .WithAssessment(requirement.RevisionId, Fulfillment.Fulfilled, "Fassung 2").BuildNextVersion(first, 2, day.AddDays(30));
        first.Entry.ShowVersion(second);
        await StoreAsync([.. first.RowsWithoutProduct, second]);
        var list = await AListAsync(_tenants.A.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels);
        using var anonymous = CreateClient();
        var path = $"{EntriesPath}/{first.Entry.Id}";
        EntryVersionReference[] versions = [new(2, day.AddDays(30), IsCurrent: true), new(1, day, IsCurrent: false)];

        var current = await ReadAsync<EntryDetailResponse>(anonymous, path);
        var earlier = await ReadAsync<EntryDetailResponse>(anonymous, $"{path}?version=1");
        var named = await ReadAsync<EntryDetailResponse>(anonymous, $"{path}?version=2");
        var compared = await ReadAsync<EntryDetailResponse>(CreateClient(TestUsers.OwnerA), $"{path}?version=1&configurationId={list.Id}");

        current.ShouldSatisfyAllConditions(
            d => d.IsCurrentVersion.ShouldBeTrue(),
            d => d.Versions.ShouldBe(versions),
            d => d.Entry.Version.ShouldBe(2),
            d => d.Entry.WasTested.ShouldBeFalse(),
            d => d.Assessments.ShouldNotBeNull().ShouldHaveSingleItem().Note.ShouldBe("Fassung 2"));
        named.ShouldBeEquivalentTo(current);
        earlier.ShouldSatisfyAllConditions(
            d => d.IsCurrentVersion.ShouldBeFalse(),
            d => d.Versions.ShouldBe(versions),
            d => d.Entry.Version.ShouldBe(1),
            d => d.Entry.PublishedAt.ShouldBe(day),
            d => d.Entry.WasTested.ShouldBeTrue(),
            d => d.Entry.Documentation.TestEvidences.ShouldHaveSingleItem().Kind.ShouldBe("procedure"),
            d => d.Entry.Context.ShouldNotBeNull().AppTypes.ShouldHaveSingleItem().Id.ShouldBe("web"),
            d => d.Entry.Fulfillment.ShouldBe(new FulfillmentCounts(0, 0, 0, 0, Blockade: 1, 0, 0, 0)),
            d => d.Assessments.ShouldNotBeNull().ShouldHaveSingleItem().Note.ShouldBe("Fassung 1"));
        // Owner decision S7-27b 3 (a): an earlier version is projected like the current one.
        compared.ShouldSatisfyAllConditions(
            d => d.IsCurrentVersion.ShouldBeFalse(),
            d => d.Comparison.ShouldNotBeNull().ConfigurationId.ShouldBe(list.Id),
            d => d.Entry.Fulfillment.ShouldBe(new FulfillmentCounts(0, 0, 0, 0, Blockade: 1, 0, 0, 0)));

        foreach (var (query, expected) in new[]
        {
            ("version=3", HttpStatusCode.NotFound), ("version=0", HttpStatusCode.BadRequest), ("version=-1", HttpStatusCode.BadRequest),
            ("version=eins", HttpStatusCode.BadRequest), ("version=", HttpStatusCode.BadRequest), ("version=1&version=2", HttpStatusCode.BadRequest),
        })
        {
            using var response = await anonymous.GetAsync($"{path}?{query}", Cancellation);

            response.StatusCode.ShouldBe(expected, query);
            response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue(query);
        }
    }

    [Fact]
    public async Task EntryDetail_UnknownHiddenOrReport_Answers404AlsoForItsVersions_AnEntryOfAMergedProductNamesItsTarget()
    {
        var target = ASoftwareProduct().Named("Ziel").Build();
        var duplicate = ASoftwareProduct().Named("Ziel Duplikat").Build();
        duplicate.MergeInto(target);
        await StoreAsync(target, duplicate);
        var withdrawn = APublishedEntry().PublishedBy(_institution.Id).About(target).Build();
        var restricted = AVendorPublication().PublishedBy(_vendor.Id).About(target).InContext(["web"], []).Build();
        var flagged = APublishedEntry().PublishedBy(_institution.Id).About(target)
            .WithAssessment(_t1[MiniCatalog.Keys.PriorityAllLevels].RevisionId, Fulfillment.Fulfilled).Build();
        var report = AnExperienceReport().PublishedBy(_individual.Id).About(target).WithoutAssessments().Build();
        var ofDuplicate = APublishedEntry().PublishedBy(_institution.Id).About(duplicate)
            .WithAssessment(_t1[MiniCatalog.Keys.PriorityAllLevels].RevisionId, Fulfillment.Barrier).Build();
        await StoreAsync([
            .. withdrawn.RowsWithoutProduct, .. restricted.RowsWithoutProduct, .. flagged.RowsWithoutProduct,
            .. report.RowsWithoutProduct, .. ofDuplicate.RowsWithoutProduct]);
        await SetStateAsync(withdrawn.Entry.Id, EntryState.Withdrawn);
        await SetStateAsync(restricted.Entry.Id, EntryState.Restricted);
        await SetStateAsync(flagged.Entry.Id, EntryState.Flagged);
        var list = await AListAsync(_tenants.A.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels);
        using var anonymous = CreateClient();
        using var owner = CreateClient(TestUsers.OwnerA);

        // Owner decision S7-27b 2 (a): a report has no detail page.
        foreach (var id in new[] { Guid.NewGuid(), withdrawn.Entry.Id, restricted.Entry.Id, report.Entry.Id })
        {
            foreach (var response in new[]
            {
                await anonymous.GetAsync($"{EntriesPath}/{id}", Cancellation),
                await anonymous.GetAsync($"{EntriesPath}/{id}?version=1", Cancellation),
                await owner.GetAsync($"{EntriesPath}/{id}?configurationId={list.Id}", Cancellation),
            })
            {
                using (response)
                {
                    response.StatusCode.ShouldBe(HttpStatusCode.NotFound, id.ToString());
                    response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue();
                }
            }
        }

        // A reported entry stays readable (owner decision S7-25 3 (a)).
        (await ReadAsync<EntryDetailResponse>(anonymous, $"{EntriesPath}/{flagged.Entry.Id}")).Entry.Id.ShouldBe(flagged.Entry.Id);

        // PUB-07, S8-22b: the entry of a merged duplicate is an entry of the target — on its own page and in the
        // comparison of the target, reached by either product id; nothing of the entry is rewritten.
        foreach (var detail in new[]
        {
            await ReadAsync<EntryDetailResponse>(anonymous, $"{EntriesPath}/{ofDuplicate.Entry.Id}"),
            await ReadAsync<EntryDetailResponse>(owner, $"{EntriesPath}/{ofDuplicate.Entry.Id}?configurationId={list.Id}"),
        })
        {
            detail.Product.Id.ShouldBe(target.Id);
            detail.Product.Name.ShouldBe("Ziel");
            detail.Entry.Id.ShouldBe(ofDuplicate.Entry.Id);
        }

        foreach (var productId in new[] { target.Id, duplicate.Id })
        {
            var compared = await ReadAsync<ProductEntriesResponse>(owner, $"{ProductsPath}/{productId}/entries?configurationId={list.Id}");
            compared.Product.Id.ShouldBe(target.Id);
            compared.Entries.Select(e => e.Id).ShouldBe([flagged.Entry.Id, ofDuplicate.Entry.Id], ignoreOrder: true);
            compared.Comparison.ShouldNotBeNull().ConfigurationId.ShouldBe(list.Id);
        }

        await using var directory = new DirectoryDbContext(
            new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);
        (await directory.PublishedEntries.AsNoTracking().SingleAsync(e => e.Id == ofDuplicate.Entry.Id, Cancellation))
            .SoftwareProductId.ShouldBe(duplicate.Id);
    }

    [Theory(DisplayName = "INV:TEN-04 INV:API-06 " + nameof(EntryDetail_Anonymous_IsPublicCachedAndGermanForAnyLanguage))]
    [Trait("Invariant", "TEN-04")]
    [Trait("Invariant", "API-06")]
    [InlineData(null)]
    [InlineData("en-US,en;q=0.9")]
    public async Task EntryDetail_Anonymous_IsPublicCachedAndGermanForAnyLanguage(string? acceptLanguage)
    {
        var entry = await AnEntryAsync();
        var path = $"{EntriesPath}/{entry.Entry.Id}";
        using var client = CreateClient();
        if (acceptLanguage is not null)
        {
            client.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Language", acceptLanguage);
        }

        using var first = await client.GetAsync(path, Cancellation);
        var etag = first.Headers.ETag.ShouldNotBeNull();
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.TryAddWithoutValidation("If-None-Match", etag.Tag);
        using var revalidated = await client.SendAsync(request, Cancellation);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        first.Headers.CacheControl.ShouldNotBeNull().ShouldSatisfyAllConditions(
            c => c.Public.ShouldBeTrue(),
            // The 🔧 age of the entry reads (O-S8-4); its default is checked in CacheHeaderTests.
            c => c.MaxAge.ShouldBe(Api.Factory.Services.GetRequiredService<DirectoryEntrySettings>().CacheAge),
            c => c.MustRevalidate.ShouldBeTrue(),
            c => c.NoStore.ShouldBeFalse());
        first.Headers.Contains("Set-Cookie").ShouldBeFalse();
        first.Content.Headers.ContentLanguage.ShouldBe(["de"]);
        first.Headers.Vary.ShouldContain("Accept-Language");
        revalidated.StatusCode.ShouldBe(HttpStatusCode.NotModified);
    }

    [Fact(DisplayName = "INV:PRV-03 INV:PRV-08 " + nameof(DetailAndComparedAnswers_ContainNoCandidateProfileIdConsentOrOrganisation))]
    [Trait("Invariant", "PRV-03")]
    [Trait("Invariant", "PRV-08")]
    public async Task DetailAndComparedAnswers_ContainNoCandidateProfileIdConsentOrOrganisation()
    {
        var product = ASoftwareProduct().Named("Sentinel Produkt").ByVendor("Muster AG").Build();
        await StoreAsync(product);
        var candidateId = Guid.NewGuid();
        var requirement = _t1[MiniCatalog.Keys.PriorityAllLevels];
        var workspace = APublishedEntry().PublishedBy(_institution.Id).About(product).FromCandidate(candidateId)
            .WithAssessment(requirement.RevisionId, Fulfillment.Fulfilled).Build();
        var vendor = AVendorPublication().PublishedBy(_vendor.Id).About(product).InContext(["web"], [])
            .WithAssessment(requirement.RevisionId, Fulfillment.Fulfilled).Build();
        await StoreAsync([.. workspace.RowsWithoutProduct, .. vendor.RowsWithoutProduct]);
        var consent = vendor.Version.Consent.ShouldNotBeNull();
        var list = await AListAsync(_tenants.A.Id, MiniCatalog.T1Version, MiniCatalog.Keys.PriorityAllLevels);
        using var owner = CreateClient(TestUsers.OwnerA);

        var bodies = new List<string>();
        foreach (var path in new[]
        {
            $"{EntriesPath}/{workspace.Entry.Id}", $"{EntriesPath}/{vendor.Entry.Id}",
            $"{EntriesPath}/{workspace.Entry.Id}?configurationId={list.Id}", $"{EntriesPath}/{vendor.Entry.Id}?configurationId={list.Id}",
            $"{ProductsPath}/{product.Id}/entries?configurationId={list.Id}",
        })
        {
            using var response = await owner.GetAsync(path, Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, path);
            bodies.Add(await response.Content.ReadAsStringAsync(Cancellation));
        }

        var all = string.Join('\n', bodies);
        all.ShouldNotContain(candidateId.ToString(), Case.Insensitive);
        foreach (var id in new[] { _institution.Id, _vendor.Id, _tenants.A.Id, _tenants.B.Id, vendor.Version.ClientRequestId, vendor.Version.Id })
        {
            all.ShouldNotContain(id.ToString(), Case.Insensitive);
        }

        all.ShouldNotContain(TestUsers.OwnerA.Id, Case.Insensitive);
        all.ShouldNotContain(TestUsers.OwnerA.Email, Case.Insensitive);
        all.ShouldNotContain(consent.ConsentGivenBy);
        all.ShouldNotContain(consent.OnBehalfOf);
        all.ShouldNotContain(consent.EvidenceNote.ShouldNotBeNull());
        foreach (var body in bodies)
        {
            using var json = JsonDocument.Parse(body);
            AllNames(json.RootElement).Where(name => Provenance().IsMatch(name)).ShouldBeEmpty();
        }
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    /// <summary>A workspace publication about a new product, published by the institution profile.</summary>
    private async Task<PublishedDirectoryEntry> AnEntryAsync(Func<PublishedEntryBuilder, PublishedEntryBuilder>? shape = null)
    {
        var product = ASoftwareProduct().Named("Beispiel Office").ByVendor("Muster AG").Build();
        var builder = APublishedEntry().PublishedBy(_institution.Id).About(product);
        builder = shape is null
            ? builder.WithAssessment(_t1[MiniCatalog.Keys.PriorityAllLevels].RevisionId, Fulfillment.Fulfilled)
            : shape(builder);
        var entry = builder.Build();
        await StoreAsync(entry.Rows);
        return entry;
    }

    private Task<CriteriaConfiguration> AListAsync(Guid organizationId, string release, params string[] included) =>
        AListAsync(organizationId, release, included, excluded: []);

    /// <summary>A saved criteria list of <paramref name="organizationId"/> on <paramref name="release"/> with the criteria of these keys.</summary>
    private async Task<CriteriaConfiguration> AListAsync(Guid organizationId, string release, string[] included, string[] excluded)
    {
        var titles = release == MiniCatalog.T1Version ? _t1 : _t2;
        var list = CriteriaConfiguration.Create(
            organizationId,
            $"Liste {Guid.NewGuid():N}",
            organizationId == _tenants.A.Id ? TestUsers.OwnerA.Id : TestUsers.OwnerB.Id,
            Clock.GetUtcNow(),
            release,
            null,
            ["web"],
            ["base"],
            [],
            [
                .. included.Select(key => new ConfigurationCriterionDraft(titles[key].RevisionId, PriorityLevel.B)),
                .. excluded.Select(key => new ConfigurationCriterionDraft(titles[key].RevisionId, PriorityLevel.B, IsIncluded: false)),
            ]);
        await StoreAsync(list);
        return list;
    }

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

    private static async Task<T> ReadAsync<T>(HttpClient client, string path)
        where T : class
    {
        using var response = await client.GetAsync(path, Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        return (await response.Content.ReadFromJsonAsync<T>(JsonSerializerOptions.Web, Cancellation)).ShouldNotBeNull();
    }

    private static async Task<JsonDocument> JsonAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path, Cancellation);
        var body = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, body);
        return JsonDocument.Parse(body);
    }

    /// <summary>A problem answer without the trace id, which differs per request.</summary>
    private static async Task<string> ProblemWithoutTraceAsync(HttpResponseMessage response)
    {
        var problem = JsonNode.Parse(await response.Content.ReadAsStringAsync(Cancellation)).ShouldNotBeNull().AsObject();
        problem.Remove("traceId");
        return problem.ToJsonString();
    }

    private static List<string> Names(JsonElement element) => [.. element.EnumerateObject().Select(p => p.Name)];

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

    /// <summary>The pattern of SIG-01 and SIG-02 (TESTING §4.1).</summary>
    [GeneratedRegex("score|rating|percent|overall|average", RegexOptions.IgnoreCase)]
    private static partial Regex Verdict();

    /// <summary>What would lead from a statement to an organisation, an account or a consent (PRV-03, PRV-04, PRV-08).</summary>
    [GeneratedRegex("organi[sz]ation|tenant|member|user|account|email|candidate|consent|profile|project|requestId|hash", RegexOptions.IgnoreCase)]
    private static partial Regex Provenance();
}
