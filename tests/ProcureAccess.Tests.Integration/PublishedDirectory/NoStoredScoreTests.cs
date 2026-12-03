// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// What the database can hold and what the read contracts of other modules hand to the Directory
/// (S7-27a): no schema that stores statements, assessments or criteria lists has a place for an
/// aggregate accessibility score (SIG-01; ARCHITECTURE §4.4 „hard at the persistence layer“), a
/// contributor profile is read without its user (PRV-04), and the catalog names what a statement
/// stored by key and revision.
/// </summary>
public sealed partial class NoStoredScoreTests(ApiFixture api) : IntegrationTest(api)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact(DisplayName = "INV:SIG-01 " + nameof(Schemas_ColumnsViewsAndIndexes_NameNoAggregateScore))]
    [Trait("Invariant", "SIG-01")]
    public async Task Schemas_ColumnsViewsAndIndexes_NameNoAggregateScore()
    {
        // Every name a score could hide behind: tables, views (also materialised), columns, indexes.
        const string sql =
            """
            SELECT table_schema, 'column ' || table_name || '.' || column_name FROM information_schema.columns
                WHERE table_schema = ANY(@schemas)
            UNION ALL SELECT table_schema, 'table ' || table_name FROM information_schema.tables
                WHERE table_schema = ANY(@schemas)
            UNION ALL SELECT schemaname, 'view ' || matviewname FROM pg_matviews WHERE schemaname = ANY(@schemas)
            UNION ALL SELECT schemaname, 'index ' || indexname FROM pg_indexes WHERE schemaname = ANY(@schemas)
            """;
        string[] schemas = ["directory", "workspace", "configurator"];
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("schemas", schemas);
        var names = new List<(string Schema, string Name)>();
        await using (var reader = await command.ExecuteReaderAsync(Cancellation))
        {
            while (await reader.ReadAsync(Cancellation))
            {
                names.Add((reader.GetString(0), reader.GetString(1)));
            }
        }

        // The schemas were read: each has tables, columns and indexes.
        foreach (var schema in schemas)
        {
            names.Count(n => n.Schema == schema).ShouldBeGreaterThan(5, schema);
        }

        names.ShouldContain(("directory", "column PublishedAssessments.Fulfillment"));
        names.Where(n => Verdict().IsMatch(n.Name)).ShouldBeEmpty(
            "No column, view or index holds an aggregate accessibility score (SIG-01); nothing can be sorted or filtered by one.");
        new[] { "column Products.AccessibilityScore", "index IX_Entries_OverallRating", "view entry_percentages", "column x.AverageLevel" }
            .ShouldAllBe(name => Verdict().IsMatch(name));
    }

    [Fact(DisplayName = "INV:PRV-04 " + nameof(ContributorProfiles_KnownAndUnknownIds_AnswerNameAndKindOfTheKnownOnes))]
    [Trait("Invariant", "PRV-04")]
    public async Task ContributorProfiles_KnownAndUnknownIds_AnswerNameAndKindOfTheKnownOnes()
    {
        await Api.ResetDatabaseAsync();
        var auditor = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, Clock.GetUtcNow());
        var person = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, Clock.GetUtcNow());
        await StoreAsync(auditor, person);
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var profiles = scope.ServiceProvider.GetRequiredService<IContributorProfiles>();

        var found = await profiles.GetAsync([auditor.Id, person.Id, auditor.Id, Guid.NewGuid()], Cancellation);
        var none = await profiles.GetAsync([], Cancellation);

        found.ShouldBe(
            new Dictionary<Guid, PublicContributor>
            {
                [auditor.Id] = new("Prüfstelle Nord", PublicContributorKind.Auditor),
                [person.Id] = new("Nutzerin 42", PublicContributorKind.Individual),
            },
            ignoreOrder: true);
        none.ShouldBeEmpty();
        // Every stored kind has its public name; a new kind fails here.
        Enum.GetNames<ContributorKind>().ShouldBe(Enum.GetNames<PublicContributorKind>(), ignoreOrder: true);
    }

    [Fact]
    public async Task CatalogNames_StoredReleaseAndFilterValues_NameCriteriaAndValuesInCatalogOrder()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>();
        var selection = await scope.ServiceProvider.GetRequiredService<ICatalogSelectionResolver>().ResolveAsync(
            MiniCatalog.T1Version, new CatalogSelectionQuery("hr", ["web"], ["base"], ["softwareTest"]), Cancellation);

        var release = (await titles.GetAsync(MiniCatalog.T1Version, Cancellation)).ShouldNotBeNull();
        var names = await scope.ServiceProvider.GetRequiredService<ICatalogValueNames>().GetAsync(Cancellation);

        (await titles.GetAsync("not-stored", Cancellation)).ShouldBeNull();
        release.Select(c => c.RevisionId).ShouldBeUnique();
        // The same names, numbers and order as a resolved selection of the release.
        var resolved = selection.Selection.ShouldNotBeNull().Criteria;
        release.Where(c => resolved.Any(r => r.RevisionId == c.RevisionId))
            .Select(c => (c.RevisionId, c.Key, c.Kind, c.Number, c.Title, c.PlainLanguageTitle, c.TestTypeKey))
            .ShouldBe(resolved.Select(r => (r.RevisionId, r.Key, r.Kind, r.Number, r.Title, r.PlainLanguageTitle, r.TestTypeKey)));
        release.Where(c => c.Kind == CriterionKind.TestProcedure).ShouldAllBe(c => c.Number == null && c.TestTypeKey != null);
        release.Where(c => c.Kind == CriterionKind.Requirement).ShouldAllBe(c => c.Number == c.Key && c.TestTypeKey == null);

        names.AppTypes.Take(2).ShouldBe([new CatalogValueName("web", "Website oder Webanwendung"), names.AppTypes[1]]);
        names.AppTypes.Select(a => a.Key).ShouldContain("softwareOpen");
        names.TestTypes.Select(t => t.Key).ShouldContain("softwareTest");
        names.UseCases.Select(u => u.Key).ShouldContain("hr");
        names.UseCases.Select(u => u.Name).ShouldBe(names.UseCases.Select(u => u.Name).Order(StringComparer.Create(
            System.Globalization.CultureInfo.GetCultureInfo("de-DE"), ignoreCase: false)));
    }

    /// <summary>The pattern of SIG-01 and SIG-02 (TESTING §4.1).</summary>
    [GeneratedRegex("score|rating|percent|overall|average", RegexOptions.IgnoreCase)]
    private static partial Regex Verdict();
}
