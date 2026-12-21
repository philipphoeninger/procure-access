// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using API.ProcureAccess.Extensions;
using DAL.ProcureAccess.EFStructures;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using MODELS.ProcureAccess.Entities;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Operations;

/// <summary>
/// The E2E users (S5-14, TESTING §6.3) are seeded at startup only in <c>Development</c> and
/// <c>E2E</c> and only when their password is set (owner decision S5-14 1 (a)), never in Staging or
/// Production. Each test starts the API on a database of its own.
/// </summary>
public sealed class TestUserSeedGuardTests(ApiFixture api) : IAsyncDisposable
{
    // Test data like the one in docker-compose.e2e.yml, not a secret; meets the password rule.
    private const string Password = "e2e-Seed-Passwort-lang";

    private const string AdminRequestsPath = "/api/v1/admin/product-identity-requests";

    private readonly string _connectionString = api.ConnectionStringForNewDatabase();

    [Theory]
    [InlineData("Testing")]
    [InlineData("Staging")]
    [InlineData("Production")]
    public async Task Startup_TestUsersConfiguredOutsideDevelopmentAndE2E_SeedsNothing(string environment)
    {
        await StartApiAsync(environment, Password);

        (await UsersAsync()).ShouldBeEmpty();
        (await OrganizationsAsync()).ShouldBeEmpty();
    }

    /// <summary>
    /// Control for the theory above: the same settings do seed in Development and E2E, so the
    /// theory cannot pass merely because the settings never reached the API. The users of a
    /// platform role are E2E's alone (the tests below).
    /// </summary>
    [Theory]
    [InlineData("Development")]
    [InlineData(TestCatalogSeedExtensions.E2EEnvironmentName)]
    public async Task Startup_TestUsersConfiguredInDevelopmentOrE2E_CreatesThemWithThatPassword(string environment)
    {
        await StartApiAsync(environment, Password);

        var users = await UsersAsync();
        users.Where(u => !IsPlatformRoleUser(u)).Select(u => (u.Email!, u.EmailConfirmed)).OrderBy(u => u.Item1)
            .ShouldBe(TestUserSeedExtensions.Users.OrderBy(u => u.Email));
        foreach (var user in users)
        {
            user.UserName.ShouldBe(user.Email);
            new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash!, Password)
                .ShouldNotBe(PasswordVerificationResult.Failed);
        }
    }

    /// <summary>
    /// S9-08, owner decision O-S9-5: in Development (the restore rehearsal sets the password too) the
    /// seeder creates no user of a platform role and grants no role; only the E2E stack has them.
    /// Staging and Production seed no user at all (the first theory).
    /// </summary>
    [Fact(DisplayName = "INV:TEN-06 " + nameof(Startup_TestUsersConfiguredInDevelopment_CreatesNoPlatformRoleUserAndGrantsNoRole))]
    [Trait("Invariant", "TEN-06")]
    public async Task Startup_TestUsersConfiguredInDevelopment_CreatesNoPlatformRoleUserAndGrantsNoRole()
    {
        await StartApiAsync("Development", Password);

        var users = await UsersAsync();
        users.ShouldNotBeEmpty();
        users.Where(IsPlatformRoleUser).ShouldBeEmpty();
        (await RoleGrantsAsync()).ShouldBeEmpty();
    }

    /// <summary>
    /// S9-08, owner decision O-S9-5: in E2E the PlatformAdmin and the Moderator exist, confirmed, with
    /// the test password and exactly their role; no other seeded user holds one.
    /// </summary>
    [Fact(DisplayName = "INV:TEN-06 " + nameof(Startup_TestUsersConfiguredInE2E_CreatesThePlatformAdminAndTheModeratorWithTheirRoleOnly))]
    [Trait("Invariant", "TEN-06")]
    public async Task Startup_TestUsersConfiguredInE2E_CreatesThePlatformAdminAndTheModeratorWithTheirRoleOnly()
    {
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName, Password);

        var roleUsers = (await UsersAsync()).Where(IsPlatformRoleUser).ToList();
        roleUsers.Select(u => u.Email!).Order()
            .ShouldBe(TestUserSeedExtensions.PlatformRoleUsers.Select(u => u.Email).Order());
        roleUsers.ShouldAllBe(u => u.EmailConfirmed && !u.IsDeleted);
        (await RoleGrantsAsync()).OrderBy(g => g.Email)
            .ShouldBe(TestUserSeedExtensions.PlatformRoleUsers.OrderBy(u => u.Email));
    }

    /// <summary>
    /// A role revoked by hand on a running E2E stack (the <c>roles</c> command) is granted again at the
    /// next start; the account stays the same.
    /// </summary>
    [Fact]
    public async Task Startup_SeededRoleRevokedInE2E_NextStartGrantsItAgain()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName, Password);
        string adminId;
        await using (var db = CreateIdentityAccessContext())
        {
            adminId = await db.Users.IgnoreQueryFilters()
                .Where(u => u.Email == TestUserSeedExtensions.PlatformAdminEmail)
                .Select(u => u.Id).SingleAsync(cancellationToken);
            await db.UserRoles.Where(r => r.UserId == adminId).ExecuteDeleteAsync(cancellationToken);
        }

        (await RoleGrantsAsync()).ShouldNotContain(g => g.Email == TestUserSeedExtensions.PlatformAdminEmail);

        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName, Password);

        (await RoleGrantsAsync()).OrderBy(g => g.Email)
            .ShouldBe(TestUserSeedExtensions.PlatformRoleUsers.OrderBy(u => u.Email));
        (await UsersAsync()).Single(u => u.Email == TestUserSeedExtensions.PlatformAdminEmail).Id.ShouldBe(adminId);
    }

    /// <summary>
    /// The seeded PlatformAdmin signs in with the test password and reads S81's list; the seeded
    /// Moderator gets 403: the role decides, not the seeding (TEN-06; SPEC SD29).
    /// </summary>
    [Fact(DisplayName = "INV:TEN-06 " + nameof(Startup_PlatformRoleUsersSeededInE2E_OnlyThePlatformAdminReadsTheProductRequests))]
    [Trait("Invariant", "TEN-06")]
    public async Task Startup_PlatformRoleUsersSeededInE2E_OnlyThePlatformAdminReadsTheProductRequests()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var host = NewHost(TestCatalogSeedExtensions.E2EEnvironmentName, Password, realAuthentication: true);

        (await ProductRequestListStatusAsync(host, TestUserSeedExtensions.PlatformAdminEmail, cancellationToken))
            .ShouldBe(HttpStatusCode.OK);
        (await ProductRequestListStatusAsync(host, TestUserSeedExtensions.ModeratorEmail, cancellationToken))
            .ShouldBe(HttpStatusCode.Forbidden);
    }

    /// <summary>
    /// The part of the S81 journey a browser cannot see (owner decision S9-08 2, 2026-12-21): no
    /// screen shows the administration log, so the E2E journey leaves it here. A product request of a
    /// seeded user that the seeded PlatformAdmin accepts is in the log under that admin's account.
    /// </summary>
    [Fact]
    public async Task Startup_PlatformRoleUsersSeededInE2E_TheSeededAdminsDecisionIsLoggedUnderItsAccount()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var host = NewHost(TestCatalogSeedExtensions.E2EEnvironmentName, Password, realAuthentication: true);
        Guid requestId;
        using (var requester = await SignedInClientAsync(host, TestUserSeedExtensions.ConfirmedEmail, cancellationToken))
        using (var sent = await requester.PostAsJsonAsync(
                   "/api/v1/directory/product-identity-requests",
                   new { name = "Seed-Protokoll Beispiel", vendor = "Beispiel GmbH" },
                   cancellationToken))
        {
            sent.StatusCode.ShouldBe(HttpStatusCode.Created);
            requestId = (await sent.Content.ReadFromJsonAsync<JsonElement>(cancellationToken)).GetProperty("id").GetGuid();
        }

        using (var admin = await SignedInClientAsync(host, TestUserSeedExtensions.PlatformAdminEmail, cancellationToken))
        using (var accepted = await admin.PostAsync($"{AdminRequestsPath}/{requestId}/accept", content: null, cancellationToken))
        {
            accepted.StatusCode.ShouldBe(HttpStatusCode.OK);
        }

        var adminId = (await UsersAsync()).Single(u => u.Email == TestUserSeedExtensions.PlatformAdminEmail).Id;
        await using var directory = new DirectoryDbContext(
            new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(_connectionString).Options);
        (await directory.AdministrationLog.AsNoTracking().SingleAsync(cancellationToken)).ShouldSatisfyAllConditions(
            l => l.Action.ShouldBe(AdministrationAction.ProductRequestAccepted),
            l => l.PerformedByUserId.ShouldBe(adminId),
            l => l.ProductIdentityRequestId.ShouldBe(requestId));
    }

    /// <summary>The E2E organisation with its Owner, Editor and Reader (S5-16b, owner decision S5-16 7a).</summary>
    [Fact]
    public async Task Startup_TestUsersConfigured_CreatesTheE2EOrganizationWithItsThreeMembers()
    {
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName, Password);

        var users = (await UsersAsync()).ToDictionary(u => u.Email!, u => u.Id);
        var organization = (await OrganizationsAsync()).ShouldHaveSingleItem();
        organization.Id.ShouldBe(TestUserSeedExtensions.OrganizationId);
        organization.Name.ShouldBe(TestUserSeedExtensions.OrganizationName);
        organization.CreatedByUserId.ShouldBe(users[TestUserSeedExtensions.OrganizationOwnerEmail]);
        await using var identity = CreateIdentityAccessContext();
        var memberships = await identity.OrganizationMemberships.IgnoreQueryFilters().AsNoTracking()
            .Select(m => new { m.UserId, m.Role })
            .ToListAsync(TestContext.Current.CancellationToken);
        memberships.Select(m => (m.UserId, m.Role)).OrderBy(m => m.Role)
            .ShouldBe(TestUserSeedExtensions.OrganizationMembers.Select(m => (users[m.Email], m.Role)).OrderBy(m => m.Item2));
    }

    [Fact]
    public async Task Startup_NoTestUserPassword_SeedsNothing()
    {
        await StartApiAsync("Development", password: null);

        (await UsersAsync()).ShouldBeEmpty();
    }

    /// <summary>A second start leaves the users as they are (idempotent, TESTING §6.3).</summary>
    [Fact]
    public async Task Startup_TestUsersExistAlready_LeavesThemUnchanged()
    {
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName, Password);
        var first = await UsersAsync();

        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName, Password);

        var second = await UsersAsync();
        second.Select(u => (u.Id, u.PasswordHash, u.SecurityStamp)).OrderBy(u => u.Id)
            .ShouldBe(first.Select(u => (u.Id, u.PasswordHash, u.SecurityStamp)).OrderBy(u => u.Id));
        (await OrganizationsAsync()).ShouldHaveSingleItem();
    }

    /// <summary>
    /// A rebuild deletes the users and the seeder creates them again with new ids: the E2E
    /// organisation is created again for them, so its memberships never name a deleted user.
    /// </summary>
    [Fact]
    public async Task Startup_RebuildDatabaseTwice_TheE2EOrganizationNamesTheCurrentUsers()
    {
        await StartApiAsync("Development", Password, rebuildDatabase: true);
        await StartApiAsync("Development", Password, rebuildDatabase: true);

        var users = (await UsersAsync()).ToDictionary(u => u.Email!, u => u.Id);
        (await OrganizationsAsync()).ShouldHaveSingleItem().CreatedByUserId
            .ShouldBe(users[TestUserSeedExtensions.OrganizationOwnerEmail]);
        await using var identity = CreateIdentityAccessContext();
        var memberIds = await identity.OrganizationMemberships.IgnoreQueryFilters().AsNoTracking()
            .Select(m => m.UserId).ToListAsync(TestContext.Current.CancellationToken);
        memberIds.Order().ShouldBe(TestUserSeedExtensions.OrganizationMembers.Select(m => users[m.Email]).Order());
    }

    /// <summary>
    /// <c>RebuildDatabase</c> in Development (where the E2E stack ran until S8-04) deletes every
    /// user: the seeder runs after it, so the users are there when the API serves requests.
    /// </summary>
    [Fact]
    public async Task Startup_RebuildDatabaseInDevelopment_SeedsTestUsersAfterTheRebuild()
    {
        await StartApiAsync("Development", Password, rebuildDatabase: true);

        (await UsersAsync()).Select(u => u.Email).Order()
            .ShouldBe(TestUserSeedExtensions.Users.Select(u => u.Email).Order());
    }

    /// <summary>
    /// S5-14 P5, S8-04 (#506): the E2E stack runs in <c>E2E</c> without a rebuild, so an account a
    /// test deleted stays in its database until the stack stops. The deletion moved it to an address
    /// under <c>deleted.invalid</c>, so a later start of the API creates the seeded user again under
    /// its address, and the E2E organisation is replaced, so its memberships name the new account.
    /// </summary>
    [Fact]
    public async Task Startup_SeededMemberDeletedTheAccountInE2E_NextStartCreatesItAgainAndTheOrganizationNamesIt()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using (var first = NewHost(TestCatalogSeedExtensions.E2EEnvironmentName, Password, realAuthentication: true))
        {
            var cookies = new CookieContainer();
            using var client = first.CreateDefaultClient(
                IntegrationTest.BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
            using (var signIn = await client.PostAsJsonAsync(
                       "/api/v1/auth/login",
                       new { email = TestUserSeedExtensions.OrganizationEditorEmail, password = Password },
                       cancellationToken))
            {
                signIn.StatusCode.ShouldBe(HttpStatusCode.NoContent);
            }

            using var deleted = await client.DeleteAsync("/api/v1/account", cancellationToken);
            deleted.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName, Password);

        var users = await UsersAsync();
        var active = users.Where(u => !u.IsDeleted).ToDictionary(u => u.Email!, u => u.Id);
        active.Keys.Order().ShouldBe(TestUserSeedExtensions.Users.Select(u => u.Email)
            .Concat(TestUserSeedExtensions.PlatformRoleUsers.Select(u => u.Email)).Order());
        users.Where(u => u.IsDeleted).ShouldHaveSingleItem().Email.ShouldNotBeNull().ShouldEndWith("@deleted.invalid");
        (await OrganizationsAsync()).ShouldHaveSingleItem().CreatedByUserId
            .ShouldBe(active[TestUserSeedExtensions.OrganizationOwnerEmail]);
        await using var identity = CreateIdentityAccessContext();
        var memberships = await identity.OrganizationMemberships.IgnoreQueryFilters().AsNoTracking()
            .Select(m => new { m.UserId, m.Role })
            .ToListAsync(cancellationToken);
        memberships.Select(m => (m.UserId, m.Role)).OrderBy(m => m.Role)
            .ShouldBe(TestUserSeedExtensions.OrganizationMembers.Select(m => (active[m.Email], m.Role)).OrderBy(m => m.Item2));
    }

    /// <summary>Starts the API (Program.cs runs up to <c>app.Run()</c>) and stops it again.</summary>
    private async Task StartApiAsync(string environment, string? password, bool rebuildDatabase = false)
    {
        await using var factory = NewHost(environment, password, rebuildDatabase);
        _ = factory.Services; // builds the host, which runs the startup code
    }

    private ProcureAccessApiFactory NewHost(
        string environment, string? password, bool rebuildDatabase = false, bool realAuthentication = false) =>
        new(
            _connectionString,
            api.Clock,
            environment,
            new Dictionary<string, string?>
            {
                [TestUserSeedExtensions.PasswordKey] = password,
                ["RebuildDatabase"] = rebuildDatabase ? "true" : "false",
            },
            realAuthentication: realAuthentication);

    /// <summary>Signs in <paramref name="email"/> with the test password and asks for S81's list.</summary>
    private static async Task<HttpStatusCode> ProductRequestListStatusAsync(
        ProcureAccessApiFactory host, string email, CancellationToken cancellationToken)
    {
        using var client = await SignedInClientAsync(host, email, cancellationToken);
        using var list = await client.GetAsync(AdminRequestsPath, cancellationToken);
        return list.StatusCode;
    }

    /// <summary>A client of <paramref name="host"/> with the session of <paramref name="email"/> (test password).</summary>
    private static async Task<HttpClient> SignedInClientAsync(
        ProcureAccessApiFactory host, string email, CancellationToken cancellationToken)
    {
        var cookies = new CookieContainer();
        var client = host.CreateDefaultClient(
            IntegrationTest.BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
        using var signIn = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password = Password }, cancellationToken);
        signIn.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        return client;
    }

    private static bool IsPlatformRoleUser(User user) =>
        TestUserSeedExtensions.PlatformRoleUsers.Any(r => r.Email == user.Email);

    /// <summary>Every role grant of the database, as address and role name.</summary>
    private async Task<List<(string Email, string Role)>> RoleGrantsAsync()
    {
        await using var db = CreateIdentityAccessContext();
        var grants = await (
                from grant in db.UserRoles
                join user in db.Users.IgnoreQueryFilters() on grant.UserId equals user.Id
                join role in db.Roles on grant.RoleId equals role.Id
                select new { user.Email, role.Name })
            .ToListAsync(TestContext.Current.CancellationToken);
        return grants.Select(g => (g.Email!, g.Name!)).ToList();
    }

    private async Task<List<User>> UsersAsync()
    {
        await using var db = CreateIdentityAccessContext();
        return await db.Users.IgnoreQueryFilters().AsNoTracking().ToListAsync(TestContext.Current.CancellationToken);
    }

    private async Task<List<Organization>> OrganizationsAsync()
    {
        await using var db = CreateIdentityAccessContext();
        return await db.Organizations.IgnoreQueryFilters().AsNoTracking().ToListAsync(TestContext.Current.CancellationToken);
    }

    private IdentityAccessDbContext CreateIdentityAccessContext() =>
        new(new DbContextOptionsBuilder<IdentityAccessDbContext>().UseNpgsql(_connectionString).Options, FixedOrganizationContext.None);

    private ApplicationDBContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<ApplicationDBContext>()
            .UseNpgsql(_connectionString)
            .Options);

    public async ValueTask DisposeAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
    }
}
