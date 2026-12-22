// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Time;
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
/// <c>POST /api/v1/directory/vendor-publications/preview</c> and <c>POST …/{entryId}/preview</c>
/// against PostgreSQL (S8-17b; SPEC R-VEN-06, §8.27): the preview answers the entry card the
/// product page shows once the same statement is published — the same projection, not a second
/// one — and stores nothing; it is refused where the publication would be, and its body has no
/// consent (PRV-08).
/// </summary>
/// <remarks>
/// The accounts and profiles of <c>VendorPublicationTests</c>: the user without organisation
/// (<c>member</c>) holds a vendor profile, Owner A an auditor's and an institution's, Reader B —
/// whose address is not confirmed — a vendor's. The MiniCatalog with <c>T.1</c> active.
/// </remarks>
public sealed class VendorPublicationPreviewTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Path = "/api/v1/directory/vendor-publications";
    private const string PreviewPath = Path + "/preview";
    private const string ProductsPath = "/api/v1/directory/products";

    private ContributorProfile _vendor = null!;
    private ContributorProfile _auditor = null!;
    private ContributorProfile _institution = null!;
    private ContributorProfile _unconfirmed = null!;
    private SoftwareProduct _product = null!;
    private IReadOnlyDictionary<string, int> _revisions = null!;
    private AppTimeZone _timeZone = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private DateOnly Today => _timeZone.DayOf(Clock.GetUtcNow());

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        var now = Clock.GetUtcNow();
        // The accounts first: memberships and profile links reference them (S6-10b). Reader B stays unconfirmed.
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: u != TestUsers.ReaderB))]);
        await StoreAsync(Tenants.Build(now).Entities);
        _vendor = ContributorProfile.Create("Fiktiva GmbH", ContributorKind.Vendor, now);
        _auditor = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        _institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        _unconfirmed = ContributorProfile.Create("Unbestätigt GmbH", ContributorKind.Vendor, now);
        _product = ASoftwareProduct().Build();
        await StoreAsync(
            _vendor,
            _auditor,
            _institution,
            _unconfirmed,
            UserContributorLink.Create(TestUsers.Member.Id, _vendor),
            UserContributorLink.Create(TestUsers.OwnerA.Id, _auditor),
            UserContributorLink.Create(TestUsers.OwnerA.Id, _institution),
            UserContributorLink.Create(TestUsers.ReaderB.Id, _unconfirmed),
            _product);

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T1Version, Cancellation);
        _revisions = titles.ShouldNotBeNull().ToDictionary(c => c.Key, c => c.RevisionId, StringComparer.Ordinal);
        _timeZone = scope.ServiceProvider.GetRequiredService<AppTimeZone>();
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- The real entry card, and nothing stored -----------------------------------------------------

    /// <summary>
    /// The preview of a statement with everything — a new product, two app types and use cases,
    /// three evidences, assessments — and then its publication: the card the product page serves
    /// is the previewed one, member for member, apart from the id the entry did not have yet.
    /// </summary>
    [Fact(DisplayName = "INV:SIG-03 INV:PUB-11 " + nameof(Preview_NewProductWithEverything_IsTheCardTheProductPageShowsAfterThePublicationAndStoresNothing))]
    [Trait("Invariant", "SIG-03")]
    [Trait("Invariant", "PUB-11")]
    public async Task Preview_NewProductWithEverything_IsTheCardTheProductPageShowsAfterThePublicationAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["productIdentity"] = new JsonObject
        {
            ["name"] = " Fiktiva Zeiterfassung ",
            ["vendor"] = "Fiktiva GmbH",
            ["website"] = "https://fiktiva.example/zeit",
        };
        body["context"] = new JsonObject
        {
            ["appTypeIds"] = new JsonArray("mobileOpen", "web"),
            ["useCaseTemplateIds"] = new JsonArray("hr", "databaseApplication"),
        };
        body["wasTested"] = true;
        body["testEvidences"] = new JsonArray(
            Evidence("own"),
            Evidence("other", otherTestTypeName: "Hausprüfung"),
            Evidence("procedure", testTypeId: "softwareTest", testedVersion: "4.2", evidenceUrl: "https://fiktiva.example/bericht"));
        body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
        body["assessments"] = new JsonArray(
            Assessment(Keys.DefaultOnly, "slightRestriction", "Kontrast im Kalender."), Assessment(Keys.PriorityAllLevels, "notApplicable"));
        var before = await DirectoryRowsAsync();

        using var response = await client.PostAsJsonAsync(PreviewPath, body, Cancellation);

        var preview = await OkAsync(response);
        Names(preview).ShouldBe(["product", "entry"]);
        var product = preview["product"]!.AsObject();
        Names(product).ShouldBe(["id", "name", "vendor"]);
        product["id"]!.GetValue<Guid>().ShouldBe(Guid.Empty, "the product does not exist yet");
        product["name"]!.GetValue<string>().ShouldBe("Fiktiva Zeiterfassung");
        product["vendor"]!.GetValue<string>().ShouldBe("Fiktiva GmbH");
        var card = preview["entry"]!.AsObject();
        card["id"]!.GetValue<Guid>().ShouldBe(Guid.Empty, "the entry does not exist yet");
        card["channel"]!.GetValue<string>().ShouldBe("vendorOrAuditor");
        card["version"]!.GetValue<int>().ShouldBe(1);
        card["wasTested"]!.GetValue<bool>().ShouldBeTrue();
        card["contributor"]!["displayName"]!.GetValue<string>().ShouldBe("Fiktiva GmbH");
        card["context"]!["source"]!.GetValue<string>().ShouldBe("vendorDeclared");
        card["fulfillment"]!["slightRestriction"]!.GetValue<int>().ShouldBe(1);
        card["fulfillment"]!["notApplicable"]!.GetValue<int>().ShouldBe(1);
        card["fulfillment"]!["unknown"]!.GetValue<int>().ShouldBeGreaterThan(0, "the rest of the scope is „Nicht eingeschätzt“ (PUB-12)");

        // Nothing was stored: not the product, not an entry, not a row of any table of the directory.
        (await DirectoryRowsAsync()).ShouldBe(before);

        // Published, the product page serves exactly that card.
        using var publication = await client.PostAsJsonAsync(Path, Publication(body), Cancellation);
        var published = await OkAsync(publication);
        using var anonymous = CreateClient();
        var entries = await ReadAsync(anonymous, $"{ProductsPath}/{published["softwareProductId"]!.GetValue<Guid>()}/entries");
        var shown = entries["entries"]!.AsArray().ShouldHaveSingleItem()!.AsObject();
        shown["id"]!.GetValue<Guid>().ShouldBe(published["entryId"]!.GetValue<Guid>());
        shown["id"] = Guid.Empty;
        shown.ToJsonString().ShouldBe(card.ToJsonString());
        entries["product"]!["name"]!.GetValue<string>().ShouldBe(product["name"]!.GetValue<string>());
        entries["product"]!["vendor"]!.GetValue<string>().ShouldBe(product["vendor"]!.GetValue<string>());
    }

    [Fact(DisplayName = "INV:PUB-14 " + nameof(Preview_WithoutAssessments_HasNoFulfillmentAndNamesTheStoredProduct))]
    [Trait("Invariant", "PUB-14")]
    public async Task Preview_WithoutAssessments_HasNoFulfillmentAndNamesTheStoredProduct()
    {
        var duplicate = ASoftwareProduct().Named("Beispiel Office (alt)").Build();
        duplicate.MergeInto(_product);
        await StoreAsync(duplicate);
        using var client = CreateClient(TestUsers.OwnerA);
        var body = Body(_auditor.Id);
        // A product merged into another means its target, as in the publication (PUB-07).
        body["productIdentity"] = new JsonObject { ["softwareProductId"] = duplicate.Id };

        using var response = await client.PostAsJsonAsync(PreviewPath, body, Cancellation);

        var preview = await OkAsync(response);
        preview["product"]!["id"]!.GetValue<Guid>().ShouldBe(_product.Id);
        preview["product"]!["name"]!.GetValue<string>().ShouldBe(_product.Name);
        var card = preview["entry"]!.AsObject();
        card.ContainsKey("fulfillment").ShouldBeTrue();
        card["fulfillment"].ShouldBeNull("no assessment, no counts — the client shows signals.fulfillment.none");
        card["wasTested"]!.GetValue<bool>().ShouldBeFalse();
        card["documentation"]!["testEvidences"]!.AsArray().ShouldBeEmpty();
        card["contributor"]!["kind"]!.GetValue<string>().ShouldBe("auditor");
    }

    /// <summary>The update mode: the card of the next version of the entry, and the entry stays as it is.</summary>
    [Fact(DisplayName = "INV:PUB-05 " + nameof(PreviewRepublication_SameProfile_IsTheCardOfTheNextVersionAndLeavesTheEntryAsItIs))]
    [Trait("Invariant", "PUB-05")]
    public async Task PreviewRepublication_SameProfile_IsTheCardOfTheNextVersionAndLeavesTheEntryAsItIs()
    {
        using var client = CreateClient(TestUsers.Member);
        using var first = await client.PostAsJsonAsync(Path, Publication(Body()), Cancellation);
        var entryId = (await OkAsync(first))["entryId"]!.GetValue<Guid>();
        Clock.Advance(TimeSpan.FromDays(40));
        var body = Body();
        body.Remove("productIdentity");
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("softwareOpen") };
        body["wasTested"] = true;
        body["testEvidences"] = new JsonArray(Evidence("procedure", testTypeId: "softwareTest"));
        var before = await DirectoryRowsAsync();

        using var response = await client.PostAsJsonAsync($"{Path}/{entryId}/preview", body, Cancellation);

        var preview = await OkAsync(response);
        preview["product"]!["id"]!.GetValue<Guid>().ShouldBe(_product.Id);
        var card = preview["entry"]!.AsObject();
        card["id"]!.GetValue<Guid>().ShouldBe(entryId);
        card["version"]!.GetValue<int>().ShouldBe(2);
        card["publishedAt"]!.GetValue<DateTimeOffset>().ShouldBe(Clock.GetUtcNow());
        card["wasTested"]!.GetValue<bool>().ShouldBeTrue();
        (await DirectoryRowsAsync()).ShouldBe(before, "the entry still shows its first version");

        using var republication = await client.PutAsJsonAsync($"{Path}/{entryId}", Publication(body), Cancellation);
        await OkAsync(republication);
        using var anonymous = CreateClient();
        var entries = await ReadAsync(anonymous, $"{ProductsPath}/{_product.Id}/entries");
        entries["entries"]!.AsArray().ShouldHaveSingleItem()!.ToJsonString().ShouldBe(card.ToJsonString());
    }

    /// <summary>
    /// #590: the preview of a republication names the product the directory shows the entry
    /// under — the target of a product merged since the entry was published —, as the publication
    /// answers it; the card is the one the target's page shows afterwards.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(PreviewRepublication_EntryOfAProductMergedSince_NamesTheTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task PreviewRepublication_EntryOfAProductMergedSince_NamesTheTarget()
    {
        using var client = CreateClient(TestUsers.Member);
        using var first = await client.PostAsJsonAsync(Path, Publication(Body()), Cancellation);
        var entryId = (await OkAsync(first))["entryId"]!.GetValue<Guid>();
        var target = ASoftwareProduct().Named("Beispiel Office Neu").ByVendor("Neu GmbH").Build();
        await StoreAsync(target);
        await ProductMerges.MergeAsync(Api.ConnectionString, _product.Id, target.Id, Cancellation);
        var body = Body();
        body.Remove("productIdentity");
        var before = await DirectoryRowsAsync();

        using var response = await client.PostAsJsonAsync($"{Path}/{entryId}/preview", body, Cancellation);

        var preview = await OkAsync(response);
        preview["product"]!.ToJsonString().ShouldBe(
            new JsonObject { ["id"] = target.Id, ["name"] = "Beispiel Office Neu", ["vendor"] = "Neu GmbH" }.ToJsonString());
        var card = preview["entry"]!.AsObject();
        card["id"]!.GetValue<Guid>().ShouldBe(entryId);
        card["version"]!.GetValue<int>().ShouldBe(2);
        (await DirectoryRowsAsync()).ShouldBe(before, "a preview stores nothing");

        using var republication = await client.PutAsJsonAsync($"{Path}/{entryId}", Publication(body), Cancellation);
        (await OkAsync(republication))["softwareProductId"]!.GetValue<Guid>().ShouldBe(target.Id);
        using var anonymous = CreateClient();
        var entries = await ReadAsync(anonymous, $"{ProductsPath}/{target.Id}/entries");
        entries["entries"]!.AsArray().ShouldHaveSingleItem()!.ToJsonString().ShouldBe(card.ToJsonString());
    }

    [Fact(DisplayName = "INV:PUB-15 INV:MOD-06 " + nameof(PreviewRepublication_EntryTheCallerCannotUpdate_IsRefusedAsThePublicationWouldBe))]
    [Trait("Invariant", "PUB-15")]
    [Trait("Invariant", "MOD-06")]
    public async Task PreviewRepublication_EntryTheCallerCannotUpdate_IsRefusedAsThePublicationWouldBe()
    {
        using var vendor = CreateClient(TestUsers.Member);
        using var first = await vendor.PostAsJsonAsync(Path, Publication(Body()), Cancellation);
        var entryId = (await OkAsync(first))["entryId"]!.GetValue<Guid>();
        using var auditor = CreateClient(TestUsers.OwnerA);
        var report = AnExperienceReport().PublishedBy(_vendor.Id).Build();
        await StoreAsync(report.Rows);

        using var otherProfile = await auditor.PostAsJsonAsync($"{Path}/{entryId}/preview", Body(_auditor.Id), Cancellation);
        using var unknown = await vendor.PostAsJsonAsync($"{Path}/{Guid.NewGuid()}/preview", Body(), Cancellation);
        using var otherOrigin = await vendor.PostAsJsonAsync($"{Path}/{report.Entry.Id}/preview", Body(), Cancellation);
        using var noGuid = await vendor.PostAsJsonAsync($"{Path}/not-an-id/preview", Body(), Cancellation);

        await ProblemAsync(otherProfile, HttpStatusCode.Conflict, ProblemTypes.ProfileMismatch);
        await ProblemAsync(unknown, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        await ProblemAsync(otherOrigin, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        await ProblemAsync(noGuid, HttpStatusCode.BadRequest, ProblemTypes.Validation);

        using var withdrawal = await vendor.DeleteAsync($"/api/v1/directory/entries/{entryId}", Cancellation);
        withdrawal.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        using var withdrawn = await vendor.PostAsJsonAsync($"{Path}/{entryId}/preview", Body(), Cancellation);
        using var withdrawnOfAnother = await auditor.PostAsJsonAsync($"{Path}/{entryId}/preview", Body(_auditor.Id), Cancellation);

        await ProblemAsync(withdrawn, HttpStatusCode.Conflict, ProblemTypes.EntryWithdrawn);
        await ProblemAsync(withdrawnOfAnother, HttpStatusCode.NotFound, ProblemTypes.NotFound);
    }

    // ---- The body and the refusals of the publication --------------------------------------------------

    /// <summary>The consent is not sent to an endpoint that stores nothing: the body has no member for it, nor for a request id.</summary>
    [Theory(DisplayName = "INV:PRV-08 " + nameof(Preview_BodyWithAConsentOrARequestId_Returns400))]
    [Trait("Invariant", "PRV-08")]
    [InlineData("consent")]
    [InlineData("clientRequestId")]
    [InlineData("channel")]
    public async Task Preview_BodyWithAConsentOrARequestId_Returns400(string member)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Publication(Body());
        foreach (var other in new[] { "consent", "clientRequestId" }.Where(m => m != member))
        {
            body.Remove(other);
        }

        if (member == "channel")
        {
            body["channel"] = "independent";
        }

        using var response = await client.PostAsJsonAsync(PreviewPath, body, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync(Cancellation));
    }

    [Fact(DisplayName = "INV:PRV-08 " + nameof(Preview_Answer_NamesNoConsent))]
    [Trait("Invariant", "PRV-08")]
    public async Task Preview_Answer_NamesNoConsent()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(PreviewPath, Body(), Cancellation);

        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        text.ShouldNotContain("consent", Case.Insensitive);
        text.ShouldNotContain("preview", Case.Insensitive, "the placeholder the checks run with is shown nowhere");
        response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue();
    }

    [Theory(DisplayName = "INV:PUB-08 INV:PUB-14 INV:PUB-11 " + nameof(Preview_WhatThePublicationWouldRefuse_IsRefusedTheSameWay))]
    [Trait("Invariant", "PUB-08")]
    [Trait("Invariant", "PUB-14")]
    [Trait("Invariant", "PUB-11")]
    [InlineData("profileOfAnotherKind", HttpStatusCode.Forbidden, ProblemTypes.ProfileKind, null)]
    [InlineData("foreignProfile", HttpStatusCode.BadRequest, ProblemTypes.Validation, "contributorProfileId")]
    [InlineData("noAppType", HttpStatusCode.BadRequest, ProblemTypes.Validation, "context.appTypeIds")]
    [InlineData("testedWithoutEvidence", HttpStatusCode.BadRequest, ProblemTypes.Validation, "testEvidences")]
    [InlineData("unknownProduct", HttpStatusCode.BadRequest, ProblemTypes.Validation, "productIdentity.softwareProductId")]
    [InlineData("excludedAppType", HttpStatusCode.BadRequest, ProblemTypes.SelectionExcluded, "context.appTypeIds[1]")]
    [InlineData("assessmentsWithoutParts", HttpStatusCode.UnprocessableEntity, ProblemTypes.Validation, "scope.productPartIds")]
    [InlineData("partsWithoutAssessments", HttpStatusCode.BadRequest, ProblemTypes.Validation, "scope")]
    [InlineData("levelNotAllowed", HttpStatusCode.BadRequest, ProblemTypes.Validation, "assessments[0].value")]
    [InlineData("criterionOutsideTheScope", HttpStatusCode.BadRequest, ProblemTypes.Validation, "assessments[0].criterionRevisionId")]
    public async Task Preview_WhatThePublicationWouldRefuse_IsRefusedTheSameWay(string change, HttpStatusCode status, string type, string? errorKey)
    {
        var user = change == "profileOfAnotherKind" ? TestUsers.OwnerA : TestUsers.Member;
        using var client = CreateClient(user);
        var body = Body();
        switch (change)
        {
            case "profileOfAnotherKind": body["contributorProfileId"] = _institution.Id; break;
            case "foreignProfile": body["contributorProfileId"] = _auditor.Id; break;
            case "noAppType": body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray() }; break;
            case "testedWithoutEvidence": body["wasTested"] = true; break;
            case "unknownProduct": body["productIdentity"] = new JsonObject { ["softwareProductId"] = Guid.NewGuid() }; break;
            case "excludedAppType":
                body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web", "hardware"), ["useCaseTemplateIds"] = new JsonArray("hr") };
                break;
            case "assessmentsWithoutParts": body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled")); break;
            case "partsWithoutAssessments": body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") }; break;
            case "levelNotAllowed":
                body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
                body["assessments"] = new JsonArray(Assessment(Keys.PriorityAllLevels, "notApplicable"));
                break;
            default:
                body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
                body["assessments"] = new JsonArray(Assessment(Keys.AudioOnly, "fulfilled"));
                break;
        }

        // The publication of the same statement is refused with the same status, type and field.
        foreach (var (path, sent) in new[] { (PreviewPath, body), (Path, Publication(body)) })
        {
            using var response = await client.PostAsJsonAsync(path, sent, Cancellation);

            var problem = await ProblemAsync(response, status, type);
            if (errorKey is not null)
            {
                problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe([errorKey], path);
            }
        }
    }

    [Fact(DisplayName = "INV:SEC-10 " + nameof(Preview_UnconfirmedAddressOrAnonymous_IsRefused))]
    [Trait("Invariant", "SEC-10")]
    public async Task Preview_UnconfirmedAddressOrAnonymous_IsRefused()
    {
        using var unconfirmed = CreateClient(TestUsers.ReaderB);
        using var anonymous = CreateClient();

        using var forbidden = await unconfirmed.PostAsJsonAsync(PreviewPath, Body(_unconfirmed.Id), Cancellation);
        using var unauthorized = await anonymous.PostAsJsonAsync(PreviewPath, Body(), Cancellation);
        using var unauthorizedUpdate = await anonymous.PostAsJsonAsync($"{Path}/{Guid.NewGuid()}/preview", Body(), Cancellation);

        await ProblemAsync(forbidden, HttpStatusCode.Forbidden, ProblemTypes.EmailUnconfirmed);
        unauthorized.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        unauthorizedUpdate.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    // ---- Helpers ---------------------------------------------------------------------------------------

    /// <summary>The smallest preview: the vendor profile, the stored product, Web, not tested, no assessments.</summary>
    private JsonObject Body(Guid? profileId = null) => new()
    {
        ["contributorProfileId"] = profileId ?? _vendor.Id,
        ["productIdentity"] = new JsonObject { ["softwareProductId"] = _product.Id },
        ["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web") },
        ["wasTested"] = false,
    };

    /// <summary>The publication of a previewed statement: the same body with a request id and a consent.</summary>
    private JsonObject Publication(JsonObject preview)
    {
        var body = preview.DeepClone().AsObject();
        body["clientRequestId"] = Guid.NewGuid();
        body["consent"] = new JsonObject
        {
            ["givenBy"] = "Leitung IT",
            ["onBehalfOf"] = "Fiktiva GmbH",
            ["consentedAt"] = Day(Today.AddDays(-7)),
            ["confirmed"] = true,
        };
        return body;
    }

    private JsonObject Evidence(
        string kind, string? testTypeId = null, string? otherTestTypeName = null, string? testedVersion = null, string? evidenceUrl = null)
    {
        var evidence = new JsonObject { ["testKind"] = kind, ["testedBy"] = "Prüfstelle Nord", ["testDate"] = Day(Today.AddDays(-30)) };
        foreach (var (name, value) in new[]
                 {
                     ("testTypeId", testTypeId), ("otherTestTypeName", otherTestTypeName), ("testedVersion", testedVersion), ("evidenceUrl", evidenceUrl),
                 })
        {
            if (value is not null)
            {
                evidence[name] = value;
            }
        }

        return evidence;
    }

    private JsonObject Assessment(string criterionKey, string value, string? note = null)
    {
        var assessment = new JsonObject { ["criterionRevisionId"] = _revisions[criterionKey], ["value"] = value };
        if (note is not null)
        {
            assessment["note"] = note;
        }

        return assessment;
    }

    private static string Day(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<JsonObject> OkAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        return JsonNode.Parse(text).ShouldNotBeNull().AsObject();
    }

    private static async Task<JsonObject> ReadAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path, Cancellation);
        return await OkAsync(response);
    }

    private static async Task<JsonElement> ProblemAsync(HttpResponseMessage response, HttpStatusCode status, string type)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(status, text);
        using var body = JsonDocument.Parse(text);
        body.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/problems/" + type);
        return body.RootElement.Clone();
    }

    private static List<string> Names(JsonObject node) => [.. node.Select(p => p.Key)];

    /// <summary>Every row of every table of the <c>directory</c> schema as JSON text, sorted: equal lists mean nothing was written or changed.</summary>
    private async Task<List<string>> DirectoryRowsAsync()
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        var tables = new List<string>();
        await using (var list = new NpgsqlCommand(
                         $"SELECT table_name FROM information_schema.tables WHERE table_schema = '{DirectoryDbContext.Schema}' ORDER BY table_name", connection))
        await using (var reader = await list.ExecuteReaderAsync(Cancellation))
        {
            while (await reader.ReadAsync(Cancellation))
            {
                if (reader.GetString(0) != DirectoryDbContext.HistoryTable)
                {
                    tables.Add(reader.GetString(0));
                }
            }
        }

        var rows = new List<string>();
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand(
                $"SELECT to_jsonb(t)::text FROM {DirectoryDbContext.Schema}.\"{table}\" t", connection);
            await using var reader = await command.ExecuteReaderAsync(Cancellation);
            while (await reader.ReadAsync(Cancellation))
            {
                rows.Add($"{table}: {reader.GetString(0)}");
            }
        }

        rows.Sort(StringComparer.Ordinal);
        return rows;
    }
}
