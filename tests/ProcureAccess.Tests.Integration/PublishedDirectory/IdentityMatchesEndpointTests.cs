// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Tests.Integration.Api;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <c>GET /api/v1/directory/products/identity-matches</c> (S8-14a; SPEC §8.22, R-PUB-03; PUB-07):
/// the endpoint answers what <see cref="ProductIdentityResolver"/> offers, to every signed-in user,
/// never cached, and refuses a name of fewer than three or more than 200 characters. The order and
/// the threshold of the matches are the resolver's (<c>ProductIdentityResolverTests</c>).
/// </summary>
public sealed class IdentityMatchesEndpointTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Path = "/api/v1/directory/products/identity-matches";

    private readonly ProductIdentities _products = new();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.Member, confirmed: false));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Matches_SameInputAsTheResolver_AreTheResolversProductsInItsOrder))]
    [Trait("Invariant", "PUB-07")]
    public async Task Matches_SameInputAsTheResolver_AreTheResolversProductsInItsOrder()
    {
        // A duplicate merged into the office product: never offered, by the endpoint as by the resolver.
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice").ByVendor(ProductIdentities.Vendor);
        duplicate.MergeInto(_products.Office);
        await StoreAsync([.. _products.Rows, duplicate]);
        using var client = CreateClient(TestUsers.OwnerA);

        var answer = await ReadAsync(client, $"{Path}?name=Beispiel%20Ofice&vendor=Beispiel%20GmbH");
        var offered = await FindMatchesAsync("Beispiel Ofice", ProductIdentities.Vendor);

        offered.ShouldNotBeEmpty();
        answer.Matches.Select(m => (m.Id, m.Name, m.Vendor, m.WebsiteUrl))
            .ShouldBe(offered.Select(m => (m.ProductId, m.Name, m.VendorName, m.WebsiteUrl)));
        answer.Matches.ShouldNotContain(m => m.Id == duplicate.Id);
        answer.Matches[0].Id.ShouldBe(_products.Office.Id);
    }

    [Fact]
    public async Task Matches_Answer_HoldsOnlyIdNameVendorAndWebsiteAndIsNeverCached()
    {
        await StoreAsync(_products.Rows);
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await client.GetAsync($"{Path}?name={Uri.EscapeDataString(ProductIdentities.OfficeName)}", Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
        json.RootElement.EnumerateObject().Select(p => p.Name).ShouldBe(["matches"]);
        var first = json.RootElement.GetProperty("matches")[0];
        first.EnumerateObject().Select(p => p.Name).ShouldBe(["id", "name", "vendor", "websiteUrl"]);
    }

    [Fact]
    public async Task Matches_UserWithoutOrganisationOrConfirmedAddress_GetsThem()
    {
        // A vendor publishes without an organisation (Flow E); asking is no write, so no gate.
        await StoreAsync(_products.Rows);
        using var client = CreateClient(TestUsers.Member);

        var answer = await ReadAsync(client, $"{Path}?name={Uri.EscapeDataString(ProductIdentities.OfficeName)}");

        answer.Matches.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task Matches_NameWithoutSimilarProduct_IsAnEmptyList()
    {
        await StoreAsync(_products.Rows);
        using var client = CreateClient(TestUsers.OwnerA);

        var answer = await ReadAsync(client, $"{Path}?name=Lohnbuchhaltung");

        answer.Matches.ShouldBeEmpty();
    }

    [Fact]
    public async Task Matches_Anonymous_Returns401()
    {
        using var client = CreateClient();

        using var response = await client.GetAsync($"{Path}?name=Beispiel", Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    public static TheoryData<string, string> RefusedQueries => new()
    {
        { string.Empty, "name" },
        { "?name=", "name" },
        { "?name=ab", "name" },
        { "?name=%20%20ab%20%20", "name" },
        { $"?name={new string('a', SoftwareProduct.NameMaxLength + 1)}", "name" },
        { "?name=Bei%00spiel", "name" },
        { $"?name=Beispiel&vendor={new string('v', SoftwareProduct.NameMaxLength + 1)}", "vendor" },
        { "?name=Beispiel&vendor=Bei%0Aspiel", "vendor" },
    };

    [Theory]
    [MemberData(nameof(RefusedQueries))]
    public async Task Matches_NameOrVendorOutOfRange_Returns400AtTheField(string query, string field)
    {
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await client.GetAsync(Path + query, Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.Deviations(HttpStatusCode.BadRequest, TypeUri(ProblemTypes.Validation), requireErrors: true).ShouldBeEmpty();
        problem.ErrorKeys.ShouldBe([field]);
    }

    public static TheoryData<string> AcceptedNames => [" abc ", new string('a', SoftwareProduct.NameMaxLength)];

    [Theory]
    [MemberData(nameof(AcceptedNames))]
    public async Task Matches_NameOfThreeOrTwoHundredCharactersAfterTrimming_IsAnswered(string name)
    {
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await client.GetAsync($"{Path}?name={Uri.EscapeDataString(name)}", Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private async Task<IReadOnlyList<ProductIdentityMatch>> FindMatchesAsync(string name, string? vendorName)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ProductIdentityResolver>().FindMatchesAsync(name, vendorName, Cancellation);
    }

    private static async Task<IdentityMatchesResponse> ReadAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path, Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        return (await response.Content.ReadFromJsonAsync<IdentityMatchesResponse>(JsonSerializerOptions.Web, Cancellation)).ShouldNotBeNull();
    }

    private string TypeUri(string name) =>
        $"{Api.Factory.Services.GetRequiredService<IConfiguration>()["ProblemTypes:BaseUri"]}/problems/{name}";
}
