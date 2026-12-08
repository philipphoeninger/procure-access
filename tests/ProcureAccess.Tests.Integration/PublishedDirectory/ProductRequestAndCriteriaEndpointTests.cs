// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// The second part of Flow D on the server against PostgreSQL (S8-13b; ARCHITECTURE §4.5, §5.5,
/// §7.2; SPEC R-CTR-03, R-CTR-04, §8.24, §8.25): the product request
/// <c>POST /api/v1/directory/product-identity-requests</c> — stored for the administration, never
/// a product, never public (PUB-03) — and <c>GET /api/v1/directory/contribution-criteria</c>, the
/// criteria and levels a report may assess, which is exactly what the report endpoint accepts
/// (CAT-15).
/// </summary>
/// <remarks>
/// The MiniCatalog with <c>T.1</c> active. The user without organisation (<c>member</c>) and Owner
/// A have confirmed addresses, Reader B has not. The rate limit is in <c>RateLimitTests</c>.
/// </remarks>
public sealed class ProductRequestAndCriteriaEndpointTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string RequestsPath = "/api/v1/directory/product-identity-requests";
    private const string CriteriaPath = "/api/v1/directory/contribution-criteria";
    private const string ProductsPath = "/api/v1/directory/products";

    private static readonly string[] AllSix = ["fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable"];

    private static readonly string[] RequirementsOfT1 =
    [
        Keys.PriorityAllLevels, Keys.PriorityAppTypes, Keys.DefaultOnly, Keys.AudioOnly, Keys.VideoOnly, Keys.Changed,
        Keys.Removed, Keys.RenamedOld, Keys.MergedA, Keys.MergedB, Keys.SplitOld,
    ];

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: u != TestUsers.ReaderB))]);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- The product request (R-CTR-04, PUB-03) --------------------------------------------------

    [Fact(DisplayName = "INV:PUB-03 INV:PUB-04 " + nameof(Request_UserWithoutOrganisationOrProfile_IsStoredOpenWithTheAccountAndCreatesNoProduct))]
    [Trait("Invariant", "PUB-03")]
    [Trait("Invariant", "PUB-04")]
    public async Task Request_UserWithoutOrganisationOrProfile_IsStoredOpenWithTheAccountAndCreatesNoProduct()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(
            RequestsPath, new { name = "  Beispiel Office  ", vendor = " Beispiel GmbH ", website = " https://example.invalid/office " }, Cancellation);

        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.Created, text);
        using var json = JsonDocument.Parse(text);
        json.RootElement.EnumerateObject().Select(p => p.Name).ShouldBe(["id", "reviewWorkingDays"]);
        json.RootElement.GetProperty("reviewWorkingDays").GetInt32().ShouldBe(5);
        text.ShouldNotContain(TestUsers.Member.Id, Case.Insensitive);

        await using var directory = Directory();
        var request = await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation);
        request.ShouldSatisfyAllConditions(
            r => r.Id.ShouldBe(json.RootElement.GetProperty("id").GetGuid()),
            r => r.ProposedName.ShouldBe("Beispiel Office"),
            r => r.ProposedVendor.ShouldBe("Beispiel GmbH"),
            r => r.ProposedWebsiteUrl.ShouldBe("https://example.invalid/office"),
            r => r.RequestedByUserId.ShouldBe(TestUsers.Member.Id),
            r => r.State.ShouldBe(ProductIdentityRequestState.Open),
            r => r.CreatedAt.ShouldBe(Clock.GetUtcNow()));
        // A request is a proposal: the product exists only once the administration accepts it (S8-22).
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(0);
    }

    [Fact]
    public async Task Request_WithoutWebsite_IsStoredWithoutOne_AndTheSameProposalTwiceIsTwoRows()
    {
        using var client = CreateClient(TestUsers.OwnerA);
        var body = new { name = "Beispiel Office", vendor = "Beispiel GmbH", website = "" };

        using var first = await client.PostAsJsonAsync(RequestsPath, body, Cancellation);
        using var second = await client.PostAsJsonAsync(RequestsPath, body, Cancellation);

        first.StatusCode.ShouldBe(HttpStatusCode.Created);
        second.StatusCode.ShouldBe(HttpStatusCode.Created);
        await using var directory = Directory();
        // Owner decision S8-13b 2 (a): every request is stored; the limit bounds it.
        var requests = await directory.ProductIdentityRequests.AsNoTracking().ToListAsync(Cancellation);
        requests.Count.ShouldBe(2);
        requests.ShouldAllBe(r => r.ProposedWebsiteUrl == null && r.RequestedByUserId == TestUsers.OwnerA.Id);
    }

    public static TheoryData<string, string?, string?, string?> RefusedRequests => new()
    {
        { "name", null, "Beispiel GmbH", null },
        { "name", "   ", "Beispiel GmbH", null },
        { "name", new string('n', 201), "Beispiel GmbH", null },
        { "name", "Beispiel\u0000Office", "Beispiel GmbH", null },
        { "vendor", "Beispiel Office", null, null },
        { "vendor", "Beispiel Office", "", null },
        { "vendor", "Beispiel Office", new string('v', 201), null },
        { "website", "Beispiel Office", "Beispiel GmbH", "http://example.invalid" },
        { "website", "Beispiel Office", "Beispiel GmbH", "example.invalid" },
        { "website", "Beispiel Office", "Beispiel GmbH", "https://example.invalid/a b" },
        { "website", "Beispiel Office", "Beispiel GmbH", "https://example.invalid/" + new string('p', 2048) },
    };

    [Theory]
    [MemberData(nameof(RefusedRequests))]
    public async Task Request_FieldMissingTooLongOrMalformed_Returns400AtTheFieldAndStoresNothing(
        string field, string? name, string? vendor, string? website)
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(RequestsPath, new { name, vendor, website }, Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
        problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe([field]);
        await ShouldHaveStoredNoRequestAsync();
    }

    [Fact]
    public async Task Request_FieldsAtTheirLimits_AreStored()
    {
        using var client = CreateClient(TestUsers.Member);
        var website = "https://example.invalid/" + new string('p', 2048 - "https://example.invalid/".Length);

        using var response = await client.PostAsJsonAsync(
            RequestsPath, new { name = new string('n', 200), vendor = new string('v', 200), website }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created, await response.Content.ReadAsStringAsync(Cancellation));
    }

    /// <summary>A request states a name, a vendor and a website and nothing else — no profile, no requester, no state.</summary>
    [Theory]
    [InlineData("contributorProfileId")]
    [InlineData("requestedByUserId")]
    [InlineData("state")]
    public async Task Request_UnknownMember_Returns400AndStoresNothing(string member)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = new JsonObject { ["name"] = "Beispiel Office", ["vendor"] = "Beispiel GmbH", [member] = TestUsers.OwnerA.Id };

        using var response = await client.PostAsJsonAsync(RequestsPath, body, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync(Cancellation));
        await ShouldHaveStoredNoRequestAsync();
    }

    [Fact(DisplayName = "INV:SEC-10 " + nameof(Request_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing))]
    [Trait("Invariant", "SEC-10")]
    public async Task Request_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.ReaderB);

        using var response = await client.PostAsJsonAsync(RequestsPath, new { name = "Beispiel Office", vendor = "Beispiel GmbH" }, Cancellation);

        await ProblemAsync(response, HttpStatusCode.Forbidden, ProblemTypes.EmailUnconfirmed);
        await ShouldHaveStoredNoRequestAsync();
    }

    [Fact]
    public async Task Request_Anonymous_Returns401AndStoresNothing()
    {
        using var client = CreateClient();

        using var response = await client.PostAsJsonAsync(RequestsPath, new { name = "Beispiel Office", vendor = "Beispiel GmbH" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        await ShouldHaveStoredNoRequestAsync();
    }

    /// <summary>
    /// PRV-03, PRV-04: the request is the one Directory row that names an account. Nothing public
    /// shows it — not the search, where the proposed product must not appear either —, and the
    /// account is stored in its one column, beside no profile and no entry.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-03 INV:PRV-04 " + nameof(Request_Stored_IsInNoPublicReadAndNamesTheAccountInItsOneColumn))]
    [Trait("Invariant", "PRV-03")]
    [Trait("Invariant", "PRV-04")]
    public async Task Request_Stored_IsInNoPublicReadAndNamesTheAccountInItsOneColumn()
    {
        var profile = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, Clock.GetUtcNow());
        var product = ASoftwareProduct().Named("Anderes Produkt").Build();
        await StoreAsync(profile, UserContributorLink.Create(TestUsers.Member.Id, profile), product);
        using var client = CreateClient(TestUsers.Member);
        using (var request = await client.PostAsJsonAsync(
                   RequestsPath, new { name = "SENTINEL-NAME-7f3a", vendor = "SENTINEL-VENDOR-7f3a" }, Cancellation))
        {
            request.StatusCode.ShouldBe(HttpStatusCode.Created);
        }

        using (var report = await client.PostAsJsonAsync(
                   $"{ProductsPath}/{product.Id}/contributions",
                   new
                   {
                       contributorProfileId = profile.Id,
                       clientRequestId = Guid.NewGuid(),
                       narrative = "Ein Bericht.",
                       consent = new { given = true, textVersion = "2026-1" },
                   },
                   Cancellation))
        {
            report.StatusCode.ShouldBe(HttpStatusCode.OK, await report.Content.ReadAsStringAsync(Cancellation));
        }

        using var anonymous = CreateClient();
        foreach (var path in new[] { ProductsPath, $"{ProductsPath}?q=SENTINEL", $"{ProductsPath}/{product.Id}", $"{ProductsPath}/{product.Id}/entries" })
        {
            using var read = await anonymous.GetAsync(path, Cancellation);
            var body = await read.Content.ReadAsStringAsync(Cancellation);
            read.StatusCode.ShouldBe(HttpStatusCode.OK, path);
            body.ShouldNotContain("SENTINEL");
            body.ShouldNotContain(TestUsers.Member.Id, Case.Insensitive);
        }

        // The account only on the request row; the profile only on the entry; no row holds both.
        await using var connection = new Npgsql.NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        var holders = new List<(string Table, bool User, bool Profile)>();
        foreach (var table in new[]
                 {
                     "SoftwareProducts", "PublishedEntries", "PublishedEntryVersions", "PublishedEntryAppTypes", "PublishedEntryUseCases",
                     "PublishedAssessments", "PublishedTestEvidences", "ExperienceReports", "PublicationConsents", "ProductIdentityRequests",
                 })
        {
            await using var command = new Npgsql.NpgsqlCommand(
                $"SELECT bool_or(t::text ILIKE @user), bool_or(t::text ILIKE @profile) FROM directory.\"{table}\" t", connection);
            command.Parameters.AddWithValue("user", $"%{TestUsers.Member.Id}%");
            command.Parameters.AddWithValue("profile", $"%{profile.Id}%");
            await using var reader = await command.ExecuteReaderAsync(Cancellation);
            await reader.ReadAsync(Cancellation);
            holders.Add((table, !reader.IsDBNull(0) && reader.GetBoolean(0), !reader.IsDBNull(1) && reader.GetBoolean(1)));
        }

        holders.Where(h => h.User).Select(h => h.Table).ShouldBe(["ProductIdentityRequests"]);
        holders.Where(h => h.Profile).Select(h => h.Table).ShouldBe(["PublishedEntries"]);
    }

    // ---- The criteria a report may assess (R-CTR-03, CAT-15) --------------------------------------

    [Fact(DisplayName = "INV:CAT-15 " + nameof(Criteria_StatedAppType_AreItsRequirementCriteriaAcrossAllProductPartsWithTheirLevels))]
    [Trait("Invariant", "CAT-15")]
    public async Task Criteria_StatedAppType_AreItsRequirementCriteriaAcrossAllProductPartsWithTheirLevels()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.GetAsync($"{CriteriaPath}?appTypeIds[]=web", Cancellation);

        var json = await OkAsync(response);
        response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue("which release is active is never cached");
        json.EnumerateObject().Select(p => p.Name).ShouldBe(["release", "criteria"]);
        json.GetProperty("release").GetString().ShouldBe(MiniCatalog.T1Version);
        var criteria = json.GetProperty("criteria").EnumerateArray().ToList();
        criteria.Select(c => c.GetProperty("number").GetString()).ShouldBe(RequirementsOfT1.Except([Keys.SplitOld]));
        criteria.ShouldAllBe(c => c.EnumerateObject().Select(p => p.Name).SequenceEqual(
            new[] { "criterionRevisionId", "number", "title", "plainLanguageTitle", "productPart", "allowedValues" }));

        JsonElement Of(string key) => criteria.Single(c => c.GetProperty("number").GetString() == key);
        Levels(Of(Keys.PriorityAllLevels)).ShouldBe(AllSix.Except(["notApplicable"]));
        Levels(Of(Keys.Changed)).ShouldBe(["fulfilled", "blockade"]);
        Levels(Of(Keys.VideoOnly)).ShouldBe(AllSix);
        Of(Keys.PriorityAllLevels).GetProperty("title").GetString().ShouldBe("Testkriterium mit Regeln auf allen vier Ebenen");
        Of(Keys.PriorityAllLevels).GetProperty("productPart").ValueKind.ShouldBe(JsonValueKind.Null);
        Of(Keys.AudioOnly).GetProperty("productPart").GetProperty("id").GetString().ShouldBe("audio");
        Of(Keys.AudioOnly).GetProperty("productPart").GetProperty("name").GetString().ShouldNotBeNullOrWhiteSpace();
        Of(Keys.DefaultOnly).GetProperty("productPart").GetProperty("id").GetString().ShouldBe("base");
    }

    [Fact(DisplayName = "INV:CAT-15 INV:PUB-16 " + nameof(Criteria_NoStatement_AreAllRequirementCriteriaWithAllSixLevels))]
    [Trait("Invariant", "CAT-15")]
    [Trait("Invariant", "PUB-16")]
    public async Task Criteria_NoStatement_AreAllRequirementCriteriaWithAllSixLevels()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.GetAsync(CriteriaPath, Cancellation);

        var criteria = (await OkAsync(response)).GetProperty("criteria").EnumerateArray().ToList();
        criteria.Select(c => c.GetProperty("number").GetString()).ShouldBe(RequirementsOfT1);
        criteria.ShouldAllBe(c => Levels(c).SequenceEqual(AllSix));
    }

    /// <summary>
    /// The read and the report endpoint are one resolution: every criterion the read offers is
    /// accepted with every level it lists and refused with every level it does not list, and a
    /// criterion it does not offer is refused — for no statement, one app type and two.
    /// </summary>
    [Theory(DisplayName = "INV:CAT-15 " + nameof(Criteria_WhatTheReadOffers_IsExactlyWhatAReportMayAssess))]
    [Trait("Invariant", "CAT-15")]
    [InlineData("")]
    [InlineData("web")]
    [InlineData("web,mobileOpen")]
    [InlineData("hardware")]
    public async Task Criteria_WhatTheReadOffers_IsExactlyWhatAReportMayAssess(string appTypes)
    {
        var product = ASoftwareProduct().Build();
        var profile = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, Clock.GetUtcNow());
        await StoreAsync(product, profile, UserContributorLink.Create(TestUsers.Member.Id, profile));
        using var client = CreateClient(TestUsers.Member);
        var keys = appTypes.Split(',', StringSplitOptions.RemoveEmptyEntries);
        using var read = await client.GetAsync($"{CriteriaPath}?{string.Join('&', keys.Select(k => $"appTypeIds[]={k}"))}", Cancellation);
        var offered = (await OkAsync(read)).GetProperty("criteria").EnumerateArray()
            .ToDictionary(c => c.GetProperty("criterionRevisionId").GetInt32(), c => Levels(c).ToList());

        async Task<HttpStatusCode> ReportAsync(IEnumerable<(int Criterion, string Value)> assessments)
        {
            var body = new JsonObject
            {
                ["contributorProfileId"] = profile.Id,
                ["clientRequestId"] = Guid.NewGuid(),
                ["narrative"] = "Ein Bericht.",
                ["context"] = new JsonObject { ["appTypeIds"] = new JsonArray([.. keys.Select(k => (JsonNode)k)]) },
                ["consent"] = new JsonObject { ["given"] = true, ["textVersion"] = "2026-1" },
                ["assessments"] = new JsonArray([.. assessments.Select(a => (JsonNode)new JsonObject { ["criterionRevisionId"] = a.Criterion, ["value"] = a.Value })]),
            };
            using var response = await client.PostAsJsonAsync($"{ProductsPath}/{product.Id}/contributions", body, Cancellation);
            return response.StatusCode;
        }

        // Every offered criterion at once, each with each of its levels in turn.
        for (var round = 0; round < AllSix.Length; round++)
        {
            var assessments = offered.Where(c => c.Value.Count > round).Select(c => (c.Key, c.Value[round])).ToList();
            if (assessments.Count > 0)
            {
                (await ReportAsync(assessments)).ShouldBe(HttpStatusCode.OK, $"round {round}");
            }
        }

        // Every level the read does not list is refused, and so is every criterion it does not offer.
        foreach (var (criterion, levels) in offered)
        {
            foreach (var level in AllSix.Except(levels))
            {
                (await ReportAsync([(criterion, level)])).ShouldBe(HttpStatusCode.BadRequest, $"{criterion} {level}");
            }
        }

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var all = await scope.ServiceProvider.GetRequiredService<ProcureAccess.Modules.Catalog.Contracts.ICatalogCriterionTitles>()
            .GetAsync(MiniCatalog.T1Version, Cancellation);
        foreach (var other in all.ShouldNotBeNull().Where(c => !offered.ContainsKey(c.RevisionId)))
        {
            (await ReportAsync([(other.RevisionId, "fulfilled")])).ShouldBe(HttpStatusCode.BadRequest, other.Key);
        }
    }

    [Fact]
    public async Task Criteria_AfterAnotherReleaseIsActivated_AreThoseOfThatRelease()
    {
        using var client = CreateClient(TestUsers.Member);
        var error = new StringWriter();
        (await CatalogModule.RunCommandAsync(Api.Factory.Services, ["catalog", "activate", MiniCatalog.T2Version], TextWriter.Null, error, Cancellation))
            .ShouldBe(0, error.ToString());

        using var response = await client.GetAsync($"{CriteriaPath}?appTypeIds[]=web", Cancellation);

        var json = await OkAsync(response);
        json.GetProperty("release").GetString().ShouldBe(MiniCatalog.T2Version);
        var numbers = json.GetProperty("criteria").EnumerateArray().Select(c => c.GetProperty("number").GetString()).ToList();
        numbers.ShouldContain(Keys.Merged);
        numbers.ShouldNotContain(Keys.Removed);
    }

    [Fact]
    public async Task Criteria_UnknownAppType_Returns400AtItsPosition()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.GetAsync($"{CriteriaPath}?appTypeIds[]=web&appTypeIds[]=no-such-type", Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
        problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(["appTypeIds[1]"]);
    }

    [Fact]
    public async Task Criteria_SignedInWithoutConfirmedAddress_AreAnswered_Anonymous401()
    {
        // Reading writes nothing: the gate of SEC-10 is on the report, not on its form.
        using var unconfirmed = CreateClient(TestUsers.ReaderB);
        using var anonymous = CreateClient();

        using var read = await unconfirmed.GetAsync(CriteriaPath, Cancellation);
        using var refused = await anonymous.GetAsync(CriteriaPath, Cancellation);

        read.StatusCode.ShouldBe(HttpStatusCode.OK);
        refused.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Criteria_WhileNoReleaseIsActive_Returns404()
    {
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.Member, confirmed: true));
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.GetAsync(CriteriaPath, Cancellation);

        await ProblemAsync(response, HttpStatusCode.NotFound, ProblemTypes.NotFound);
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    private static IEnumerable<string> Levels(JsonElement criterion) =>
        criterion.GetProperty("allowedValues").EnumerateArray().Select(v => v.GetString()!);

    private static async Task<JsonElement> OkAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        using var body = JsonDocument.Parse(text);
        return body.RootElement.Clone();
    }

    private static async Task<JsonElement> ProblemAsync(HttpResponseMessage response, HttpStatusCode status, string type)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(status, text);
        using var body = JsonDocument.Parse(text);
        body.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/problems/" + type);
        return body.RootElement.Clone();
    }

    private async Task ShouldHaveStoredNoRequestAsync()
    {
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.CountAsync(Cancellation)).ShouldBe(0);
    }

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);
}
