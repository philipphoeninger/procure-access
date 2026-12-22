// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Api;

/// <summary>
/// The rate limits of SPEC §7.3 on the anonymous endpoints (API-05; S4-21a, owner decisions
/// O-S4-56 (b), O-S4-69 (a)): limit + 1 → 429 as Problem Details of type <c>rate-limit</c> with
/// <c>retryAfterMinutes</c>, counted per client IP as the trusted proxies forward it; since S5-12a
/// also the registration (per client IP) and the confirmation resend (per signed-in user); since S6-26
/// the sign-in per client IP and the organisation creation per user (the sign-in per address is in
/// <c>SignInRateLimitTests</c>); since S8-13 the two windows of the experience report per user. Runs on an API
/// host of its own with a limit of <see cref="PermitLimit"/>, on the shared database.
/// </summary>
public sealed class RateLimitTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const int PermitLimit = 2;
    private const string WindowSetting = "00:10:00";
    private const string ExportPath = "/api/v1/exports";
    private const string CriteriaListShownPath = "/api/v1/configurator/criteria-list-shown";
    private const string RegisterPath = "/api/v1/auth/register";
    private const string ResendPath = "/api/v1/auth/confirm-email/resend";
    private const string PasswordResetPath = "/api/v1/auth/password-reset";
    private const string LoginPath = "/api/v1/auth/login";
    private const string OrganizationsPath = "/api/v1/organizations";
    private const string ContributorProfilesPath = "/api/v1/contributor-profiles";

    /// <summary>Address of the client's nginx in the Docker network: a trusted proxy.</summary>
    private const string Nginx = "172.18.0.3";

    /// <summary>Address of Traefik in the Docker network: a trusted proxy.</summary>
    private const string Traefik = "172.18.0.2";

    private ProcureAccessApiFactory? _host;

    private ProcureAccessApiFactory Host => _host ?? throw new InvalidOperationException("The host is not started.");

    public ValueTask InitializeAsync()
    {
        _host = new ProcureAccessApiFactory(
            Api.ConnectionString,
            Clock,
            settings: new Dictionary<string, string?>
            {
                ["RateLimits:AnonymousExport:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:AnonymousExport:Window"] = WindowSetting,
                ["RateLimits:CriteriaListShown:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:CriteriaListShown:Window"] = WindowSetting,
                ["RateLimits:Registration:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:Registration:Window"] = WindowSetting,
                ["RateLimits:ConfirmationResend:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:ConfirmationResend:Window"] = WindowSetting,
                ["RateLimits:PasswordReset:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:PasswordReset:Window"] = WindowSetting,
                ["RateLimits:Invitation:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:Invitation:Window"] = WindowSetting,
                ["RateLimits:SavedExport:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:SavedExport:Window"] = WindowSetting,
                ["RateLimits:SignIn:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:SignIn:Window"] = WindowSetting,
                ["RateLimits:OrganizationCreation:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:OrganizationCreation:Window"] = WindowSetting,
                ["RateLimits:WorkspacePublication:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:WorkspacePublication:Window"] = WindowSetting,
                ["RateLimits:VendorPublication:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:VendorPublication:Window"] = WindowSetting,
                ["RateLimits:IdentityMatches:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:IdentityMatches:Window"] = WindowSetting,
                ["RateLimits:ExperienceReport:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:ExperienceReport:Window"] = WindowSetting,
                ["RateLimits:ProductIdentityRequest:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:ProductIdentityRequest:Window"] = WindowSetting,
                ["RateLimits:ContributorProfileCreation:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:ContributorProfileCreation:Window"] = WindowSetting,
                ["RateLimits:ContentReport:PermitLimit"] = $"{PermitLimit}",
                ["RateLimits:ContentReport:Window"] = WindowSetting,
                // The second window of the report: smaller than the first, so it is the one that refuses.
                ["RateLimits:ExperienceReportDaily:PermitLimit"] = "1",
                ["RateLimits:ExperienceReportDaily:Window"] = "1.00:00:00",
            },
            configureServices: TestRemoteAddress.AddTo);
        return ValueTask.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null)
        {
            await _host.DisposeAsync();
        }
    }

    public static TheoryData<string> LimitedPaths => [ExportPath, CriteriaListShownPath, RegisterPath, PasswordResetPath, LoginPath];

    [Theory(DisplayName = "INV:API-05 " + nameof(Post_OneMoreThanTheLimit_Returns429WithRetryAfterMinutes))]
    [Trait("Invariant", "API-05")]
    [MemberData(nameof(LimitedPaths))]
    public async Task Post_OneMoreThanTheLimit_Returns429WithRetryAfterMinutes(string path)
    {
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string clientAddress = "203.0.113.10";

        // Refused requests count too: the export bodies here are empty and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsync(client, path, ForwardedBy(Nginx, Traefik, clientAddress));
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsync(client, path, ForwardedBy(Nginx, Traefik, clientAddress));

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.MediaTypeOfResponse.ShouldBe(ProblemResponse.MediaType);
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        limited.Headers.RetryAfter.ShouldNotBeNull().Delta.ShouldBe(TimeSpan.FromMinutes(10));
    }

    [Theory(DisplayName = "INV:API-05 " + nameof(Post_TwoClientsBehindTheProxies_AreCountedSeparately))]
    [Trait("Invariant", "API-05")]
    [MemberData(nameof(LimitedPaths))]
    public async Task Post_TwoClientsBehindTheProxies_AreCountedSeparately(string path)
    {
        using var client = Host.CreateDefaultClient(BaseAddress);
        await UseUpTheLimitAsync(client, path, ForwardedBy(Nginx, Traefik, "203.0.113.20"));

        using var otherClient = await PostAsync(client, path, ForwardedBy(Nginx, Traefik, "203.0.113.21"));

        otherClient.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(Post_IPv6ClientsOfOneNetwork_ShareOneCounter))]
    [Trait("Invariant", "API-05")]
    public async Task Post_IPv6ClientsOfOneNetwork_ShareOneCounter()
    {
        using var client = Host.CreateDefaultClient(BaseAddress);
        await UseUpTheLimitAsync(client, CriteriaListShownPath, ForwardedBy(Nginx, Traefik, "2001:db8:1:2::10"));

        using var sameNetwork = await PostAsync(client, CriteriaListShownPath, ForwardedBy(Nginx, Traefik, "2001:db8:1:2::99"));
        using var otherNetwork = await PostAsync(client, CriteriaListShownPath, ForwardedBy(Nginx, Traefik, "2001:db8:1:3::10"));

        sameNetwork.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        otherNetwork.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(Post_ForwardedHeaderFromAnUntrustedAddress_DoesNotChooseTheCounter))]
    [Trait("Invariant", "API-05")]
    public async Task Post_ForwardedHeaderFromAnUntrustedAddress_DoesNotChooseTheCounter()
    {
        // A caller on the internet that reaches the API directly sends a new X-Forwarded-For each
        // time: it still has one counter, its own address.
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string caller = "198.51.100.7";
        await UseUpTheLimitAsync(client, CriteriaListShownPath, new Request(caller, "203.0.113.30"));

        using var spoofed = await PostAsync(client, CriteriaListShownPath, new Request(caller, "203.0.113.31"));

        spoofed.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(Post_ProxyAsIPv4MappedAddress_IsTrusted))]
    [Trait("Invariant", "API-05")]
    public async Task Post_ProxyAsIPv4MappedAddress_IsTrusted()
    {
        // Kestrel listening on [::] reports an IPv4 peer as ::ffff:a.b.c.d.
        using var client = Host.CreateDefaultClient(BaseAddress);
        await UseUpTheLimitAsync(client, CriteriaListShownPath, ForwardedBy($"::ffff:{Nginx}", Traefik, "203.0.113.40"));

        using var otherClient = await PostAsync(client, CriteriaListShownPath, ForwardedBy($"::ffff:{Nginx}", Traefik, "203.0.113.41"));

        otherClient.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(Post_MoreProxiesThanTheForwardLimit_CountsTheLastTrustedHop))]
    [Trait("Invariant", "API-05")]
    public async Task Post_MoreProxiesThanTheForwardLimit_CountsTheLastTrustedHop()
    {
        // ForwardLimit 2 (Traefik → nginx → API): an address a client put in front of the chain is
        // never read, so two such clients behind the same Traefik entry share one counter.
        using var client = Host.CreateDefaultClient(BaseAddress);
        await UseUpTheLimitAsync(client, CriteriaListShownPath, new Request(Nginx, $"203.0.113.50, 203.0.113.51, {Traefik}"));

        using var invented = await PostAsync(client, CriteriaListShownPath, new Request(Nginx, $"203.0.113.52, 203.0.113.51, {Traefik}"));

        invented.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(Resend_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task Resend_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.60";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, ResendPath, "member", sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, ResendPath, "member", sharedAddress);
        using var otherUser = await PostAsUserAsync(client, ResendPath, "moderator", sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);

        // Per user, not per address: another user behind the same address still has requests left.
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(Invite_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task Invite_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.80";
        // Any organisation: the limit counts before the route's organisation is checked.
        var path = $"/api/v1/organizations/{Guid.NewGuid()}/invitations";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, path, "owner-a", sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, path, "owner-a", sharedAddress);
        using var otherUser = await PostAsUserAsync(client, path, "owner-b", sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(SavedExport_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task SavedExport_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.90";
        // Any list: the limit counts before the list is looked up (SPEC §7.3 „Saved export“, S5-21a).
        var path = $"/api/v1/configurations/{Guid.NewGuid()}/exports";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, path, "reader-a", sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, path, "reader-a", sharedAddress);
        using var otherUser = await PostAsUserAsync(client, path, "editor-a", sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(CreateOrganization_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task CreateOrganization_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // The endpoint needs a confirmed address, and authorization runs before the limiter: without
        // the accounts every request would answer 403 and never count (SPEC §7.3, S6-26).
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.100";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, OrganizationsPath, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, OrganizationsPath, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await PostAsUserAsync(client, OrganizationsPath, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(CreateContributorProfile_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task CreateContributorProfile_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // The endpoint needs a confirmed address, and authorization runs before the limiter (SPEC §7.3
        // „Contributor profile creation“; S9-06, #526).
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.170";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, ContributorProfilesPath, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, ContributorProfilesPath, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await PostAsUserAsync(client, ContributorProfilesPath, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(PublishCandidate_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task PublishCandidate_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // The endpoint needs a confirmed address, and authorization runs before the limiter (SPEC §7.3
        // „Workspace publication“, S8-10). Any candidate: the limit counts before it is looked up.
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.120";
        var path = $"/api/v1/candidates/{Guid.NewGuid()}/publication";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await PostAsUserAsync(client, path, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(PublishVendorTestResult_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task PublishVendorTestResult_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // SPEC §7.3 „Vendor publication“ (S8-17), per signed-in user: the publication and the
        // republication share one window, so the requests alternate between the two endpoints.
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.160";
        const string path = "/api/v1/directory/vendor-publications";
        var republication = $"{path}/{Guid.NewGuid()}";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = i % 2 == 0
                ? await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress)
                : await SendAsUserAsync(client, HttpMethod.Put, republication, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
        using var limitedRepublication = await SendAsUserAsync(client, HttpMethod.Put, republication, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await PostAsUserAsync(client, path, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        limitedRepublication.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);

        // The preview stores nothing and takes no permit of this window, nor has one of its own
        // (owner decision S8-17 6 (a)): the user who is limited above still gets it answered.
        using var preview = await PostAsUserAsync(client, $"{path}/preview", TestUsers.OwnerA.Name, sharedAddress);
        using var previewOfAnUpdate = await PostAsUserAsync(client, $"{republication}/preview", TestUsers.OwnerA.Name, sharedAddress);
        preview.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
        previewOfAnUpdate.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(IdentityMatches_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task IdentityMatches_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // Per signed-in user (owner decision S8-14a 2); refused requests count too: these names are too short.
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.130";
        const string path = "/api/v1/directory/products/identity-matches?name=ab";

        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await SendAsUserAsync(client, HttpMethod.Get, path, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await SendAsUserAsync(client, HttpMethod.Get, path, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await SendAsUserAsync(client, HttpMethod.Get, path, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(PublishExperienceReport_OneMoreThanTheHourlyLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task PublishExperienceReport_OneMoreThanTheHourlyLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // The first window of SPEC §7.3 „Experience report“ (S8-13), per signed-in user, on the
        // endpoint: it counts every request. Any product: the limit counts before it is looked up.
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.140";
        var path = ContributionsPath(Guid.NewGuid());

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await PostAsUserAsync(client, path, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(RequestProduct_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task RequestProduct_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // SPEC §7.3 „Product-identity request“ (S8-13b), per signed-in user; the endpoint needs a
        // confirmed address, and authorization runs before the limiter.
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.160";
        const string path = "/api/v1/directory/product-identity-requests";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await PostAsUserAsync(client, path, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(ReportEntry_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task ReportEntry_OneMoreThanTheLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // SPEC §7.3 „Content report“ (R-MOD-03; S9-12), per signed-in user; the endpoint needs a
        // confirmed address, and authorization runs before the limiter.
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.OwnerA, confirmed: true), TestAccounts.Of(TestUsers.OwnerB, confirmed: true));
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string sharedAddress = "203.0.113.170";
        var path = $"/api/v1/directory/entries/{Guid.NewGuid()}/reports";

        // Refused requests count too: these carry no antiforgery token and answer 400.
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }

        using var limited = await PostAsUserAsync(client, path, TestUsers.OwnerA.Name, sharedAddress);
        using var otherUser = await PostAsUserAsync(client, path, TestUsers.OwnerB.Name, sharedAddress);

        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(10);
        otherUser.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests);
    }

    [Fact(DisplayName = "INV:API-05 " + nameof(PublishExperienceReport_OneMoreThanTheDailyLimitForOneUser_Returns429AndLeavesOtherUsersFree))]
    [Trait("Invariant", "API-05")]
    public async Task PublishExperienceReport_OneMoreThanTheDailyLimitForOneUser_Returns429AndLeavesOtherUsersFree()
    {
        // The second window (20 per day 🔧, here 1): asked by the endpoint with the user's id once
        // the body is in order, so a body that is refused takes no permit of the day.
        await Api.ResetDatabaseAsync();
        var now = Clock.GetUtcNow();
        var profileOfA = ContributorProfile.Create("Nutzerin A", ContributorKind.Individual, now);
        var profileOfB = ContributorProfile.Create("Nutzer B", ContributorKind.Individual, now);
        await StoreAsync(
            TestAccounts.Of(TestUsers.OwnerA, confirmed: true),
            TestAccounts.Of(TestUsers.OwnerB, confirmed: true),
            profileOfA,
            profileOfB,
            UserContributorLink.Create(TestUsers.OwnerA.Id, profileOfA),
            UserContributorLink.Create(TestUsers.OwnerB.Id, profileOfB));
        // The product does not exist: the report is refused with 404 after the permit of the day is taken.
        var path = ContributionsPath(Guid.NewGuid());
        using var userA = ReportClient(TestUsers.OwnerA, "203.0.113.150");
        using var userB = ReportClient(TestUsers.OwnerB, "203.0.113.150");

        using var first = await userA.PostAsJsonAsync(path, ReportBody(profileOfA.Id), Cancellation);
        using var limited = await userA.PostAsJsonAsync(path, ReportBody(profileOfA.Id), Cancellation);
        using var refusedBody = await userB.PostAsJsonAsync(path, ReportBody(profileOfB.Id, narrative: " "), Cancellation);
        using var otherUser = await userB.PostAsJsonAsync(path, ReportBody(profileOfB.Id), Cancellation);

        first.StatusCode.ShouldBe(HttpStatusCode.NotFound, await first.Content.ReadAsStringAsync(Cancellation));
        var problem = await ProblemResponse.ReadAsync(limited, Cancellation);
        problem.Deviations(HttpStatusCode.TooManyRequests, TypeUri(ProblemTypes.RateLimit), requireErrors: false).ShouldBeEmpty();
        problem.Json!.Value.GetProperty("retryAfterMinutes").GetInt32().ShouldBe(24 * 60);
        limited.Headers.RetryAfter.ShouldNotBeNull().Delta.ShouldBe(TimeSpan.FromDays(1));
        refusedBody.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        otherUser.StatusCode.ShouldBe(HttpStatusCode.NotFound, "the refused body of this user took no permit, and user A's count is not theirs");
    }

    [Fact]
    public async Task CreateOrganization_UnconfirmedUser_Returns403AndDoesNotCount()
    {
        await Api.ResetDatabaseAsync();
        await StoreAsync(TestAccounts.Of(TestUsers.EditorA, confirmed: false));
        using var client = Host.CreateDefaultClient(BaseAddress);

        for (var i = 0; i <= PermitLimit; i++)
        {
            using var refused = await PostAsUserAsync(client, OrganizationsPath, TestUsers.EditorA.Name, "203.0.113.110");
            refused.StatusCode.ShouldBe(HttpStatusCode.Forbidden, $"request {i + 1}");
        }
    }

    [Fact]
    public async Task Resend_Anonymous_Returns401AndDoesNotCount()
    {
        using var client = Host.CreateDefaultClient(BaseAddress);
        const string address = "203.0.113.70";

        for (var i = 0; i <= PermitLimit; i++)
        {
            using var anonymous = await PostAsync(client, ResendPath, new Request(address, null));
            anonymous.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        }
    }

    [Fact]
    public void Configuration_Defaults_AreTheValuesOfSpec73()
    {
        // appsettings.json carries the 🔧 defaults; the factory raises the limits for the shared host.
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        foreach (var policy in new[] { "AnonymousExport", "CriteriaListShown", "SignIn" })
        {
            configuration[$"RateLimits:{policy}:PermitLimit"].ShouldBe("30", policy);
            configuration[$"RateLimits:{policy}:Window"].ShouldBe("00:10:00", policy);
        }

        foreach (var policy in new[] { "Registration", "ConfirmationResend", "PasswordReset", "Invitation" })
        {
            configuration[$"RateLimits:{policy}:PermitLimit"].ShouldBe("5", policy);
            configuration[$"RateLimits:{policy}:Window"].ShouldBe("01:00:00", policy);
        }

        configuration["RateLimits:SavedExport:PermitLimit"].ShouldBe("60");
        configuration["RateLimits:SavedExport:Window"].ShouldBe("00:10:00");

        configuration["RateLimits:PasswordResetAddress:PermitLimit"].ShouldBe("3");
        configuration["RateLimits:PasswordResetAddress:Window"].ShouldBe("01:00:00");

        // S6-26, owner decision O-S6-2.
        configuration["RateLimits:SignInAddress:PermitLimit"].ShouldBe("10");
        configuration["RateLimits:SignInAddress:Window"].ShouldBe("01:00:00");
        configuration["RateLimits:OrganizationCreation:PermitLimit"].ShouldBe("5");
        configuration["RateLimits:OrganizationCreation:Window"].ShouldBe("1.00:00:00");
        configuration["RateLimits:WorkspacePublication:PermitLimit"].ShouldBe("20");
        configuration["RateLimits:WorkspacePublication:Window"].ShouldBe("01:00:00");
        // S8-17: SPEC §7.3 „Vendor publication“.
        configuration["RateLimits:VendorPublication:PermitLimit"].ShouldBe("20");
        configuration["RateLimits:VendorPublication:Window"].ShouldBe("01:00:00");
        // S8-14a, owner decision 2.
        configuration["RateLimits:IdentityMatches:PermitLimit"].ShouldBe("30");
        configuration["RateLimits:IdentityMatches:Window"].ShouldBe("00:01:00");
        // S8-13: the two windows of „Experience report“.
        configuration["RateLimits:ExperienceReport:PermitLimit"].ShouldBe("5");
        configuration["RateLimits:ExperienceReport:Window"].ShouldBe("01:00:00");
        configuration["RateLimits:ExperienceReportDaily:PermitLimit"].ShouldBe("20");
        configuration["RateLimits:ExperienceReportDaily:Window"].ShouldBe("1.00:00:00");
        // S8-13b.
        configuration["RateLimits:ProductIdentityRequest:PermitLimit"].ShouldBe("5");
        configuration["RateLimits:ProductIdentityRequest:Window"].ShouldBe("1.00:00:00");
        // S9-06, owner decision O-S9-4 (#526).
        configuration["RateLimits:ContributorProfileCreation:PermitLimit"].ShouldBe("5");
        configuration["RateLimits:ContributorProfileCreation:Window"].ShouldBe("1.00:00:00");
        // S9-12 (SPEC §7.3 „Content report“).
        configuration["RateLimits:ContentReport:PermitLimit"].ShouldBe("10");
        configuration["RateLimits:ContentReport:Window"].ShouldBe("1.00:00:00");

        configuration["ForwardedHeaders:ForwardLimit"].ShouldBe("2");
        configuration["Health:ReadyConcurrentChecks"].ShouldBe("2");
        configuration["Health:ReadyTimeout"].ShouldBe("00:00:05");
    }

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    /// <summary>A request from <paramref name="remote"/> with an <c>X-Forwarded-For</c> of <paramref name="forwardedFor"/>.</summary>
    private static string ContributionsPath(Guid productId) => $"/api/v1/directory/products/{productId}/contributions";

    /// <summary>A client of <paramref name="user"/> that sends the antiforgery token, so its requests reach the endpoint.</summary>
    private HttpClient ReportClient(TestUser user, string remote)
    {
        var cookies = new CookieContainer();
        var client = Host.CreateDefaultClient(BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, user.Name);
        client.DefaultRequestHeaders.Add(TestRemoteAddress.Header, remote);
        return client;
    }

    private static object ReportBody(Guid profileId, string narrative = "Ein Bericht.") => new
    {
        contributorProfileId = profileId,
        clientRequestId = Guid.NewGuid(),
        narrative,
        consent = new { given = true, textVersion = "2026-1" },
    };

    private sealed record Request(string Remote, string? ForwardedFor);

    /// <summary>
    /// The chain client → Traefik → nginx → API: nginx connects, and the header holds the client
    /// (added by Traefik) and Traefik (added by nginx).
    /// </summary>
    private static Request ForwardedBy(string nginx, string traefik, string clientAddress) =>
        new(nginx, $"{clientAddress}, {traefik}");

    private static async Task UseUpTheLimitAsync(HttpClient client, string path, Request request)
    {
        for (var i = 0; i < PermitLimit; i++)
        {
            using var allowed = await PostAsync(client, path, request);
            allowed.StatusCode.ShouldNotBe(HttpStatusCode.TooManyRequests, $"request {i + 1}");
        }
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string path, Request request)
    {
        var message = new HttpRequestMessage(HttpMethod.Post, path);
        message.Headers.Add(TestRemoteAddress.Header, request.Remote);
        if (request.ForwardedFor is { } forwardedFor)
        {
            message.Headers.Add("X-Forwarded-For", forwardedFor);
        }

        return SendAndDisposeRequestAsync(client, message);
    }

    private static Task<HttpResponseMessage> PostAsUserAsync(HttpClient client, string path, string testUser, string remote) =>
        SendAsUserAsync(client, HttpMethod.Post, path, testUser, remote);

    private static Task<HttpResponseMessage> SendAsUserAsync(HttpClient client, HttpMethod method, string path, string testUser, string remote)
    {
        var message = new HttpRequestMessage(method, path);
        message.Headers.Add(TestRemoteAddress.Header, remote);
        message.Headers.Add(TestAuthHandler.UserHeader, testUser);
        return SendAndDisposeRequestAsync(client, message);
    }

    private static async Task<HttpResponseMessage> SendAndDisposeRequestAsync(HttpClient client, HttpRequestMessage message)
    {
        using (message)
        {
            return await client.SendAsync(message, Cancellation);
        }
    }

    private string TypeUri(string name) =>
        $"{Host.Services.GetRequiredService<IConfiguration>()["ProblemTypes:BaseUri"]}/problems/{name}";
}
