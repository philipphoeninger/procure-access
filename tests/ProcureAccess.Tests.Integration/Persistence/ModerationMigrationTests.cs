// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using DAL.ProcureAccess.EFStructures;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcureAccess.Modules.Moderation.Persistence;
using ProcureAccess.Modules.Moderation.Persistence.Configurations;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Modules.Platform.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Persistence;

/// <summary>
/// OPS-03 for the Moderation module's own context (ARCHITECTURE ADR-014; S9-12): its migrations
/// apply to an empty database after the legacy and Platform ones (as at startup), record
/// themselves in <c>moderation."__EFMigrationsHistory"</c>, and its model matches the last
/// migration. Also what the database itself says about a report (SPEC R-MOD-03, MOD-06).
/// Each test uses databases of its own on the shared container.
/// </summary>
public sealed class ModerationMigrationTests(ApiFixture api) : IAsyncDisposable
{
    private readonly List<string> _databases = [];

    [Fact(DisplayName = "INV:OPS-03 " + nameof(Migrate_EmptyDatabaseAfterLegacyAndPlatform_AppliesAllMigrationsWithOwnHistory))]
    [Trait("Invariant", "OPS-03")]
    public async Task Migrate_EmptyDatabaseAfterLegacyAndPlatform_AppliesAllMigrationsWithOwnHistory()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var connectionString = NewDatabase();

        await using var legacy = Legacy(connectionString);
        await using var platform = Platform(connectionString);
        await using var moderation = Moderation(connectionString);
        await legacy.Database.MigrateAsync(cancellationToken);
        await platform.Database.MigrateAsync(cancellationToken);
        await moderation.Database.MigrateAsync(cancellationToken);

        moderation.Database.GetMigrations().ShouldNotBeEmpty();
        (await moderation.Database.GetAppliedMigrationsAsync(cancellationToken)).ShouldBe(moderation.Database.GetMigrations());

        // Each context only knows its own migrations.
        (await legacy.Database.GetAppliedMigrationsAsync(cancellationToken))
            .ShouldNotContain(id => moderation.Database.GetMigrations().Contains(id));
        (await platform.Database.GetAppliedMigrationsAsync(cancellationToken))
            .ShouldNotContain(id => moderation.Database.GetMigrations().Contains(id));
        (await ScalarAsync(connectionString, """SELECT count(*) FROM moderation."__EFMigrationsHistory" """))
            .ShouldBe(moderation.Database.GetMigrations().Count());
    }

    [Fact(DisplayName = "INV:OPS-03 " + nameof(ModerationModel_ComparedWithLastMigration_HasNoPendingChanges))]
    [Trait("Invariant", "OPS-03")]
    public async Task ModerationModel_ComparedWithLastMigration_HasNoPendingChanges()
    {
        // Same check as `dotnet ef migrations has-pending-model-changes --context ModerationDbContext`.
        await using var moderation = Moderation(NewDatabase());

        moderation.Database.HasPendingModelChanges().ShouldBeFalse(
            "the Moderation model differs from the last migration's snapshot; add a migration");
    }

    [Fact]
    public async Task Startup_EmptyDatabase_AppliesTheModerationMigrations()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var connectionString = NewDatabase();

        // Program.cs migrates the legacy context and then runs every IModuleDatabaseMigrator.
        await using (var factory = new ProcureAccessApiFactory(connectionString, api.Clock))
        {
            _ = factory.Services;
        }

        await using var moderation = Moderation(connectionString);
        (await moderation.Database.GetAppliedMigrationsAsync(cancellationToken)).ShouldBe(moderation.Database.GetMigrations());
    }

    /// <summary>
    /// The database's own word on a report: one open report per reporter and entry, a report of an
    /// entry names the version shown (MOD-06), and only a closed report has an outcome.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-06 " + nameof(ContentReports_Schema_RefusesASecondOpenReportAReportWithoutVersionAndAnOutcomeWhileOpen))]
    [Trait("Invariant", "MOD-06")]
    public async Task ContentReports_Schema_RefusesASecondOpenReportAReportWithoutVersionAndAnOutcomeWhileOpen()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var connectionString = NewDatabase();
        await using (var moderation = Moderation(connectionString))
        {
            await moderation.Database.MigrateAsync(cancellationToken);
        }

        var entry = Guid.NewGuid();
        string Insert(string reporter, string version = "gen_random_uuid()", string state = "Open", string outcome = "NULL", string closedAt = "NULL") => $"""
            INSERT INTO moderation."ContentReports"
                ("Id", "PublishedEntryId", "PublishedEntryVersionId", "ReporterUserId", "Reason", "Description", "State", "Outcome", "ClosedAt", "CreatedAt")
            VALUES (gen_random_uuid(), '{entry}', {version}, {reporter}, 'Other', 'Text', '{state}', {outcome}, {closedAt}, now())
            """;

        await ExecuteAsync(connectionString, Insert("'user-1'"));
        // Another reporter, and a reporter whose account is gone (several rows without one).
        await ExecuteAsync(connectionString, Insert("'user-2'"));
        await ExecuteAsync(connectionString, Insert("NULL"));
        await ExecuteAsync(connectionString, Insert("NULL"));
        // A closed report does not stand in the way of a new one.
        await ExecuteAsync(connectionString, Insert("'user-3'", state: "Closed", outcome: "'Kept'", closedAt: "now()"));
        await ExecuteAsync(connectionString, Insert("'user-3'"));

        (await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, Insert("'user-1'"))))
            .ConstraintName.ShouldBe(ContentReportConfiguration.OneOpenReportPerReporterIndex);
        (await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, Insert("'user-4'", version: "NULL"))))
            .ConstraintName.ShouldBe(ContentReportConfiguration.ItemCheck);
        (await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, Insert("'user-4'", outcome: "'Kept'"))))
            .ConstraintName.ShouldBe(ContentReportConfiguration.ClosedCheck);
        (await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, Insert("'user-4'", state: "Closed"))))
            .ConstraintName.ShouldBe(ContentReportConfiguration.ClosedCheck);
        (await ScalarAsync(connectionString, """SELECT count(*) FROM moderation."ContentReports" """)).ShouldBe(6);
    }

    /// <summary>
    /// The database's own word on the moderation log, on a database built by the migrations alone
    /// (MOD-03; SPEC R-MOD-14): a row can be inserted, never changed and never deleted — the
    /// trigger of the migration <c>AddModerationActions</c> refuses both —, and every action but
    /// the beginning of a review has its reason.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-03 " + nameof(ModerationActions_Schema_RefusesUpdateDeleteAndAReasonThatDoesNotFitTheAction))]
    [Trait("Invariant", "MOD-03")]
    public async Task ModerationActions_Schema_RefusesUpdateDeleteAndAReasonThatDoesNotFitTheAction()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var connectionString = NewDatabase();
        await using (var moderation = Moderation(connectionString))
        {
            await moderation.Database.MigrateAsync(cancellationToken);
        }

        static string Insert(string action, string reason) => $"""
            INSERT INTO moderation."ModerationActions"
                ("Id", "PublishedEntryId", "PublishedEntryVersionId", "ModeratorUserId", "Action", "ReasonDe", "CreatedAt")
            VALUES (gen_random_uuid(), gen_random_uuid(), gen_random_uuid(), 'moderator-1', '{action}', {reason}, now())
            """;

        await ExecuteAsync(connectionString, Insert("BeginReview", "NULL"));
        await ExecuteAsync(connectionString, Insert("Restrict", "'Nicht belegt.'"));
        (await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, Insert("Restrict", "NULL"))))
            .ConstraintName.ShouldBe(ModerationActionConfiguration.ReasonCheck);
        (await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, Insert("BeginReview", "'Grund'"))))
            .ConstraintName.ShouldBe(ModerationActionConfiguration.ReasonCheck);

        foreach (var statement in new[]
                 {
                     """UPDATE moderation."ModerationActions" SET "ReasonDe" = 'Ein anderer Grund.' WHERE "Action" = 'Restrict' """,
                     """UPDATE moderation."ModerationActions" SET "CreatedAt" = now() """,
                     """DELETE FROM moderation."ModerationActions" WHERE "Action" = 'BeginReview' """,
                     """DELETE FROM moderation."ModerationActions" """,
                 })
        {
            var refused = await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, statement));
            refused.SqlState.ShouldBe(PostgresErrorCodes.RestrictViolation, statement);
            refused.MessageText.ShouldContain("append-only");
        }

        (await ScalarAsync(connectionString, """SELECT count(*) FROM moderation."ModerationActions" """)).ShouldBe(2);
        (await ScalarAsync(connectionString, """SELECT count(*) FROM moderation."ModerationActions" WHERE "ReasonDe" = 'Nicht belegt.' """)).ShouldBe(1);
        (await ScalarAsync(
            connectionString,
            $"SELECT count(*) FROM pg_trigger WHERE tgname = '{ModerationActionConfiguration.AppendOnlyTrigger}' AND NOT tgisinternal")).ShouldBe(1);
    }

    public async ValueTask DisposeAsync()
    {
        NpgsqlConnection.ClearAllPools();
        foreach (var connectionString in _databases)
        {
            await using var context = Moderation(connectionString);
            await context.Database.EnsureDeletedAsync();
        }
    }

    private string NewDatabase()
    {
        var connectionString = api.ConnectionStringForNewDatabase();
        _databases.Add(connectionString);
        return connectionString;
    }

    private static ApplicationDBContext Legacy(string connectionString) =>
        new(new DbContextOptionsBuilder<ApplicationDBContext>().UseNpgsql(connectionString).Options);

    private static PlatformDbContext Platform(string connectionString) =>
        new(new DbContextOptionsBuilder<PlatformDbContext>().UseNpgsql(connectionString).Options, FixedOrganizationContext.None);

    private static ModerationDbContext Moderation(string connectionString) =>
        new(new DbContextOptionsBuilder<ModerationDbContext>().UseNpgsql(connectionString).Options);

    private static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<long> ScalarAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        return (long)(await command.ExecuteScalarAsync())!;
    }
}
