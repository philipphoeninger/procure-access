// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// PUB-13, versions part (ARCHITECTURE §5.5, C56, C66; S7-21), against PostgreSQL: entries of all
/// three origin kinds are stored through the application's context; then one attempt per version
/// type to change a stored row and one to delete it, each refused before a statement is sent, and
/// the rows are compared with what was stored. The content purge is the one change that passes.
/// </summary>
public sealed class PublishedVersionImmutabilityTests(ApiFixture api) : IntegrationTest(api)
{
    /// <summary>The seven types of a version, each with the builder whose version has such a row.</summary>
    public static TheoryData<string> VersionTypes =>
        [.. DirectoryImmutabilityInterceptor.ImmutableTypes.Select(t => t.Name).Order(StringComparer.Ordinal)];

    [Fact]
    public async Task Store_EntriesOfAllThreeOriginKinds_AreReadBackAsBuilt()
    {
        await Api.ResetDatabaseAsync();
        var stored = await StoreAllKindsAsync();

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        foreach (var published in stored)
        {
            var entry = await db.PublishedEntries.AsNoTracking().SingleAsync(e => e.Id == published.Entry.Id, TestContext.Current.CancellationToken);
            var version = await db.PublishedEntryVersions.AsNoTracking()
                .Include(v => v.AppTypes).Include(v => v.UseCases).Include(v => v.Assessments).Include(v => v.TestEvidences)
                .Include(v => v.ExperienceReport).Include(v => v.Consent)
                .AsSplitQuery()
                .SingleAsync(v => v.PublishedEntryId == entry.Id, TestContext.Current.CancellationToken);

            entry.ShouldSatisfyAllConditions(
                e => e.CurrentVersionId.ShouldBe(version.Id),
                e => e.Channel.ShouldBe(published.Entry.Channel),
                e => e.OriginKind.ShouldBe(published.Entry.OriginKind),
                e => e.State.ShouldBe(EntryState.Published),
                e => e.ContributorProfileId.ShouldBe(published.Entry.ContributorProfileId));
            version.ShouldSatisfyAllConditions(
                v => v.WasTested.ShouldBe(published.Version.WasTested),
                v => v.ContextSource.ShouldBe(published.Version.ContextSource),
                v => v.RequestHash.ShouldBe(published.Version.RequestHash),
                v => v.AppTypes.Select(a => a.AppTypeKey).ShouldBe(published.Version.AppTypes.Select(a => a.AppTypeKey), ignoreOrder: true),
                v => v.UseCases.Count.ShouldBe(published.Version.UseCases.Count),
                v => v.Assessments.Count.ShouldBe(published.Version.Assessments.Count),
                v => v.TestEvidences.Count.ShouldBe(published.Version.TestEvidences.Count),
                v => (v.ExperienceReport is null).ShouldBe(published.Version.ExperienceReport is null),
                v => (v.Consent is null).ShouldBe(published.Version.Consent is null));
        }
    }

    [Theory(DisplayName = "INV:PUB-13 " + nameof(StoredVersionRow_Changed_IsRefusedAndStaysAsStored))]
    [Trait("Invariant", "PUB-13")]
    [MemberData(nameof(VersionTypes))]
    public async Task StoredVersionRow_Changed_IsRefusedAndStaysAsStored(string typeName)
    {
        await Api.ResetDatabaseAsync();
        await StoreAllKindsAsync();
        var before = await SnapshotAsync();

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        var row = await FirstRowAsync(db, typeName);
        // Around the entity, as only EF allows it: every type has a column that is no key, except
        // the two context rows, whose state is set instead.
        var property = db.Entry(row).Properties.FirstOrDefault(p => !p.Metadata.IsKey() && !p.Metadata.IsForeignKey());
        if (property is null)
        {
            db.Entry(row).State = EntityState.Modified;
        }
        else
        {
            property.IsModified = true;
        }

        var refused = await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));

        refused.Message.ShouldContain(typeName);
        (await SnapshotAsync()).ShouldBe(before);
    }

    [Theory(DisplayName = "INV:PUB-13 " + nameof(StoredVersionRow_Deleted_IsRefusedAndStaysAsStored))]
    [Trait("Invariant", "PUB-13")]
    [MemberData(nameof(VersionTypes))]
    public async Task StoredVersionRow_Deleted_IsRefusedAndStaysAsStored(string typeName)
    {
        await Api.ResetDatabaseAsync();
        await StoreAllKindsAsync();
        var before = await SnapshotAsync();

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        db.Remove(await FirstRowAsync(db, typeName));

        // Also inside a content purge: the purge empties fields, it deletes nothing.
        using (db.BeginContentPurge())
        {
            await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
        }

        await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
        (await SnapshotAsync()).ShouldBe(before);
    }

    [Fact(DisplayName = "INV:PUB-13 " + nameof(StoredVersion_ChildAddedLater_IsRefused))]
    [Trait("Invariant", "PUB-13")]
    public async Task StoredVersion_ChildAddedLater_IsRefused()
    {
        await Api.ResetDatabaseAsync();
        var published = APublishedEntry().Build();
        await StoreAsync(published.Rows);
        var before = await SnapshotAsync();

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        var version = await db.PublishedEntryVersions.Include(v => v.Assessments)
                              .SingleAsync(v => v.Id == published.Version.Id, TestContext.Current.CancellationToken);
        version.AddAssessment(criterionRevisionId: 99, Fulfillment.Fulfilled);

        await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
        (await SnapshotAsync()).ShouldBe(before);
    }

    /// <summary>
    /// The database's own guard below the interceptor: a statement that never passes
    /// <c>SaveChanges</c> still cannot delete a version or an entry that has rows below it.
    /// </summary>
    [Theory(DisplayName = "INV:PUB-13 " + nameof(StoredVersionOrEntry_DeletedBySql_IsRefusedByTheForeignKeys))]
    [Trait("Invariant", "PUB-13")]
    [InlineData("PublishedEntryVersions")]
    [InlineData("PublishedEntries")]
    [InlineData("SoftwareProducts")]
    public async Task StoredVersionOrEntry_DeletedBySql_IsRefusedByTheForeignKeys(string table)
    {
        await Api.ResetDatabaseAsync();
        await StoreAsync(APublishedEntry().Build().Rows);

        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var delete = new NpgsqlCommand($"DELETE FROM directory.\"{table}\"", connection);

        var refused = await Should.ThrowAsync<PostgresException>(() => delete.ExecuteNonQueryAsync(TestContext.Current.CancellationToken));
        refused.SqlState.ShouldBe(PostgresErrorCodes.ForeignKeyViolation);
    }

    /// <summary>
    /// What stays possible (PUB-05, C42): a republication stores a further version and moves the
    /// entry to it; the first version is untouched.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-13 " + nameof(Republication_NewVersionOfTheSameEntry_IsStoredAndTheFirstStaysAsItWas))]
    [Trait("Invariant", "PUB-13")]
    public async Task Republication_NewVersionOfTheSameEntry_IsStoredAndTheFirstStaysAsItWas()
    {
        await Api.ResetDatabaseAsync();
        var builder = AVendorPublication();
        var published = builder.Build();
        await StoreAsync(published.Rows);
        var before = await SnapshotAsync();

        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
            var entry = await db.PublishedEntries.SingleAsync(TestContext.Current.CancellationToken);
            var second = builder.BuildNextVersion(published with { Entry = entry }, versionNumber: 2, DefaultPublishedAt.AddDays(30));
            db.Add(second);
            entry.ShowVersion(second);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var after = await SnapshotAsync();
        after.Where(row => row.Contains(published.Version.Id.ToString(), StringComparison.Ordinal))
             .ShouldBe(before.Where(row => row.Contains(published.Version.Id.ToString(), StringComparison.Ordinal)));
        after.Count(row => row.StartsWith("PublishedEntryVersions|", StringComparison.Ordinal)).ShouldBe(2);
        after.Count(row => row.StartsWith("PublicationConsents|", StringComparison.Ordinal)).ShouldBe(2, "each version has its own consent");
    }

    /// <summary>
    /// The content purge (C56, PRV-10): the personal content of the report and the notes of its
    /// assessments become null; the consent, the ids, the dates and the values stay as a tombstone.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-13 " + nameof(ContentPurge_ExperienceReport_EmptiesThePersonalContentAndKeepsTheTombstone))]
    [Trait("Invariant", "PUB-13")]
    public async Task ContentPurge_ExperienceReport_EmptiesThePersonalContentAndKeepsTheTombstone()
    {
        await Api.ResetDatabaseAsync();
        var published = AnExperienceReport().Build();
        await StoreAsync(published.Rows);

        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
            var report = await db.ExperienceReports.SingleAsync(TestContext.Current.CancellationToken);
            var assessments = await db.PublishedAssessments.Where(a => a.PublishedEntryVersionId == report.PublishedEntryVersionId)
                                      .ToListAsync(TestContext.Current.CancellationToken);
            report.Purge();
            assessments.ForEach(a => a.PurgeNote());

            // Outside the scope the same change is refused.
            await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
            using (db.BeginContentPurge())
            {
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            }
        }

        await using var check = Api.Factory.Services.CreateAsyncScope();
        var read = check.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        var purged = await read.ExperienceReports.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken);
        purged.ShouldSatisfyAllConditions(
            r => r.NarrativeDe.ShouldBeNull(),
            r => r.AssistiveTechnologyContext.ShouldBeNull(),
            r => r.ProductVersionUsed.ShouldBeNull(),
            r => r.ConsentedAt.ShouldBe(published.Version.ExperienceReport!.ConsentedAt),
            r => r.ConsentTextVersion.ShouldBe("2026-1"));
        var assessment = await read.PublishedAssessments.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken);
        assessment.EvidenceNote.ShouldBeNull();
        assessment.Fulfillment.ShouldBe(Fulfillment.Barrier);
        (await read.PublishedEntryVersions.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken)).PublishedAt
            .ShouldBe(published.Version.PublishedAt);
    }

    /// <summary>The purge reaches the notes of a report only: a test-result version has no report, so its notes stay.</summary>
    [Fact(DisplayName = "INV:PUB-13 " + nameof(ContentPurge_NoteOfATestResultVersion_IsRefused))]
    [Trait("Invariant", "PUB-13")]
    public async Task ContentPurge_NoteOfATestResultVersion_IsRefused()
    {
        await Api.ResetDatabaseAsync();
        await StoreAllKindsAsync();
        var before = await SnapshotAsync();

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        // The report of another entry is tracked too: it does not open the notes of this version.
        _ = await db.ExperienceReports.SingleAsync(TestContext.Current.CancellationToken);
        var testResultNotes = await db.PublishedAssessments
            .Where(a => a.EvidenceNote != null && !db.ExperienceReports.Any(r => r.PublishedEntryVersionId == a.PublishedEntryVersionId))
            .ToListAsync(TestContext.Current.CancellationToken);
        testResultNotes.ShouldNotBeEmpty();
        testResultNotes.ForEach(a => a.PurgeNote());

        using (db.BeginContentPurge())
        {
            await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
        }

        (await SnapshotAsync()).ShouldBe(before);
    }

    private async Task<PublishedDirectoryEntry[]> StoreAllKindsAsync()
    {
        PublishedDirectoryEntry[] all = [APublishedEntry().Build(), AVendorPublication().Build(), AnExperienceReport().Build()];
        foreach (var published in all)
        {
            await StoreAsync(published.Rows);
        }

        return all;
    }

    /// <summary>The first stored row of the version type named <paramref name="typeName"/>, tracked by <paramref name="db"/>.</summary>
    private static async Task<object> FirstRowAsync(DirectoryDbContext db, string typeName)
    {
        var type = DirectoryImmutabilityInterceptor.ImmutableTypes.Single(t => t.Name == typeName);
        var rows = (IQueryable<object>)db.GetType().GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!.MakeGenericMethod(type).Invoke(db, null)!;
        return await rows.FirstAsync(TestContext.Current.CancellationToken);
    }

    /// <summary>Every row of the version tables as text (<c>table|row</c>), sorted: what is compared before and after an attempt.</summary>
    private async Task<IReadOnlyList<string>> SnapshotAsync()
    {
        string[] tables =
        [
            "PublishedEntryVersions", "PublishedEntryAppTypes", "PublishedEntryUseCases", "PublishedAssessments",
            "PublishedTestEvidences", "ExperienceReports", "PublicationConsents",
        ];
        var rows = new List<string>();
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand($"SELECT t::text FROM directory.\"{table}\" t", connection);
            await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
            while (await reader.ReadAsync(TestContext.Current.CancellationToken))
            {
                rows.Add($"{table}|{reader.GetString(0)}");
            }
        }

        rows.Sort(StringComparer.Ordinal);
        return rows;
    }
}
