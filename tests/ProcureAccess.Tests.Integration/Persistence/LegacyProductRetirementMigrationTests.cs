// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using DAL.ProcureAccess.EFStructures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Persistence;

/// <summary>
/// The retirement of the legacy products (S8-25, M6.6d): the legacy migration
/// <c>RetireLegacyProducts</c> drops <c>public."Products"</c> and <c>public."ProductCriteriaFilters"</c>
/// with their rows and leaves the catalog of the legacy filter (criteria, criteria filters, filter
/// types, exclusions) alone; <c>Down</c> brings both tables back with the seed rows. Each test uses
/// a database of its own on the shared container.
/// </summary>
public sealed class LegacyProductRetirementMigrationTests(ApiFixture api) : IAsyncDisposable
{
    /// <summary>The last legacy migration before <c>RetireLegacyProducts</c>.</summary>
    private const string LegacyBefore = "20261118123648_RetireProposals";

    private static readonly string[] LegacyFilterTables = ["Criteria", "CriteriaFilters", "FilterTypes", "CriteriaFilterExclusions"];

    private readonly List<string> _databases = [];

    [Fact]
    public async Task RetireLegacyProducts_SeededDatabase_DropsBothProductTablesAndKeepsTheLegacyFilter()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var connectionString = NewDatabase();
        await using var legacy = Legacy(connectionString);
        await legacy.GetService<IMigrator>().MigrateAsync(LegacyBefore, cancellationToken);

        var seededProducts = await ScalarAsync(connectionString, """SELECT count(*) FROM public."Products" """);
        var seededLinks = await ScalarAsync(connectionString, """SELECT count(*) FROM public."ProductCriteriaFilters" """);
        seededProducts.ShouldBeGreaterThan(0);
        seededLinks.ShouldBeGreaterThan(0);
        var filterRows = await CountRowsAsync(connectionString, LegacyFilterTables);

        await legacy.Database.MigrateAsync(cancellationToken);

        (await ScalarAsync(connectionString, ProductTables)).ShouldBe(0);
        (await CountRowsAsync(connectionString, LegacyFilterTables)).ShouldBe(filterRows);
        (await legacy.Database.GetPendingMigrationsAsync(cancellationToken)).ShouldBeEmpty();

        // Down creates both tables again with the seed rows of AddSeedData.
        await legacy.GetService<IMigrator>().MigrateAsync(LegacyBefore, cancellationToken);
        (await ScalarAsync(connectionString, ProductTables)).ShouldBe(2);
        (await ScalarAsync(connectionString, """SELECT count(*) FROM public."Products" """)).ShouldBe(seededProducts);
        (await ScalarAsync(connectionString, """SELECT count(*) FROM public."ProductCriteriaFilters" """)).ShouldBe(seededLinks);
        (await CountRowsAsync(connectionString, LegacyFilterTables)).ShouldBe(filterRows);
    }

    public async ValueTask DisposeAsync()
    {
        NpgsqlConnection.ClearAllPools();
        foreach (var connectionString in _databases)
        {
            await using var context = Legacy(connectionString);
            await context.Database.EnsureDeletedAsync();
        }
    }

    private const string ProductTables = """
        SELECT count(*) FROM pg_tables
        WHERE schemaname = 'public' AND tablename IN ('Products', 'ProductCriteriaFilters')
        """;

    /// <summary>The row count of each table, in the order given.</summary>
    private static async Task<long[]> CountRowsAsync(string connectionString, string[] tables)
    {
        var counts = new long[tables.Length];
        for (var i = 0; i < tables.Length; i++)
        {
            counts[i] = await ScalarAsync(connectionString, $"""SELECT count(*) FROM public."{tables[i]}" """);
        }
        return counts;
    }

    private static async Task<long> ScalarAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        return (long)(await command.ExecuteScalarAsync())!;
    }

    private string NewDatabase()
    {
        var connectionString = api.ConnectionStringForNewDatabase();
        _databases.Add(connectionString);
        return connectionString;
    }

    private static ApplicationDBContext Legacy(string connectionString) =>
        new(new DbContextOptionsBuilder<ApplicationDBContext>().UseNpgsql(connectionString).Options);
}
