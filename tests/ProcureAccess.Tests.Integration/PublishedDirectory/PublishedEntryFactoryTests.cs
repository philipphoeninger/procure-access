// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <see cref="PublishedEntryFactory"/> against PostgreSQL (ARCHITECTURE §4.3, §5.5, §7.1; S7-22):
/// what it stores for the three origin kinds, the replay of a request id (PUB-06), the
/// republication, and that a refused request leaves nothing behind. The factory is resolved from
/// the application's services, as a write path will get it.
/// </summary>
public sealed class PublishedEntryFactoryTests(ApiFixture api) : IntegrationTest(api)
{
    public static TheoryData<OriginKind> AllOrigins => [.. PublicationRequests.OriginKinds];

    [Theory(DisplayName = "INV:PUB-02 " + nameof(Publish_ValidRequestOfEveryOrigin_StoresEntryAndVersionAsRequested))]
    [Trait("Invariant", "PUB-02")]
    [MemberData(nameof(AllOrigins))]
    public async Task Publish_ValidRequestOfEveryOrigin_StoresEntryAndVersionAsRequested(OriginKind origin)
    {
        var product = await StoredProductAsync();
        var request = PublicationRequests.Of(origin, product.Id);

        var result = await PublishAsync(request);

        result.Outcome.ShouldBe(PublicationOutcome.Published);
        result.VersionNumber.ShouldBe(1);
        result.Errors.ShouldBeEmpty();
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        var entry = await db.PublishedEntries.AsNoTracking().SingleAsync(e => e.Id == result.PublishedEntryId, Cancellation);
        var version = await db.PublishedEntryVersions.AsNoTracking()
            .Include(v => v.AppTypes).Include(v => v.UseCases).Include(v => v.Assessments).Include(v => v.TestEvidences)
            .Include(v => v.ExperienceReport).Include(v => v.Consent)
            .AsSplitQuery()
            .SingleAsync(v => v.Id == result.PublishedEntryVersionId, Cancellation);

        entry.ShouldSatisfyAllConditions(
            e => e.SoftwareProductId.ShouldBe(product.Id),
            e => e.OriginKind.ShouldBe(origin),
            e => e.Channel.ShouldBe(origin == OriginKind.VendorPublication ? Channel.VendorOrAuditor : Channel.Independent),
            e => e.ContributorProfileId.ShouldBe(request.ContributorProfileId),
            e => e.SourceCandidateProductId.ShouldBe(request.SourceCandidateProductId),
            e => e.State.ShouldBe(EntryState.Published),
            e => e.FirstPublishedAt.ShouldBe(Clock.GetUtcNow()),
            // Open point 2 of S7-21: an entry the factory stores always names its current version.
            e => e.CurrentVersionId.ShouldBe(version.Id));
        version.ShouldSatisfyAllConditions(
            v => v.PublishedEntryId.ShouldBe(entry.Id),
            v => v.PublishedAt.ShouldBe(Clock.GetUtcNow()),
            v => v.CatalogReleaseVersion.ShouldBe(request.CatalogReleaseVersion),
            v => v.WasTested.ShouldBe(request.WasTested),
            v => v.AppTypes.Select(a => a.AppTypeKey).ShouldBe(request.AppTypeKeys, ignoreOrder: true),
            v => v.UseCases.Select(u => u.UseCaseTemplateKey).ShouldBe(request.UseCaseTemplateKeys, ignoreOrder: true),
            v => v.TestEvidences.Count.ShouldBe(request.TestEvidences.Count),
            v => (v.Consent is not null).ShouldBe(origin == OriginKind.VendorPublication),
            v => (v.ExperienceReport is not null).ShouldBe(origin == OriginKind.DirectContribution),
            // PUB-12: the scope in full for a test result, the assessed criteria for a report.
            v => v.Assessments.Count.ShouldBe(origin == OriginKind.DirectContribution ? request.Assessments.Count : request.Scope!.Count));
    }

    [Fact(DisplayName = "INV:SIG-03 " + nameof(StoredVersions_OfTestResultEntries_AlwaysHaveADefiniteTestStatus))]
    [Trait("Invariant", "SIG-03")]
    public async Task StoredVersions_OfTestResultEntries_AlwaysHaveADefiniteTestStatus()
    {
        await Api.ResetDatabaseAsync();
        var product = await StoredProductAsync();
        foreach (var origin in PublicationRequests.OriginKinds)
        {
            var request = PublicationRequests.Of(origin, product.Id);
            (await PublishAsync(request)).Outcome.ShouldBe(PublicationOutcome.Published);
            if (origin != OriginKind.DirectContribution)
            {
                (await PublishAsync((request with { WasTested = false, TestEvidences = [] }).AsNewRequest())).Outcome
                    .ShouldBe(PublicationOutcome.Published);

                // Without „Ja“ or „Nein“ nothing is stored.
                var refused = await PublishAsync((request with { WasTested = null, TestEvidences = [] }).AsNewRequest());
                refused.Outcome.ShouldBe(PublicationOutcome.Rejected);
                refused.Errors.ShouldBe([new PublicationError(PublicationRule.TestStatusRequired, "wasTested")]);
                refused.PublishedEntryId.ShouldBeNull();
            }
        }

        (await CountAsync("""SELECT count(*) FROM directory."PublishedEntries" """)).ShouldBe(5);
        (await CountAsync("""SELECT count(*) FROM directory."PublishedEntryVersions" """)).ShouldBe(5);
        // The rule spans two tables, so it is asked of the stored rows (C66).
        (await CountAsync("""
            SELECT count(*) FROM directory."PublishedEntryVersions" v
            JOIN directory."PublishedEntries" e ON e."Id" = v."PublishedEntryId"
            WHERE (e."OriginKind" <> 'DirectContribution') = (v."WasTested" IS NULL)
            """)).ShouldBe(0);
        (await CountAsync("""SELECT count(*) FROM directory."PublishedEntries" WHERE "CurrentVersionId" IS NULL""")).ShouldBe(0);
    }

    [Theory(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestIdAgain_ReturnsTheFirstResultOrAConflict))]
    [Trait("Invariant", "PUB-06")]
    [MemberData(nameof(AllOrigins))]
    public async Task Publish_SameRequestIdAgain_ReturnsTheFirstResultOrAConflict(OriginKind origin)
    {
        var product = await StoredProductAsync();
        var request = PublicationRequests.Of(origin, product.Id);
        var first = await PublishAsync(request);
        first.Outcome.ShouldBe(PublicationOutcome.Published);

        // The same id with the same hash: the original result, no second version.
        var replayed = await PublishAsync(request);
        replayed.ShouldBe(first with { Outcome = PublicationOutcome.Replayed });

        // The same id with another hash is another request: a conflict, whatever it contains.
        var other = await PublishAsync(request with { RequestHash = PublicationRequests.HashOf(Guid.NewGuid()) });
        other.Outcome.ShouldBe(PublicationOutcome.RequestConflict);
        other.PublishedEntryId.ShouldBeNull();

        (await VersionCountAsync(first.PublishedEntryId!.Value)).ShouldBe(1);
    }

    [Fact(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestTwiceAtOnce_StoresOneVersionAndAnswersBothWithIt))]
    [Trait("Invariant", "PUB-06")]
    public async Task Publish_SameRequestTwiceAtOnce_StoresOneVersionAndAnswersBothWithIt()
    {
        var product = await StoredProductAsync();
        for (var round = 0; round < 5; round++)
        {
            var request = PublicationRequests.VendorPublication(product.Id);

            var results = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() => PublishAsync(request), Cancellation)));

            results.Count(r => r.Outcome == PublicationOutcome.Published).ShouldBe(1);
            results.Count(r => r.Outcome == PublicationOutcome.Replayed).ShouldBe(3);
            results.Select(r => r.PublishedEntryVersionId).Distinct().Count().ShouldBe(1);
            (await CountAsync(
                """SELECT count(*) FROM directory."PublishedEntryVersions" WHERE "ClientRequestId" = @id""",
                ("id", request.ClientRequestId))).ShouldBe(1);
        }
    }

    [Fact(DisplayName = "INV:PUB-06 " + nameof(ClientRequestId_Schema_IsUniqueOnItsOwn))]
    [Trait("Invariant", "PUB-06")]
    public async Task ClientRequestId_Schema_IsUniqueOnItsOwn() =>
        (await CountAsync(
            """
            SELECT count(*) FROM pg_indexes
            WHERE schemaname = 'directory' AND indexname = @name
              AND indexdef LIKE 'CREATE UNIQUE INDEX%("ClientRequestId")'
            """,
            ("name", PublishedEntryFactory.ClientRequestIdIndex))).ShouldBe(1);

    [Theory]
    [MemberData(nameof(AllOrigins))]
    public async Task Publish_Republication_AddsTheNextVersionAndMovesTheEntry(OriginKind origin)
    {
        var product = await StoredProductAsync();
        var request = PublicationRequests.Of(origin, product.Id);
        var first = await PublishAsync(request);
        var firstRows = await VersionRowsAsync(first.PublishedEntryVersionId!.Value);
        Clock.Advance(TimeSpan.FromDays(2));

        var second = await PublishAsync((request with { RepublishedEntryId = first.PublishedEntryId, AppTypeKeys = ["web"] }).AsNewRequest());

        second.Outcome.ShouldBe(PublicationOutcome.Published);
        second.PublishedEntryId.ShouldBe(first.PublishedEntryId);
        second.PublishedEntryVersionId.ShouldNotBe(first.PublishedEntryVersionId);
        second.VersionNumber.ShouldBe(2);
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var entry = await scope.ServiceProvider.GetRequiredService<DirectoryDbContext>().PublishedEntries.AsNoTracking()
            .SingleAsync(e => e.Id == first.PublishedEntryId, Cancellation);
        entry.CurrentVersionId.ShouldBe(second.PublishedEntryVersionId);
        entry.FirstPublishedAt.ShouldBe(Clock.GetUtcNow() - TimeSpan.FromDays(2));
        entry.State.ShouldBe(EntryState.Published);
        // The first version is what it was (PUB-13).
        (await VersionRowsAsync(first.PublishedEntryVersionId!.Value)).ShouldBe(firstRows);
    }

    [Fact]
    public async Task Publish_RepublicationThatIsNotAllowed_IsRejectedAndStoresNothing()
    {
        var product = await StoredProductAsync();
        var request = PublicationRequests.WorkspacePublication(product.Id);
        var first = await PublishAsync(request);
        var again = request with { RepublishedEntryId = first.PublishedEntryId };

        (await PublishAsync((again with { ContributorProfileId = Guid.NewGuid() }).AsNewRequest())).Errors
            .ShouldBe([new PublicationError(PublicationRule.EntryOfAnotherProfile, "contributorProfileId")]);
        (await PublishAsync((again with { RepublishedEntryId = Guid.NewGuid() }).AsNewRequest())).Errors
            .ShouldBe([new PublicationError(PublicationRule.EntryUnknown, "republishedEntryId")]);
        (await PublishAsync((request with { SoftwareProductId = Guid.NewGuid() }).AsNewRequest())).Errors
            .ShouldBe([new PublicationError(PublicationRule.ProductUnknown, "softwareProductId")]);

        (await VersionCountAsync(first.PublishedEntryId!.Value)).ShouldBe(1);
    }

    [Fact]
    public async Task Publish_ProductAddedByTheCaller_IsSavedWithTheEntryAndNotAfterAReplay()
    {
        // As the identity resolver will do it (S7-23): a new product in the context, saved by the factory.
        SoftwareProduct product = ASoftwareProduct().Named("Neues Produkt");
        var request = PublicationRequests.VendorPublication(product.Id);
        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<DirectoryDbContext>().Add(product);
            var result = await scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>().PublishAsync(request, Cancellation);
            result.Outcome.ShouldBe(PublicationOutcome.Published);
        }

        (await CountAsync("""SELECT count(*) FROM directory."SoftwareProducts" WHERE "Id" = @id""", ("id", product.Id))).ShouldBe(1);

        // The replay answers before anything is saved: a product the caller created again stays unsaved.
        SoftwareProduct duplicate = ASoftwareProduct().Named("Neues Produkt");
        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<DirectoryDbContext>().Add(duplicate);
            var result = await scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>().PublishAsync(request, Cancellation);
            result.Outcome.ShouldBe(PublicationOutcome.Replayed);
        }

        (await CountAsync("""SELECT count(*) FROM directory."SoftwareProducts" WHERE "Id" = @id""", ("id", duplicate.Id))).ShouldBe(0);
    }

    [Fact(DisplayName = "INV:PUB-10 " + nameof(StoredEntry_IdentityChangedOrDeleted_IsRefusedByTheContext))]
    [Trait("Invariant", "PUB-10")]
    public async Task StoredEntry_IdentityChangedOrDeleted_IsRefusedByTheContext()
    {
        var product = await StoredProductAsync();
        var published = await PublishAsync(PublicationRequests.WorkspacePublication(product.Id));

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        var entry = await db.PublishedEntries.SingleAsync(e => e.Id == published.PublishedEntryId, Cancellation);
        db.Entry(entry).Property(e => e.Channel).CurrentValue = Channel.VendorOrAuditor;
        db.Entry(entry).Property(e => e.OriginKind).CurrentValue = OriginKind.VendorPublication;

        (await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(Cancellation))).Message.ShouldContain("Channel");

        db.ChangeTracker.Clear();
        db.Remove(await db.PublishedEntries.SingleAsync(e => e.Id == published.PublishedEntryId, Cancellation));
        await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(Cancellation));
        (await CountAsync(
            """SELECT count(*) FROM directory."PublishedEntries" WHERE "Id" = @id AND "Channel" = 'Independent'""",
            ("id", published.PublishedEntryId!.Value))).ShouldBe(1);
    }

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private async Task<SoftwareProduct> StoredProductAsync()
    {
        SoftwareProduct product = ASoftwareProduct();
        await StoreAsync(product);
        return product;
    }

    /// <summary>One publication in a scope of its own, as one request of a write path.</summary>
    private async Task<PublicationResult> PublishAsync(PublicationRequest request)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>().PublishAsync(request, Cancellation);
    }

    private Task<long> VersionCountAsync(Guid entryId) => CountAsync(
        """SELECT count(*) FROM directory."PublishedEntryVersions" WHERE "PublishedEntryId" = @id""", ("id", entryId));

    private async Task<long> CountAsync(string sql, params (string Name, object Value)[] parameters)
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var command = new NpgsqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        return (long)(await command.ExecuteScalarAsync(Cancellation))!;
    }

    /// <summary>The version and every child row of it as text, sorted.</summary>
    private async Task<IReadOnlyList<string>> VersionRowsAsync(Guid versionId)
    {
        (string Table, string Key)[] tables =
        [
            ("PublishedEntryVersions", "Id"), ("PublishedEntryAppTypes", "PublishedEntryVersionId"),
            ("PublishedEntryUseCases", "PublishedEntryVersionId"), ("PublishedAssessments", "PublishedEntryVersionId"),
            ("PublishedTestEvidences", "PublishedEntryVersionId"), ("ExperienceReports", "PublishedEntryVersionId"),
            ("PublicationConsents", "PublishedEntryVersionId"),
        ];
        var rows = new List<string>();
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        foreach (var (table, key) in tables)
        {
            await using var command = new NpgsqlCommand($"SELECT t::text FROM directory.\"{table}\" t WHERE t.\"{key}\" = @id", connection);
            command.Parameters.AddWithValue("id", versionId);
            await using var reader = await command.ExecuteReaderAsync(Cancellation);
            while (await reader.ReadAsync(Cancellation))
            {
                rows.Add($"{table}|{reader.GetString(0)}");
            }
        }

        rows.Sort(StringComparer.Ordinal);
        rows.ShouldNotBeEmpty();
        return rows;
    }
}
