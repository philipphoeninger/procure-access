// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcureAccess.Modules.Catalog;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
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
/// <c>POST /api/v1/directory/products/{id}/contributions</c> against PostgreSQL (S8-13;
/// ARCHITECTURE §4.5, §7.2; SPEC R-CTR-02 – R-CTR-04, §8.23): an experience report is always an
/// independent statement about an existing product (PUB-03), without a use case and with optional
/// app types (PUB-16), only with consent, which is stored and never shown (PRV-09), for a user
/// without any organisation (PUB-04), once per request id (PUB-06), with assessments only of the
/// criteria and levels the catalog offers (CAT-15) — and it never gets a count or a test status in
/// any read (SIG-06).
/// </summary>
/// <remarks>
/// The Tenants fixture with its accounts; the user without organisation (<c>member</c>) holds the
/// individual's profile, Owner A the institution's, Reader B — whose address is not confirmed —
/// one of their own, and one profile belongs to nobody here. The catalog is the MiniCatalog with
/// <c>T.1</c> active. The rate limits are in <c>RateLimitTests</c>.
/// </remarks>
public sealed class ContributionEndpointTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Marker = "SENTINEL-";
    private const string ProductsPath = "/api/v1/directory/products";
    private const string TextVersion = "2026-1";

    private ContributorProfile _individual = null!;
    private ContributorProfile _institution = null!;
    private ContributorProfile _unconfirmed = null!;
    private ContributorProfile _ofNobody = null!;
    private SoftwareProduct _product = null!;
    private IReadOnlyDictionary<string, int> _revisions = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        await StoreAccountsProfilesAndProductAsync();

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T1Version, Cancellation);
        _revisions = titles.ShouldNotBeNull().ToDictionary(c => c.Key, c => c.RevisionId, StringComparer.Ordinal);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- PUB-03, PUB-16, PRV-09: what a report becomes ------------------------------------------

    [Fact(DisplayName = "INV:PUB-03 INV:PUB-16 INV:PRV-09 " + nameof(Publish_ReportWithEverything_IsStoredAsAnIndependentStatementWithItsConsentAndOnlyWhatItAssessed))]
    [Trait("Invariant", "PUB-03")]
    [Trait("Invariant", "PUB-16")]
    [Trait("Invariant", "PRV-09")]
    public async Task Publish_ReportWithEverything_IsStoredAsAnIndependentStatementWithItsConsentAndOnlyWhatItAssessed()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["assistiveTechnologyContext"] = " Screenreader ";
        body["productVersionUsed"] = "12.3";
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web", "mobileOpen") };
        body["assessments"] = new JsonArray(
            Assessment(Keys.AudioOnly, "blockade", "Kein Fokus im Dialog."),
            Assessment(Keys.PriorityAllLevels, "notApplicable"));

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        using var json = JsonDocument.Parse(text);
        Names(json.RootElement).ShouldBe(["softwareProductId", "entryId", "versionNumber", "publishedAt"]);
        json.RootElement.GetProperty("softwareProductId").GetGuid().ShouldBe(_product.Id);
        json.RootElement.GetProperty("versionNumber").GetInt32().ShouldBe(1);
        json.RootElement.GetProperty("publishedAt").GetDateTimeOffset().ShouldBe(Clock.GetUtcNow());

        await using var directory = Directory();
        var entry = await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation);
        entry.ShouldSatisfyAllConditions(
            e => e.Id.ShouldBe(json.RootElement.GetProperty("entryId").GetGuid()),
            e => e.SoftwareProductId.ShouldBe(_product.Id),
            e => e.Channel.ShouldBe(Channel.Independent),
            e => e.OriginKind.ShouldBe(OriginKind.DirectContribution),
            e => e.ContributorProfileId.ShouldBe(_individual.Id),
            e => e.SourceCandidateProductId.ShouldBeNull(),
            e => e.State.ShouldBe(EntryState.Published));
        var version = await directory.PublishedEntryVersions.AsNoTracking().Include(v => v.ExperienceReport).SingleAsync(Cancellation);
        version.ShouldSatisfyAllConditions(
            v => v.WasTested.ShouldBeNull("a report is no test (SIG-12)"),
            v => v.CatalogReleaseVersion.ShouldBe(MiniCatalog.T1Version),
            v => v.ContextSource.ShouldBe(ContextSource.ContributorDeclared),
            v => v.ClientRequestId.ShouldBe(body["clientRequestId"]!.GetValue<Guid>()));
        version.ExperienceReport.ShouldNotBeNull().ShouldSatisfyAllConditions(
            r => r.NarrativeDe.ShouldBe("Das Formular lässt sich nur mit der Maus absenden."),
            r => r.AssistiveTechnologyContext.ShouldBe("Screenreader"),
            r => r.ProductVersionUsed.ShouldBe("12.3"),
            r => r.ConsentedAt.ShouldBe(Clock.GetUtcNow()),
            r => r.ConsentTextVersion.ShouldBe(TextVersion));
        (await directory.PublishedEntryAppTypes.AsNoTracking().Select(a => a.AppTypeKey).ToListAsync(Cancellation))
            .ShouldBe(["web", "mobileOpen"], ignoreOrder: true);
        (await directory.PublishedEntryUseCases.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedTestEvidences.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublicationConsents.CountAsync(Cancellation)).ShouldBe(0, "that record belongs to Kanal 1 (C67)");

        // Ten criteria are offered for Web and Mobile; only the two assessed ones are stored (C33).
        (await directory.PublishedAssessments.AsNoTracking().ToListAsync(Cancellation))
            .Select(a => (a.CriterionRevisionId, a.Fulfillment, a.EvidenceNote))
            .ShouldBe(
            [
                (_revisions[Keys.PriorityAllLevels], Fulfillment.NotApplicable, null),
                (_revisions[Keys.AudioOnly], Fulfillment.Blockade, "Kein Fokus im Dialog."),
            ],
            ignoreOrder: true);
    }

    [Fact(DisplayName = "INV:PUB-16 " + nameof(Publish_ReportWithoutAppTypesAndAssessments_HasNoContextAndNoAssessmentRow))]
    [Trait("Invariant", "PUB-16")]
    public async Task Publish_ReportWithoutAppTypesAndAssessments_HasNoContextAndNoAssessmentRow()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        await using var directory = Directory();
        var version = await directory.PublishedEntryVersions.AsNoTracking().SingleAsync(Cancellation);
        version.ContextSource.ShouldBeNull();
        version.CatalogReleaseVersion.ShouldBe(MiniCatalog.T1Version, "pinned also without an assessment (ADR-002)");
        (await directory.PublishedEntryAppTypes.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedEntryUseCases.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedAssessments.CountAsync(Cancellation)).ShouldBe(0);
    }

    /// <summary>
    /// Nothing a client sends makes a report anything else: a channel, a use case in any place, a
    /// test status and a test evidence are unknown members, and an unknown member is refused.
    /// </summary>
    [Theory(DisplayName = "INV:PUB-03 INV:PUB-16 " + nameof(Publish_BodyNamesAChannelAUseCaseOrATest_Returns400AndStoresNothing))]
    [Trait("Invariant", "PUB-03")]
    [Trait("Invariant", "PUB-16")]
    [InlineData("channel")]
    [InlineData("useCaseTemplateIds")]
    [InlineData("context.useCaseTemplateIds")]
    [InlineData("context.useCase")]
    [InlineData("wasTested")]
    [InlineData("testEvidences")]
    [InlineData("softwareProduct")]
    public async Task Publish_BodyNamesAChannelAUseCaseOrATest_Returns400AndStoresNothing(string member)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        var context = new JsonObject { ["appTypeIds"] = new JsonArray("web") };
        body["context"] = context;
        switch (member)
        {
            case "channel": body["channel"] = "vendorOrAuditor"; break;
            case "useCaseTemplateIds": body["useCaseTemplateIds"] = new JsonArray("hr"); break;
            case "context.useCaseTemplateIds": context["useCaseTemplateIds"] = new JsonArray("hr"); break;
            case "context.useCase": context["useCase"] = "hr"; break;
            case "wasTested": body["wasTested"] = true; break;
            case "testEvidences": body["testEvidences"] = new JsonArray(new JsonObject { ["testKind"] = "own" }); break;
            default: body["softwareProduct"] = new JsonObject { ["name"] = "Neu", ["vendor"] = "Neu GmbH" }; break;
        }

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync(Cancellation));
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:PUB-03 " + nameof(Publish_UnknownProduct_Returns404ThatPointsToTheProductRequestAndCreatesNoProduct))]
    [Trait("Invariant", "PUB-03")]
    public async Task Publish_UnknownProduct_Returns404ThatPointsToTheProductRequestAndCreatesNoProduct()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(ContributionsPath(Guid.NewGuid()), Body(), Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        problem.GetProperty("detail").GetString().ShouldNotBeNull().ShouldContain("product-identity-requests");
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_ProductThatWasMerged_PublishesUnderItsTarget()
    {
        var duplicate = ASoftwareProduct().Named("Beispiel Office (alt)").Build();
        duplicate.MergeInto(_product);
        await StoreAsync(duplicate);
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(ContributionsPath(duplicate.Id), Body(), Cancellation);

        var published = await PublishedAsync(response);
        published.GetProperty("softwareProductId").GetGuid().ShouldBe(_product.Id);
        await using var directory = Directory();
        (await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation)).SoftwareProductId.ShouldBe(_product.Id);
    }

    [Fact]
    public async Task Publish_IdThatIsNoGuid_Returns400()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync($"{ProductsPath}/not-an-id/contributions", Body(), Cancellation);

        await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
    }

    // ---- PRV-09: consent -------------------------------------------------------------------------

    [Theory(DisplayName = "INV:PRV-09 " + nameof(Publish_WithoutConsent_Returns422WithAFieldErrorAtConsentAndStoresNothing))]
    [Trait("Invariant", "PRV-09")]
    [InlineData("missing")]
    [InlineData("null")]
    [InlineData("notGiven")]
    [InlineData("givenMissing")]
    public async Task Publish_WithoutConsent_Returns422WithAFieldErrorAtConsentAndStoresNothing(string consent)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        switch (consent)
        {
            case "missing": body.Remove("consent"); break;
            case "null": body["consent"] = null; break;
            case "notGiven": body["consent"] = new JsonObject { ["given"] = false, ["textVersion"] = TextVersion }; break;
            default: body["consent"] = new JsonObject { ["textVersion"] = TextVersion }; break;
        }

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.UnprocessableEntity, ProblemTypes.ConsentRequired);
        ErrorKeys(problem).ShouldBe(["consent"]);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:PRV-09 " + nameof(Publish_WithoutConsentAndWithOtherFieldErrors_Returns400WithAllOfThem))]
    [Trait("Invariant", "PRV-09")]
    public async Task Publish_WithoutConsentAndWithOtherFieldErrors_Returns400WithAllOfThem()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body.Remove("consent");
        body["narrative"] = "  ";
        body["contributorProfileId"] = _ofNobody.Id;

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        // One answer a form can show at once (API-02): the consent is one of its errors.
        await ShouldBeValidationProblemAsync(response, "narrative", "contributorProfileId", "consent");
        await ShouldHaveStoredNothingAsync();
    }

    /// <summary>The consent is stored with the wording shown now; a tab with an older text must load the form again (owner decision S8-13 3 (a)).</summary>
    [Theory(DisplayName = "INV:PRV-09 " + nameof(Publish_ConsentToAnotherTextVersion_Returns400AtTheVersionAndStoresNothing))]
    [Trait("Invariant", "PRV-09")]
    [InlineData("2025-1")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Publish_ConsentToAnotherTextVersion_Returns400AtTheVersionAndStoresNothing(string? textVersion)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["consent"] = new JsonObject { ["given"] = true, ["textVersion"] = textVersion };

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        await ShouldBeValidationProblemAsync(response, "consent.textVersion");
        await ShouldHaveStoredNothingAsync();
    }

    /// <summary>
    /// The consent is write-side data: no read of the directory names it — not the product page,
    /// not its entries, not the search —, and the answer of the publication does not either.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-09 " + nameof(PublishedReport_InEveryRead_NeverShowsItsConsent))]
    [Trait("Invariant", "PRV-09")]
    public async Task PublishedReport_InEveryRead_NeverShowsItsConsent()
    {
        using var client = CreateClient(TestUsers.Member);
        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(), Cancellation);
        var published = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, published);
        using var anonymous = CreateClient();

        var reads = new List<string> { published };
        foreach (var path in new[] { ProductsPath, $"{ProductsPath}/{_product.Id}", $"{ProductsPath}/{_product.Id}/entries" })
        {
            using var read = await anonymous.GetAsync(path, Cancellation);
            read.StatusCode.ShouldBe(HttpStatusCode.OK, path);
            reads.Add(await read.Content.ReadAsStringAsync(Cancellation));
        }

        reads[3].ShouldContain("Das Formular lässt sich nur mit der Maus absenden.");
        foreach (var read in reads)
        {
            read.ShouldNotContain("consent", Case.Insensitive);
            read.ShouldNotContain(TextVersion);
        }
    }

    [Fact(DisplayName = "INV:PRV-09 INV:PRV-10 " + nameof(Withdraw_ReportPublishedThroughTheEndpoint_PurgesItsContentAndKeepsTheConsentRecord))]
    [Trait("Invariant", "PRV-09")]
    [Trait("Invariant", "PRV-10")]
    public async Task Withdraw_ReportPublishedThroughTheEndpoint_PurgesItsContentAndKeepsTheConsentRecord()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["assistiveTechnologyContext"] = "Screenreader";
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "barrier", "Eine Notiz."));
        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);
        var entryId = (await PublishedAsync(response)).GetProperty("entryId").GetGuid();
        var consentedAt = Clock.GetUtcNow();
        Clock.Advance(TimeSpan.FromDays(2));

        using var withdrawn = await client.DeleteAsync($"/api/v1/directory/entries/{entryId}", Cancellation);

        withdrawn.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        await using var directory = Directory();
        (await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(EntryState.Withdrawn);
        (await directory.ExperienceReports.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            r => r.NarrativeDe.ShouldBeNull(),
            r => r.AssistiveTechnologyContext.ShouldBeNull(),
            r => r.ConsentedAt.ShouldBe(consentedAt),
            r => r.ConsentTextVersion.ShouldBe(TextVersion));
        (await directory.PublishedAssessments.AsNoTracking().SingleAsync(Cancellation)).EvidenceNote.ShouldBeNull();
    }

    // ---- PUB-04, SEC-10, PRV-04: who may ---------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-04 " + nameof(Publish_UserWithoutAnyOrganisation_Succeeds))]
    [Trait("Invariant", "PUB-04")]
    public async Task Publish_UserWithoutAnyOrganisation_Succeeds()
    {
        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var identity = scope.ServiceProvider.GetRequiredService<ProcureAccess.Modules.IdentityAccess.Persistence.IdentityAccessDbContext>();
            (await identity.Set<OrganizationMembership>().IgnoreQueryFilters().CountAsync(m => m.UserId == TestUsers.Member.Id, Cancellation))
                .ShouldBe(0, "the fixture user of this test belongs to no organisation");
        }

        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(), Cancellation);

        await PublishedAsync(response);
    }

    [Fact]
    public async Task Publish_MemberOfAnOrganisation_PublishesUnderTheirProfileWithoutNamingTheOrganisation()
    {
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(_institution.Id), Cancellation);

        await PublishedAsync(response);
        var stored = await DirectoryValuesAsync();
        stored.Where(v => v.Value.Contains(Tenants.Build(Clock.GetUtcNow()).A.Id.ToString(), StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty();
    }

    [Fact(DisplayName = "INV:SEC-10 " + nameof(Publish_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing))]
    [Trait("Invariant", "SEC-10")]
    public async Task Publish_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.ReaderB);

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(_unconfirmed.Id), Cancellation);

        await ProblemAsync(response, HttpStatusCode.Forbidden, ProblemTypes.EmailUnconfirmed);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_Anonymous_Returns401AndStoresNothing()
    {
        using var client = CreateClient();

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        await ShouldHaveStoredNothingAsync();
    }

    [Theory(DisplayName = "INV:PRV-04 " + nameof(Publish_ProfileThatIsNotTheCallers_Returns400AtTheProfileWithOneAnswerAndStoresNothing))]
    [Trait("Invariant", "PRV-04")]
    [InlineData("missing")]
    [InlineData("unknown")]
    [InlineData("ofAnotherUser")]
    [InlineData("ofNobody")]
    public async Task Publish_ProfileThatIsNotTheCallers_Returns400AtTheProfileWithOneAnswerAndStoresNothing(string profile)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["contributorProfileId"] = profile switch
        {
            "unknown" => Guid.NewGuid(),
            "ofAnotherUser" => _institution.Id,
            "ofNobody" => _ofNobody.Id,
            _ => null,
        };

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        // The same answer for all: it says nothing about somebody else's profile.
        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
        ErrorKeys(problem).ShouldBe(["contributorProfileId"]);
        problem.GetProperty("errors").GetProperty("contributorProfileId")[0].GetString().ShouldBe("One of your contributor profiles is required.");
        await ShouldHaveStoredNothingAsync();
    }

    // ---- The fields (SPEC §7.2) ------------------------------------------------------------------

    [Fact]
    public async Task Publish_FieldsMissingOrTooLong_Returns400WithEveryFieldAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body.Remove("clientRequestId");
        body["narrative"] = new string('n', 5001);
        body["assistiveTechnologyContext"] = new string('a', 201);
        body["productVersionUsed"] = new string('v', 201);
        body["assessments"] = new JsonArray(
            Assessment(Keys.DefaultOnly, "barrier", new string('x', 1001)),
            new JsonObject { ["criterionRevisionId"] = _revisions[Keys.Changed], ["value"] = "unknown" });

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        await ShouldBeValidationProblemAsync(
            response,
            "clientRequestId", "narrative", "assistiveTechnologyContext", "productVersionUsed", "assessments[0].note", "assessments[1].value");
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_UnknownAppType_Returns400AtItsPositionAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web", "no-such-type") };

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        await ShouldBeValidationProblemAsync(response, "context.appTypeIds[1]");
        await ShouldHaveStoredNothingAsync();
    }

    // ---- CAT-15: scope and levels come from the catalog ------------------------------------------

    /// <summary>
    /// Web is tested with the Software-Test, whose text allows only „Erfüllt“ and „Blockade“ for
    /// this criterion; Mobile adds nothing for it. Without a statement all six levels are allowed.
    /// </summary>
    [Theory(DisplayName = "INV:CAT-15 INV:PUB-16 " + nameof(Publish_AssessmentLevel_IsCheckedAgainstTheUnionOfTheStatedAppTypes_AllSixWithoutAStatement))]
    [Trait("Invariant", "CAT-15")]
    [Trait("Invariant", "PUB-16")]
    [InlineData("web", Keys.Changed, "fulfilled", true)]
    [InlineData("web", Keys.Changed, "barrier", false)]
    [InlineData("", Keys.Changed, "barrier", true)]
    [InlineData("", Keys.Changed, "notApplicable", true)]
    [InlineData("web", Keys.PriorityAllLevels, "notApplicable", false)]
    [InlineData("mobileOpen", Keys.PriorityAllLevels, "notApplicable", true)]
    [InlineData("web,mobileOpen", Keys.PriorityAllLevels, "slightRestriction", true)]
    [InlineData("web", Keys.VideoOnly, "restriction", true)]
    public async Task Publish_AssessmentLevel_IsCheckedAgainstTheUnionOfTheStatedAppTypes_AllSixWithoutAStatement(
        string appTypes, string criterion, string value, bool allowed)
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray([.. appTypes.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(a => (JsonNode)a)]) };
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled"), Assessment(criterion, value));

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        if (allowed)
        {
            await PublishedAsync(response);
            await using var directory = Directory();
            (await directory.PublishedAssessments.CountAsync(Cancellation)).ShouldBe(2);
        }
        else
        {
            await ShouldBeValidationProblemAsync(response, "assessments[1].value");
            await ShouldHaveStoredNothingAsync();
        }
    }

    /// <summary>
    /// The criteria are the catalog's for the stated app types, across all product parts: the
    /// criterion of Mobile with Video is not Web's, a „Geprüft nach …“ criterion is never
    /// assessed (CAT-17), and a revision of another release or an invented id is none of the
    /// active release's.
    /// </summary>
    [Theory(DisplayName = "INV:CAT-15 " + nameof(Publish_AssessmentOfACriterionTheCatalogDoesNotOffer_Returns400AtTheCriterionAndStoresNothing))]
    [Trait("Invariant", "CAT-15")]
    [InlineData("web", Keys.SplitOld)]
    [InlineData("hardware", Keys.DefaultOnly)]
    [InlineData("", Keys.ProcedureSoftwareTest)]
    [InlineData("web", Keys.ProcedureSoftwareTest)]
    [InlineData("", "revision of T.2")]
    [InlineData("", "invented")]
    public async Task Publish_AssessmentOfACriterionTheCatalogDoesNotOffer_Returns400AtTheCriterionAndStoresNothing(string appTypes, string criterion)
    {
        var revisionId = criterion switch
        {
            "revision of T.2" => await RevisionOfT2Async(Keys.Added),
            "invented" => int.MaxValue,
            _ => _revisions[criterion],
        };
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray([.. appTypes.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(a => (JsonNode)a)]) };
        body["assessments"] = new JsonArray(new JsonObject { ["criterionRevisionId"] = revisionId, ["value"] = "fulfilled" });

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        await ShouldBeValidationProblemAsync(response, "assessments[0].criterionRevisionId");
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_SameCriterionAssessedTwice_Returns400AtTheSecond()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled"), Assessment(Keys.DefaultOnly, "barrier"));

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);

        await ShouldBeValidationProblemAsync(response, "assessments[1].criterionRevisionId");
        await ShouldHaveStoredNothingAsync();
    }

    /// <summary>
    /// The release, the criteria and the levels are read from the catalog at the moment of the
    /// report, never from the client: after <c>T.2</c> is activated the same body is pinned to
    /// <c>T.2</c>, a criterion only <c>T.1</c> has is refused, and the level <c>T.2</c> newly
    /// allows is accepted.
    /// </summary>
    [Fact(DisplayName = "INV:CAT-15 " + nameof(Publish_AfterAnotherReleaseIsActivated_UsesItsCriteriaAndLevels))]
    [Trait("Invariant", "CAT-15")]
    public async Task Publish_AfterAnotherReleaseIsActivated_UsesItsCriteriaAndLevels()
    {
        using var client = CreateClient(TestUsers.Member);
        var web = new JsonObject { ["appTypeIds"] = new JsonArray("web") };
        var removedInT2 = Body();
        removedInT2["context"] = web.DeepClone();
        removedInT2["assessments"] = new JsonArray(Assessment(Keys.Removed, "fulfilled"));
        using (var underT1 = await client.PostAsJsonAsync(ContributionsPath(_product.Id), removedInT2, Cancellation))
        {
            await PublishedAsync(underT1);
        }

        var error = new StringWriter();
        (await CatalogModule.RunCommandAsync(Api.Factory.Services, ["catalog", "activate", MiniCatalog.T2Version], TextWriter.Null, error, Cancellation))
            .ShouldBe(0, error.ToString());
        var changedV2 = await RevisionOfT2Async(Keys.Changed);

        var again = (JsonObject)removedInT2.DeepClone();
        again["clientRequestId"] = Guid.NewGuid();
        using var refused = await client.PostAsJsonAsync(ContributionsPath(_product.Id), again, Cancellation);
        var nowAllowed = Body();
        nowAllowed["context"] = web.DeepClone();
        nowAllowed["assessments"] = new JsonArray(new JsonObject { ["criterionRevisionId"] = changedV2, ["value"] = "barrier" });
        using var accepted = await client.PostAsJsonAsync(ContributionsPath(_product.Id), nowAllowed, Cancellation);

        await ShouldBeValidationProblemAsync(refused, "assessments[0].criterionRevisionId");
        await PublishedAsync(accepted);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.AsNoTracking().OrderBy(v => v.PublishedAt).ThenBy(v => v.CatalogReleaseVersion)
                .Select(v => v.CatalogReleaseVersion).ToListAsync(Cancellation))
            .ShouldBe([MiniCatalog.T1Version, MiniCatalog.T2Version]);
    }

    [Fact]
    public async Task Publish_WhileNoReleaseIsActive_Returns404AndStoresNothing()
    {
        // A database without a catalog release: a report could not be pinned to one (ADR-002).
        await Api.ResetDatabaseAsync();
        await StoreAccountsProfilesAndProductAsync();
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(), Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        problem.GetProperty("detail").GetString().ShouldBe("No catalog release is active.");
        await ShouldHaveStoredNothingAsync();
    }

    // ---- PUB-06: once per request id; O-S8-10: every request a new report --------------------------

    [Fact(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestAgain_AnswersTheSameAndStoresOneReport))]
    [Trait("Invariant", "PUB-06")]
    public async Task Publish_SameRequestAgain_AnswersTheSameAndStoresOneReport()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web", "mobileOpen") };
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled"), Assessment(Keys.AudioOnly, "blockade"));
        using var first = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);
        var published = await first.Content.ReadAsStringAsync(Cancellation);
        first.StatusCode.ShouldBe(HttpStatusCode.OK, published);
        Clock.Advance(TimeSpan.FromMinutes(5));

        // The same choices in another order are the same request.
        var reordered = (JsonObject)body.DeepClone();
        reordered["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("mobileOpen", "web") };
        reordered["assessments"] = new JsonArray(Assessment(Keys.AudioOnly, "blockade"), Assessment(Keys.DefaultOnly, "fulfilled"));
        using var again = await client.PostAsJsonAsync(ContributionsPath(_product.Id), reordered, Cancellation);

        again.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await again.Content.ReadAsStringAsync(Cancellation)).ShouldBe(published);
        await using var directory = Directory();
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.ExperienceReports.AsNoTracking().SingleAsync(Cancellation)).ConsentedAt.ShouldBe(Clock.GetUtcNow().AddMinutes(-5));
    }

    [Theory(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestIdWithAnotherBody_Returns409RequestConflictAndStoresNoSecondReport))]
    [Trait("Invariant", "PUB-06")]
    [InlineData("narrative")]
    [InlineData("product")]
    [InlineData("assessment")]
    public async Task Publish_SameRequestIdWithAnotherBody_Returns409RequestConflictAndStoresNoSecondReport(string change)
    {
        var otherProduct = ASoftwareProduct().Named("Anderes Produkt").Build();
        await StoreAsync(otherProduct);
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        using var first = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);
        await PublishedAsync(first);
        var productId = _product.Id;
        switch (change)
        {
            case "narrative": body["narrative"] = "Ein anderer Bericht."; break;
            case "product": productId = otherProduct.Id; break;
            default: body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "fulfilled")); break;
        }

        using var response = await client.PostAsJsonAsync(ContributionsPath(productId), body, Cancellation);

        await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.RequestConflict);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
    }

    /// <summary>Owner decision O-S8-10: a report is not updated — a second one of the same profile about the same product is a second entry.</summary>
    [Fact]
    public async Task Publish_SecondReportOfTheSameProfileAboutTheSameProduct_IsASecondEntryWithVersionOne()
    {
        using var client = CreateClient(TestUsers.Member);
        using var first = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(), Cancellation);
        var firstEntry = (await PublishedAsync(first)).GetProperty("entryId").GetGuid();

        using var second = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(), Cancellation);

        var published = await PublishedAsync(second);
        published.GetProperty("entryId").GetGuid().ShouldNotBe(firstEntry);
        published.GetProperty("versionNumber").GetInt32().ShouldBe(1);
        await using var directory = Directory();
        (await directory.PublishedEntries.CountAsync(e => e.State == EntryState.Published, Cancellation)).ShouldBe(2);
    }

    // ---- SIG-06: no count and no test status in any read -------------------------------------------

    [Fact(DisplayName = "INV:SIG-06 INV:SIG-12 " + nameof(PublishedReport_InEveryRead_IsASingleContributionWithoutCountsOrTestStatus))]
    [Trait("Invariant", "SIG-06")]
    [Trait("Invariant", "SIG-12")]
    public async Task PublishedReport_InEveryRead_IsASingleContributionWithoutCountsOrTestStatus()
    {
        using var client = CreateClient(TestUsers.Member);
        var body = Body();
        body["assistiveTechnologyContext"] = "Bildschirmlupe";
        body["context"] = new JsonObject { ["appTypeIds"] = new JsonArray("web") };
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "barrier", "Dialog nicht erreichbar."), Assessment(Keys.VideoOnly, "fulfilled"));
        using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);
        var entryId = (await PublishedAsync(response)).GetProperty("entryId").GetGuid();
        using var anonymous = CreateClient();

        // The search counts the report as a report and as nothing else.
        using var search = await ReadAsync(anonymous, ProductsPath);
        var item = search.RootElement.GetProperty("items").EnumerateArray().ShouldHaveSingleItem();
        item.GetProperty("reportCount").GetInt32().ShouldBe(1);
        item.GetProperty("vendorEntryCount").GetInt32().ShouldBe(0);
        item.GetProperty("independentEntryCount").GetInt32().ShouldBe(0);

        // The product page lists it under the reports only, with its own context and its assessments as a plain list.
        using var entries = await ReadAsync(anonymous, $"{ProductsPath}/{_product.Id}/entries");
        entries.RootElement.GetProperty("entries").GetArrayLength().ShouldBe(0);
        var report = entries.RootElement.GetProperty("experienceReports").EnumerateArray().ShouldHaveSingleItem();
        report.GetProperty("id").GetGuid().ShouldBe(entryId);
        report.GetProperty("assistiveTechnologyContext").GetString().ShouldBe("Bildschirmlupe");
        report.GetProperty("context").GetProperty("source").GetString().ShouldBe("contributorDeclared");
        report.GetProperty("context").GetProperty("useCases").GetArrayLength().ShouldBe(0);
        report.GetProperty("assessments").EnumerateArray().Select(a => (a.GetProperty("criterionRevisionId").GetInt32(), a.GetProperty("value").GetString()))
            .ShouldBe([(_revisions[Keys.DefaultOnly], "barrier"), (_revisions[Keys.VideoOnly], "fulfilled")]);
        var names = AllNames(report);
        foreach (var forbidden in new[] { "wasTested", "documentation", "testEvidences", "fulfillment", "procedureAnswers", "channel" })
        {
            names.ShouldNotContain(forbidden);
        }

        // No count of any level anywhere in the three reads; the entry detail is for test results only.
        using var page = await ReadAsync(anonymous, $"{ProductsPath}/{_product.Id}");
        foreach (var read in new[] { search, entries, page })
        {
            AllNames(read.RootElement).Intersect(
                ["fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable", "unknown", "notCovered"])
                .ShouldBeEmpty();
        }

        using var detail = await anonymous.GetAsync($"/api/v1/directory/entries/{entryId}", Cancellation);
        detail.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    // ---- PRV-03, PRV-04: what is stored and what is logged ------------------------------------------

    /// <summary>
    /// Through the real path with every text marked: each lands in exactly its column of the
    /// <c>directory</c> schema, no user id is stored there, and no log event names the user
    /// together with the profile or the entry — or any of the texts.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-03 INV:PRV-04 " + nameof(Publish_ReportWithEveryTextMarked_StoresEachInItsColumnAndLogsNeitherTextsNorUserWithProfileOrEntry))]
    [Trait("Invariant", "PRV-03")]
    [Trait("Invariant", "PRV-04")]
    public async Task Publish_ReportWithEveryTextMarked_StoresEachInItsColumnAndLogsNeitherTextsNorUserWithProfileOrEntry()
    {
        static string Text(string field) => $"{Marker}{field}-7f3a";
        var body = Body();
        body["narrative"] = Text("NARRATIVE");
        body["assistiveTechnologyContext"] = Text("AT");
        body["productVersionUsed"] = Text("VERSION");
        body["assessments"] = new JsonArray(Assessment(Keys.DefaultOnly, "barrier", Text("NOTE")));

        var logs = new CapturingLoggerProvider();
        var host = new ProcureAccessApiFactory(
            Api.ConnectionString,
            Clock,
            configureServices: services => services.AddLogging(logging => logging
                .AddProvider(logs)
                .AddFilter<CapturingLoggerProvider>(null, LogLevel.Information)));
        Guid entryId;
        try
        {
            var cookies = new CookieContainer();
            using var client = host.CreateDefaultClient(BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, TestUsers.Member.Name);
            using var response = await client.PostAsJsonAsync(ContributionsPath(_product.Id), body, Cancellation);
            entryId = (await PublishedAsync(response)).GetProperty("entryId").GetGuid();
            using var refused = await client.PostAsJsonAsync(ContributionsPath(_product.Id), Body(_ofNobody.Id), Cancellation);
            refused.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
            foreach (var logged in logs.Events.Where(e => e.Contains(TestUsers.Member.Id, StringComparison.OrdinalIgnoreCase)))
            {
                logged.ShouldNotContain(_individual.Id.ToString(), Case.Insensitive);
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
        foreach (var (field, column) in new[]
                 {
                     ("NARRATIVE", "ExperienceReports.NarrativeDe"),
                     ("AT", "ExperienceReports.AssistiveTechnologyContext"),
                     ("VERSION", "ExperienceReports.ProductVersionUsed"),
                     ("NOTE", "PublishedAssessments.EvidenceNote"),
                 })
        {
            stored.Where(v => v.Value.Contains(Text(field), StringComparison.Ordinal)).Select(v => v.Column).ShouldBe([column], field);
        }

        // No user in the directory (PRV-03); the profile only on the entry.
        stored.Where(v => v.Value.Contains(TestUsers.Member.Id, StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty();
        stored.Where(v => v.Value.Contains(_individual.Id.ToString(), StringComparison.OrdinalIgnoreCase)).Select(v => v.Column)
            .ShouldBe(["PublishedEntries.ContributorProfileId"]);
        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    // SPEC §7.2 (S9-06, TD-122): never more assessments than the release has criteria.
    [Fact]
    public async Task Contribute_MoreAssessmentsThanTheReleaseHasCriteria_Returns400AtAssessmentsAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.Member);
        // `_revisions` names every criterion of the release, so its count is the limit.
        JsonObject BodyWith(int assessments)
        {
            var body = Body();
            body["assessments"] = new JsonArray([.. Enumerable.Range(0, assessments).Select(_ => (JsonNode)Assessment(Keys.DefaultOnly, "fulfilled"))]);
            return body;
        }

        using var tooMany = await client.PostAsJsonAsync(ContributionsPath(_product.Id), BodyWith(_revisions.Count + 1), Cancellation);
        // At the limit the list is read entry by entry: here every entry after the first repeats its criterion.
        using var atTheLimit = await client.PostAsJsonAsync(ContributionsPath(_product.Id), BodyWith(_revisions.Count), Cancellation);

        await ShouldBeValidationProblemAsync(tooMany, "assessments");
        var entries = ErrorKeys(await ProblemAsync(atTheLimit, HttpStatusCode.BadRequest, ProblemTypes.Validation));
        entries.ShouldNotContain("assessments");
        entries.ShouldNotBeEmpty();
        await ShouldHaveStoredNothingAsync();
    }

    private async Task StoreAccountsProfilesAndProductAsync()
    {
        var now = Clock.GetUtcNow();
        // The accounts first: memberships and profile links reference them (S6-10b). Reader B stays unconfirmed.
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: u != TestUsers.ReaderB))]);
        await StoreAsync(Tenants.Build(now).Entities);
        _individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        _institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        _unconfirmed = ContributorProfile.Create("Unbestätigt", ContributorKind.Individual, now);
        _ofNobody = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        _product = ASoftwareProduct().Build();
        await StoreAsync(
            _individual,
            _institution,
            _unconfirmed,
            _ofNobody,
            UserContributorLink.Create(TestUsers.Member.Id, _individual),
            UserContributorLink.Create(TestUsers.OwnerA.Id, _institution),
            UserContributorLink.Create(TestUsers.ReaderB.Id, _unconfirmed),
            _product);
    }

    private static string ContributionsPath(Guid productId) => $"{ProductsPath}/{productId}/contributions";

    /// <summary>The smallest report: a new request id, the profile, a narrative and the consent to the current text.</summary>
    private JsonObject Body(Guid? profileId = null) => new()
    {
        ["contributorProfileId"] = profileId ?? _individual.Id,
        ["clientRequestId"] = Guid.NewGuid(),
        ["narrative"] = "Das Formular lässt sich nur mit der Maus absenden.",
        ["consent"] = new JsonObject { ["given"] = true, ["textVersion"] = TextVersion },
    };

    private JsonObject Assessment(string criterionKey, string value, string? note = null)
    {
        var assessment = new JsonObject { ["criterionRevisionId"] = _revisions[criterionKey], ["value"] = value };
        if (note is not null)
        {
            assessment["note"] = note;
        }

        return assessment;
    }

    private async Task<int> RevisionOfT2Async(string key)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T2Version, Cancellation);
        return titles.ShouldNotBeNull().Single(c => c.Key == key).RevisionId;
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

    /// <summary>Nothing of a refused report: no entry, no version, no report, no assessment, and no product beyond the stored ones.</summary>
    private async Task ShouldHaveStoredNothingAsync()
    {
        await using var directory = Directory();
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.ExperienceReports.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedAssessments.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.SoftwareProducts.AsNoTracking().Select(p => p.Id).ToListAsync(Cancellation)).ShouldBe([_product.Id]);
    }

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);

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
