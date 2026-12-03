// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using ProcureAccess.Modules.Catalog.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Persistence;

/// <summary>
/// The Catalog migration <c>AddCriterionSuccessors</c> (S7-20; TD-31, owner decision O-S7-10): the
/// successor a criterion had in the column <c>SupersededByKey</c> arrives as one row of
/// <c>CriterionSuccessors</c>, and no other stored row changes. The test uses a database of its own
/// on the shared container.
/// </summary>
public sealed class CriterionSuccessorsMigrationTests(ApiFixture api) : IAsyncDisposable
{
    /// <summary>The last Catalog migration before <c>AddCriterionSuccessors</c>.</summary>
    private const string Before = "20261112163358_AddShortDescription";

    private const string CriteriaWithoutSuccessorColumn = """
        SELECT string_agg("Key" || '/' || "Kind" || '/' || "CreatedAt"::text, ',' ORDER BY "Key" COLLATE "C")
        FROM catalog."Criteria"
        """;

    private readonly List<string> _databases = [];

    [Fact(DisplayName = "INV:CAT-05 " + nameof(AddCriterionSuccessors_StoredSuccessors_BecomeRowsAndNothingElseChanges))]
    [Trait("Invariant", "CAT-05")]
    public async Task AddCriterionSuccessors_StoredSuccessors_BecomeRowsAndNothingElseChanges()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var connectionString = NewDatabase();
        await using var catalog = Catalog(connectionString);
        var migrator = catalog.GetService<IMigrator>();
        await migrator.MigrateAsync(Before, cancellationToken);

        // As a release before S7-20 stored them: a rename, the two halves of a merge, one criterion without successor.
        await ExecuteAsync(connectionString, """
            INSERT INTO catalog."Criteria" ("Key", "Kind", "CreatedAt", "SupersededByKey") VALUES
                ('99.8', 'Requirement', '2026-11-06T10:00:00Z', '99.9'),
                ('99.10a', 'Requirement', '2026-11-06T10:00:00Z', '99.10'),
                ('99.10b', 'Requirement', '2026-11-06T10:00:00Z', '99.10'),
                ('99.1', 'Requirement', '2026-11-06T10:00:00Z', NULL);
            """);
        var criteriaBefore = await TextAsync(connectionString, CriteriaWithoutSuccessorColumn);

        await catalog.Database.MigrateAsync(cancellationToken);

        (await SuccessorsAsync(connectionString)).ShouldBe("99.10a>99.10,99.10b>99.10,99.8>99.9");
        (await TextAsync(connectionString, CriteriaWithoutSuccessorColumn)).ShouldBe(criteriaBefore);
        (await TextAsync(connectionString, """
            SELECT count(*)::text FROM information_schema.columns
            WHERE table_schema = 'catalog' AND table_name = 'Criteria' AND column_name = 'SupersededByKey'
            """)).ShouldBe("0");
        (await catalog.Database.GetPendingMigrationsAsync(cancellationToken)).ShouldBeEmpty();

        // Down brings the column back; of a split only the first successor in key order fits into it.
        await ExecuteAsync(connectionString, """
            INSERT INTO catalog."CriterionSuccessors" ("CriterionId", "SuccessorKey")
            SELECT "Id", s FROM catalog."Criteria", unnest(ARRAY['99.1b', '99.1a']) AS s WHERE "Key" = '99.1';
            """);
        await migrator.MigrateAsync(Before, cancellationToken);
        (await TextAsync(connectionString, """
            SELECT string_agg("Key" || '>' || coalesce("SupersededByKey", '-'), ',' ORDER BY "Key" COLLATE "C") FROM catalog."Criteria"
            """)).ShouldBe("99.1>99.1a,99.10a>99.10,99.10b>99.10,99.8>99.9");
    }

    public async ValueTask DisposeAsync()
    {
        NpgsqlConnection.ClearAllPools();
        foreach (var connectionString in _databases)
        {
            await using var context = Catalog(connectionString);
            await context.Database.EnsureDeletedAsync();
        }
    }

    private static Task<string> SuccessorsAsync(string connectionString) => TextAsync(connectionString, """
        SELECT string_agg(c."Key" || '>' || s."SuccessorKey", ',' ORDER BY c."Key" COLLATE "C", s."SuccessorKey" COLLATE "C")
        FROM catalog."CriterionSuccessors" s JOIN catalog."Criteria" c ON c."Id" = s."CriterionId"
        """);

    private static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<string> TextAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        return (string)(await command.ExecuteScalarAsync())!;
    }

    private string NewDatabase()
    {
        var connectionString = api.ConnectionStringForNewDatabase();
        _databases.Add(connectionString);
        return connectionString;
    }

    private static CatalogDbContext Catalog(string connectionString) =>
        new(new DbContextOptionsBuilder<CatalogDbContext>().UseNpgsql(connectionString).Options, TimeProvider.System);
}
