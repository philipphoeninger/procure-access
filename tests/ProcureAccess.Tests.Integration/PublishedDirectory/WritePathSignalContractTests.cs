// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Integration.PublishedDirectory.ProductPageTests;
using static ProcureAccess.Tests.Integration.Workspace.ProjectLists;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// The two-signal contracts over what the three write paths really publish (S8-26; ARCHITECTURE
/// §7.3, ADR-003; TESTING §4.1): one product with a tested and an untested statement of Flow B,
/// a tested one with assessments and a bare one of Flow E, and two experience reports of Flow D,
/// every one sent to its endpoint. The search, the product page, its entries, the entry detail
/// and the comparison with a list then keep SIG-02, SIG-03, SIG-04, SIG-06, SIG-07, SIG-12 and
/// SIG-14 — the contracts <see cref="ProductPageTests"/> and <c>DirectoryComparisonTests</c> hold
/// for rows a builder stored.
/// </summary>
public sealed partial class WritePathSignalContractTests(ApiFixture api) : WritePathTest(api)
{
    private Guid _product;
    private Guid _vendorTested;
    private Guid _vendorBare;
    private Guid _workspaceTested;
    private Guid _workspaceNotTested;
    private Guid _reportWithAssessment;
    private Guid _reportWithout;

    private Guid[] TestResults => [_vendorTested, _vendorBare, _workspaceTested, _workspaceNotTested];

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        // Flow E creates the product: tested, with two assessments in the scope of Web and the base part.
        (_product, _vendorTested) = await PublishedAsync(await PublishVendorResultAsync(
            NewProduct("Fiktiva Zeiterfassung", "Fiktiva GmbH"),
            wasTested: true,
            [Assessment(RevisionOf(Keys.DefaultOnly), "slightRestriction"), Assessment(RevisionOf(Keys.PriorityAllLevels), "fulfilled")]));
        // Flow E again, by an auditor: not tested, nothing assessed (PUB-14).
        (_, _vendorBare) = await PublishedAsync(await PublishVendorResultAsync(
            ChosenProduct(_product), wasTested: false, user: TestUsers.OwnerA, profileId: Auditor.Id));

        // Flow B: a tested candidate with one assessment, and one that was not tested.
        var tested = await CandidateWithListAsync("Fiktiva Zeiterfassung", "Fiktiva GmbH", TestStatus.Tested, WebSelection);
        using (var owner = CreateClient(TestUsers.OwnerA))
        {
            using var saved = await SetAssessmentAsync(owner, tested.Id, RevisionOf(Keys.PriorityAllLevels), "restriction", Cancellation);
            saved.IsSuccessStatusCode.ShouldBeTrue(await saved.Content.ReadAsStringAsync(Cancellation));
        }

        (_, _workspaceTested) = await PublishedAsync(await PublishCandidateAsync(tested, _product));
        var notTested = await CandidateWithListAsync("Zeiterfassung", "Fiktiva GmbH", TestStatus.NotTested, WebAndMobileSelection);
        (_, _workspaceNotTested) = await PublishedAsync(await PublishCandidateAsync(notTested, _product));

        // Flow D: a report that assesses a criterion and, a day later, one of another person that assesses none.
        (_, _reportWithAssessment) = await PublishedAsync(await PublishReportAsync(
            _product, ["web"], [Assessment(RevisionOf(Keys.DefaultOnly), "barrier")]));
        Clock.Advance(TimeSpan.FromDays(1));
        (_, _reportWithout) = await PublishedAsync(await PublishReportAsync(_product, [], user: TestUsers.EditorB, profileId: OtherIndividual.Id));
    }

    [Fact(DisplayName = "INV:SIG-03 INV:SIG-10 " + nameof(TestResultsOfFlowsBAndE_EveryRead_CarryABooleanWasTestedAndNotBekanntIsNeverPublished))]
    [Trait("Invariant", "SIG-03")]
    [Trait("Invariant", "SIG-10")]
    [Trait("Kind", "Contract")]
    public async Task TestResultsOfFlowsBAndE_EveryRead_CarryABooleanWasTestedAndNotBekanntIsNeverPublished()
    {
        // „Nicht bekannt“ stays in the workspace (SIG-10): the same product gets no fifth entry.
        var unknown = await CandidateWithListAsync("Zeiterfassung Web", "Fiktiva GmbH", TestStatus.Unknown, WebSelection);
        (await ErrorKeysAsync(await PublishCandidateAsync(unknown, _product), HttpStatusCode.UnprocessableEntity)).ShouldBe(["testStatus"]);
        using var client = CreateClient();
        using var owner = CreateClient(TestUsers.OwnerA);
        var list = await ListOfOrganisationAAsync(owner);

        foreach (var (reader, query) in new[] { (client, string.Empty), (owner, $"?configurationId={list}") })
        {
            using var entries = await JsonAsync(reader, $"{ProductsPath}/{_product}/entries{query}");
            var items = entries.RootElement.GetProperty("entries").EnumerateArray().ToList();
            items.Select(e => e.GetProperty("id").GetGuid()).ShouldBe(TestResults, ignoreOrder: true);
            items.ShouldAllBe(e => e.GetProperty("wasTested").ValueKind == JsonValueKind.True || e.GetProperty("wasTested").ValueKind == JsonValueKind.False);
            items.Select(e => (e.GetProperty("channel").GetString(), e.GetProperty("originKind").GetString(), e.GetProperty("wasTested").GetBoolean()))
                .ShouldBe(
                [
                    ("vendorOrAuditor", "vendorPublication", true), ("vendorOrAuditor", "vendorPublication", false),
                    ("independent", "workspacePublication", true), ("independent", "workspacePublication", false),
                ],
                ignoreOrder: true);

            foreach (var item in items)
            {
                using var detail = await JsonAsync(reader, $"{EntriesPath}/{item.GetProperty("id").GetGuid()}{query}");
                detail.RootElement.GetProperty("entry").GetProperty("wasTested").GetBoolean().ShouldBe(item.GetProperty("wasTested").GetBoolean());
            }
        }

        // And what is stored: a definite test status on every test-result version, none on a report (SIG-12).
        await using var directory = Directory();
        var stored = await (from version in directory.PublishedEntryVersions.AsNoTracking()
                            join entry in directory.PublishedEntries.AsNoTracking() on version.PublishedEntryId equals entry.Id
                            select new { entry.OriginKind, version.WasTested }).ToListAsync(Cancellation);
        stored.Count.ShouldBe(6);
        stored.ShouldAllBe(v => v.WasTested.HasValue == (v.OriginKind != OriginKind.DirectContribution));
    }

    [Fact(DisplayName = "INV:SIG-02 INV:SIG-04 INV:SIG-07 " + nameof(Answers_PublicAndCompared_KeepTwoBranchesEightCountsAndNothingThatReadsAsAVerdict))]
    [Trait("Invariant", "SIG-02")]
    [Trait("Invariant", "SIG-04")]
    [Trait("Invariant", "SIG-07")]
    [Trait("Kind", "Contract")]
    public async Task Answers_PublicAndCompared_KeepTwoBranchesEightCountsAndNothingThatReadsAsAVerdict()
    {
        using var client = CreateClient();
        using var owner = CreateClient(TestUsers.OwnerA);
        var list = await ListOfOrganisationAAsync(owner);
        var answers = new List<(HttpClient Reader, string Path)>
        {
            (client, ProductsPath),
            (client, $"{ProductsPath}/{_product}"),
            (client, $"{ProductsPath}/{_product}/entries"),
            (owner, $"{ProductsPath}/{_product}/entries?configurationId={list}"),
        };
        answers.AddRange(TestResults.Select(id => (client, $"{EntriesPath}/{id}")));
        answers.AddRange(TestResults.Select(id => (owner, $"{EntriesPath}/{id}?configurationId={list}")));

        var seen = new List<Guid>();
        foreach (var (reader, path) in answers)
        {
            using var json = await JsonAsync(reader, path);

            // SIG-02: no name that reads as a verdict, and no sum of the counts („total“ of the search counts products).
            var names = AllNames(json.RootElement);
            names.Where(name => Verdict().IsMatch(name)).ShouldBeEmpty(path);
            if (path != ProductsPath)
            {
                names.Where(name => name.Contains("total", StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty(path);
            }

            var items = json.RootElement.TryGetProperty("entries", out var entries) ? entries.EnumerateArray().ToList()
                : json.RootElement.TryGetProperty("entry", out var entry) ? [entry]
                : [];
            foreach (var item in items)
            {
                var id = item.GetProperty("id").GetGuid();
                seen.Add(id);
                Names(item).ShouldBe(EntryFields, ignoreOrder: false, path);

                // SIG-07: the eight counts in their order, or no counts at all (PUB-14) — never eight zeros for a bare statement.
                var fulfillment = item.GetProperty("fulfillment");
                if (id == _vendorBare)
                {
                    fulfillment.ValueKind.ShouldBe(JsonValueKind.Null, path);
                }
                else
                {
                    Names(fulfillment).ShouldBe(CountNames, ignoreOrder: false, path);
                    fulfillment.EnumerateObject().ShouldAllBe(count => count.Value.ValueKind == JsonValueKind.Number);
                }

                // SIG-04: documentation and fulfilment share no field, and none of either sits beside the branches.
                var documentation = AllNames(item.GetProperty("documentation"));
                documentation.ShouldContain("testEvidences");
                documentation.Intersect(CountNames).ShouldBeEmpty(path);
                Names(item).Intersect(documentation.Concat(CountNames)).ShouldBeEmpty(path);
            }
        }

        // Every test result was looked at in the list of the product and on its own page, public and compared.
        seen.GroupBy(id => id).ToDictionary(g => g.Key, g => g.Count()).ShouldBe(TestResults.ToDictionary(id => id, _ => 4), ignoreOrder: true);

        // The counts are what each path's statement said about its own scope.
        using var open = await JsonAsync(client, $"{ProductsPath}/{_product}/entries");
        var counts = open.RootElement.GetProperty("entries").EnumerateArray()
            .ToDictionary(e => e.GetProperty("id").GetGuid(), e => e.GetProperty("fulfillment"));
        counts[_vendorTested].GetProperty("fulfilled").GetInt32().ShouldBe(1);
        counts[_vendorTested].GetProperty("slightRestriction").GetInt32().ShouldBe(1);
        counts[_workspaceTested].GetProperty("restriction").GetInt32().ShouldBe(1);
        counts[_workspaceNotTested].EnumerateObject().Where(c => c.Name != "unknown").ShouldAllBe(c => c.Value.GetInt32() == 0);
        counts[_workspaceNotTested].GetProperty("unknown").GetInt32().ShouldBeGreaterThan(0);

        new[] { "score", "accessibilityRating", "percentFulfilled", "overallStatus", "averageLevel" }.ShouldAllBe(n => Verdict().IsMatch(n));
    }

    [Fact(DisplayName = "INV:SIG-06 INV:SIG-12 INV:SIG-14 " + nameof(ReportsOfFlowD_EveryRead_AreSingleItemsWithoutTestStatusDocumentationCountsOrAggregate))]
    [Trait("Invariant", "SIG-06")]
    [Trait("Invariant", "SIG-12")]
    [Trait("Invariant", "SIG-14")]
    [Trait("Kind", "Contract")]
    public async Task ReportsOfFlowD_EveryRead_AreSingleItemsWithoutTestStatusDocumentationCountsOrAggregate()
    {
        using var client = CreateClient();
        using var owner = CreateClient(TestUsers.OwnerA);
        var list = await ListOfOrganisationAAsync(owner);

        using var open = await JsonAsync(client, $"{ProductsPath}/{_product}/entries");
        using var compared = await JsonAsync(owner, $"{ProductsPath}/{_product}/entries?configurationId={list}");

        // Only in their own list, newest first, each with its own context of use (SIG-06) — never among the test results.
        open.RootElement.GetProperty("entries").EnumerateArray().Select(e => e.GetProperty("id").GetGuid())
            .ShouldNotContain(id => id == _reportWithAssessment || id == _reportWithout);
        var reports = open.RootElement.GetProperty("experienceReports").EnumerateArray().ToList();
        reports.Select(r => r.GetProperty("id").GetGuid()).ShouldBe([_reportWithout, _reportWithAssessment]);
        foreach (var report in reports)
        {
            Names(report).ShouldBe(ReportFields);
            report.GetProperty("assistiveTechnologyContext").GetString().ShouldBe("Screenreader");
            AllNames(report).Intersect([.. CountNames, "wasTested", "documentation", "testEvidences", "fulfillment", "procedureAnswers"]).ShouldBeEmpty();
        }

        // What a report assessed is a plain list, possibly empty (SIG-14).
        reports[0].GetProperty("assessments").GetArrayLength().ShouldBe(0);
        var assessed = reports[1].GetProperty("assessments").EnumerateArray().ShouldHaveSingleItem();
        Names(assessed).ShouldBe(["criterionRevisionId", "number", "title", "plainLanguageTitle", "value", "note"]);
        assessed.GetProperty("value").GetString().ShouldBe("barrier");

        // No aggregate over the reports anywhere: the product names itself only, and a list changes nothing of a report (C33).
        Names(open.RootElement).ShouldBe(["product", "entries", "experienceReports", "comparison"]);
        Names(open.RootElement.GetProperty("product")).ShouldBe(["id", "name", "vendor"]);
        compared.RootElement.GetProperty("experienceReports").GetRawText().ShouldBe(open.RootElement.GetProperty("experienceReports").GetRawText());

        // A report has no detail page, so no read could show it as a test result.
        foreach (var id in new[] { _reportWithAssessment, _reportWithout })
        {
            using var detail = await client.GetAsync($"{EntriesPath}/{id}", Cancellation);
            detail.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }
    }

    /// <summary>A list of organisation A for the comparison, saved as S12 does.</summary>
    private async Task<Guid> ListOfOrganisationAAsync(HttpClient owner) =>
        (await SaveAsync(owner, Fixture.A.Id, WebSelection, Cancellation)).Id;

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

    /// <summary>The pattern of SIG-01 and SIG-02 (TESTING §4.1).</summary>
    [GeneratedRegex("score|rating|percent|overall|average", RegexOptions.IgnoreCase)]
    private static partial Regex Verdict();
}
