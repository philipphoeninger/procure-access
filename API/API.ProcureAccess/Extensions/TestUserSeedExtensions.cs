// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Organizations;

namespace API.ProcureAccess.Extensions;

/// <summary>
/// User part of the E2E seeder (TESTING §6.3; S5-14): creates the E2E users with known test
/// credentials, so E2E tests sign in for real instead of faking the session. It runs only in
/// <c>Development</c> and <c>E2E</c>, whatever the configuration says, and only when
/// <see cref="PasswordKey"/> is set, which only <c>docker-compose.e2e.yml</c> does (owner decision
/// S5-14 1 (a)): the dev stack, <c>dotnet run</c>, Staging and Production seed nothing. The addresses
/// are reserved (<c>example.invalid</c>), the password is test data in the repository, never a secret
/// (owner decision S5-14 3 (a)). A user that exists already is left as it is, so a second start
/// changes nothing. A deleted one moved to an address under <c>deleted.invalid</c> (S5-28a), so a
/// later start creates it again, and the organisation gets its new account (S8-04, #506: the E2E
/// stack runs in <c>E2E</c> without <c>RebuildDatabase</c>; its database lives as long as the stack).
/// Since S5-16b (owner decision S5-16 7a) it also creates three organisation users and the
/// organisation <see cref="OrganizationName"/> with them as Owner, Editor and Reader; E2E tests only
/// read it, a test that changes an organisation builds its own. Since S6-10 the IdentityAccess
/// module creates the users and the organisation (<c>IdentityAccessModule.SeedTestUsersAsync</c>);
/// this class decides whether it runs and names the test data. Since S9-08 (owner decision O-S9-5)
/// it also creates <see cref="PlatformAdminEmail"/> with the role <c>PlatformAdmin</c> and
/// <see cref="ModeratorEmail"/> with the role <c>Moderator</c>, but only in <c>E2E</c>: in
/// <c>Development</c> (the restore rehearsal sets the password too) no seeded user holds a role.
/// </summary>
public static class TestUserSeedExtensions
{
    /// <summary>Password of every E2E user; the switch of the seeder (compose <c>TestUsers__Password</c>).</summary>
    public const string PasswordKey = "TestUsers:Password";

    /// <summary>E2E user with a confirmed address (sign-in, sign-out, gated actions).</summary>
    public const string ConfirmedEmail = "e2e-confirmed@example.invalid";

    /// <summary>E2E user whose address is not confirmed (the confirmation gate, SEC-10).</summary>
    public const string UnconfirmedEmail = "e2e-unconfirmed@example.invalid";

    /// <summary>Owner of <see cref="OrganizationName"/> (S5-16b, owner decision S5-16 7a).</summary>
    public const string OrganizationOwnerEmail = "e2e-org-owner@example.invalid";

    /// <summary>Editor of <see cref="OrganizationName"/>.</summary>
    public const string OrganizationEditorEmail = "e2e-org-editor@example.invalid";

    /// <summary>Reader of <see cref="OrganizationName"/>.</summary>
    public const string OrganizationReaderEmail = "e2e-org-reader@example.invalid";

    /// <summary>The E2E organisation; E2E tests only read it (owner decision S5-16 7a).</summary>
    public const string OrganizationName = "E2E-Organisation";

    /// <summary>
    /// The known id of <see cref="OrganizationName"/>, so E2E tests open its members page before an
    /// endpoint lists a user's organisations (S5-18); the same value is in <c>e2e/support/users.ts</c>.
    /// </summary>
    public static readonly Guid OrganizationId = new("0e2e0000-0000-4000-8000-000000000001");

    /// <summary>The E2E users and whether their address is confirmed (owner decision S5-14 2 (a); S5-16 7a).</summary>
    public static IReadOnlyList<(string Email, bool EmailConfirmed)> Users { get; } =
    [
        (ConfirmedEmail, true),
        (UnconfirmedEmail, false),
        (OrganizationOwnerEmail, true),
        (OrganizationEditorEmail, true),
        (OrganizationReaderEmail, true),
    ];

    /// <summary>
    /// E2E user with the platform role <c>PlatformAdmin</c> (S81; S9-08, owner decision O-S9-5), seeded
    /// in <c>E2E</c> only. Shared by the tests: never change it or its role.
    /// </summary>
    public const string PlatformAdminEmail = "e2e-platform-admin@example.invalid";

    /// <summary>
    /// E2E user with the platform role <c>Moderator</c> (M7; S9-08, owner decision O-S9-5), seeded in
    /// <c>E2E</c> only. A user of its own, because a PlatformAdmin does not moderate (SPEC SD29).
    /// </summary>
    public const string ModeratorEmail = "e2e-moderator@example.invalid";

    /// <summary>The E2E users of a platform role, each with its role; their addresses are confirmed.</summary>
    public static IReadOnlyList<(string Email, string Role)> PlatformRoleUsers { get; } =
    [
        (PlatformAdminEmail, PlatformRoles.PlatformAdmin),
        (ModeratorEmail, PlatformRoles.Moderator),
    ];

    /// <summary>The members of <see cref="OrganizationName"/> by address.</summary>
    public static IReadOnlyList<(string Email, OrganizationRole Role)> OrganizationMembers { get; } =
    [
        (OrganizationOwnerEmail, OrganizationRole.Owner),
        (OrganizationEditorEmail, OrganizationRole.Editor),
        (OrganizationReaderEmail, OrganizationRole.Reader),
    ];

    /// <summary>True only in <c>Development</c> and <c>E2E</c>, like the test catalog release.</summary>
    public static bool IsTestUserSeedAllowed(IHostEnvironment environment) =>
        TestCatalogSeedExtensions.IsTestCatalogSeedAllowed(environment);

    /// <summary>
    /// True only in <c>E2E</c>: a user with a platform role and a known test password must
    /// not exist on a stack a person uses, so <c>Development</c> gets none (owner decision O-S9-5).
    /// </summary>
    public static bool IsPlatformRoleUserSeedAllowed(IHostEnvironment environment) =>
        environment.IsEnvironment(TestCatalogSeedExtensions.E2EEnvironmentName);

    public static async Task SeedTestUsersIfAllowedAsync(this WebApplication app)
    {
        var password = app.Configuration[PasswordKey];
        if (string.IsNullOrEmpty(password))
        {
            return;
        }

        if (!IsTestUserSeedAllowed(app.Environment))
        {
            app.Logger.LogWarning(
                "E2E test users are configured, but the environment is {EnvironmentName}: no test user is seeded",
                app.Environment.EnvironmentName);
            return;
        }

        await IdentityAccessModule.SeedTestUsersAsync(
            app.Services, Users, password, OrganizationId, OrganizationName, OrganizationMembers);
        app.Logger.LogInformation("E2E test users and the E2E organisation are seeded");

        if (IsPlatformRoleUserSeedAllowed(app.Environment))
        {
            await IdentityAccessModule.SeedTestPlatformRoleUsersAsync(app.Services, PlatformRoleUsers, password);
            app.Logger.LogInformation("E2E test users with a platform role are seeded");
        }
    }
}
