// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Platform.Contracts.Email;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// The product requests of S81 on the server against PostgreSQL (S8-22a; SPEC R-ADM-02, R-CTR-04,
/// §8.29, §8.30; ARCHITECTURE §5.5, §7.2): the PlatformAdmin's list with the resolver's matches,
/// accept — a product is created, never linked (PUB-07) — and reject with a reason, the e-mail to
/// the requester, the administration log (owner decision O-S8-5 (a)), who may call the endpoints
/// (TEN-06), and the identity read the report form uses for a product without an entry.
/// </summary>
/// <remarks>
/// The MiniCatalog with <c>T.1</c> active; every fixture user has a confirmed account. The
/// requests are stored directly: how one is sent is <c>ProductRequestAndCriteriaEndpointTests</c>.
/// </remarks>
public sealed class ProductRequestAdministrationTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string ListPath = "/api/v1/admin/product-identity-requests";
    private const string ProductsPath = "/api/v1/directory/products";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private CapturingEmailSender Emails => Api.Factory.Emails;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        Emails.Clear();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: true))]);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- Who may (TEN-06) ------------------------------------------------------------------------

    public static TheoryData<string, string, HttpStatusCode> Matrix()
    {
        var data = new TheoryData<string, string, HttpStatusCode>();
        foreach (var action in new[] { "list", "accept", "reject" })
        {
            data.Add(action, "anonymous", HttpStatusCode.Unauthorized);
            data.Add(action, TestUsers.Member.Name, HttpStatusCode.Forbidden);
            data.Add(action, TestUsers.OwnerA.Name, HttpStatusCode.Forbidden);
            data.Add(action, TestUsers.Moderator.Name, HttpStatusCode.Forbidden);
            data.Add(action, TestUsers.CatalogEditor.Name, HttpStatusCode.Forbidden);
            data.Add(action, TestUsers.PlatformAdmin.Name, HttpStatusCode.OK);
        }

        return data;
    }

    [Theory(DisplayName = "INV:TEN-06 " + nameof(AdminEndpoint_EveryRole_OnlyPlatformAdminIsAnsweredAndNothingElseChangesAnything))]
    [Trait("Invariant", "TEN-06")]
    [MemberData(nameof(Matrix))]
    public async Task AdminEndpoint_EveryRole_OnlyPlatformAdminIsAnsweredAndNothingElseChangesAnything(
        string action, string userName, HttpStatusCode expected)
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        using var client = CreateClient(TestUsers.ByName.GetValueOrDefault(userName));

        using var response = action switch
        {
            "list" => await client.GetAsync(ListPath, Cancellation),
            "accept" => await client.PostAsync(AcceptPath(request.Id), null, Cancellation),
            _ => await client.PostAsJsonAsync(RejectPath(request.Id), new { reason = "Kein Softwareprodukt." }, Cancellation),
        };

        response.StatusCode.ShouldBe(expected, await response.Content.ReadAsStringAsync(Cancellation));
        // Never cached: the administration's answers are not public (TEN-04).
        response.Headers.CacheControl?.NoStore.ShouldBe(true);
        if (expected != HttpStatusCode.OK)
        {
            await using var directory = Directory();
            (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(ProductIdentityRequestState.Open);
            (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(0);
            (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(0);
            Emails.Sent.ShouldBeEmpty();
        }
    }

    // ---- The list --------------------------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-07 INV:PRV-04 " + nameof(List_OpenAndDecidedRequests_ListsTheOpenOnesOldestFirstWithTheResolversMatchesAndNoRequester))]
    [Trait("Invariant", "PUB-07")]
    [Trait("Invariant", "PRV-04")]
    public async Task List_OpenAndDecidedRequests_ListsTheOpenOnesOldestFirstWithTheResolversMatchesAndNoRequester()
    {
        var stored = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH").WithWebsite("https://example.invalid/office").Build();
        var target = ASoftwareProduct().Named("Beispiel Office Suite").ByVendor("Beispiel GmbH").Build();
        var duplicate = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel AG").Build();
        duplicate.MergeInto(target);
        await StoreAsync(stored, target, duplicate);
        var older = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH", "https://example.invalid/vorschlag");
        Clock.Advance(TimeSpan.FromMinutes(5));
        var newer = await StoreRequestAsync("Ganz anderes Werkzeug", "Niemand KG");
        var decided = await StoreRequestAsync("Erledigt", "Beispiel GmbH");
        await DecideDirectlyAsync(decided.Id, r => r.Reject());
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.GetAsync(ListPath + "?state=open", Cancellation);

        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        using var json = JsonDocument.Parse(text);
        json.RootElement.EnumerateObject().Select(p => p.Name).ShouldBe(["total", "requests"]);
        json.RootElement.GetProperty("total").GetInt32().ShouldBe(2);
        var requests = json.RootElement.GetProperty("requests").EnumerateArray().ToList();
        requests.Select(r => r.GetProperty("id").GetGuid()).ShouldBe([older.Id, newer.Id]);
        requests[0].EnumerateObject().Select(p => p.Name).ShouldBe(["id", "name", "vendor", "websiteUrl", "createdAt", "matches"]);
        requests[0].GetProperty("name").GetString().ShouldBe("Beispiel Office");
        requests[0].GetProperty("vendor").GetString().ShouldBe("Beispiel GmbH");
        requests[0].GetProperty("websiteUrl").GetString().ShouldBe("https://example.invalid/vorschlag");
        requests[0].GetProperty("createdAt").GetDateTimeOffset().ShouldBe(older.CreatedAt);

        // What the resolver offers for the name (PUB-07): the more similar vendor first, a merged duplicate never.
        var matches = requests[0].GetProperty("matches").EnumerateArray().ToList();
        matches.Select(m => m.GetProperty("id").GetGuid()).ShouldBe([stored.Id, target.Id]);
        matches[0].EnumerateObject().Select(p => p.Name).ShouldBe(["id", "name", "vendor", "websiteUrl"]);
        requests[1].GetProperty("matches").GetArrayLength().ShouldBe(0);

        // Nothing of the requester (admin.requests.item: „Beitragsprofil wird nicht angezeigt“).
        text.ShouldNotContain(TestUsers.Member.Id, Case.Insensitive);
        text.ShouldNotContain(TestUsers.Member.Email, Case.Insensitive);
    }

    [Theory]
    [InlineData("?state=accepted")]
    [InlineData("?state=")]
    [InlineData("?state=open&state=open")]
    public async Task List_AnotherState_Returns400AtState(string query)
    {
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.GetAsync(ListPath + query, Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
        problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(["state"]);
    }

    // ---- Accept ----------------------------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-03 " + nameof(Accept_OpenRequest_CreatesTheProductClosesTheRequestLogsItAndMailsTheLinkToTheReportForm))]
    [Trait("Invariant", "PUB-03")]
    public async Task Accept_OpenRequest_CreatesTheProductClosesTheRequestLogsItAndMailsTheLinkToTheReportForm()
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH", "https://example.invalid/office");
        Clock.Advance(TimeSpan.FromHours(3));
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.PostAsync(AcceptPath(request.Id), null, Cancellation);

        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        using var json = JsonDocument.Parse(text);
        json.RootElement.EnumerateObject().Select(p => p.Name).ShouldBe(["softwareProductId", "requesterNotified"]);
        json.RootElement.GetProperty("requesterNotified").GetBoolean().ShouldBeTrue();
        var productId = json.RootElement.GetProperty("softwareProductId").GetGuid();

        await using var directory = Directory();
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            p => p.Id.ShouldBe(productId),
            p => p.Name.ShouldBe("Beispiel Office"),
            p => p.VendorName.ShouldBe("Beispiel GmbH"),
            p => p.WebsiteUrl.ShouldBe("https://example.invalid/office"),
            p => p.MergedIntoId.ShouldBeNull(),
            p => p.CreatedAt.ShouldBe(Clock.GetUtcNow()));
        (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(ProductIdentityRequestState.Accepted);
        // No entry is published for anybody: the product waits for its first report.
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(0);

        // „Every action is logged with user and timestamp“ (R-ADM-02).
        (await directory.AdministrationLog.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            l => l.Action.ShouldBe(AdministrationAction.ProductRequestAccepted),
            l => l.PerformedByUserId.ShouldBe(TestUsers.PlatformAdmin.Id),
            l => l.PerformedAt.ShouldBe(Clock.GetUtcNow()),
            l => l.ProductIdentityRequestId.ShouldBe(request.Id),
            l => l.SoftwareProductId.ShouldBe(productId),
            l => l.TargetSoftwareProductId.ShouldBeNull(),
            l => l.Reason.ShouldBeNull());

        // The e-mail to the account that asked, with the link to S51 for the product (R-CTR-04).
        var mail = Emails.Sent.ShouldHaveSingleItem().ShouldBeOfType<ProductRequestAcceptedEmail>();
        mail.Recipient.ShouldBe(TestUsers.Member.Email);
        mail.ProductName.ShouldBe("Beispiel Office");
        var baseUrl = Api.Factory.Services.GetRequiredService<IConfiguration>()["App:BaseUrl"]!.TrimEnd('/');
        mail.Link.AbsoluteUri.ShouldBe($"{baseUrl}/produkte/{productId}/erfahrungsbericht");
    }

    /// <summary>
    /// The accepted product has no entry: the public directory does not show it (S7-27 5 (a)), and
    /// the report form reads it through the identity read (owner decision S8-22 2 (a)), so the
    /// link of the e-mail leads to a form and not to „not found“.
    /// </summary>
    [Fact]
    public async Task Accept_ProductWithoutAnEntry_IsNotInTheSearchOrOnAProductPageButHasAnIdentityForTheReportForm()
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        using var admin = CreateClient(TestUsers.PlatformAdmin);
        var accepted = await admin.PostAsync(AcceptPath(request.Id), null, Cancellation);
        var productId = (await OkAsync(accepted)).GetProperty("softwareProductId").GetGuid();
        using var anonymous = CreateClient();
        using var requester = CreateClient(TestUsers.Member);

        (await OkAsync(await anonymous.GetAsync(ProductsPath, Cancellation))).GetProperty("total").GetInt32().ShouldBe(0);
        (await anonymous.GetAsync($"{ProductsPath}/{productId}", Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await anonymous.GetAsync($"{ProductsPath}/{productId}/entries", Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);

        using var response = await requester.GetAsync(IdentityPath(productId), Cancellation);
        var identity = await OkAsync(response);
        identity.EnumerateObject().Select(p => p.Name).ShouldBe(["id", "name", "vendor", "hasPage"]);
        // Owner decision P1 (a): S51 links to the product page only when there is one.
        identity.GetProperty("hasPage").GetBoolean().ShouldBeFalse();
        identity.GetProperty("id").GetGuid().ShouldBe(productId);
        identity.GetProperty("name").GetString().ShouldBe("Beispiel Office");
        identity.GetProperty("vendor").GetString().ShouldBe("Beispiel GmbH");
        response.Headers.CacheControl?.NoStore.ShouldBe(true);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Accept_ProductOfTheSameNameIsStored_CreatesASecondProductAndLinksNothing))]
    [Trait("Invariant", "PUB-07")]
    public async Task Accept_ProductOfTheSameNameIsStored_CreatesASecondProductAndLinksNothing()
    {
        var stored = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH").Build();
        await StoreAsync(stored);
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.PostAsync(AcceptPath(request.Id), null, Cancellation);

        // Owner decision S8-22 3 (a): the list showed the match; accepting never merges by itself.
        var productId = (await OkAsync(response)).GetProperty("softwareProductId").GetGuid();
        productId.ShouldNotBe(stored.Id);
        await using var directory = Directory();
        var products = await directory.SoftwareProducts.AsNoTracking().ToListAsync(Cancellation);
        products.Count.ShouldBe(2);
        products.ShouldAllBe(p => p.MergedIntoId == null);
    }

    // ---- Reject ----------------------------------------------------------------------------------

    [Fact]
    public async Task Reject_OpenRequestWithReason_ClosesTheRequestLogsTheReasonAndMailsItWithoutCreatingAProduct()
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.PostAsJsonAsync(
            RejectPath(request.Id), new { reason = "  Das Produkt ist schon im Verzeichnis:\r\n  „Beispiel Office Suite“.  " }, Cancellation);

        var json = await OkAsync(response);
        json.EnumerateObject().Select(p => p.Name).ShouldBe(["requesterNotified"]);
        json.GetProperty("requesterNotified").GetBoolean().ShouldBeTrue();

        // One paragraph: the line break and the run of blanks are one space, as stored so mailed.
        const string Reason = "Das Produkt ist schon im Verzeichnis: „Beispiel Office Suite“.";
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(ProductIdentityRequestState.Rejected);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.AdministrationLog.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            l => l.Action.ShouldBe(AdministrationAction.ProductRequestRejected),
            l => l.PerformedByUserId.ShouldBe(TestUsers.PlatformAdmin.Id),
            l => l.PerformedAt.ShouldBe(Clock.GetUtcNow()),
            l => l.ProductIdentityRequestId.ShouldBe(request.Id),
            l => l.SoftwareProductId.ShouldBeNull(),
            l => l.Reason.ShouldBe(Reason));

        var mail = Emails.Sent.ShouldHaveSingleItem().ShouldBeOfType<ProductRequestRejectedEmail>();
        mail.Recipient.ShouldBe(TestUsers.Member.Email);
        mail.ProductName.ShouldBe("Beispiel Office");
        mail.Reason.ShouldBe(Reason);
    }

    public static TheoryData<string?> RefusedReasons => [(string?)null, "", " \r\n ", new string('r', 1001), "Kein\u0000Produkt"];

    [Theory]
    [MemberData(nameof(RefusedReasons))]
    public async Task Reject_ReasonMissingTooLongOrWithAControlCharacter_Returns400AtReasonAndDecidesNothing(string? reason)
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.PostAsJsonAsync(RejectPath(request.Id), new { reason }, Cancellation);

        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
        problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(["reason"]);
        await ShouldStillBeOpenAsync();
    }

    [Fact]
    public async Task Reject_ReasonAtItsLimit_IsAccepted_AndAnUnknownMemberIsRefused()
    {
        var first = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        var second = await StoreRequestAsync("Beispiel Mail", "Beispiel GmbH");
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var atLimit = await client.PostAsJsonAsync(RejectPath(first.Id), new { reason = new string('r', 1000) }, Cancellation);
        using var unknown = await client.PostAsJsonAsync(
            RejectPath(second.Id), new JsonObject { ["reason"] = "Nein.", ["softwareProductId"] = Guid.NewGuid() }, Cancellation);

        atLimit.StatusCode.ShouldBe(HttpStatusCode.OK, await atLimit.Content.ReadAsStringAsync(Cancellation));
        unknown.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(r => r.Id == second.Id, Cancellation))
            .State.ShouldBe(ProductIdentityRequestState.Open);
    }

    // ---- Unknown, decided, concurrent --------------------------------------------------------------

    [Fact]
    public async Task AcceptAndReject_UnknownRequest_Return404()
    {
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var accept = await client.PostAsync(AcceptPath(Guid.NewGuid()), null, Cancellation);
        using var reject = await client.PostAsJsonAsync(RejectPath(Guid.NewGuid()), new { reason = "Nein." }, Cancellation);

        await ProblemAsync(accept, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        await ProblemAsync(reject, HttpStatusCode.NotFound, ProblemTypes.NotFound);
    }

    [Fact]
    public async Task AcceptAndReject_RequestDecidedAlready_Return409AndChangeNothingMore()
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        using var client = CreateClient(TestUsers.PlatformAdmin);
        (await client.PostAsync(AcceptPath(request.Id), null, Cancellation)).StatusCode.ShouldBe(HttpStatusCode.OK);
        Emails.Clear();

        using var accept = await client.PostAsync(AcceptPath(request.Id), null, Cancellation);
        using var reject = await client.PostAsJsonAsync(RejectPath(request.Id), new { reason = "Nein." }, Cancellation);

        await ProblemAsync(accept, HttpStatusCode.Conflict, ProblemTypes.Conflict);
        await ProblemAsync(reject, HttpStatusCode.Conflict, ProblemTypes.Conflict);
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(ProductIdentityRequestState.Accepted);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(1);
        Emails.Sent.ShouldBeEmpty();
    }

    /// <summary>Two administrators at once: the state is the concurrency token, so the second save stores nothing.</summary>
    [Fact]
    public async Task Decide_TwoContextsDecideTheSameRequest_TheSecondSaveFails()
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        await using var first = Directory();
        await using var second = Directory();
        var mine = await first.ProductIdentityRequests.SingleAsync(r => r.Id == request.Id, Cancellation);
        var theirs = await second.ProductIdentityRequests.SingleAsync(r => r.Id == request.Id, Cancellation);

        mine.Accept();
        await first.SaveChangesAsync(Cancellation);
        theirs.Reject();
        second.AdministrationLog.Add(
            AdministrationLogEntry.RequestRejected(request.Id, "Nein.", TestUsers.PlatformAdmin.Id, Clock.GetUtcNow()));

        await Should.ThrowAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync(Cancellation));
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(ProductIdentityRequestState.Accepted);
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(0);
    }

    // ---- The e-mail that cannot be sent (owner decision 6 (a)) --------------------------------------

    [Fact]
    public async Task AcceptAndReject_EmailCannotBeSent_TheDecisionStandsAndTheAnswerSaysNotNotified()
    {
        var accepted = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH");
        var rejected = await StoreRequestAsync("Beispiel Mail", "Beispiel GmbH");
        using var client = CreateClient(TestUsers.PlatformAdmin);
        Emails.Fail = true;

        using var accept = await client.PostAsync(AcceptPath(accepted.Id), null, Cancellation);
        using var reject = await client.PostAsJsonAsync(RejectPath(rejected.Id), new { reason = "Nein." }, Cancellation);

        Emails.Fail = false;
        (await OkAsync(accept)).GetProperty("requesterNotified").GetBoolean().ShouldBeFalse();
        (await OkAsync(reject)).GetProperty("requesterNotified").GetBoolean().ShouldBeFalse();
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.AsNoTracking().Select(r => r.State).ToListAsync(Cancellation))
            .ShouldBe([ProductIdentityRequestState.Accepted, ProductIdentityRequestState.Rejected], ignoreOrder: true);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(2);
    }

    [Fact]
    public async Task Accept_AccountOfTheRequesterIsGone_TheDecisionStandsWithoutAnEmail()
    {
        var request = await StoreRequestAsync("Beispiel Office", "Beispiel GmbH", userId: "00000000-0000-0000-0000-0000000dead1");
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.PostAsync(AcceptPath(request.Id), null, Cancellation);

        (await OkAsync(response)).GetProperty("requesterNotified").GetBoolean().ShouldBeFalse();
        Emails.Sent.ShouldBeEmpty();
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(ProductIdentityRequestState.Accepted);
    }

    // ---- The administration log is append-only (O-S8-5) ---------------------------------------------

    [Fact]
    public async Task AdministrationLog_ChangeOrDeleteOfAStoredRow_IsRefused()
    {
        await StoreAsync(AdministrationLogEntry.RequestRejected(Guid.NewGuid(), "Nein.", TestUsers.PlatformAdmin.Id, Clock.GetUtcNow()));

        await using (var change = Directory())
        {
            var row = await change.AdministrationLog.SingleAsync(Cancellation);
            change.Entry(row).Property(l => l.Reason).CurrentValue = "Doch.";
            await Should.ThrowAsync<AdministrationLogChangeException>(() => change.SaveChangesAsync(Cancellation));
        }

        await using (var delete = Directory())
        {
            delete.AdministrationLog.Remove(await delete.AdministrationLog.SingleAsync(Cancellation));
            await Should.ThrowAsync<AdministrationLogChangeException>(() => delete.SaveChangesAsync(Cancellation));
        }

        await using var directory = Directory();
        (await directory.AdministrationLog.AsNoTracking().SingleAsync(Cancellation)).Reason.ShouldBe("Nein.");
    }

    // ---- The identity read (SPEC §8.30) -------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Identity_MergedDuplicate_AnswersItsTarget_Unknown404_Anonymous401))]
    [Trait("Invariant", "PUB-07")]
    public async Task Identity_MergedDuplicate_AnswersItsTarget_Unknown404_Anonymous401()
    {
        var target = ASoftwareProduct().Named("Beispiel Office").ByVendor(null).Build();
        var duplicate = ASoftwareProduct().Named("Beispiel Ofice").ByVendor("Beispiel GmbH").Build();
        duplicate.MergeInto(target);
        await StoreAsync(target, duplicate);
        using var client = CreateClient(TestUsers.ReaderB);
        using var anonymous = CreateClient();

        var identity = await OkAsync(await client.GetAsync(IdentityPath(duplicate.Id), Cancellation));
        using var unknown = await client.GetAsync(IdentityPath(Guid.NewGuid()), Cancellation);
        using var refused = await anonymous.GetAsync(IdentityPath(target.Id), Cancellation);

        identity.GetProperty("id").GetGuid().ShouldBe(target.Id);
        identity.GetProperty("name").GetString().ShouldBe("Beispiel Office");
        identity.GetProperty("vendor").ValueKind.ShouldBe(JsonValueKind.Null);
        await ProblemAsync(unknown, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        refused.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    /// <summary>Owner decision S8-22 P1 (a): the form links to S41 only for a product that has a page.</summary>
    [Fact]
    public async Task Identity_ProductWithAVisibleEntry_HasAPage_WithoutOneNot()
    {
        var report = AnExperienceReport().Build();
        var bare = ASoftwareProduct().Named("Ohne Eintrag").Build();
        await StoreAsync([.. report.Rows, bare]);
        using var client = CreateClient(TestUsers.Member);

        var listed = await OkAsync(await client.GetAsync(IdentityPath(report.Entry.SoftwareProductId), Cancellation));
        var unlisted = await OkAsync(await client.GetAsync(IdentityPath(bare.Id), Cancellation));

        listed.GetProperty("hasPage").GetBoolean().ShouldBeTrue();
        (await client.GetAsync($"{ProductsPath}/{report.Entry.SoftwareProductId}", Cancellation)).StatusCode.ShouldBe(HttpStatusCode.OK);
        unlisted.GetProperty("hasPage").GetBoolean().ShouldBeFalse();
        (await client.GetAsync($"{ProductsPath}/{bare.Id}", Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    private static string AcceptPath(Guid requestId) => $"{ListPath}/{requestId}/accept";

    private static string RejectPath(Guid requestId) => $"{ListPath}/{requestId}/reject";

    private static string IdentityPath(Guid productId) => $"{ProductsPath}/{productId}/identity";

    /// <summary>An open request of the user without organisation, or of <paramref name="userId"/>.</summary>
    private async Task<ProductIdentityRequest> StoreRequestAsync(string name, string vendor, string? website = null, string? userId = null)
    {
        var request = ProductIdentityRequest.Create(name, vendor, website, userId ?? TestUsers.Member.Id, Clock.GetUtcNow());
        await StoreAsync(request);
        return request;
    }

    private async Task DecideDirectlyAsync(Guid requestId, Action<ProductIdentityRequest> decide)
    {
        await using var directory = Directory();
        decide(await directory.ProductIdentityRequests.SingleAsync(r => r.Id == requestId, Cancellation));
        await directory.SaveChangesAsync(Cancellation);
    }

    private async Task ShouldStillBeOpenAsync()
    {
        await using var directory = Directory();
        (await directory.ProductIdentityRequests.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(ProductIdentityRequestState.Open);
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(0);
        Emails.Sent.ShouldBeEmpty();
    }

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

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);
}
