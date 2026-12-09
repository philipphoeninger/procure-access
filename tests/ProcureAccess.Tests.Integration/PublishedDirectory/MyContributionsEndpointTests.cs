// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <c>GET /api/v1/directory/my-contributions</c> against PostgreSQL (S8-18a; SPEC R-CTR-05, §8.28):
/// everything the account published across its own contributor profiles — every kind, every
/// state, withdrawn ones with their date —, never an item of somebody else, never an id of a
/// profile or an account, never cached.
/// </summary>
/// <remarks>
/// The user without organisation (<c>member</c>) holds three profiles — an individual, a vendor
/// and an institution —; Owner A holds one of its own; one profile has no user. The member's
/// address is left unconfirmed: reading the list needs only the sign-in.
/// </remarks>
public sealed class MyContributionsEndpointTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Path = "/api/v1/directory/my-contributions";

    private ContributorProfile _individual = null!;
    private ContributorProfile _vendor = null!;
    private ContributorProfile _institution = null!;
    private ContributorProfile _ownerA = null!;
    private ContributorProfile _nobody = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        var now = Clock.GetUtcNow();
        await StoreAsync(
            TestAccounts.Of(TestUsers.Member, confirmed: false),
            TestAccounts.Of(TestUsers.OwnerA, confirmed: true),
            TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        _individual = ContributorProfile.Create("Lese Lupe", ContributorKind.Individual, now);
        _vendor = ContributorProfile.Create("Beispiel Software", ContributorKind.Vendor, now);
        _institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        _ownerA = ContributorProfile.Create("Beschaffung Nord", ContributorKind.Institution, now);
        _nobody = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        await StoreAsync(
            _individual, _vendor, _institution, _ownerA, _nobody,
            UserContributorLink.Create(TestUsers.Member.Id, _individual),
            UserContributorLink.Create(TestUsers.Member.Id, _vendor),
            UserContributorLink.Create(TestUsers.Member.Id, _institution),
            UserContributorLink.Create(TestUsers.OwnerA.Id, _ownerA));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    /// <summary>
    /// The three kinds under three profiles of one account, the newest publication first, each
    /// with the product, the profile as K3 names it, the date and number of the version the
    /// directory shows and the status; nothing published under another account's profile or a
    /// profile without user.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-04 " + nameof(List_EveryKindAcrossTheCallersProfiles_NewestFirstAndNothingOfOthers))]
    [Trait("Invariant", "PRV-04")]
    public async Task List_EveryKindAcrossTheCallersProfiles_NewestFirstAndNothingOfOthers()
    {
        var day = Clock.GetUtcNow().AddDays(-30);
        var office = ASoftwareProduct().Named("Beispiel Office").Build();
        var mail = ASoftwareProduct().Named("Beispiel Mail").Build();
        var report = AnExperienceReport().PublishedBy(_individual.Id).About(office).PublishedAt(day.AddDays(3)).Build();
        var result = AVendorPublication().PublishedBy(_vendor.Id).About(mail).InContext(["web"], []).PublishedAt(day).Build();
        var second = AVendorPublication().InContext(["web"], []).BuildNextVersion(result, 2, day.AddDays(10));
        result.Entry.ShowVersion(second);
        var project = APublishedEntry().PublishedBy(_institution.Id).FromCandidate(Guid.NewGuid()).About(office).PublishedAt(day.AddDays(5)).Build();
        var ofOwnerA = AnExperienceReport().PublishedBy(_ownerA.Id).About(office).Build();
        var ofNobody = AVendorPublication().PublishedBy(_nobody.Id).About(mail).InContext(["web"], []).Build();
        await StoreAsync([.. report.Rows, .. result.Rows, second, .. project.RowsWithoutProduct, .. ofOwnerA.RowsWithoutProduct, .. ofNobody.RowsWithoutProduct]);

        using var json = await ListAsync(TestUsers.Member);

        var items = json.RootElement.GetProperty("items").EnumerateArray().ToList();
        items.Select(i => i.GetProperty("entryId").GetGuid()).ShouldBe([result.Entry.Id, project.Entry.Id, report.Entry.Id]);
        Fields(items[0]).ShouldBe(new Dictionary<string, string>
        {
            ["entryId"] = result.Entry.Id.ToString(),
            ["softwareProductId"] = mail.Id.ToString(),
            ["productName"] = "Beispiel Mail",
            ["kind"] = "testResult",
            ["profile"] = """{"displayName":"Beispiel Software","kind":"vendor"}""",
            ["publishedAt"] = Iso(day.AddDays(10)),
            ["versionNumber"] = "2",
            ["state"] = "published",
            ["withdrawnAt"] = string.Empty,
        });
        Fields(items[1])["kind"].ShouldBe("projectEntry");
        Fields(items[1])["profile"].ShouldBe("""{"displayName":"Stadt Beispielhausen","kind":"institution"}""");
        Fields(items[2])["kind"].ShouldBe("experienceReport");
        Fields(items[2])["publishedAt"].ShouldBe(Iso(day.AddDays(3)));
        Fields(items[2])["versionNumber"].ShouldBe("1");

        using var ownerA = await ListAsync(TestUsers.OwnerA);
        ownerA.RootElement.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("entryId").GetGuid())
            .ShouldBe([ofOwnerA.Entry.Id]);
    }

    /// <summary>
    /// A withdrawn entry stays in the list with its status and the date of the withdrawal — a
    /// report too, whose text the withdrawal removed (PRV-10): the item never named it.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-10 " + nameof(List_WithdrawnEntries_StayWithStatusAndDate))]
    [Trait("Invariant", "PRV-10")]
    public async Task List_WithdrawnEntries_StayWithStatusAndDate()
    {
        var report = AnExperienceReport().PublishedBy(_individual.Id).Saying("NARRATIVE-TO-PURGE", "AT-TO-PURGE").Build();
        var project = APublishedEntry().PublishedBy(_institution.Id).FromCandidate(Guid.NewGuid()).Build();
        await StoreAsync([.. report.Rows, .. project.Rows]);
        using (var client = CreateClient(TestUsers.Member))
        {
            using var withdrawn = await client.DeleteAsync($"/api/v1/directory/entries/{report.Entry.Id}", Cancellation);
            withdrawn.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        using var json = await ListAsync(TestUsers.Member);

        var byId = json.RootElement.GetProperty("items").EnumerateArray().ToDictionary(i => i.GetProperty("entryId").GetGuid());
        byId.Count.ShouldBe(2);
        Fields(byId[report.Entry.Id])["state"].ShouldBe("withdrawn");
        Fields(byId[report.Entry.Id])["withdrawnAt"].ShouldBe(Iso(Clock.GetUtcNow()));
        Fields(byId[project.Entry.Id])["state"].ShouldBe("published");
        json.RootElement.GetRawText().ShouldNotContain("TO-PURGE");
    }

    /// <summary>
    /// An Editor of the organisation may withdraw an entry published from its project without its
    /// profile (TEN-10), but that entry is not the Editor's contribution and is not listed.
    /// </summary>
    [Fact(DisplayName = "INV:TEN-10 " + nameof(List_EntryOfAnotherProfileTheCallerMayWithdraw_IsNotListed))]
    [Trait("Invariant", "TEN-10")]
    public async Task List_EntryOfAnotherProfileTheCallerMayWithdraw_IsNotListed()
    {
        var ofMember = APublishedEntry().PublishedBy(_institution.Id).FromCandidate(Guid.NewGuid()).Build();
        await StoreAsync(ofMember.Rows);

        using var json = await ListAsync(TestUsers.OwnerA);

        json.RootElement.GetProperty("items").GetArrayLength().ShouldBe(0);
    }

    /// <summary>
    /// The answer is never cached (a signed-in read, TEN-04) and holds no id of a profile or an
    /// account in any member (PRV-04); a caller without a profile gets an empty list, an anonymous
    /// one 401.
    /// </summary>
    [Fact(DisplayName = "INV:TEN-04 INV:PRV-04 " + nameof(List_SignedIn_NoStoreAndNoProfileOrAccountId_EmptyWithoutProfile_Anonymous401))]
    [Trait("Invariant", "TEN-04")]
    [Trait("Invariant", "PRV-04")]
    public async Task List_SignedIn_NoStoreAndNoProfileOrAccountId_EmptyWithoutProfile_Anonymous401()
    {
        var report = AnExperienceReport().PublishedBy(_individual.Id).Build();
        await StoreAsync(report.Rows);

        using (var client = CreateClient(TestUsers.Member))
        using (var response = await client.GetAsync(Path, Cancellation))
        {
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            response.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue();
            var body = await response.Content.ReadAsStringAsync(Cancellation);
            foreach (var id in new[] { _individual.Id.ToString(), TestUsers.Member.Id })
            {
                body.ShouldNotContain(id, Case.Insensitive);
            }

            body.ShouldNotContain(TestUsers.Member.Email, Case.Insensitive);
        }

        using (var withoutProfile = await ListAsync(TestUsers.OwnerB))
        {
            withoutProfile.RootElement.GetProperty("items").GetArrayLength().ShouldBe(0);
        }

        using var anonymous = CreateClient();
        using var refused = await anonymous.GetAsync(Path, Cancellation);
        refused.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    /// <summary>
    /// The contract behind the list: the caller's own profiles with name and kind, none of
    /// another account, nothing for an anonymous caller (PRV-04).
    /// </summary>
    [Fact(DisplayName = "INV:PRV-04 " + nameof(OfCaller_OwnProfilesOnly_EmptyForAnonymous))]
    [Trait("Invariant", "PRV-04")]
    public async Task OfCaller_OwnProfilesOnly_EmptyForAnonymous()
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var profiles = scope.ServiceProvider.GetRequiredService<ICallerContributorProfiles>();

        var member = await profiles.OfCallerAsync(Principal(TestUsers.Member.Id), Cancellation);
        var anonymous = await profiles.OfCallerAsync(new ClaimsPrincipal(new ClaimsIdentity()), Cancellation);

        member.Keys.ShouldBe([_individual.Id, _vendor.Id, _institution.Id], ignoreOrder: true);
        member[_vendor.Id].ShouldBe(new PublicContributor("Beispiel Software", PublicContributorKind.Vendor));
        anonymous.ShouldBeEmpty();
    }

    // ---- Helpers ----------------------------------------------------------------------------------

    private async Task<JsonDocument> ListAsync(TestUser user)
    {
        using var client = CreateClient(user);
        using var response = await client.GetAsync(Path, Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
    }

    /// <summary>Every member of an item as text; null as an empty string.</summary>
    private static Dictionary<string, string> Fields(JsonElement item) =>
        item.EnumerateObject().ToDictionary(
            p => p.Name,
            p => p.Value.ValueKind switch
            {
                JsonValueKind.Null => string.Empty,
                JsonValueKind.Object => p.Value.GetRawText(),
                _ => p.Value.ToString(),
            },
            StringComparer.Ordinal);

    private static string Iso(DateTimeOffset moment) =>
        JsonSerializer.Serialize(moment).Trim('"');

    private static ClaimsPrincipal Principal(string userId) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "Test"));
}
