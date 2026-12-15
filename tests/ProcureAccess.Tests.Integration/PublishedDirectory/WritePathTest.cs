// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Time;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Integration.Workspace.ProjectLists;
using PublishedFulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// The base of the contract tests that run across the three write paths (S8-26; ARCHITECTURE
/// §4.4 – §4.6): every published entry of these tests comes from a real endpoint — Flow B
/// <c>POST /candidates/{id}/publication</c>, Flow D <c>POST /directory/products/{id}/contributions</c>,
/// Flow E <c>POST /directory/vendor-publications</c> — and none from a builder, so what the
/// contracts see is what <c>PublishedEntryFactory</c> stored for a path (owner decision S8-26
/// D1 (a)). Only what a path reads is stored directly: accounts, organisations, profiles, and the
/// project with its candidate, as the tests of each path do.
/// </summary>
/// <remarks>
/// The Tenants fixture with its accounts, the MiniCatalog with <c>T.1</c> active. Owner A holds the
/// institution's profile (Flow B) and an auditor's, <c>member</c> — without organisation — the
/// vendor's (Flow E) and an individual's (Flow D), Editor B a second individual's.
/// </remarks>
public abstract class WritePathTest(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    protected const string ProductsPath = "/api/v1/directory/products";
    protected const string EntriesPath = "/api/v1/directory/entries";
    protected const string VendorPublicationsPath = "/api/v1/directory/vendor-publications";
    protected const string IdentityMatchesPath = ProductsPath + "/identity-matches";

    /// <summary>The six levels a statement can give a criterion, as the bodies name them, in the order of the scale.</summary>
    protected static readonly IReadOnlyList<(string Name, PublishedFulfillment Value)> Levels =
    [
        ("fulfilled", PublishedFulfillment.Fulfilled),
        ("slightRestriction", PublishedFulfillment.SlightRestriction),
        ("restriction", PublishedFulfillment.Restriction),
        ("barrier", PublishedFulfillment.Barrier),
        ("blockade", PublishedFulfillment.Blockade),
        ("notApplicable", PublishedFulfillment.NotApplicable),
    ];

    private Tenants? _tenants;
    private AppTimeZone? _timeZone;

    protected static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private protected Tenants Fixture => _tenants ?? throw new InvalidOperationException("The fixture is not stored.");

    /// <summary>Owner A's profile for Flow B.</summary>
    private protected ContributorProfile Institution { get; private set; } = null!;

    /// <summary>Owner A's second profile, of the vendor side.</summary>
    private protected ContributorProfile Auditor { get; private set; } = null!;

    /// <summary><c>member</c>'s profile for Flow E.</summary>
    private protected ContributorProfile Vendor { get; private set; } = null!;

    /// <summary><c>member</c>'s profile for Flow D.</summary>
    private protected ContributorProfile Individual { get; private set; } = null!;

    /// <summary>Editor B's profile for Flow D.</summary>
    private protected ContributorProfile OtherIndividual { get; private set; } = null!;

    /// <summary>Every criterion of <c>T.1</c>, requirement and procedure, in list order.</summary>
    protected IReadOnlyList<CatalogCriterionTitle> Criteria { get; private set; } = [];

    protected DateOnly Today => _timeZone!.DayOf(Clock.GetUtcNow());

    public virtual async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        var now = Clock.GetUtcNow();
        _tenants = Tenants.Build(now);
        // The accounts first: organisations, memberships and profile links reference them (S6-10b).
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: true))]);
        await StoreAsync(_tenants.Entities);
        Institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        Auditor = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        Vendor = ContributorProfile.Create("Fiktiva GmbH", ContributorKind.Vendor, now);
        Individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        OtherIndividual = ContributorProfile.Create("Nutzer 7", ContributorKind.Individual, now);
        await StoreAsync(
            Institution,
            Auditor,
            Vendor,
            Individual,
            OtherIndividual,
            UserContributorLink.Create(TestUsers.OwnerA.Id, Institution),
            UserContributorLink.Create(TestUsers.OwnerA.Id, Auditor),
            UserContributorLink.Create(TestUsers.Member.Id, Vendor),
            UserContributorLink.Create(TestUsers.Member.Id, Individual),
            UserContributorLink.Create(TestUsers.EditorB.Id, OtherIndividual));

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        Criteria = (await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T1Version, Cancellation))
            .ShouldNotBeNull();
        _timeZone = scope.ServiceProvider.GetRequiredService<AppTimeZone>();
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    protected int RevisionOf(string key) => Criteria.Single(c => c.Key == key).RevisionId;

    // ---- Flow B -------------------------------------------------------------------------------------

    /// <summary>
    /// A candidate of a new project of organisation A with the test status
    /// <paramref name="status"/> — with a Software-Test evidence when it is tested — whose project
    /// has its copy of a list of <paramref name="selection"/>, saved and assigned through the API.
    /// </summary>
    private protected async Task<CandidateProduct> CandidateWithListAsync(
        string name, string? vendor, TestStatus status, JsonObject selection, Action<string, JsonObject>? adjust = null)
    {
        var now = Clock.GetUtcNow();
        var project = ProcurementProject.Create(Fixture.A.Id, "Projekt " + name, TestUsers.OwnerA.Id, now);
        var candidate = CandidateProduct.Create(project, new CandidateFacts(name, vendor, null, null), now);
        candidate.ChangeTestStatus(status, removeEvidences: false, now);
        if (status == TestStatus.Tested)
        {
            candidate.AddEvidence(new TestEvidenceFacts(TestKind.Procedure, "softwareTest", null, "Prüfstelle", new DateOnly(2026, 1, 15), null, null), now);
        }

        await StoreAsync(project, candidate);
        using var owner = CreateClient(TestUsers.OwnerA);
        var (listId, _) = await SaveAsync(owner, Fixture.A.Id, selection, Cancellation, adjust);
        await AssignAsync(owner, project.Id, listId, Cancellation);
        return candidate;
    }

    /// <summary>The publication of a candidate as S35 sends it, by Owner A under the institution's profile.</summary>
    private protected async Task<HttpResponseMessage> PublishCandidateAsync(CandidateProduct candidate, Guid? chosenProductId = null)
    {
        using var owner = CreateClient(TestUsers.OwnerA);
        var body = new JsonObject
        {
            ["contributorProfileId"] = Institution.Id,
            ["clientRequestId"] = Guid.NewGuid(),
            ["productIdentity"] = chosenProductId is { } id ? new JsonObject { ["softwareProductId"] = id } : new JsonObject { ["createNew"] = true },
        };
        return await owner.PostAsJsonAsync($"/api/v1/candidates/{candidate.Id}/publication", body, Cancellation);
    }

    // ---- Flow D -------------------------------------------------------------------------------------

    /// <summary>An experience report as S51 sends it, by <c>member</c> unless another user and profile are named.</summary>
    private protected async Task<HttpResponseMessage> PublishReportAsync(
        Guid productId, string[] appTypes, JsonArray? assessments = null, TestUser? user = null, Guid? profileId = null)
    {
        using var client = CreateClient(user ?? TestUsers.Member);
        var body = new JsonObject
        {
            ["contributorProfileId"] = profileId ?? Individual.Id,
            ["clientRequestId"] = Guid.NewGuid(),
            ["narrative"] = "Das Formular lässt sich nur mit der Maus absenden.",
            ["assistiveTechnologyContext"] = "Screenreader",
            ["consent"] = new JsonObject { ["given"] = true, ["textVersion"] = "2026-1" },
            ["context"] = new JsonObject { ["appTypeIds"] = new JsonArray([.. appTypes.Select(a => (JsonNode)a)]) },
        };
        if (assessments is not null)
        {
            body["assessments"] = assessments;
        }

        return await client.PostAsJsonAsync($"{ProductsPath}/{productId}/contributions", body, Cancellation);
    }

    // ---- Flow E -------------------------------------------------------------------------------------

    /// <summary>
    /// A vendor publication as S55 sends it, by <c>member</c> under the vendor's profile unless
    /// another user and profile are named: for Web, with the base part as its scope when it
    /// assesses, and with a Software-Test evidence when it was tested.
    /// </summary>
    private protected async Task<HttpResponseMessage> PublishVendorResultAsync(
        JsonObject productIdentity,
        bool wasTested,
        JsonArray? assessments = null,
        string[]? appTypes = null,
        TestUser? user = null,
        Guid? profileId = null)
    {
        using var client = CreateClient(user ?? TestUsers.Member);
        var body = new JsonObject
        {
            ["contributorProfileId"] = profileId ?? Vendor.Id,
            ["clientRequestId"] = Guid.NewGuid(),
            ["productIdentity"] = productIdentity,
            ["context"] = new JsonObject { ["appTypeIds"] = new JsonArray([.. (appTypes ?? ["web"]).Select(a => (JsonNode)a)]) },
            ["wasTested"] = wasTested,
            ["consent"] = new JsonObject
            {
                ["givenBy"] = "Leitung IT",
                ["onBehalfOf"] = "Fiktiva GmbH",
                ["consentedAt"] = Day(Today.AddDays(-7)),
                ["confirmed"] = true,
            },
        };
        if (wasTested)
        {
            body["testEvidences"] = new JsonArray(new JsonObject
            {
                ["testKind"] = "procedure",
                ["testTypeId"] = "softwareTest",
                ["testedBy"] = "Prüfstelle Nord",
                ["testDate"] = Day(Today.AddDays(-30)),
            });
        }

        if (assessments is not null)
        {
            body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
            body["assessments"] = assessments;
        }

        return await client.PostAsJsonAsync(VendorPublicationsPath, body, Cancellation);
    }

    private protected static JsonObject NewProduct(string name, string? vendor)
    {
        var identity = new JsonObject { ["name"] = name };
        if (vendor is not null)
        {
            identity["vendor"] = vendor;
        }

        return identity;
    }

    private protected static JsonObject ChosenProduct(Guid id) => new() { ["softwareProductId"] = id };

    // ---- Answers ------------------------------------------------------------------------------------

    private protected static JsonObject Assessment(int revisionId, string value) =>
        new() { ["criterionRevisionId"] = revisionId, ["value"] = value };

    /// <summary>The answer of a publication of any path: <c>softwareProductId</c> and <c>entryId</c>.</summary>
    private protected static async Task<(Guid ProductId, Guid EntryId)> PublishedAsync(HttpResponseMessage response)
    {
        using (response)
        {
            var text = await response.Content.ReadAsStringAsync(Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
            using var json = JsonDocument.Parse(text);
            return (json.RootElement.GetProperty("softwareProductId").GetGuid(), json.RootElement.GetProperty("entryId").GetGuid());
        }
    }

    /// <summary>The keys of the <c>errors</c> map of a refused publication with <paramref name="status"/>.</summary>
    private protected static async Task<List<string>> ErrorKeysAsync(HttpResponseMessage response, HttpStatusCode status)
    {
        using (response)
        {
            var text = await response.Content.ReadAsStringAsync(Cancellation);
            response.StatusCode.ShouldBe(status, text);
            using var json = JsonDocument.Parse(text);
            return [.. json.RootElement.GetProperty("errors").EnumerateObject().Select(p => p.Name)];
        }
    }

    private protected static async Task<JsonDocument> JsonAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path, Cancellation);
        var body = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, $"{path}: {body}");
        return JsonDocument.Parse(body);
    }

    private protected DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);

    private static string Day(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
