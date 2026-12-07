// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Collections;
using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.IdentityAccess.Contributors;
using ProcureAccess.Modules.IdentityAccess.Persistence;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.IdentityAccess;

/// <summary>
/// The signed-in user's contributor profiles, <c>/api/v1/contributor-profiles</c> (S8-12; SPEC
/// R-CTR-01, §8.6; ARCHITECTURE §5.2, §7.2): creating and listing, the normal form and the
/// uniqueness of the display name, the confirmation gate (SEC-10), no organisation needed (PUB-04)
/// and the identity part of PRV-04 — no answer of the API links a profile to a user or two
/// profiles to each other in public.
/// </summary>
public sealed class ContributorProfileEndpointsTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Profiles = "/api/v1/contributor-profiles";

    /// <summary>The one endpoint PRV-04 exempts: the user's own data export (TESTING V238).</summary>
    private const string ExportPattern = "api/v{version:apiVersion}/account/export";

    /// <summary>The name „Zoé“ with its last letter as one code point (NFC) and as „e“ plus a combining accent (NFD).</summary>
    private const string Composed = "Zo\u00e9";
    private const string Decomposed = "Zoe\u0301";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        // Accounts only, no organisation and no membership: ReaderB is the unconfirmed one.
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: u != TestUsers.ReaderB))]);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact(DisplayName = "INV:PUB-04 " + nameof(Create_UserWithoutOrganisation_Returns201AndTheProfileIsListed))]
    [Trait("Invariant", "PUB-04")]
    public async Task Create_UserWithoutOrganisation_Returns201AndTheProfileIsListed()
    {
        // No organisation exists at all: nothing the endpoints do can depend on a membership.
        await using (var before = IdentityAccess())
        {
            (await before.OrganizationMemberships.IgnoreQueryFilters().CountAsync(Cancellation)).ShouldBe(0);
        }

        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(Profiles, new { displayName = "Leselupe", kind = "individual" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = (await response.Content.ReadFromJsonAsync<ContributorProfileResponse>(Cancellation)).ShouldNotBeNull();
        created.DisplayName.ShouldBe("Leselupe");
        created.Kind.ShouldBe("individual");
        created.CreatedAt.ShouldBe(Clock.GetUtcNow());
        created.Id.ShouldNotBe(Guid.Empty);

        (await ListAsync(client)).ShouldHaveSingleItem().ShouldBe(created);

        await using var db = IdentityAccess();
        (await db.UserContributorLinks.SingleAsync(Cancellation)).UserId.ShouldBe(TestUsers.Member.Id);
    }

    [Theory]
    [InlineData("individual", "Individual")]
    [InlineData("institution", "Institution")]
    [InlineData("vendor", "Vendor")]
    [InlineData("auditor", "Auditor")]
    public async Task Create_EachKind_IsStoredAndAnswered(string kind, string expected)
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(Profiles, new { displayName = "Leselupe", kind }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await response.Content.ReadFromJsonAsync<ContributorProfileResponse>(Cancellation)).ShouldNotBeNull().Kind.ShouldBe(kind);
        await using var db = IdentityAccess();
        (await db.ContributorProfiles.SingleAsync(Cancellation)).Kind.ToString().ShouldBe(expected);
    }

    [Fact]
    public async Task Create_NameWithSpacesAndDecomposedLetters_IsStoredInNormalForm()
    {
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(
            Profiles, new { displayName = $"  {Decomposed} \t  Leselupe ", kind = "individual" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var expected = $"{Composed} Leselupe";
        (await response.Content.ReadFromJsonAsync<ContributorProfileResponse>(Cancellation)).ShouldNotBeNull().DisplayName.ShouldBe(expected);
        await using var db = IdentityAccess();
        (await db.ContributorProfiles.SingleAsync(Cancellation)).DisplayName.ShouldBe(expected);
    }

    [Fact]
    public async Task Create_NameOf60CharactersInNormalForm_IsAccepted()
    {
        using var client = CreateClient(TestUsers.Member);
        // 60 characters once the outer spaces are gone and the two inner ones are one.
        var name = "  " + new string('a', 29) + "  " + new string('b', 30) + "  ";

        using var response = await client.PostAsJsonAsync(Profiles, new { displayName = name, kind = "vendor" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Theory]
    [InlineData("Lese Lupe", "lese lupe")]
    [InlineData("Lese Lupe", "LESE LUPE")]
    [InlineData("Lese Lupe", "  Lese Lupe ")]
    [InlineData("Lese Lupe", "Lese   Lupe")]
    [InlineData(Composed, Decomposed)]
    [InlineData(Decomposed, Composed)]
    [InlineData(Composed, "ZOE\u0301")]
    [InlineData("Anna", "Anna\u200b")]
    public async Task Create_NameThatDiffersOnlyInCaseSpacesOrComposition_Returns409DisplayNameTaken(string first, string second)
    {
        using var owner = CreateClient(TestUsers.Member);
        using var other = CreateClient(TestUsers.OwnerA);
        (await owner.PostAsJsonAsync(Profiles, new { displayName = first, kind = "individual" }, Cancellation))
            .StatusCode.ShouldBe(HttpStatusCode.Created);

        // The same answer for another user and for the profile's own user: it does not say whose.
        foreach (var client in new[] { other, owner })
        {
            using var response = await client.PostAsJsonAsync(Profiles, new { displayName = second, kind = "auditor" }, Cancellation);

            response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
            var problem = await ProblemOf(response);
            problem.Type.ShouldEndWith("/problems/" + ProblemTypes.DisplayNameTaken);
            problem.Body.ShouldNotContain(TestUsers.Member.Id);
        }

        (await CountProfilesAsync()).ShouldBe(1);
        (await ListAsync(other)).ShouldBeEmpty();
    }

    [Fact]
    public async Task Create_StoredNameInAnotherComposition_StillCollides()
    {
        // A row as an earlier version could have stored it: decomposed and not normalised. The
        // column's collation compares it equal to the composed name, so no stored name needs a
        // migration (S8-12).
        await using (var db = IdentityAccess())
        {
            await db.Database.ExecuteSqlAsync(
                $"""
                 INSERT INTO identity."ContributorProfiles" ("Id", "DisplayName", "Kind", "CreatedAt")
                 VALUES ({Guid.NewGuid()}, {Decomposed}, 'Individual', {Clock.GetUtcNow()})
                 """,
                Cancellation);
        }

        using var client = CreateClient(TestUsers.Member);

        using var response = await client.PostAsJsonAsync(Profiles, new { displayName = Composed.ToUpperInvariant(), kind = "individual" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await CountProfilesAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task Create_DifferentNames_AreNotTakenForEachOther()
    {
        using var client = CreateClient(TestUsers.Member);

        // An accent and a missing space make another name.
        foreach (var name in new[] { "Zoe", Composed, "Lese Lupe", "LeseLupe" })
        {
            using var response = await client.PostAsJsonAsync(Profiles, new { displayName = name, kind = "individual" }, Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.Created, name);
        }
    }

    [Fact]
    public async Task Create_SameNameTwiceAtOnce_StoresOneProfileAndAnswersNo500()
    {
        using var first = CreateClient(TestUsers.Member);
        using var second = CreateClient(TestUsers.OwnerA);

        var responses = await Task.WhenAll(
            first.PostAsJsonAsync(Profiles, new { displayName = "Leselupe", kind = "individual" }, Cancellation),
            second.PostAsJsonAsync(Profiles, new { displayName = "leselupe", kind = "individual" }, Cancellation));

        responses.Select(r => r.StatusCode).Order().ShouldBe([HttpStatusCode.Created, HttpStatusCode.Conflict]);
        (await CountProfilesAsync()).ShouldBe(1);
        await using var db = IdentityAccess();
        (await db.UserContributorLinks.CountAsync(Cancellation)).ShouldBe(1);
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }

    [Theory]
    [InlineData(null, "individual", "displayName")]
    [InlineData("   ", "individual", "displayName")]
    [InlineData("61", "individual", "displayName")]
    [InlineData("Lese\u0000Lupe", "individual", "displayName")]
    [InlineData("Lese\u0007Lupe", "individual", "displayName")]
    [InlineData("Leselupe", null, "kind")]
    [InlineData("Leselupe", "Individual", "kind")]
    [InlineData("Leselupe", "unknown", "kind")]
    [InlineData(null, null, "displayName,kind")]
    public async Task Create_InvalidBody_Returns400AtTheFieldAndStoresNothing(string? displayName, string? kind, string expectedKeys)
    {
        using var client = CreateClient(TestUsers.Member);
        var sentName = displayName == "61" ? new string('a', 61) : displayName;

        using var response = await client.PostAsJsonAsync(Profiles, new { displayName = sentName, kind }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await ProblemOf(response);
        problem.Type.ShouldEndWith("/problems/" + ProblemTypes.Validation);
        problem.ErrorKeys.ShouldBe(expectedKeys.Split(','));
        (await CountProfilesAsync()).ShouldBe(0);
    }

    [Fact(DisplayName = "INV:SEC-10 " + nameof(Create_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing))]
    [Trait("Invariant", "SEC-10")]
    public async Task Create_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing()
    {
        using var client = CreateClient(TestUsers.ReaderB);

        using var response = await client.PostAsJsonAsync(Profiles, new { displayName = "Leselupe", kind = "individual" }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await ProblemOf(response)).Type.ShouldEndWith("/problems/" + ProblemTypes.EmailUnconfirmed);
        (await CountProfilesAsync()).ShouldBe(0);

        // Listing is a read of the user's own data and needs no confirmed address.
        (await ListAsync(client)).ShouldBeEmpty();
    }

    [Fact]
    public async Task CreateAndList_Anonymous_Return401()
    {
        using var client = CreateClient();

        using var post = await client.PostAsJsonAsync(Profiles, new { displayName = "Leselupe", kind = "individual" }, Cancellation);
        using var get = await client.GetAsync(Profiles, Cancellation);

        post.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        get.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await CountProfilesAsync()).ShouldBe(0);
    }

    [Fact]
    public async Task List_SeveralProfilesOfOneUser_AreListedOldestFirst()
    {
        using var client = CreateClient(TestUsers.Member);
        foreach (var (name, kind) in new[] { ("Zweites Profil", "vendor"), ("Erstes danach", "individual") })
        {
            (await client.PostAsJsonAsync(Profiles, new { displayName = name, kind }, Cancellation)).StatusCode.ShouldBe(HttpStatusCode.Created);
            Clock.Advance(TimeSpan.FromSeconds(1));
        }

        var listed = await ListAsync(client);

        listed.Select(p => (p.DisplayName, p.Kind)).ShouldBe([("Zweites Profil", "vendor"), ("Erstes danach", "individual")]);
    }

    [Fact(DisplayName = "INV:PRV-04 " + nameof(List_TwoUsers_EachSeesOnlyTheOwnProfilesAndNoAnswerNamesAUser))]
    [Trait("Invariant", "PRV-04")]
    public async Task List_TwoUsers_EachSeesOnlyTheOwnProfilesAndNoAnswerNamesAUser()
    {
        using var member = CreateClient(TestUsers.Member);
        using var owner = CreateClient(TestUsers.OwnerA);
        using var created = await member.PostAsJsonAsync(Profiles, new { displayName = "Leselupe", kind = "individual" }, Cancellation);
        (await member.PostAsJsonAsync(Profiles, new { displayName = "Prüfstelle Nord", kind = "auditor" }, Cancellation))
            .StatusCode.ShouldBe(HttpStatusCode.Created);
        (await owner.PostAsJsonAsync(Profiles, new { displayName = "Stadt am Fluss", kind = "institution" }, Cancellation))
            .StatusCode.ShouldBe(HttpStatusCode.Created);

        var ofMember = await member.GetStringAsync(Profiles, Cancellation);
        var ofOwner = await owner.GetStringAsync(Profiles, Cancellation);

        ofMember.ShouldContain("Leselupe");
        ofMember.ShouldContain("Prüfstelle Nord");
        ofMember.ShouldNotContain("Stadt am Fluss");
        ofOwner.ShouldContain("Stadt am Fluss");
        ofOwner.ShouldNotContain("Leselupe");

        // Nothing of an account in any answer: no id, no address, no user name.
        foreach (var body in new[] { ofMember, ofOwner, await created.Content.ReadAsStringAsync(Cancellation) })
        {
            foreach (var user in new[] { TestUsers.Member, TestUsers.OwnerA })
            {
                body.ShouldNotContain(user.Id, Case.Insensitive);
                body.ShouldNotContain(user.Email, Case.Insensitive);
            }

            using var json = JsonDocument.Parse(body);
            var items = json.RootElement.ValueKind == JsonValueKind.Array ? json.RootElement.EnumerateArray().ToList() : [json.RootElement];
            foreach (var item in items)
            {
                item.EnumerateObject().Select(p => p.Name).ShouldBe(["id", "displayName", "kind", "createdAt"]);
            }
        }
    }

    [Fact(DisplayName = "INV:PRV-04 " + nameof(EveryEndpoint_AnswerTypes_NeverNameAUserTogetherWithAContributorProfile))]
    [Trait("Invariant", "PRV-04")]
    public void EveryEndpoint_AnswerTypes_NeverNameAUserTogetherWithAContributorProfile()
    {
        var endpoints = Api.Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => (e.RoutePattern.RawText ?? string.Empty).TrimStart('/').StartsWith("api/", StringComparison.Ordinal))
            .Select(e => (
                Pattern: (e.RoutePattern.RawText ?? string.Empty).TrimStart('/'),
                Types: e.Metadata.GetOrderedMetadata<IProducesResponseTypeMetadata>()
                        .Select(m => m.Type)
                        .Where(t => t is not null && t != typeof(void))
                        .Select(t => t!)
                        .ToList()))
            .ToList();

        // The scan sees the endpoints of this task and the one exemption.
        endpoints.Where(e => e.Pattern.TrimEnd('/').EndsWith("/contributor-profiles", StringComparison.Ordinal))
                 .SelectMany(e => e.Types)
                 .ShouldContain(t => Members(t).Contains(typeof(ContributorProfileResponse)));
        var export = endpoints.Where(e => e.Pattern == ExportPattern).ShouldHaveSingleItem();
        Violation(export.Types).ShouldNotBeNull("The scan must recognise the one answer that names both: the user's own data export.");

        var violations = endpoints
            .Where(e => e.Pattern != ExportPattern)
            .Select(e => (e.Pattern, Found: Violation(e.Types)))
            .Where(e => e.Found is not null)
            .Select(e => $"{e.Pattern}: {e.Found}")
            .Distinct(StringComparer.Ordinal)
            .ToList();

        violations.ShouldBeEmpty(
            "No endpoint may return a user identifier together with a contributor profile (PRV-04); " +
            "the only exemption is GET /api/v1/account/export.");
    }

    /// <summary>
    /// What makes the answer types of one endpoint name a user and a contributor profile together,
    /// or <c>null</c>. A user: a member called <c>…UserId</c>, <c>…UserName</c> or <c>…Email</c>.
    /// A profile: a type or a member with <c>Contributor</c> in its name.
    /// </summary>
    private static string? Violation(IEnumerable<Type> answerTypes)
    {
        var types = answerTypes.SelectMany(Members).Distinct().ToList();
        var properties = types.Where(t => t.Namespace?.StartsWith("System", StringComparison.Ordinal) != true)
                              .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                                .Select(p => (Owner: t, p.Name)))
                              .ToList();
        var user = properties.FirstOrDefault(p =>
            p.Name.EndsWith("UserId", StringComparison.Ordinal)
            || p.Name.EndsWith("UserName", StringComparison.Ordinal)
            || p.Name.EndsWith("Email", StringComparison.Ordinal));
        var profile = properties.FirstOrDefault(p =>
            p.Name.Contains("Contributor", StringComparison.Ordinal) || p.Owner.Name.Contains("Contributor", StringComparison.Ordinal));
        return user.Owner is not null && profile.Owner is not null
            ? $"{user.Owner.Name}.{user.Name} with {profile.Owner.Name}.{profile.Name}"
            : null;
    }

    /// <summary><paramref name="type"/> and every type its public properties reach, through collections too.</summary>
    private static HashSet<Type> Members(Type type)
    {
        var seen = new HashSet<Type>();
        var open = new Stack<Type>([type]);
        while (open.Count > 0)
        {
            var current = open.Pop();
            current = Nullable.GetUnderlyingType(current) ?? current;
            if (!seen.Add(current))
            {
                continue;
            }

            if (current.IsArray)
            {
                open.Push(current.GetElementType()!);
                continue;
            }

            foreach (var argument in current.IsGenericType ? current.GetGenericArguments() : [])
            {
                open.Push(argument);
            }

            if (current.Namespace?.StartsWith("System", StringComparison.Ordinal) == true || typeof(IEnumerable).IsAssignableFrom(current))
            {
                continue;
            }

            foreach (var property in current.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                open.Push(property.PropertyType);
            }
        }

        return seen;
    }

    private static async Task<List<ContributorProfileResponse>> ListAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<List<ContributorProfileResponse>>(Profiles, Cancellation)).ShouldNotBeNull();

    private async Task<int> CountProfilesAsync()
    {
        await using var db = IdentityAccess();
        return await db.ContributorProfiles.CountAsync(Cancellation);
    }

    /// <summary>A context of its own outside any request.</summary>
    private IdentityAccessDbContext IdentityAccess() =>
        new(new DbContextOptionsBuilder<IdentityAccessDbContext>().UseNpgsql(Api.ConnectionString).Options, FixedOrganizationContext.None);

    private static async Task<(string Type, string[] ErrorKeys, string Body)> ProblemOf(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        using var body = JsonDocument.Parse(text);
        var keys = body.RootElement.TryGetProperty("errors", out var errors)
            ? errors.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToArray()
            : [];
        return (body.RootElement.GetProperty("type").GetString()!, keys, text);
    }
}
