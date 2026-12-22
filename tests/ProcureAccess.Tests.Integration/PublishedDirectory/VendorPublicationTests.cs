// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Time;
using ProcureAccess.Modules.Platform.Persistence.Configurations;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;
using Fulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <c>POST /api/v1/directory/vendor-publications</c> and <c>PUT …/{entryId}</c> against PostgreSQL
/// (S8-17; ARCHITECTURE §4.6, §7.2; SPEC R-VEN-01 – R-VEN-07, §8.26): a vendor or auditor profile
/// publishes a test result of the vendor side (PUB-08) without an organisation (PUB-04), about a
/// product of the directory or a new one (PUB-07), in a context of its own statement (PUB-11),
/// tested or not, with evidences (PUB-02), without assessments (PUB-14) or with the whole scope of
/// the catalog (PUB-12, CAT-15), once per request id (PUB-06), with a consent that is stored with
/// each version and shown nowhere (PUB-05, PRV-08) — and again only under the same profile, never
/// after a withdrawal (PUB-15, MOD-06).
/// </summary>
/// <remarks>
/// The Tenants fixture with its accounts; the user without organisation (<c>member</c>) holds a
/// vendor profile, Owner A an auditor's and an institution's, Editor A an individual's, Reader B —
/// whose address is not confirmed — a vendor's, and one vendor profile belongs to nobody here. The
/// catalog is the MiniCatalog with <c>T.1</c> active. The rate limit is in <c>RateLimitTests</c>.
/// </remarks>
public sealed class VendorPublicationTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Marker = "SENTINEL-";
    private const string Path = "/api/v1/directory/vendor-publications";
    private const string ProductsPath = "/api/v1/directory/products";

    private ContributorProfile _vendor = null!;
    private ContributorProfile _auditor = null!;
    private ContributorProfile _institution = null!;
    private ContributorProfile _individual = null!;
    private ContributorProfile _unconfirmed = null!;
    private ContributorProfile _ofNobody = null!;
    private SoftwareProduct _product = null!;
    private IReadOnlyDictionary<string, int> _revisions = null!;
    private AppTimeZone _timeZone = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private DateOnly Today => _timeZone.DayOf(Clock.GetUtcNow());

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        await StoreAccountsProfilesAndProductAsync();

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T1Version, Cancellation);
        _revisions = titles.ShouldNotBeNull().ToDictionary(c => c.Key, c => c.RevisionId, StringComparer.Ordinal);
        _timeZone = scope.ServiceProvider.GetRequiredService<AppTimeZone>();
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- PUB-08, PUB-04, PUB-02, PUB-11, PUB-12: what a vendor publication becomes -----------------

    [Fact(DisplayName = "INV:PUB-08 INV:PUB-04 INV:PUB-02 INV:PUB-11 INV:PUB-12 " + nameof(Publish_NewProductWithEverything_IsStoredAsAStatementOfTheVendorSideWithItsConsentAndTheWholeScope))]
    [Trait("Invariant", "PUB-08")]
    [Trait("Invariant", "PUB-04")]
    [Trait("Invariant", "PUB-02")]
    [Trait("Invariant", "PUB-11")]
    [Trait("Invariant", "PUB-12")]
    public async Task Publish_NewProductWithEverything_IsStoredAsAStatementOfTheVendorSideWithItsConsentAndTheWholeScope()
    {
        // `member` belongs to no organisation (PUB-04).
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
            ["appTypeIds"] = new JsonArray("web", "mobileOpen"),
            ["useCaseTemplateIds"] = new JsonArray("hr", "databaseApplication", "hr"),
        };
        body["wasTested"] = true;
        body["testEvidences"] = new JsonArray(
            Evidence("procedure", testTypeId: "softwareTest", testedVersion: "4.2", evidenceUrl: "https://fiktiva.example/bericht"),
            Evidence("other", otherTestTypeName: "Hausprüfung"),
            Evidence("own"));
        body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
        body["assessments"] = new JsonArray(
            Assessment(Keys.DefaultOnly, "slightRestriction", "Kontrast im Kalender."),
            Assessment(Keys.PriorityAllLevels, "notApplicable"));

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        var published = await PublishedAsync(response);
        Names(published).ShouldBe(["softwareProductId", "entryId", "versionNumber", "publishedAt"]);
        published.GetProperty("versionNumber").GetInt32().ShouldBe(1);
        published.GetProperty("publishedAt").GetDateTimeOffset().ShouldBe(Clock.GetUtcNow());

        await using var directory = Directory();
        var product = await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id != _product.Id, Cancellation);
        product.ShouldSatisfyAllConditions(
            p => p.Id.ShouldBe(published.GetProperty("softwareProductId").GetGuid()),
            p => p.Name.ShouldBe("Fiktiva Zeiterfassung"),
            p => p.VendorName.ShouldBe("Fiktiva GmbH"),
            p => p.WebsiteUrl.ShouldBe("https://fiktiva.example/zeit"));
        var entry = await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation);
        entry.ShouldSatisfyAllConditions(
            e => e.Id.ShouldBe(published.GetProperty("entryId").GetGuid()),
            e => e.SoftwareProductId.ShouldBe(product.Id),
            e => e.Channel.ShouldBe(Channel.VendorOrAuditor),
            e => e.OriginKind.ShouldBe(OriginKind.VendorPublication),
            e => e.ContributorProfileId.ShouldBe(_vendor.Id),
            e => e.SourceCandidateProductId.ShouldBeNull(),
            e => e.State.ShouldBe(EntryState.Published));
        var version = await directory.PublishedEntryVersions.AsNoTracking().SingleAsync(Cancellation);
        version.ShouldSatisfyAllConditions(
            v => v.WasTested.ShouldBe(true),
            v => v.CatalogReleaseVersion.ShouldBe(MiniCatalog.T1Version),
            v => v.ContextSource.ShouldBe(ContextSource.VendorDeclared),
            v => v.ClientRequestId.ShouldBe(body["clientRequestId"]!.GetValue<Guid>()));
        (await directory.PublishedEntryAppTypes.AsNoTracking().Select(a => a.AppTypeKey).ToListAsync(Cancellation))
            .ShouldBe(["web", "mobileOpen"], ignoreOrder: true);
        (await directory.PublishedEntryUseCases.AsNoTracking().Select(u => u.UseCaseTemplateKey).ToListAsync(Cancellation))
            .ShouldBe(["hr", "databaseApplication"], ignoreOrder: true);
        (await directory.PublishedTestEvidences.AsNoTracking().ToListAsync(Cancellation))
            .Select(e => (e.TestKind, e.TestTypeKey, e.OtherTestTypeName, e.TestedByName, e.TestDate, e.TestedVersion, e.EvidenceUrl))
            .ShouldBe(
            [
                (TestKind.Procedure, "softwareTest", null, "Prüfstelle Nord", Today.AddDays(-30), "4.2", "https://fiktiva.example/bericht"),
                (TestKind.Other, null, "Hausprüfung", "Prüfstelle Nord", Today.AddDays(-30), null, null),
                (TestKind.Own, null, null, "Prüfstelle Nord", Today.AddDays(-30), null, null),
            ],
            ignoreOrder: true);
        (await directory.PublicationConsents.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            c => c.PublishedEntryVersionId.ShouldBe(version.Id),
            c => c.ConsentGivenBy.ShouldBe("Leitung IT"),
            c => c.OnBehalfOf.ShouldBe("Fiktiva GmbH"),
            c => c.ConsentedAt.ShouldBe(_timeZone.StartOf(Today.AddDays(-7)), "the start of the stated day in App:TimeZone"),
            c => c.EvidenceNote.ShouldBe("schriftlich per E-Mail"));

        // The scope is the catalog's for Web and Mobile with the base part; every criterion of it is
        // stored, „Nicht eingeschätzt“ where the body said nothing (PUB-12).
        var scope = await ScopeOfAsync(["web", "mobileOpen"], ["base"]);
        scope.Count.ShouldBeGreaterThan(2);
        var stored = await directory.PublishedAssessments.AsNoTracking().ToListAsync(Cancellation);
        stored.Select(a => a.CriterionRevisionId).ShouldBe(scope, ignoreOrder: true);
        stored.Where(a => a.Fulfillment != Fulfillment.Unknown).Select(a => (a.CriterionRevisionId, a.Fulfillment, a.EvidenceNote)).ShouldBe(
            [
                (_revisions[Keys.DefaultOnly], Fulfillment.SlightRestriction, "Kontrast im Kalender."),
                (_revisions[Keys.PriorityAllLevels], Fulfillment.NotApplicable, null),
            ],
            ignoreOrder: true);
        stored.ShouldNotContain(a => a.CriterionRevisionId == _revisions[Keys.AudioOnly], "the audio part was not stated");
        stored.ShouldNotContain(a => a.CriterionRevisionId == _revisions[Keys.ProcedureSoftwareTest], "„Geprüft nach …“ is never assessed (CAT-17)");
    }

    [Fact(DisplayName = "INV:PUB-14 INV:SIG-03 " + nameof(Publish_WithoutAssessmentsAndNotTested_StoresNoAssessmentRowAndReadsWithoutFulfillment))]
    [Trait("Invariant", "PUB-14")]
    [Trait("Invariant", "SIG-03")]
    public async Task Publish_WithoutAssessmentsAndNotTested_StoresNoAssessmentRowAndReadsWithoutFulfillment()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(Path, Body(), Cancellation);

        var published = await PublishedAsync(response);
        await using var directory = Directory();
        (await directory.PublishedAssessments.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedTestEvidences.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedEntryVersions.AsNoTracking().SingleAsync(Cancellation)).WasTested.ShouldBe(false);

        using var anonymous = CreateClient();
        using var entries = await ReadAsync(anonymous, $"{ProductsPath}/{_product.Id}/entries");
        var entry = entries.RootElement.GetProperty("entries").EnumerateArray().ShouldHaveSingleItem();
        entry.GetProperty("id").GetGuid().ShouldBe(published.GetProperty("entryId").GetGuid());
        entry.GetProperty("channel").GetString().ShouldBe("vendorOrAuditor");
        entry.GetProperty("wasTested").ValueKind.ShouldBe(JsonValueKind.False, "„Geprüft: Nein“ is shown too");
        entry.GetProperty("fulfillment").ValueKind.ShouldBe(JsonValueKind.Null, "no assessment, no counts — never eight zeros");
        entry.GetProperty("context").GetProperty("source").GetString().ShouldBe("vendorDeclared");
        using var detail = await ReadAsync(anonymous, $"/api/v1/directory/entries/{published.GetProperty("entryId").GetGuid()}");
        detail.RootElement.GetProperty("entry").GetProperty("fulfillment").ValueKind.ShouldBe(JsonValueKind.Null);
    }

    [Fact(DisplayName = "INV:PUB-14 " + nameof(Publish_AssessmentsWithoutProductParts_Returns422WithAFieldErrorAndStoresNothing))]
    [Trait("Invariant", "PUB-14")]
    public async Task Publish_AssessmentsWithoutProductParts_Returns422WithAFieldErrorAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled"));
        var withEmptyList = body.DeepClone().AsObject();
        withEmptyList["clientRequestId"] = Guid.NewGuid();
        withEmptyList["scope"] = new JsonObject { ["productPartIds"] = new JsonArray() };

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);
        using var emptyList = await client.PostAsJsonAsync(Path, withEmptyList, Cancellation);

        foreach (var refused in new[] { response, emptyList })
        {
            var problem = await ProblemAsync(refused, HttpStatusCode.UnprocessableEntity, ProblemTypes.Validation);
            ErrorKeys(problem).ShouldBe(["scope.productPartIds"]);
        }

        // With another field wrong it is one 400 that lists both, so a form shows all its errors at once.
        body["wasTested"] = null;
        using var both = await client.PostAsJsonAsync(Path, body, Cancellation);
        await ShouldBeValidationProblemAsync(both, "wasTested", "scope.productPartIds");
        await ShouldHaveStoredNothingAsync();
    }

    /// <summary>Owner decision S8-17 5 (a): product parts alone make no scope — the entry would show a row of „Nicht eingeschätzt“ instead of the note.</summary>
    [Fact(DisplayName = "INV:PUB-14 " + nameof(Publish_ProductPartsWithoutAnAssessment_Returns400AtScope))]
    [Trait("Invariant", "PUB-14")]
    public async Task Publish_ProductPartsWithoutAnAssessment_Returns400AtScope()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
        body["assessments"] = new JsonArray();

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await ShouldBeValidationProblemAsync(response, "scope");
        await ShouldHaveStoredNothingAsync();
    }

    // ---- PUB-08, PRV-04, SEC-10: who may publish ---------------------------------------------------

    [Fact(DisplayName = "INV:PUB-08 " + nameof(Publish_AuditorProfile_IsAStatementOfTheVendorSideToo))]
    [Trait("Invariant", "PUB-08")]
    public async Task Publish_AuditorProfile_IsAStatementOfTheVendorSideToo()
    {
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await client.PostAsJsonAsync(Path, Body(_auditor.Id), Cancellation);

        await PublishedAsync(response);
        await using var directory = Directory();
        (await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            e => e.Channel.ShouldBe(Channel.VendorOrAuditor),
            e => e.ContributorProfileId.ShouldBe(_auditor.Id));

        // Nothing of the organisation Owner A belongs to is stored (PRV-03).
        (await DirectoryValuesAsync())
            .Where(v => v.Value.Contains(Tenants.Build(Clock.GetUtcNow()).A.Id.ToString(), StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty();
    }

    [Theory(DisplayName = "INV:PUB-08 " + nameof(Publish_OwnProfileOfAnotherKind_Returns403ProfileKindAndStoresNothing))]
    [Trait("Invariant", "PUB-08")]
    [InlineData("institution")]
    [InlineData("individual")]
    public async Task Publish_OwnProfileOfAnotherKind_Returns403ProfileKindAndStoresNothing(string kind)
    {
        var (user, profile) = kind == "institution" ? (TestUsers.OwnerA, _institution) : (TestUsers.EditorA, _individual);
        using var client = CreateClient(user);

        using var response = await client.PostAsJsonAsync(Path, Body(profile.Id), Cancellation);

        await ProblemAsync(response, HttpStatusCode.Forbidden, ProblemTypes.ProfileKind);
        await ShouldHaveStoredNothingAsync();
    }

    /// <summary>One answer for a missing profile, an unknown one and one of somebody else — of whatever kind (PRV-04).</summary>
    [Fact(DisplayName = "INV:PRV-04 " + nameof(Publish_ProfileThatIsMissingUnknownOrNotTheCallers_AnswersTheSame400))]
    [Trait("Invariant", "PRV-04")]
    public async Task Publish_ProfileThatIsMissingUnknownOrNotTheCallers_AnswersTheSame400()
    {
        using var client = CreateClient(TestUsers.Member);
        var missing = Body();
        missing.Remove("contributorProfileId");
        var bodies = new List<string>();

        foreach (var body in new[] { missing, Body(Guid.NewGuid()), Body(_auditor.Id), Body(_institution.Id), Body(_ofNobody.Id) })
        {
            using var response = await client.PostAsJsonAsync(Path, body, Cancellation);
            var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
            ErrorKeys(problem).ShouldBe(["contributorProfileId"]);
            bodies.Add(problem.GetProperty("errors").GetRawText());
        }

        bodies.Distinct().Count().ShouldBe(1);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:SEC-10 " + nameof(Publish_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing))]
    [Trait("Invariant", "SEC-10")]
    public async Task Publish_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.ReaderB);

        using var response = await client.PostAsJsonAsync(Path, Body(_unconfirmed.Id), Cancellation);
        using var republication = await client.PutAsJsonAsync($"{Path}/{Guid.NewGuid()}", Body(_unconfirmed.Id), Cancellation);

        await ProblemAsync(response, HttpStatusCode.Forbidden, ProblemTypes.EmailUnconfirmed);
        await ProblemAsync(republication, HttpStatusCode.Forbidden, ProblemTypes.EmailUnconfirmed);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_Anonymous_Returns401()
    {
        using var client = CreateClient();

        using var response = await client.PostAsJsonAsync(Path, Body(), Cancellation);
        using var republication = await client.PutAsJsonAsync($"{Path}/{Guid.NewGuid()}", Body(), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        republication.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    /// <summary>
    /// Nothing a client sends makes the result anything else or ties it to a workspace: a channel,
    /// an organisation, a project and a candidate are unknown members, and an unknown member is refused.
    /// </summary>
    [Theory(DisplayName = "INV:PUB-08 INV:PUB-04 " + nameof(Publish_BodyNamesAChannelOrAWorkspace_Returns400AndStoresNothing))]
    [Trait("Invariant", "PUB-08")]
    [Trait("Invariant", "PUB-04")]
    [InlineData("channel")]
    [InlineData("organizationId")]
    [InlineData("projectId")]
    [InlineData("sourceCandidateProductId")]
    [InlineData("context.source")]
    [InlineData("consent.textVersion")]
    public async Task Publish_BodyNamesAChannelOrAWorkspace_Returns400AndStoresNothing(string member)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        switch (member)
        {
            case "channel": body["channel"] = "independent"; break;
            case "context.source": body["context"]!["source"] = "projectSelection"; break;
            case "consent.textVersion": body["consent"]!["textVersion"] = "2026-1"; break;
            default: body[member] = Guid.NewGuid(); break;
        }

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync(Cancellation));
        await ShouldHaveStoredNothingAsync();
    }

    // ---- PUB-08, PUB-05: the consent ---------------------------------------------------------------

    [Theory(DisplayName = "INV:PUB-08 " + nameof(Publish_ConsentMissingOrIncomplete_Returns400WithItsFieldErrorsAndStoresNothing))]
    [Trait("Invariant", "PUB-08")]
    [InlineData("missing", "consent.givenBy,consent.onBehalfOf,consent.consentedAt,consent.confirmed")]
    [InlineData("null", "consent.givenBy,consent.onBehalfOf,consent.consentedAt,consent.confirmed")]
    [InlineData("givenBy", "consent.givenBy")]
    [InlineData("onBehalfOf", "consent.onBehalfOf")]
    [InlineData("consentedAt", "consent.consentedAt")]
    [InlineData("future", "consent.consentedAt")]
    [InlineData("notConfirmed", "consent.confirmed")]
    [InlineData("confirmedMissing", "consent.confirmed")]
    [InlineData("tooLong", "consent.givenBy,consent.onBehalfOf,consent.evidenceNote")]
    public async Task Publish_ConsentMissingOrIncomplete_Returns400WithItsFieldErrorsAndStoresNothing(string change, string expected)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        var consent = body["consent"]!.AsObject();
        switch (change)
        {
            case "missing": body.Remove("consent"); break;
            case "null": body["consent"] = null; break;
            case "givenBy": consent["givenBy"] = "  "; break;
            case "onBehalfOf": consent.Remove("onBehalfOf"); break;
            case "consentedAt": consent.Remove("consentedAt"); break;
            case "future": consent["consentedAt"] = Day(Today.AddDays(1)); break;
            case "notConfirmed": consent["confirmed"] = false; break;
            case "confirmedMissing": consent.Remove("confirmed"); break;
            default:
                consent["givenBy"] = new string('a', 201);
                consent["onBehalfOf"] = new string('b', 201);
                consent["evidenceNote"] = new string('c', 201);
                break;
        }

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await ShouldBeValidationProblemAsync(response, expected.Split(','));
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:PUB-08 " + nameof(Publish_ConsentOfToday_IsAccepted))]
    [Trait("Invariant", "PUB-08")]
    public async Task Publish_ConsentOfToday_IsAccepted()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["consent"]!["consentedAt"] = Day(Today);
        body["consent"]!.AsObject().Remove("evidenceNote");

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await PublishedAsync(response);
        await using var directory = Directory();
        (await directory.PublicationConsents.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            c => c.ConsentedAt.ShouldBe(_timeZone.StartOf(Today)),
            c => c.EvidenceNote.ShouldBeNull());
    }

    // ---- PUB-02: tested, and the evidences ---------------------------------------------------------

    [Theory(DisplayName = "INV:PUB-02 " + nameof(Publish_TestStatusOrEvidencesWrong_Returns400AtTheirFieldsAndStoresNothing))]
    [Trait("Invariant", "PUB-02")]
    [InlineData("statusMissing", "wasTested")]
    [InlineData("testedWithoutEvidence", "testEvidences")]
    [InlineData("testedWithEmptyList", "testEvidences")]
    [InlineData("notTestedWithEvidence", "testEvidences")]
    [InlineData("sameProcedureTwice", "testEvidences[1].testTypeId")]
    [InlineData("dateInTheFuture", "testEvidences[0].testDate")]
    [InlineData("dateMissing", "testEvidences[0].testDate")]
    [InlineData("testerMissing", "testEvidences[0].testedBy")]
    [InlineData("unknownKind", "testEvidences[0].testKind")]
    [InlineData("unknownProcedure", "testEvidences[0].testTypeId")]
    [InlineData("procedureWithoutType", "testEvidences[0].testTypeId")]
    [InlineData("otherWithoutName", "testEvidences[0].otherTestTypeName")]
    [InlineData("ownWithType", "testEvidences[0].testTypeId")]
    [InlineData("urlWithoutHttps", "testEvidences[0].evidenceUrl")]
    [InlineData("nullEvidence", "testEvidences[0]")]
    public async Task Publish_TestStatusOrEvidencesWrong_Returns400AtTheirFieldsAndStoresNothing(string change, string expected)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["wasTested"] = true;
        var evidence = Evidence("procedure", testTypeId: "softwareTest");
        body["testEvidences"] = new JsonArray(evidence);
        switch (change)
        {
            case "statusMissing": body.Remove("wasTested"); body.Remove("testEvidences"); break;
            case "testedWithoutEvidence": body.Remove("testEvidences"); break;
            case "testedWithEmptyList": body["testEvidences"] = new JsonArray(); break;
            case "notTestedWithEvidence": body["wasTested"] = false; break;
            case "sameProcedureTwice": body["testEvidences"]!.AsArray().Add(Evidence("procedure", testTypeId: "softwareTest")); break;
            case "dateInTheFuture": evidence["testDate"] = Day(Today.AddDays(1)); break;
            case "dateMissing": evidence.Remove("testDate"); break;
            case "testerMissing": evidence["testedBy"] = " "; break;
            case "unknownKind": evidence["testKind"] = "certificate"; break;
            case "unknownProcedure": evidence["testTypeId"] = "noSuchTest"; break;
            case "procedureWithoutType": evidence.Remove("testTypeId"); break;
            case "otherWithoutName": evidence["testKind"] = "other"; evidence.Remove("testTypeId"); break;
            case "ownWithType": evidence["testKind"] = "own"; break;
            case "urlWithoutHttps": evidence["evidenceUrl"] = "http://fiktiva.example/bericht"; break;
            default: body["testEvidences"] = new JsonArray((JsonNode?)null); break;
        }

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await ShouldBeValidationProblemAsync(response, expected);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:PUB-02 " + nameof(Publish_TestedToday_IsAccepted))]
    [Trait("Invariant", "PUB-02")]
    public async Task Publish_TestedToday_IsAccepted()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["wasTested"] = true;
        var evidence = Evidence("procedure", testTypeId: "bikWeb");
        evidence["testDate"] = Day(Today);
        body["testEvidences"] = new JsonArray(evidence, Evidence("procedure", testTypeId: "softwareTest"));

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await PublishedAsync(response);
        await using var directory = Directory();
        (await directory.PublishedTestEvidences.AsNoTracking().Select(e => e.TestTypeKey).ToListAsync(Cancellation))
            .ShouldBe(["bikWeb", "softwareTest"], ignoreOrder: true);
    }

    // ---- PUB-07: the product -----------------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Publish_NewProduct_IsOfferedToEveryFlowByTheIdentityMatchesAndTakenByItsId))]
    [Trait("Invariant", "PUB-07")]
    public async Task Publish_NewProduct_IsOfferedToEveryFlowByTheIdentityMatchesAndTakenByItsId()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["productIdentity"] = new JsonObject { ["name"] = "Kontor Zeiterfassung", ["vendor"] = "Fiktiva GmbH" };
        using var first = await client.PostAsJsonAsync(Path, body, Cancellation);
        var productId = (await PublishedAsync(first)).GetProperty("softwareProductId").GetGuid();

        // The same resolver answers Flow B, Flow E and the hint of S33: a near-duplicate name finds the new product.
        using var matches = await ReadAsync(client, $"{ProductsPath}/identity-matches?name=Kontor%20Zeiterfasung&vendor=Fiktiva");
        var match = matches.RootElement.GetProperty("matches").EnumerateArray().ShouldHaveSingleItem();
        match.GetProperty("id").GetGuid().ShouldBe(productId);
        match.GetProperty("websiteUrl").ValueKind.ShouldBe(JsonValueKind.Null, "the website is optional");

        // Another profile publishes about it by its id: a second entry, no second product.
        using var auditor = CreateClient(TestUsers.OwnerA);
        var second = Body(_auditor.Id);
        second["productIdentity"] = new JsonObject { ["softwareProductId"] = productId };
        using var response = await auditor.PostAsJsonAsync(Path, second, Cancellation);

        (await PublishedAsync(response)).GetProperty("softwareProductId").GetGuid().ShouldBe(productId);
        await using var directory = Directory();
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(2);
        (await directory.PublishedEntries.CountAsync(e => e.SoftwareProductId == productId, Cancellation)).ShouldBe(2);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Publish_ProductThatWasMerged_PublishesUnderItsTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Publish_ProductThatWasMerged_PublishesUnderItsTarget()
    {
        var duplicate = ASoftwareProduct().Named("Beispiel Office (alt)").Build();
        duplicate.MergeInto(_product);
        await StoreAsync(duplicate);
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["productIdentity"] = new JsonObject { ["softwareProductId"] = duplicate.Id };

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        (await PublishedAsync(response)).GetProperty("softwareProductId").GetGuid().ShouldBe(_product.Id);
    }

    [Theory(DisplayName = "INV:PUB-07 " + nameof(Publish_ProductIdentityWrong_Returns400AtItsFieldAndCreatesNoProduct))]
    [Trait("Invariant", "PUB-07")]
    [InlineData("missing", "productIdentity")]
    [InlineData("empty", "productIdentity")]
    [InlineData("both", "productIdentity")]
    [InlineData("unknownId", "productIdentity.softwareProductId")]
    [InlineData("nameMissing", "productIdentity.name")]
    [InlineData("vendorMissing", "productIdentity.vendor")]
    [InlineData("nameTooLong", "productIdentity.name")]
    [InlineData("controlCharacter", "productIdentity.name")]
    [InlineData("websiteWithoutHttps", "productIdentity.website")]
    public async Task Publish_ProductIdentityWrong_Returns400AtItsFieldAndCreatesNoProduct(string change, string expected)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["productIdentity"] = change switch
        {
            "missing" => null,
            "empty" => new JsonObject(),
            "both" => new JsonObject { ["softwareProductId"] = _product.Id, ["name"] = "Neu" },
            "unknownId" => new JsonObject { ["softwareProductId"] = Guid.NewGuid() },
            "nameMissing" => new JsonObject { ["vendor"] = "Fiktiva GmbH" },
            "vendorMissing" => new JsonObject { ["name"] = "Neu" },
            "nameTooLong" => new JsonObject { ["name"] = new string('n', 201), ["vendor"] = "Fiktiva GmbH" },
            "controlCharacter" => new JsonObject { ["name"] = "Neu\u0000", ["vendor"] = "Fiktiva GmbH" },
            _ => new JsonObject { ["name"] = "Neu", ["vendor"] = "Fiktiva GmbH", ["website"] = "http://fiktiva.example" },
        };

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await ShouldBeValidationProblemAsync(response, expected);
        await ShouldHaveStoredNothingAsync();
    }

    // ---- PUB-11: the context -----------------------------------------------------------------------

    [Theory(DisplayName = "INV:PUB-11 " + nameof(Publish_ContextTheCatalogDoesNotKnow_Returns400AtItsFieldAndStoresNothing))]
    [Trait("Invariant", "PUB-11")]
    [InlineData("noContext", "context.appTypeIds")]
    [InlineData("noAppType", "context.appTypeIds")]
    [InlineData("unknownAppType", "context.appTypeIds[1]")]
    [InlineData("unknownUseCase", "context.useCaseTemplateIds[1]")]
    public async Task Publish_ContextTheCatalogDoesNotKnow_Returns400AtItsFieldAndStoresNothing(string change, string expected)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["context"] = change switch
        {
            "noContext" => null,
            "noAppType" => new JsonObject { ["appTypeIds"] = new JsonArray(), ["useCaseTemplateIds"] = new JsonArray("hr") },
            "unknownAppType" => new JsonObject { ["appTypeIds"] = new JsonArray("web", "toaster") },
            _ => new JsonObject { ["appTypeIds"] = new JsonArray("web"), ["useCaseTemplateIds"] = new JsonArray("hr", "gardening") },
        };

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await ShouldBeValidationProblemAsync(response, expected);
        await ShouldHaveStoredNothingAsync();
    }

    /// <summary>The exclusions of the active release apply as in S10: in <c>T.1</c> the HR use case excludes Hardware, and Mobile excludes the audio part.</summary>
    [Theory(DisplayName = "INV:PUB-11 " + nameof(Publish_SelectionTheActiveReleaseExcludes_Returns400SelectionExcludedAtTheExcludedValue))]
    [Trait("Invariant", "PUB-11")]
    [InlineData("appTypeByUseCase", "context.appTypeIds[1]")]
    [InlineData("appTypeByTheSecondUseCase", "context.appTypeIds[1]")]
    [InlineData("productPartByAppType", "scope.productPartIds[1]")]
    [InlineData("productPartByUseCase", "scope.productPartIds[1]")]
    public async Task Publish_SelectionTheActiveReleaseExcludes_Returns400SelectionExcludedAtTheExcludedValue(string change, string expected)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        switch (change)
        {
            case "appTypeByUseCase":
                body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web", "hardware"), ["useCaseTemplateIds"] = new JsonArray("hr") };
                break;
            case "appTypeByTheSecondUseCase":
                body["context"] = new JsonObject
                {
                    ["appTypeIds"] = new JsonArray("web", "hardware"),
                    ["useCaseTemplateIds"] = new JsonArray("databaseApplication", "hr"),
                };
                break;
            case "productPartByAppType":
                body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("mobileOpen") };
                body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base", "audio") };
                body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled"));
                break;
            default:
                body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web"), ["useCaseTemplateIds"] = new JsonArray("hr") };
                body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base", "video") };
                body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled"));
                break;
        }

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.SelectionExcluded);
        ErrorKeys(problem).ShouldBe([expected]);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_NoActiveRelease_Returns404()
    {
        await Api.ResetDatabaseAsync();
        await StoreAccountsProfilesAndProductAsync();
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(Path, Body(), Cancellation);

        // The filter values are stored, so the context is known: there is only no release to pin the statement to.
        await ProblemAsync(response, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        await ShouldHaveStoredNothingAsync();
    }

    // ---- PUB-12, CAT-15: scope and levels from the catalog -----------------------------------------

    /// <summary>
    /// In <c>T.1</c> the criterion 99.1 allows „nicht anwendbar“ only through the App-Test, which is
    /// mapped to Mobile: for Web alone the level is refused, for Web and Mobile it is the union.
    /// </summary>
    [Fact(DisplayName = "INV:CAT-15 " + nameof(Publish_LevelOfAnAssessment_IsCheckedAgainstTheUnionOfTheStatedAppTypes))]
    [Trait("Invariant", "CAT-15")]
    public async Task Publish_LevelOfAnAssessment_IsCheckedAgainstTheUnionOfTheStatedAppTypes()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled"), Assessment(Keys.PriorityAllLevels, "notApplicable"));

        using var webOnly = await client.PostAsJsonAsync(Path, body, Cancellation);

        await ShouldBeValidationProblemAsync(webOnly, "assessments[1].value");
        await ShouldHaveStoredNothingAsync();

        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web", "mobileOpen") };
        using var withMobile = await client.PostAsJsonAsync(Path, body, Cancellation);

        await PublishedAsync(withMobile);
    }

    [Theory(DisplayName = "INV:PUB-12 INV:CAT-15 " + nameof(Publish_AssessmentTheScopeDoesNotOffer_Returns400AtItsFieldAndStoresNothing))]
    [Trait("Invariant", "PUB-12")]
    [Trait("Invariant", "CAT-15")]
    [InlineData("criterionOfAnotherPart", "assessments[0].criterionRevisionId")]
    [InlineData("procedureCriterion", "assessments[0].criterionRevisionId")]
    [InlineData("unknownCriterion", "assessments[0].criterionRevisionId")]
    [InlineData("criterionTwice", "assessments[1].criterionRevisionId")]
    [InlineData("unknownValue", "assessments[0].value")]
    [InlineData("valueUnknown", "assessments[0].value")]
    [InlineData("noteTooLong", "assessments[0].note")]
    [InlineData("unknownProductPart", "scope.productPartIds[1]")]
    [InlineData("withoutTheBasePart", "scope.productPartIds")]
    public async Task Publish_AssessmentTheScopeDoesNotOffer_Returns400AtItsFieldAndStoresNothing(string change, string expected)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
        var assessment = Assessment(Keys.DefaultOnly, "fulfilled");
        body["assessments"] = new JsonArray(assessment);
        switch (change)
        {
            // The audio criterion applies to Web only with the audio part, which is not stated.
            case "criterionOfAnotherPart": assessment["criterionRevisionId"] = _revisions[Keys.AudioOnly]; break;
            case "procedureCriterion": assessment["criterionRevisionId"] = _revisions[Keys.ProcedureSoftwareTest]; break;
            case "unknownCriterion": assessment["criterionRevisionId"] = int.MaxValue; break;
            case "criterionTwice": body["assessments"]!.AsArray().Add(Assessment(Keys.DefaultOnly, "barrier")); break;
            case "unknownValue": assessment["value"] = "excellent"; break;
            case "valueUnknown": assessment["value"] = "unknown"; break;
            case "noteTooLong": assessment["note"] = new string('n', 1001); break;
            case "unknownProductPart": body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base", "smell") }; break;
            default: body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("video") }; break;
        }

        using var response = await client.PostAsJsonAsync(Path, body, Cancellation);

        await ShouldBeValidationProblemAsync(response, expected);
        await ShouldHaveStoredNothingAsync();
    }

    // ---- SPEC §7.2: how much one body may carry (S9-06, TD-122) ---------------------------------------

    [Fact]
    public async Task Publish_MoreAssessmentsThanTheReleaseHasCriteria_Returns400AtAssessmentsAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.Member);
        // `_revisions` names every criterion of the release, so its count is the limit.
        JsonObject BodyWith(int assessments)
        {
            var body = Body();
            body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
            body["assessments"] = new JsonArray([.. Enumerable.Range(0, assessments).Select(_ => (JsonNode)Assessment(Keys.DefaultOnly, "fulfilled"))]);
            return body;
        }

        using var tooMany = await client.PostAsJsonAsync(Path, BodyWith(_revisions.Count + 1), Cancellation);
        var previewBody = BodyWith(_revisions.Count + 1);
        previewBody.Remove("consent");
        previewBody.Remove("clientRequestId");
        using var preview = await client.PostAsJsonAsync(Path + "/preview", previewBody, Cancellation);
        // At the limit the list is read entry by entry: here every entry after the first repeats its criterion.
        using var atTheLimit = await client.PostAsJsonAsync(Path, BodyWith(_revisions.Count), Cancellation);

        await ShouldBeValidationProblemAsync(tooMany, "assessments");
        await ShouldBeValidationProblemAsync(preview, "assessments");
        var entries = ErrorKeys(await ProblemAsync(atTheLimit, HttpStatusCode.BadRequest, ProblemTypes.Validation));
        entries.ShouldNotContain("assessments");
        entries.ShouldNotBeEmpty();
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_MoreEvidencesThanTheSetting_Returns400AtTestEvidencesAndTheLimitItselfIsAccepted()
    {
        using var client = CreateClient(TestUsers.Member);
        var max = Api.Factory.Services.GetRequiredService<IConfiguration>().GetValue<int>("Directory:VendorPublication:MaxTestEvidences");
        max.ShouldBe(20, "the default of SPEC §7.2");
        JsonObject BodyWith(int evidences)
        {
            var body = Body();
            body["wasTested"] = true;
            body["testEvidences"] = new JsonArray([.. Enumerable.Range(0, evidences).Select(_ => (JsonNode)Evidence("own"))]);
            return body;
        }

        using var tooMany = await client.PostAsJsonAsync(Path, BodyWith(max + 1), Cancellation);
        var previewBody = BodyWith(max + 1);
        previewBody.Remove("consent");
        previewBody.Remove("clientRequestId");
        using var preview = await client.PostAsJsonAsync(Path + "/preview", previewBody, Cancellation);

        // One error for the list, none for its entries.
        await ShouldBeValidationProblemAsync(tooMany, "testEvidences");
        await ShouldBeValidationProblemAsync(preview, "testEvidences");
        await ShouldHaveStoredNothingAsync();

        using var atTheLimit = await client.PostAsJsonAsync(Path, BodyWith(max), Cancellation);
        atTheLimit.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Settings_SignedIn_NameTheLimitOfEvidencesAndAnonymousGets401()
    {
        using var client = CreateClient(TestUsers.Member);
        using var anonymous = Api.Factory.CreateDefaultClient(BaseAddress);

        using var settings = await ReadAsync(client, Path + "/settings");
        using var refused = await anonymous.GetAsync(Path + "/settings", Cancellation);

        Names(settings.RootElement).ShouldBe(["maxTestEvidences"]);
        settings.RootElement.GetProperty("maxTestEvidences").GetInt32().ShouldBe(20);
        refused.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    // ---- PUB-06: once per request id ---------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestAgain_AnswersTheSameAndStoresNothingNew))]
    [Trait("Invariant", "PUB-06")]
    public async Task Publish_SameRequestAgain_AnswersTheSameAndStoresNothingNew()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["productIdentity"] = new JsonObject { ["name"] = "Fiktiva Planer", ["vendor"] = "Fiktiva GmbH" };
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web", "mobileOpen"), ["useCaseTemplateIds"] = new JsonArray("hr") };
        using var first = await client.PostAsJsonAsync(Path, body, Cancellation);
        var published = (await PublishedAsync(first)).GetRawText();
        Clock.Advance(TimeSpan.FromMinutes(5));

        // The same choices in another order are the same request.
        body["context"] = new JsonObject { ["useCaseTemplateIds"] = new JsonArray("hr"), ["appTypeIds"] = new JsonArray("mobileOpen", "web") };
        using var again = await client.PostAsJsonAsync(Path, body, Cancellation);

        (await PublishedAsync(again)).GetRawText().ShouldBe(published);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(2, "the replay creates no second product");
        (await directory.PublicationConsents.CountAsync(Cancellation)).ShouldBe(1);
    }

    [Theory(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestIdWithAnotherBody_Returns409RequestConflictAndStoresNoSecondVersion))]
    [Trait("Invariant", "PUB-06")]
    [InlineData("wasTested")]
    [InlineData("consent")]
    [InlineData("product")]
    [InlineData("republication")]
    public async Task Publish_SameRequestIdWithAnotherBody_Returns409RequestConflictAndStoresNoSecondVersion(string change)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        using var first = await client.PostAsJsonAsync(Path, body, Cancellation);
        var entryId = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();
        var path = Path;
        switch (change)
        {
            case "wasTested":
                body["wasTested"] = true;
                body["testEvidences"] = new JsonArray(Evidence("own"));
                break;
            case "consent": body["consent"]!["givenBy"] = "Jemand anderes"; break;
            case "product": body["productIdentity"] = new JsonObject { ["name"] = "Anderes Produkt", ["vendor"] = "Fiktiva GmbH" }; break;
            default: path = $"{Path}/{entryId}"; break;
        }

        using var response = change == "republication"
            ? await client.PutAsJsonAsync(path, body, Cancellation)
            : await client.PostAsJsonAsync(path, body, Cancellation);

        await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.RequestConflict);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(1);
    }

    // ---- PUB-05, PUB-15, MOD-06: republication -----------------------------------------------------

    [Fact(DisplayName = "INV:PUB-05 INV:PUB-15 " + nameof(Republish_SameProfile_AddsAnImmutableVersionWithItsOwnConsentAndShowsIt))]
    [Trait("Invariant", "PUB-05")]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_SameProfile_AddsAnImmutableVersionWithItsOwnConsentAndShowsIt()
    {
        using var client = CreateClient(TestUsers.Member);
        var first = Body();
        first["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
        first["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "barrier", "Erste Fassung."));
        using var firstResponse = await client.PostAsJsonAsync(Path, first, Cancellation);
        var entryId = (await PublishedAsync(firstResponse)).GetProperty("entryId").GetGuid();
        var before = await DirectoryValuesAsync();
        Clock.Advance(TimeSpan.FromDays(40));

        // A new test result: tested now, another context, no assessments — and a consent of its own.
        // `productIdentity` is not read: the entry has its product.
        var second = Body();
        second.Remove("productIdentity");
        second["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("softwareOpen") };
        second["wasTested"] = true;
        second["testEvidences"] = new JsonArray(Evidence("procedure", testTypeId: "softwareTest"));
        second["consent"] = Consent("Geschäftsführung", "Fiktiva Holding", Today.AddDays(-1), null);
        using var response = await client.PutAsJsonAsync($"{Path}/{entryId}", second, Cancellation);

        var published = await PublishedAsync(response);
        published.GetProperty("entryId").GetGuid().ShouldBe(entryId, "the same entry: links and reports stay attached");
        published.GetProperty("versionNumber").GetInt32().ShouldBe(2);
        published.GetProperty("softwareProductId").GetGuid().ShouldBe(_product.Id);

        await using var directory = Directory();
        var entry = await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation);
        var versions = await directory.PublishedEntryVersions.AsNoTracking().OrderBy(v => v.VersionNumber).ToListAsync(Cancellation);
        versions.Select(v => v.VersionNumber).ShouldBe([1, 2]);
        entry.CurrentVersionId.ShouldBe(versions[1].Id);
        entry.FirstPublishedAt.ShouldBe(versions[0].PublishedAt);
        versions[1].PublishedAt.ShouldBe(Clock.GetUtcNow());

        // Every version has its own consent record; the second one names nothing of the first (PUB-05).
        var consents = await directory.PublicationConsents.AsNoTracking().ToListAsync(Cancellation);
        consents.Select(c => (c.PublishedEntryVersionId, c.ConsentGivenBy, c.OnBehalfOf, c.EvidenceNote)).ShouldBe(
            [
                (versions[0].Id, "Leitung IT", "Fiktiva GmbH", "schriftlich per E-Mail"),
                (versions[1].Id, "Geschäftsführung", "Fiktiva Holding", null),
            ],
            ignoreOrder: true);

        // The first version is as it was: every value stored before is still there.
        var after = await DirectoryValuesAsync();
        foreach (var value in before.Where(v => !v.Column.StartsWith("PublishedEntries.", StringComparison.Ordinal)))
        {
            after.ShouldContain(value);
        }

        (await directory.PublishedAssessments.AsNoTracking().Where(a => a.PublishedEntryVersionId == versions[1].Id).CountAsync(Cancellation))
            .ShouldBe(0, "the new version has no assessments and takes none over");

        // The directory shows the new version, and the earlier one stays readable.
        using var anonymous = CreateClient();
        using var detail = await ReadAsync(anonymous, $"/api/v1/directory/entries/{entryId}");
        detail.RootElement.GetProperty("entry").GetProperty("version").GetInt32().ShouldBe(2);
        detail.RootElement.GetProperty("entry").GetProperty("wasTested").GetBoolean().ShouldBeTrue();
        using var earlier = await ReadAsync(anonymous, $"/api/v1/directory/entries/{entryId}?version=1");
        earlier.RootElement.GetProperty("entry").GetProperty("wasTested").GetBoolean().ShouldBeFalse();
    }

    /// <summary>
    /// #590: the product of an entry is merged, then the entry is published again. The version
    /// joins the same entry, which keeps its product (an identity field); the answer names the
    /// target, and the target's page shows the entry with its new version.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Republish_AfterTheProductOfTheEntryWasMerged_AddsTheVersionToTheSameEntryAndNamesTheTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Republish_AfterTheProductOfTheEntryWasMerged_AddsTheVersionToTheSameEntryAndNamesTheTarget()
    {
        using var client = CreateClient(TestUsers.Member);
        using var first = await client.PostAsJsonAsync(Path, Body(), Cancellation);
        var entryId = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();
        var target = ASoftwareProduct().Named("Beispiel Office Neu").Build();
        await StoreAsync(target);
        await MergeAsync(_product.Id, target.Id);

        using var response = await client.PutAsJsonAsync($"{Path}/{entryId}", Body(), Cancellation);

        var published = await PublishedAsync(response);
        published.GetProperty("entryId").GetGuid().ShouldBe(entryId);
        published.GetProperty("versionNumber").GetInt32().ShouldBe(2);
        published.GetProperty("softwareProductId").GetGuid().ShouldBe(target.Id);
        await using (var directory = Directory())
        {
            (await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation)).SoftwareProductId.ShouldBe(_product.Id);
            (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(2);
        }

        using var anonymous = CreateClient();
        using var entries = await ReadAsync(anonymous, $"{ProductsPath}/{target.Id}/entries");
        var shown = entries.RootElement.GetProperty("entries").EnumerateArray().ShouldHaveSingleItem();
        shown.GetProperty("id").GetGuid().ShouldBe(entryId);
        shown.GetProperty("version").GetInt32().ShouldBe(2);
    }

    /// <summary>
    /// #590 with the merge between the two publications while another request holds the entry (the
    /// row lock of S8-11): the republication is refused at once and adds nothing; once the entry is
    /// free, the same request adds its version and names the target.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 INV:PUB-15 " + nameof(Republish_ProductMergedWhileAnotherRequestHoldsTheEntry_Returns409ThenNamesTheTarget))]
    [Trait("Invariant", "PUB-07")]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_ProductMergedWhileAnotherRequestHoldsTheEntry_Returns409ThenNamesTheTarget()
    {
        using var client = CreateClient(TestUsers.Member);
        using var first = await client.PostAsJsonAsync(Path, Body(), Cancellation);
        var entryId = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();
        var target = ASoftwareProduct().Named("Beispiel Office Neu").Build();
        await StoreAsync(target);
        var body = Body();

        await using (var connection = new NpgsqlConnection(Api.ConnectionString))
        {
            await connection.OpenAsync(Cancellation);
            await using var other = await connection.BeginTransactionAsync(Cancellation);
            await using (var hold = new NpgsqlCommand(
                             $"""SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = '{entryId}' FOR UPDATE""", connection, other))
            {
                await hold.ExecuteScalarAsync(Cancellation);
            }

            // The merge touches no entry, so the held row does not stop it.
            await MergeAsync(_product.Id, target.Id);
            using var busy = await client.PutAsJsonAsync($"{Path}/{entryId}", body, Cancellation);

            await ProblemAsync(busy, HttpStatusCode.Conflict, ProblemTypes.Conflict);
            await other.RollbackAsync(Cancellation);
        }

        await using (var directory = Directory())
        {
            (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        }

        using var response = await client.PutAsJsonAsync($"{Path}/{entryId}", body, Cancellation);
        var published = await PublishedAsync(response);
        published.GetProperty("versionNumber").GetInt32().ShouldBe(2);
        published.GetProperty("softwareProductId").GetGuid().ShouldBe(target.Id);

        // The same request again is a replay and names the target too.
        using var replay = await client.PutAsJsonAsync($"{Path}/{entryId}", body, Cancellation);
        (await PublishedAsync(replay)).GetProperty("softwareProductId").GetGuid().ShouldBe(target.Id);
    }

    /// <summary>The consent is never carried over: a republication without one is refused like a first publication without one.</summary>
    [Fact(DisplayName = "INV:PUB-05 INV:PUB-08 " + nameof(Republish_WithoutAConsent_Returns400AndAddsNoVersion))]
    [Trait("Invariant", "PUB-05")]
    [Trait("Invariant", "PUB-08")]
    public async Task Republish_WithoutAConsent_Returns400AndAddsNoVersion()
    {
        using var client = CreateClient(TestUsers.Member);
        using var first = await client.PostAsJsonAsync(Path, Body(), Cancellation);
        var entryId = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();
        var second = Body();
        second.Remove("consent");

        using var response = await client.PutAsJsonAsync($"{Path}/{entryId}", second, Cancellation);

        await ShouldBeValidationProblemAsync(response, "consent.givenBy", "consent.onBehalfOf", "consent.consentedAt", "consent.confirmed");
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.PublicationConsents.CountAsync(Cancellation)).ShouldBe(1);
    }

    [Fact(DisplayName = "INV:PUB-15 " + nameof(Republish_AnotherProfile_Returns409ProfileMismatchAndAddsNoVersion))]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_AnotherProfile_Returns409ProfileMismatchAndAddsNoVersion()
    {
        using var vendor = CreateClient(TestUsers.Member);
        using var first = await vendor.PostAsJsonAsync(Path, Body(), Cancellation);
        var entryId = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();
        using var auditor = CreateClient(TestUsers.OwnerA);

        using var response = await auditor.PutAsJsonAsync($"{Path}/{entryId}", Body(_auditor.Id), Cancellation);

        await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.ProfileMismatch);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
    }

    [Fact(DisplayName = "INV:MOD-06 INV:PUB-15 " + nameof(Republish_WithdrawnEntry_Returns409EntryWithdrawnForItsProfileAnd404ForAnother))]
    [Trait("Invariant", "MOD-06")]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_WithdrawnEntry_Returns409EntryWithdrawnForItsProfileAnd404ForAnother()
    {
        using var vendor = CreateClient(TestUsers.Member);
        using var first = await vendor.PostAsJsonAsync(Path, Body(), Cancellation);
        var entryId = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();
        using var withdrawal = await vendor.DeleteAsync($"/api/v1/directory/entries/{entryId}", Cancellation);
        withdrawal.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        using var auditor = CreateClient(TestUsers.OwnerA);

        using var response = await vendor.PutAsJsonAsync($"{Path}/{entryId}", Body(), Cancellation);
        using var ofAnother = await auditor.PutAsJsonAsync($"{Path}/{entryId}", Body(_auditor.Id), Cancellation);

        await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.EntryWithdrawn);
        // A tombstone is shown to nobody but its profile (SPEC §8.21).
        await ProblemAsync(ofAnother, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);

        // The next publication is a new entry (R-VEN-07).
        using var anew = await vendor.PostAsJsonAsync(Path, Body(), Cancellation);
        (await PublishedAsync(anew)).ShouldSatisfyAllConditions(
            p => p.GetProperty("entryId").GetGuid().ShouldNotBe(entryId),
            p => p.GetProperty("versionNumber").GetInt32().ShouldBe(1));
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("workspacePublication")]
    [InlineData("experienceReport")]
    public async Task Republish_EntryThatIsNoVendorPublication_Returns404(string kind)
    {
        var entryId = Guid.NewGuid();
        if (kind != "unknown")
        {
            // Published under the caller's own profile id, so only the origin differs.
            var other = (kind == "workspacePublication" ? APublishedEntry() : AnExperienceReport()).PublishedBy(_vendor.Id).Build();
            await StoreAsync(other.Rows);
            entryId = other.Entry.Id;
        }

        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PutAsJsonAsync($"{Path}/{entryId}", Body(), Cancellation);

        await ProblemAsync(response, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(v => v.VersionNumber > 1, Cancellation)).ShouldBe(0);
    }

    [Fact]
    public async Task Republish_IdThatIsNoGuid_Returns400()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PutAsJsonAsync($"{Path}/not-an-id", Body(), Cancellation);

        await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
    }

    /// <summary>
    /// Another request holds the entry (a withdrawal or a republication under way): 409
    /// <c>conflict</c> at once and nothing added; released, the same request goes through.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-15 " + nameof(Republish_WhileAnotherRequestHoldsTheEntry_Returns409ConflictAndAddsNoVersion))]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_WhileAnotherRequestHoldsTheEntry_Returns409ConflictAndAddsNoVersion()
    {
        using var client = CreateClient(TestUsers.Member);
        using var first = await client.PostAsJsonAsync(Path, Body(), Cancellation);
        var entryId = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();
        var body = Body();

        await using (var connection = new NpgsqlConnection(Api.ConnectionString))
        {
            await connection.OpenAsync(Cancellation);
            await using var other = await connection.BeginTransactionAsync(Cancellation);
            await using (var hold = new NpgsqlCommand(
                             $"""SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = '{entryId}' FOR UPDATE""", connection, other))
            {
                await hold.ExecuteScalarAsync(Cancellation);
            }

            using var busy = await client.PutAsJsonAsync($"{Path}/{entryId}", body, Cancellation);

            var problem = await ProblemAsync(busy, HttpStatusCode.Conflict, ProblemTypes.Conflict);
            problem.GetProperty("editorDisplayName").ValueKind.ShouldBe(JsonValueKind.Null);
            await other.RollbackAsync(Cancellation);
        }

        await using (var directory = Directory())
        {
            (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        }

        using var response = await client.PutAsJsonAsync($"{Path}/{entryId}", body, Cancellation);
        (await PublishedAsync(response)).GetProperty("versionNumber").GetInt32().ShouldBe(2);
    }

    // ---- PRV-08, PRV-03, PRV-04: what is stored, shown and logged ----------------------------------

    /// <summary>
    /// Through the real path with every text marked: each lands in exactly its column of the
    /// <c>directory</c> schema, the consent in <c>PublicationConsents</c> alone and in no answer of
    /// the directory, no user id is stored, and no log event names the user together with the
    /// profile or the entry — or any of the texts.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-08 INV:PRV-03 INV:PRV-04 " + nameof(Publish_EveryTextMarked_StoresEachInItsColumnShowsNoConsentAndLogsNeitherTextsNorUserWithProfileOrEntry))]
    [Trait("Invariant", "PRV-08")]
    [Trait("Invariant", "PRV-03")]
    [Trait("Invariant", "PRV-04")]
    public async Task Publish_EveryTextMarked_StoresEachInItsColumnShowsNoConsentAndLogsNeitherTextsNorUserWithProfileOrEntry()
    {
        static string Text(string field) => $"{Marker}{field}-7f3a";
        var body = Body();
        body["productIdentity"] = new JsonObject
        {
            ["name"] = Text("NAME"),
            ["vendor"] = Text("VENDOR"),
            ["website"] = $"https://fiktiva.example/{Text("SITE")}",
        };
        body["wasTested"] = true;
        var evidence = Evidence("other", otherTestTypeName: Text("OTHER"), testedVersion: Text("VERSION"), evidenceUrl: $"https://fiktiva.example/{Text("URL")}");
        evidence["testedBy"] = Text("TESTER");
        body["testEvidences"] = new JsonArray(evidence);
        body["scope"] = new JsonObject { ["productPartIds"] = new JsonArray("base") };
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "barrier", Text("NOTE")));
        body["consent"] = Consent(Text("GIVENBY"), Text("BEHALF"), Today.AddDays(-3), Text("HOW"));

        var logs = new CapturingLoggerProvider();
        var host = new ProcureAccessApiFactory(
            Api.ConnectionString,
            Clock,
            configureServices: services => services.AddLogging(logging => logging
                .AddProvider(logs)
                .AddFilter<CapturingLoggerProvider>(null, LogLevel.Information)));
        Guid entryId;
        Guid productId;
        try
        {
            var cookies = new CookieContainer();
            using var client = host.CreateDefaultClient(BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, TestUsers.Member.Name);
            using var response = await client.PostAsJsonAsync(Path, body, Cancellation);
            var published = await PublishedAsync(response);
            entryId = published.GetProperty("entryId").GetGuid();
            productId = published.GetProperty("softwareProductId").GetGuid();
            using var refused = await client.PostAsJsonAsync(Path, Body(_ofNobody.Id), Cancellation);
            refused.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
            foreach (var logged in logs.Events.Where(e => e.Contains(TestUsers.Member.Id, StringComparison.OrdinalIgnoreCase)))
            {
                logged.ShouldNotContain(_vendor.Id.ToString(), Case.Insensitive);
                logged.ShouldNotContain(_ofNobody.Id.ToString(), Case.Insensitive);
                logged.ShouldNotContain(entryId.ToString(), Case.Insensitive);
            }
        }
        finally
        {
            // Disposing the host flushes the batched PostgreSQL log sink.
            await host.DisposeAsync();
        }

        var stored = await DirectoryValuesAsync();
        foreach (var (field, columns) in new (string, string[])[]
                 {
                     // The name is also the start of the product's search key.
                     ("NAME", ["SoftwareProducts.Name", "SoftwareProducts.NormalizedKey"]),
                     ("VENDOR", ["SoftwareProducts.VendorName", "SoftwareProducts.NormalizedKey"]),
                     ("SITE", ["SoftwareProducts.WebsiteUrl"]),
                     ("OTHER", ["PublishedTestEvidences.OtherTestTypeName"]),
                     ("TESTER", ["PublishedTestEvidences.TestedByName"]),
                     ("VERSION", ["PublishedTestEvidences.TestedVersion"]),
                     ("URL", ["PublishedTestEvidences.EvidenceUrl"]),
                     ("NOTE", ["PublishedAssessments.EvidenceNote"]),
                     ("GIVENBY", ["PublicationConsents.ConsentGivenBy"]),
                     ("BEHALF", ["PublicationConsents.OnBehalfOf"]),
                     ("HOW", ["PublicationConsents.EvidenceNote"]),
                 })
        {
            stored.Where(v => v.Value.Contains(Text(field), StringComparison.OrdinalIgnoreCase)).Select(v => v.Column)
                .ShouldBe(columns, ignoreOrder: true, field);
        }

        // No user in the directory (PRV-03); the profile only on the entry.
        stored.Where(v => v.Value.Contains(TestUsers.Member.Id, StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty();
        stored.Where(v => v.Value.Contains(_vendor.Id.ToString(), StringComparison.OrdinalIgnoreCase)).Select(v => v.Column)
            .ShouldBe(["PublishedEntries.ContributorProfileId"]);
        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);

        // No answer of the directory shows anything of the consent (PRV-08) — to anyone, the publisher included.
        foreach (var reader in new[] { CreateClient(), CreateClient(TestUsers.Member) })
        {
            using (reader)
            {
                foreach (var path in new[]
                         {
                             ProductsPath, $"{ProductsPath}/{productId}", $"{ProductsPath}/{productId}/entries", $"/api/v1/directory/entries/{entryId}",
                         })
                {
                    using var read = await reader.GetAsync(path, Cancellation);
                    var text = await read.Content.ReadAsStringAsync(Cancellation);
                    read.StatusCode.ShouldBe(HttpStatusCode.OK, path);
                    foreach (var consentField in new[] { "GIVENBY", "BEHALF", "HOW" })
                    {
                        text.ShouldNotContain(Text(consentField), Case.Insensitive);
                    }

                    text.ShouldNotContain("consent", Case.Insensitive);
                }
            }
        }
    }

    // ---- Helpers -----------------------------------------------------------------------------------

    private async Task StoreAccountsProfilesAndProductAsync()
    {
        var now = Clock.GetUtcNow();
        // The accounts first: memberships and profile links reference them (S6-10b). Reader B stays unconfirmed.
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: u != TestUsers.ReaderB))]);
        await StoreAsync(Tenants.Build(now).Entities);
        _vendor = ContributorProfile.Create("Fiktiva GmbH", ContributorKind.Vendor, now);
        _auditor = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        _institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        _individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        _unconfirmed = ContributorProfile.Create("Unbestätigt GmbH", ContributorKind.Vendor, now);
        _ofNobody = ContributorProfile.Create("Muster Software AG", ContributorKind.Vendor, now);
        _product = ASoftwareProduct().Build();
        await StoreAsync(
            _vendor,
            _auditor,
            _institution,
            _individual,
            _unconfirmed,
            _ofNobody,
            UserContributorLink.Create(TestUsers.Member.Id, _vendor),
            UserContributorLink.Create(TestUsers.OwnerA.Id, _auditor),
            UserContributorLink.Create(TestUsers.OwnerA.Id, _institution),
            UserContributorLink.Create(TestUsers.EditorA.Id, _individual),
            UserContributorLink.Create(TestUsers.ReaderB.Id, _unconfirmed),
            _product);
    }

    /// <summary>
    /// The smallest publication: a new request id, the vendor profile, the stored product, Web, not
    /// tested, no assessments, and a complete consent of a week ago.
    /// </summary>
    private JsonObject Body(Guid? profileId = null) => new()
    {
        ["contributorProfileId"] = profileId ?? _vendor.Id,
        ["clientRequestId"] = Guid.NewGuid(),
        ["productIdentity"] = new JsonObject { ["softwareProductId"] = _product.Id },
        ["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web") },
        ["wasTested"] = false,
        ["consent"] = Consent("Leitung IT", "Fiktiva GmbH", Today.AddDays(-7), "schriftlich per E-Mail"),
    };

    private static JsonObject Consent(string givenBy, string onBehalfOf, DateOnly day, string? how)
    {
        var consent = new JsonObject { ["givenBy"] = givenBy, ["onBehalfOf"] = onBehalfOf, ["consentedAt"] = Day(day), ["confirmed"] = true };
        if (how is not null)
        {
            consent["evidenceNote"] = how;
        }

        return consent;
    }

    /// <summary>An evidence of <paramref name="kind"/>, tested by „Prüfstelle Nord“ thirty days ago.</summary>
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

    /// <summary>The requirement criteria the catalog resolves for a selection under <c>T.1</c> — what S11 shows for it.</summary>
    private async Task<List<int>> ScopeOfAsync(string[] appTypes, string[] productParts)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var resolved = await scope.ServiceProvider.GetRequiredService<ICatalogSelectionResolver>().ResolveAsync(
            MiniCatalog.T1Version, new CatalogSelectionQuery(null, appTypes, productParts, []), Cancellation);
        return [.. resolved.Selection.ShouldNotBeNull().Criteria.Where(c => c.Kind == CriterionKind.Requirement).Select(c => c.RevisionId)];
    }

    private static async Task<JsonElement> PublishedAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        using var body = JsonDocument.Parse(text);
        return body.RootElement.Clone();
    }

    private static async Task<JsonDocument> ReadAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path, Cancellation);
        var body = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, body);
        return JsonDocument.Parse(body);
    }

    private static async Task<JsonElement> ProblemAsync(HttpResponseMessage response, HttpStatusCode status, string type)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(status, text);
        using var body = JsonDocument.Parse(text);
        body.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/problems/" + type);
        return body.RootElement.Clone();
    }

    private static List<string> ErrorKeys(JsonElement problem) => [.. problem.GetProperty("errors").EnumerateObject().Select(p => p.Name)];

    private static async Task ShouldBeValidationProblemAsync(HttpResponseMessage response, params string[] errorKeys)
    {
        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
        ErrorKeys(problem).ShouldBe(errorKeys, ignoreOrder: true);
    }

    /// <summary>Nothing of a refused publication: no entry, no version, no consent, no assessment, and no product beyond the stored one.</summary>
    private async Task ShouldHaveStoredNothingAsync()
    {
        await using var directory = Directory();
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublicationConsents.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedAssessments.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.SoftwareProducts.AsNoTracking().Select(p => p.Id).ToListAsync(Cancellation)).ShouldBe([_product.Id]);
    }

    /// <summary>A PlatformAdmin's merge of a stored product into another (SPEC §8.31): the duplicate then means the target.</summary>
    private Task MergeAsync(Guid duplicateId, Guid targetId) =>
        ProductMerges.MergeAsync(Api.ConnectionString, duplicateId, targetId, Cancellation);

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);

    private static List<string> Names(JsonElement element) => [.. element.EnumerateObject().Select(p => p.Name)];

    /// <summary>Every value of every row of the <c>directory</c> schema as text, with its <c>table.column</c>.</summary>
    private async Task<List<(string Column, string Value)>> DirectoryValuesAsync()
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

        var values = new List<(string, string)>();
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand(
                $"SELECT pair.key, pair.value FROM {DirectoryDbContext.Schema}.\"{table}\" t, jsonb_each_text(to_jsonb(t)) AS pair WHERE pair.value IS NOT NULL",
                connection);
            await using var reader = await command.ExecuteReaderAsync(Cancellation);
            while (await reader.ReadAsync(Cancellation))
            {
                values.Add(($"{table}.{reader.GetString(0)}", reader.GetString(1)));
            }
        }

        return values;
    }

    private async Task<long> StoredLogRowsWithAsync(string text)
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var command = new NpgsqlCommand(
            $"SELECT count(*) FROM \"{SeriLogEntryConfiguration.Schema}\".\"{SeriLogEntryConfiguration.Table}\" AS row WHERE row::text LIKE @pattern",
            connection);
        command.Parameters.AddWithValue("pattern", $"%{text}%");
        return (long)(await command.ExecuteScalarAsync(Cancellation))!;
    }
}
