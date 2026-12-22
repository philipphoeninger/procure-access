// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;
using ProcureAccess.Modules.IdentityAccess.Session;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.IdentityAccess;

/// <summary>
/// The write of a tab whose session changed (S9-06, #543, owner decision O-S9-4; ARCHITECTURE §9.1;
/// SPEC §8.8): a state-changing request that names another session than its cookie's in
/// <c>X-Session-Marker</c> is answered 409 <c>session-changed</c> before anything runs, and nothing
/// is changed. Two tabs of one browser are two requests with one cookie jar: the "tab" is the
/// marker a request sends. Runs on a host with the API's own authentication on a database of this
/// class, like <see cref="CookieSessionTests"/>.
/// </summary>
public sealed class SessionMarkerTests(ApiFixture api) : IAsyncLifetime
{
    private const string Probe = AntiforgeryHandler.SessionProbePath;
    private const string Login = "/api/v1/auth/login";
    private const string Logout = "/api/v1/auth/logout";
    private const string Extend = "/api/v1/auth/session/extend";
    private const string Account = "/api/v1/account";
    private const string Preferences = "/api/v1/account/preferences";
    private const string MarkerHeader = SessionCookieEvents.MarkerHeader;
    private const string FirstUser = "first-tab@example.test";
    private const string SecondUser = "second-tab@example.test";
    private const string Password = "Session-Test-1!";

    private readonly FakeTimeProvider _clock = new(ApiFixture.ClockStart);
    private ProcureAccessApiFactory? _host;
    private string? _connectionString;

    private ProcureAccessApiFactory Host => _host ?? throw new InvalidOperationException("The host is not started.");

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        _connectionString = api.ConnectionStringForNewDatabase();
        _host = new ProcureAccessApiFactory(_connectionString, _clock, realAuthentication: true);

        using var scope = _host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        foreach (var email in new[] { FirstUser, SecondUser })
        {
            (await users.CreateAsync(new User { UserName = email, Email = email, EmailConfirmed = true }, Password)).Succeeded.ShouldBeTrue();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null)
        {
            await _host.DisposeAsync();
        }

        NpgsqlConnection.ClearAllPools();
        await using var context = new IdentityAccessDbContext(
            new DbContextOptionsBuilder<IdentityAccessDbContext>().UseNpgsql(_connectionString!).Options, FixedOrganizationContext.None);
        await context.Database.EnsureDeletedAsync();
    }

    // One case per state-changing verb. No body: the request is refused before the endpoint reads one.
    [Theory(DisplayName = "INV:SEC-07 " + nameof(Write_NamingTheSessionOfThePreviousUser_Returns409SessionChangedAndChangesNothing))]
    [Trait("Invariant", "SEC-07")]
    [InlineData("POST", Extend)]
    [InlineData("POST", "/api/v1/contributor-profiles")]
    [InlineData("PUT", Preferences)]
    [InlineData("PATCH", "/api/v1/organizations/6f0f3f0e-2d0b-4a53-9d5b-2f1c2a1b0c9d/members/x")]
    [InlineData("DELETE", Account)]
    public async Task Write_NamingTheSessionOfThePreviousUser_Returns409SessionChangedAndChangesNothing(string method, string path)
    {
        var cookies = new CookieContainer();
        using var client = CreateClient(cookies);
        // Tab 1 signs in; tab 2 of the same browser signs in as another user: one cookie, another session.
        var firstMarker = await SignInAsync(client, FirstUser);
        var secondMarker = await SignInAsync(client, SecondUser);
        secondMarker.ShouldNotBe(firstMarker);

        // Tab 1 still holds its marker and sends a write.
        using var refused = await SendAsync(client, method, path, firstMarker);

        refused.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ProblemTypeOf(refused)).ShouldEndWith("/problems/" + ProblemTypes.SessionChanged);
        // The answer names the session the cookie belongs to, so the tab asks the probe (S8-05).
        Marker(refused).ShouldBe(secondMarker);
        refused.Headers.CacheControl.ShouldNotBeNull().NoStore.ShouldBeTrue();

        // Nothing ran: the second user is still signed in and still has the account.
        (await SessionEmailAsync(client)).ShouldBe(SecondUser);
        using var scope = Host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        (await users.FindByEmailAsync(SecondUser)).ShouldNotBeNull();
    }

    [Fact(DisplayName = "INV:SEC-07 " + nameof(Write_NamingAnEarlierSessionOfTheSameUser_Returns409SessionChanged))]
    [Trait("Invariant", "SEC-07")]
    public async Task Write_NamingAnEarlierSessionOfTheSameUser_Returns409SessionChanged()
    {
        // The marker names the session, not the user (O-S9-4): signed out and in again is another session.
        var cookies = new CookieContainer();
        using var client = CreateClient(cookies);
        var firstMarker = await SignInAsync(client, FirstUser);
        using (var logout = await client.PostAsync(Logout, null, Cancellation))
        {
            logout.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        var secondMarker = await SignInAsync(client, FirstUser);

        using var refused = await SendAsync(client, "POST", Extend, firstMarker);
        using var withTheNewMarker = await SendAsync(client, "POST", Extend, secondMarker);

        refused.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ProblemTypeOf(refused)).ShouldEndWith("/problems/" + ProblemTypes.SessionChanged);
        withTheNewMarker.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact(DisplayName = "INV:SEC-07 " + nameof(SignOut_NamingTheSessionOfThePreviousUser_StillEndsTheSessionOfTheBrowser))]
    [Trait("Invariant", "SEC-07")]
    public async Task SignOut_NamingTheSessionOfThePreviousUser_StillEndsTheSessionOfTheBrowser()
    {
        // „Abmelden“ is never refused: the client forgets its session whatever the answer
        // (R-AUTH-08), so a refusal would leave the browser signed in behind a signed-out page.
        var cookies = new CookieContainer();
        using var client = CreateClient(cookies);
        var firstMarker = await SignInAsync(client, FirstUser);
        await SignInAsync(client, SecondUser);

        using var signOut = await SendAsync(client, "POST", Logout, firstMarker);

        signOut.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await SessionEmailAsync(client)).ShouldBeNull();
    }

    [Fact(DisplayName = "INV:SEC-07 " + nameof(Write_NamingAnotherSession_IsRefusedBeforeTheAntiforgeryCheck))]
    [Trait("Invariant", "SEC-07")]
    public async Task Write_NamingAnotherSession_IsRefusedBeforeTheAntiforgeryCheck()
    {
        var cookies = new CookieContainer();
        using (var client = CreateClient(cookies))
        {
            await SignInAsync(client, FirstUser);
        }

        // No antiforgery token: without the marker this request is a 400 `antiforgery` (SEC-02).
        using var noToken = Host.CreateDefaultClient(IntegrationTest.BaseAddress, new CookieContainerHandler(cookies));
        using var refused = await SendAsync(noToken, "POST", Extend, "AAAAAAAAAAAAAAAAAAAAAA");

        refused.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await ProblemTypeOf(refused)).ShouldEndWith("/problems/" + ProblemTypes.SessionChanged);
    }

    [Fact(DisplayName = "INV:SEC-07 " + nameof(Request_WithoutMarkerWithItsOwnMarkerOrReading_IsNotRefused))]
    [Trait("Invariant", "SEC-07")]
    public async Task Request_WithoutMarkerWithItsOwnMarkerOrReading_IsNotRefused()
    {
        var cookies = new CookieContainer();
        using var client = CreateClient(cookies);
        var firstMarker = await SignInAsync(client, FirstUser);
        var secondMarker = await SignInAsync(client, SecondUser);

        // A tab's first request, and a client that is not the SPA, send no marker.
        using var withoutMarker = await client.PostAsync(Extend, null, Cancellation);
        using var ownMarker = await SendAsync(client, "POST", Extend, secondMarker);
        // A read changes nothing; its answer tells the tab that the session is another one (S8-05).
        using var read = await SendAsync(client, "GET", Account, firstMarker);
        // An empty header is no marker.
        using var emptyMarker = await SendAsync(client, "POST", Extend, string.Empty);

        withoutMarker.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        ownMarker.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        read.StatusCode.ShouldBe(HttpStatusCode.OK);
        Marker(read).ShouldBe(secondMarker);
        emptyMarker.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact(DisplayName = "INV:SEC-07 " + nameof(Write_WithAMarkerButWithoutASession_IsAnsweredByItsEndpoint))]
    [Trait("Invariant", "SEC-07")]
    public async Task Write_WithAMarkerButWithoutASession_IsAnsweredByItsEndpoint()
    {
        var cookies = new CookieContainer();
        using var client = CreateClient(cookies);
        var marker = await SignInAsync(client, FirstUser);
        using (var logout = await client.PostAsync(Logout, null, Cancellation))
        {
            logout.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        // Signed out here, the tab still sends the marker of its ended session: 401 opens the login
        // overlay (SEC-03), and the sign-in itself must pass.
        using var protectedWrite = await SendAsync(client, "POST", Extend, marker);
        using var signIn = new HttpRequestMessage(HttpMethod.Post, Login)
        {
            Content = JsonContent.Create(new { email = FirstUser, password = Password }),
        };
        signIn.Headers.Add(MarkerHeader, marker);
        using var signedIn = await client.SendAsync(signIn, Cancellation);

        protectedWrite.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        signedIn.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    private HttpClient CreateClient(CookieContainer cookies) =>
        Host.CreateDefaultClient(IntegrationTest.BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));

    /// <summary>Signs <paramref name="email"/> in and returns the marker of the new session.</summary>
    private static async Task<string> SignInAsync(HttpClient client, string email)
    {
        using var response = await client.PostAsJsonAsync(Login, new { email, password = Password }, Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        return Marker(response).ShouldNotBeNull();
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string path, string marker)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        request.Headers.TryAddWithoutValidation(MarkerHeader, marker);
        return await client.SendAsync(request, Cancellation);
    }

    /// <summary>The address of the probe's user, or null for an anonymous answer.</summary>
    private static async Task<string?> SessionEmailAsync(HttpClient client)
    {
        using var response = await client.GetAsync(Probe, Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
        var user = body.RootElement.GetProperty("user");
        return user.ValueKind == JsonValueKind.Null ? null : user.GetProperty("email").GetString();
    }

    private static string? Marker(HttpResponseMessage response) =>
        response.Headers.TryGetValues(MarkerHeader, out var values) ? values.Single() : null;

    private static async Task<string> ProblemTypeOf(HttpResponseMessage response)
    {
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
        return body.RootElement.GetProperty("type").GetString()!;
    }
}
