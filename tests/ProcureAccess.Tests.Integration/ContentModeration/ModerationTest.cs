// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Moderation.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;
using Fulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;

namespace ProcureAccess.Tests.Integration.ContentModeration;

/// <summary>
/// What the moderation tests share (S9-12): the accounts, four contributor profiles — the
/// institution's is linked to Owner A, the vendor's to Owner B, the individual's to the user
/// without organisation, the auditor's to nobody —, the entry builders and the reads of both
/// schemas. Editor A and Editor B have no profile: they are the reporters. Reader B's address is
/// not confirmed.
/// </summary>
public abstract class ModerationTest(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    protected const string Anonymous = "anonymous";
    protected const string ProductsPath = "/api/v1/directory/products";
    protected const string CasesPath = "/api/v1/moderation/cases";

    protected static readonly TestUser Unconfirmed = TestUsers.ReaderB;

    private protected ContributorProfile Institution { get; private set; } = null!;

    private protected ContributorProfile Individual { get; private set; } = null!;

    private protected ContributorProfile VendorProfile { get; private set; } = null!;

    private protected ContributorProfile Auditor { get; private set; } = null!;

    /// <summary>A requirement of the release T.1, so the stored entries can be read (their assessments name real criteria).</summary>
    private int _requirementRevisionId;

    protected static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        // The shared host's captured e-mails are another test's: a decision test counts its own.
        Api.Factory.Emails.Clear();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        var now = Clock.GetUtcNow();
        // The accounts first: the profile links reference them (S6-10b).
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: u != Unconfirmed))]);
        Institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        Individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        VendorProfile = ContributorProfile.Create("Beispiel Software", ContributorKind.Vendor, now);
        Auditor = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        await StoreAsync(
            Institution,
            Individual,
            VendorProfile,
            Auditor,
            UserContributorLink.Create(TestUsers.OwnerA.Id, Institution),
            UserContributorLink.Create(TestUsers.OwnerB.Id, VendorProfile),
            UserContributorLink.Create(TestUsers.Member.Id, Individual));

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T1Version, Cancellation);
        _requirementRevisionId = titles!.First(c => c.Kind == CriterionKind.Requirement).RevisionId;
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    protected static string ReportsPath(Guid entryId) => $"/api/v1/directory/entries/{entryId}/reports";

    private protected PublishedEntryBuilder Of(OriginKind origin) => (origin switch
    {
        OriginKind.WorkspacePublication => APublishedEntry().PublishedBy(Institution.Id),
        OriginKind.VendorPublication => AVendorPublication().PublishedBy(VendorProfile.Id).InContext(["web"], []),
        OriginKind.DirectContribution => AnExperienceReport().PublishedBy(Individual.Id),
        _ => throw new ArgumentOutOfRangeException(nameof(origin)),
    }).WithAssessment(_requirementRevisionId, Fulfillment.Barrier, "Ein Hinweis.");

    /// <summary>The user of the profile an entry of <paramref name="origin"/> is published under here.</summary>
    protected static TestUser AuthorOf(OriginKind origin) => origin switch
    {
        OriginKind.WorkspacePublication => TestUsers.OwnerA,
        OriginKind.VendorPublication => TestUsers.OwnerB,
        OriginKind.DirectContribution => TestUsers.Member,
        _ => throw new ArgumentOutOfRangeException(nameof(origin)),
    };

    private protected async Task<PublishedDirectoryEntry> StoredAsync(OriginKind origin)
    {
        var published = Of(origin).Build();
        await StoreAsync(published.Rows);
        return published;
    }

    protected HttpClient ClientOf(string userName) => CreateClient(userName == Anonymous ? null : TestUsers.ByName[userName]);

    protected static object Body(string reason = "falseClaim", string description = "Die Angabe stimmt nicht.", int? version = null) =>
        version is null ? new { reason, description } : new { version, reason, description };

    protected async Task<HttpStatusCode> ReportAsync(TestUser reporter, Guid entryId, object? body = null)
    {
        using var client = CreateClient(reporter);
        using var response = await client.PostAsJsonAsync(ReportsPath(entryId), body ?? Body(), Cancellation);
        return response.StatusCode;
    }

    protected static string CasePath(Guid entryId) => $"/api/v1/moderation/entries/{entryId}";

    protected static string ActionsPath(Guid entryId) => $"/api/v1/moderation/entries/{entryId}/actions";

    /// <summary>The body of a moderator's action; <c>beginReview</c> has no reason.</summary>
    protected static object ActionBody(string action, string? reason = "Die Angabe ist nicht belegt.") =>
        action == "beginReview" ? new { action } : new { action, reason };

    /// <summary>Sends one action as the moderator (or <paramref name="user"/>) through the shared host.</summary>
    protected async Task<HttpResponseMessage> ActAsync(Guid entryId, string action, string? reason = "Die Angabe ist nicht belegt.", TestUser? user = null)
    {
        using var client = CreateClient(user ?? TestUsers.Moderator);
        return await client.PostAsJsonAsync(ActionsPath(entryId), ActionBody(action, reason), Cancellation);
    }

    /// <summary>
    /// Sends the actions in order and expects 200 for each: the way to a state. The clock moves a
    /// second before each, so the rows of the log have an order; afterwards it shows the moment of
    /// the last action.
    /// </summary>
    protected async Task WalkAsync(Guid entryId, params string[] actions)
    {
        foreach (var action in actions)
        {
            Clock.Advance(TimeSpan.FromSeconds(1));
            using var response = await ActAsync(entryId, action);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, $"{action}: {await response.Content.ReadAsStringAsync(Cancellation)}");
        }
    }

    private protected async Task<List<ModerationAction>> LogAsync()
    {
        await using var moderation = Moderation();
        return await moderation.ModerationActions.AsNoTracking().OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).ToListAsync(Cancellation);
    }

    /// <summary>A host of its own on the same database, with <paramref name="settings"/>; its e-mails are captured apart.</summary>
    protected ProcureAccessApiFactory HostWith(Dictionary<string, string?> settings, Action<IServiceCollection>? configureServices = null) =>
        new(Api.ConnectionString, Clock, settings: settings, configureServices: configureServices);

    /// <summary>A client of <paramref name="host"/> signed in as <paramref name="user"/>, with cookies and the antiforgery token.</summary>
    protected static HttpClient ClientOn(ProcureAccessApiFactory host, TestUser? user)
    {
        var cookies = new CookieContainer();
        var client = host.CreateDefaultClient(BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
        if (user is not null)
        {
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, user.Name);
        }

        return client;
    }

    private protected async Task<PublishedEntry> EntryAsync(Guid id)
    {
        await using var directory = Directory();
        return await directory.PublishedEntries.AsNoTracking().SingleAsync(e => e.Id == id, Cancellation);
    }

    private protected async Task<List<ContentReport>> ReportsAsync()
    {
        await using var moderation = Moderation();
        return await moderation.ContentReports.AsNoTracking().OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).ToListAsync(Cancellation);
    }

    private protected DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);

    private protected ModerationDbContext Moderation() =>
        new(new DbContextOptionsBuilder<ModerationDbContext>().UseNpgsql(Api.ConnectionString).Options);

    /// <summary>
    /// Runs one state transition of <see cref="IEntryModeration"/> the way the Moderation module
    /// does: inside a transaction of its own context, committed or rolled back.
    /// </summary>
    protected async Task<EntryTransition> MoveAsync(
        Func<IEntryModeration, DbTransaction, Task<EntryTransition>> move, bool commit = true)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ModerationDbContext>();
        var entries = scope.ServiceProvider.GetRequiredService<IEntryModeration>();
        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(Cancellation);
            var result = await move(entries, transaction.GetDbTransaction());
            if (commit)
            {
                await transaction.CommitAsync(Cancellation);
            }

            return result;
        });
    }

    /// <summary>
    /// Every row of the schema <c>directory</c> as text, per table — the state of an entry left
    /// out, because a report and a moderation action change exactly that (MOD-02, PUB-13).
    /// <paramref name="alsoWithout"/> names a further column to leave out: the moment of a withdrawal.
    /// </summary>
    protected async Task<Dictionary<string, string>> DirectoryRowsAsync(string? alsoWithout = null)
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        var tables = new List<string>();
        await using (var list = new NpgsqlCommand(
            "SELECT table_name FROM information_schema.tables WHERE table_schema = 'directory' AND table_name <> '__EFMigrationsHistory' ORDER BY 1", connection))
        await using (var reader = await list.ExecuteReaderAsync(Cancellation))
        {
            while (await reader.ReadAsync(Cancellation))
            {
                tables.Add(reader.GetString(0));
            }
        }

        // A fixed column name of the test, never a value from outside.
        var without = alsoWithout is null ? string.Empty : $" - '{alsoWithout}'";
        var rows = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand(
                $"""SELECT coalesce(string_agg(r, E'\n' ORDER BY r), '') FROM (SELECT (to_jsonb(t) - 'State'{without})::text AS r FROM directory."{table}" AS t) AS x""",
                connection);
            rows[table] = (string)(await command.ExecuteScalarAsync(Cancellation))!;
        }

        return rows;
    }
}
