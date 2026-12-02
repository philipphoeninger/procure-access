// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using DAL.ProcureAccess.EFStructures;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Persistence.Configurations;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Modules.Platform.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Persistence;

/// <summary>
/// OPS-03 for the Directory module's own context (ARCHITECTURE ADR-014; S7-21): its migrations
/// apply to an empty database after the legacy and Platform ones (as at startup), record
/// themselves in <c>directory."__EFMigrationsHistory"</c>, and its model matches the last
/// migration. The schema rules the entities rely on are checked on the migrated database: no
/// foreign key leaves the schema, none cascades, and the constraints of PUB-06 and PUB-10 exist.
/// Each test uses databases of its own on the shared container.
/// </summary>
public sealed class DirectoryMigrationTests(ApiFixture api) : IAsyncDisposable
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
        await using var directory = Directory(connectionString);
        await legacy.Database.MigrateAsync(cancellationToken);
        await platform.Database.MigrateAsync(cancellationToken);
        await directory.Database.MigrateAsync(cancellationToken);

        directory.Database.GetMigrations().ShouldNotBeEmpty();
        (await directory.Database.GetAppliedMigrationsAsync(cancellationToken)).ShouldBe(directory.Database.GetMigrations());

        // Each context only knows its own migrations.
        (await legacy.Database.GetAppliedMigrationsAsync(cancellationToken))
            .ShouldNotContain(id => directory.Database.GetMigrations().Contains(id));
        (await platform.Database.GetAppliedMigrationsAsync(cancellationToken))
            .ShouldNotContain(id => directory.Database.GetMigrations().Contains(id));
        (await ScalarAsync(connectionString, """SELECT count(*) FROM directory."__EFMigrationsHistory" """))
            .ShouldBe(directory.Database.GetMigrations().Count());
    }

    [Fact(DisplayName = "INV:OPS-03 " + nameof(DirectoryModel_ComparedWithLastMigration_HasNoPendingChanges))]
    [Trait("Invariant", "OPS-03")]
    public async Task DirectoryModel_ComparedWithLastMigration_HasNoPendingChanges()
    {
        // Same check as `dotnet ef migrations has-pending-model-changes --context DirectoryDbContext`.
        await using var directory = Directory(NewDatabase());

        directory.Database.HasPendingModelChanges().ShouldBeFalse(
            "the Directory model differs from the last migration's snapshot; add a migration");
    }

    [Fact]
    public async Task Startup_EmptyDatabase_AppliesTheDirectoryMigrations()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var connectionString = NewDatabase();

        // Program.cs migrates the legacy context and then runs every IModuleDatabaseMigrator.
        await using (var factory = new ProcureAccessApiFactory(connectionString, api.Clock))
        {
            _ = factory.Services;
        }

        await using var directory = Directory(connectionString);
        (await directory.Database.GetAppliedMigrationsAsync(cancellationToken)).ShouldBe(directory.Database.GetMigrations());
    }

    /// <summary>
    /// ADR-014 rule 5 and PUB-13 in the schema: every foreign key of the directory stays inside
    /// it, and none deletes or empties a row with another one (<c>RESTRICT</c>, <c>confdeltype = 'r'</c>).
    /// </summary>
    [Fact(DisplayName = "INV:PUB-13 " + nameof(ForeignKeys_OfTheDirectorySchema_StayInsideAndNeverCascade))]
    [Trait("Invariant", "PUB-13")]
    public async Task ForeignKeys_OfTheDirectorySchema_StayInsideAndNeverCascade()
    {
        var connectionString = await MigratedDatabaseAsync();

        const string foreignKeys = """
            SELECT count(*) FROM pg_constraint c
            JOIN pg_class child ON child.oid = c.conrelid JOIN pg_namespace child_ns ON child_ns.oid = child.relnamespace
            JOIN pg_class parent ON parent.oid = c.confrelid JOIN pg_namespace parent_ns ON parent_ns.oid = parent.relnamespace
            WHERE c.contype = 'f' AND (child_ns.nspname = 'directory' OR parent_ns.nspname = 'directory')
            """;
        (await ScalarAsync(connectionString, foreignKeys)).ShouldBe(10, "the foreign keys of the nine tables");
        (await ScalarAsync(connectionString, foreignKeys + " AND (child_ns.nspname <> 'directory' OR parent_ns.nspname <> 'directory')"))
            .ShouldBe(0, "no foreign key crosses two contexts (ADR-014)");
        (await ScalarAsync(connectionString, foreignKeys + " AND c.confdeltype <> 'r'"))
            .ShouldBe(0, "nothing published is deleted or emptied with another row");
    }

    /// <summary>
    /// The one foreign key the model does not know (<c>PublishedEntryConfiguration.CurrentVersionForeignKey</c>):
    /// it exists, is checked at commit, and refuses an entry that names a version that is not stored.
    /// </summary>
    [Fact]
    public async Task CurrentVersion_ForeignKeyWrittenByHand_IsDeferredAndRefusesAnUnknownVersion()
    {
        var connectionString = await MigratedDatabaseAsync();

        (await ScalarAsync(connectionString, $"""
            SELECT count(*) FROM pg_constraint
            WHERE conname = '{PublishedEntryConfiguration.CurrentVersionForeignKey}' AND contype = 'f' AND condeferrable AND condeferred
            """)).ShouldBe(1);
        var product = Guid.NewGuid();
        var refused = await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, $"""
            INSERT INTO directory."SoftwareProducts" ("Id", "Name", "NormalizedKey", "CreatedAt")
            VALUES ('{product}', 'Produkt', 'produkt', now());
            INSERT INTO directory."PublishedEntries" ("Id", "SoftwareProductId", "Channel", "OriginKind", "ContributorProfileId", "State", "FirstPublishedAt", "CurrentVersionId")
            VALUES ('{Guid.NewGuid()}', '{product}', 'Independent', 'DirectContribution', '{Guid.NewGuid()}', 'Published', now(), '{Guid.NewGuid()}');
            """));
        refused.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
    }

    /// <summary>PUB-10 in the schema: Kanal 1 only with the origin <c>VendorPublication</c>, and that origin only in Kanal 1.</summary>
    [Theory]
    [InlineData("VendorOrAuditor", "VendorPublication", true)]
    [InlineData("Independent", "WorkspacePublication", true)]
    [InlineData("Independent", "DirectContribution", true)]
    [InlineData("VendorOrAuditor", "WorkspacePublication", false)]
    [InlineData("VendorOrAuditor", "DirectContribution", false)]
    [InlineData("Independent", "VendorPublication", false)]
    public async Task PublishedEntry_ChannelAndOrigin_OnlyTheAllowedPairsAreStored(string channel, string originKind, bool allowed)
    {
        var connectionString = await MigratedDatabaseAsync();
        var product = Guid.NewGuid();
        await ExecuteAsync(connectionString, $"""
            INSERT INTO directory."SoftwareProducts" ("Id", "Name", "NormalizedKey", "CreatedAt")
            VALUES ('{product}', 'Produkt', 'produkt', now())
            """);
        var insert = $"""
            INSERT INTO directory."PublishedEntries" ("Id", "SoftwareProductId", "Channel", "OriginKind", "ContributorProfileId", "State", "FirstPublishedAt")
            VALUES ('{Guid.NewGuid()}', '{product}', '{channel}', '{originKind}', '{Guid.NewGuid()}', 'Published', now())
            """;

        if (allowed)
        {
            await ExecuteAsync(connectionString, insert);
        }
        else
        {
            var refused = await Should.ThrowAsync<PostgresException>(() => ExecuteAsync(connectionString, insert));
            refused.SqlState.ShouldBe(PostgresErrorCodes.CheckViolation);
        }
    }

    /// <summary>
    /// The unique indexes the write paths rely on: <c>ClientRequestId</c> on its own (PUB-06, C64)
    /// and the version number per entry (C42).
    /// </summary>
    [Fact]
    public async Task PublishedEntryVersions_Schema_HasTheUniqueIndexes()
    {
        var connectionString = await MigratedDatabaseAsync();

        foreach (var columns in new[] { "(\"ClientRequestId\")", "(\"PublishedEntryId\", \"VersionNumber\")" })
        {
            (await ScalarAsync(connectionString, $"""
                SELECT count(*) FROM pg_indexes
                WHERE schemaname = 'directory' AND tablename = 'PublishedEntryVersions'
                  AND indexdef LIKE 'CREATE UNIQUE INDEX%' AND indexdef LIKE '%{columns}'
                """)).ShouldBe(1, columns);
        }
    }

    public async ValueTask DisposeAsync()
    {
        NpgsqlConnection.ClearAllPools();
        foreach (var connectionString in _databases)
        {
            await using var context = Directory(connectionString);
            await context.Database.EnsureDeletedAsync();
        }
    }

    /// <summary>A new database with the legacy and the Directory migrations applied.</summary>
    private async Task<string> MigratedDatabaseAsync()
    {
        var connectionString = NewDatabase();
        await using (var legacy = Legacy(connectionString))
        {
            await legacy.Database.MigrateAsync(TestContext.Current.CancellationToken);
        }

        await using var directory = Directory(connectionString);
        await directory.Database.MigrateAsync(TestContext.Current.CancellationToken);
        return connectionString;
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

    private static DirectoryDbContext Directory(string connectionString) =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(connectionString).Options);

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
