// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text.Json;
using API.ProcureAccess.Extensions;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Seeding;
using ProcureAccess.Modules.IdentityAccess;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Operations;

/// <summary>
/// The test directory (S7-24, TESTING §6.3) is seeded at startup with the test catalog release, only
/// in <c>Development</c> and <c>E2E</c> (SEC-06), through the identity resolver and the factory, and
/// a second start stores nothing again. Each test starts the API on a database of its own.
/// </summary>
public sealed class TestDirectorySeedTests(ApiFixture api) : IAsyncDisposable
{
    private static readonly string TestReleasesPath = Path.GetDirectoryName(TestReleaseFolders.PathOf(MiniCatalog.T1Version))!;

    private static readonly string[] ProfileNames =
    [
        TestDirectorySeedExtensions.InstitutionProfileName,
        TestDirectorySeedExtensions.IndividualProfileName,
        TestDirectorySeedExtensions.VendorProfileName,
        TestDirectorySeedExtensions.AuditorProfileName,
    ];

    private readonly string _connectionString = api.ConnectionStringForNewDatabase();

    [Theory(DisplayName = "INV:SEC-06 " + nameof(Startup_TestReleaseConfiguredOutsideDevelopmentAndE2E_SeedsNoDirectory))]
    [Trait("Invariant", "SEC-06")]
    [InlineData("Testing")]
    [InlineData("Staging")]
    [InlineData("Production")]
    public async Task Startup_TestReleaseConfiguredOutsideDevelopmentAndE2E_SeedsNoDirectory(string environment)
    {
        await StartApiAsync(environment);

        await using var directory = CreateDirectoryContext();
        (await directory.SoftwareProducts.CountAsync(Ct)).ShouldBe(0);
        (await directory.PublishedEntryVersions.CountAsync(Ct)).ShouldBe(0);
        await using var identity = CreateIdentityAccessContext();
        (await identity.ContributorProfiles.CountAsync(Ct)).ShouldBe(0);
    }

    /// <summary>
    /// Control for the theory above: the same settings do seed in Development and E2E, so the
    /// theory cannot pass merely because the settings never reached the API.
    /// </summary>
    [Theory]
    [InlineData("Development")]
    [InlineData(TestCatalogSeedExtensions.E2EEnvironmentName)]
    public async Task Startup_TestReleaseConfiguredInDevelopmentOrE2E_PublishesTheTestDirectory(string environment)
    {
        await StartApiAsync(environment);

        await using var directory = CreateDirectoryContext();
        (await directory.SoftwareProducts.CountAsync(Ct)).ShouldBe(TestDirectoryData.Products.Count);
        (await directory.PublishedEntries.CountAsync(Ct)).ShouldBe(TestDirectoryData.Products.Sum(p => p.Entries.Count));
        (await directory.PublishedEntryVersions.CountAsync(Ct))
            .ShouldBe(TestDirectoryData.Products.SelectMany(p => p.Entries).Sum(e => e.Versions.Count));
    }

    [Fact]
    public async Task Startup_WithoutTestRelease_SeedsNoDirectory()
    {
        await StartApiAsync("Development", withTestRelease: false);

        await using var directory = CreateDirectoryContext();
        (await directory.SoftwareProducts.CountAsync(Ct)).ShouldBe(0);
    }

    /// <summary>What S40 needs: both channels, all three origins, both test statuses, every evidence kind, on the test release.</summary>
    [Fact]
    public async Task Startup_E2E_EntriesOfBothChannelsAndAllOriginsOnTheTestRelease()
    {
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName);

        await using var directory = CreateDirectoryContext();
        var entries = await directory.PublishedEntries.AsNoTracking().ToListAsync(Ct);
        entries.Select(e => e.OriginKind).Distinct().Order().ShouldBe(Enum.GetValues<OriginKind>().Order());
        entries.ShouldAllBe(e => (e.Channel == Channel.VendorOrAuditor) == (e.OriginKind == OriginKind.VendorPublication));
        var withdrawnCount = TestDirectoryData.Products.SelectMany(p => p.Entries).Count(e => e.WithdrawnOn is not null);
        entries.ShouldAllBe(e => e.SourceCandidateProductId == null);
        entries.Count(e => e.State == EntryState.Withdrawn).ShouldBe(withdrawnCount);
        entries.Count(e => e.State == EntryState.Published).ShouldBe(entries.Count - withdrawnCount);

        var versions = await directory.PublishedEntryVersions.AsNoTracking()
            .Select(v => new { v.PublishedEntryId, v.VersionNumber, v.WasTested, v.CatalogReleaseVersion, v.PublishedAt })
            .ToListAsync(Ct);
        versions.ShouldAllBe(v => v.CatalogReleaseVersion == MiniCatalog.T1Version);
        var originOf = entries.ToDictionary(e => e.Id, e => e.OriginKind);
        versions.Where(v => originOf[v.PublishedEntryId] == OriginKind.DirectContribution).ShouldAllBe(v => v.WasTested == null);
        versions.Where(v => originOf[v.PublishedEntryId] != OriginKind.DirectContribution)
            .Select(v => v.WasTested).Distinct().Order().ShouldBe(new bool?[] { false, true });

        // The fixed past dates of the data, not the start time (decision S7-24 2 (a)).
        versions.Select(v => DateOnly.FromDateTime(v.PublishedAt.UtcDateTime)).Order()
            .ShouldBe(TestDirectoryData.Products.SelectMany(p => p.Entries).SelectMany(e => e.Versions).Select(v => v.PublishedOn).Order());

        // The republished entry shows its second version.
        var republished = versions.Where(v => v.VersionNumber == 2).ShouldHaveSingleItem();
        var current = entries.Single(e => e.Id == republished.PublishedEntryId).CurrentVersionId;
        (await directory.PublishedEntryVersions.SingleAsync(v => v.Id == current, Ct)).VersionNumber.ShouldBe(2);

        (await directory.PublishedTestEvidences.Select(e => e.TestKind).Distinct().ToListAsync(Ct)).Order()
            .ShouldBe(Enum.GetValues<TestKind>().Order());
        (await directory.PublishedAssessments.CountAsync(Ct)).ShouldBeGreaterThan(0);
        (await directory.ExperienceReports.CountAsync(Ct))
            .ShouldBe(entries.Count(e => e.OriginKind == OriginKind.DirectContribution));
    }

    /// <summary>
    /// S8-11: the withdrawn entry and the withdrawn report went through the directory's withdrawal —
    /// the date of the data, nothing deleted, the report's personal content purged on its version
    /// (PRV-10), the test result's content kept —, the product page shows neither, and a second
    /// start changes nothing of them.
    /// </summary>
    [Fact(DisplayName = "INV:SEC-06 INV:PRV-10 INV:MOD-04 " + nameof(Startup_E2E_SeedsAWithdrawnEntryAndAPurgedReportThroughTheWithdrawal))]
    [Trait("Invariant", "SEC-06")]
    [Trait("Invariant", "PRV-10")]
    [Trait("Invariant", "MOD-04")]
    public async Task Startup_E2E_SeedsAWithdrawnEntryAndAPurgedReportThroughTheWithdrawal()
    {
        await using var factory = CreateApi(TestCatalogSeedExtensions.E2EEnvironmentName);
        using var client = factory.CreateDefaultClient(IntegrationTest.BaseAddress);
        var data = TestDirectoryData.Products.SelectMany(p => p.Entries).Where(e => e.WithdrawnOn is not null).ToList();
        var withdrawnDays = data.Select(e => e.WithdrawnOn!.Value).Order().ToList();

        async Task<List<PublishedEntry>> WithdrawnAsync()
        {
            await using var context = CreateDirectoryContext();
            return await context.PublishedEntries.AsNoTracking().Where(e => e.State == EntryState.Withdrawn).OrderBy(e => e.WithdrawnAt).ToListAsync(Ct);
        }

        var withdrawn = await WithdrawnAsync();
        withdrawn.Select(e => DateOnly.FromDateTime(e.WithdrawnAt!.Value.UtcDateTime)).ShouldBe(withdrawnDays);
        withdrawn.Select(e => e.OriginKind).Order().ShouldBe(data.Select(e => e.Origin).Order());
        withdrawn.ShouldAllBe(e => e.CurrentVersionId != null);

        await using var directory = CreateDirectoryContext();
        var reportEntry = withdrawn.Single(e => e.OriginKind == OriginKind.DirectContribution);
        var reportVersion = await directory.PublishedEntryVersions.AsNoTracking()
            .Include(v => v.ExperienceReport).Include(v => v.Assessments)
            .SingleAsync(v => v.PublishedEntryId == reportEntry.Id, Ct);
        reportVersion.ExperienceReport.ShouldNotBeNull().ShouldSatisfyAllConditions(
            r => r.NarrativeDe.ShouldBeNull(),
            r => r.AssistiveTechnologyContext.ShouldBeNull(),
            r => r.ProductVersionUsed.ShouldBeNull(),
            r => r.ConsentTextVersion.ShouldBe(TestDirectoryData.ReportConsentTextVersion));
        reportVersion.Assessments.ShouldNotBeEmpty();
        reportVersion.Assessments.ShouldAllBe(a => a.EvidenceNote == null);
        var purged = data.Single(e => e.Origin == OriginKind.DirectContribution).Versions.Single().Report!;
        (await directory.ExperienceReports.CountAsync(r => r.NarrativeDe == purged.NarrativeDe, Ct)).ShouldBe(0);

        // The other reports keep what they say, and the withdrawn test result keeps its rows.
        (await directory.ExperienceReports.CountAsync(r => r.NarrativeDe == null, Ct)).ShouldBe(1);
        var resultEntry = withdrawn.Single(e => e.OriginKind != OriginKind.DirectContribution);
        (await directory.PublishedEntryVersions.Where(v => v.PublishedEntryId == resultEntry.Id).SelectMany(v => v.Assessments).CountAsync(Ct))
            .ShouldBeGreaterThan(0);

        // Neither shows on the product's page.
        var page = await client.GetStringAsync($"/api/v1/directory/products/{reportEntry.SoftwareProductId}/entries", Ct);
        page.ShouldNotContain(resultEntry.Id.ToString());
        page.ShouldNotContain(reportEntry.Id.ToString());
        page.ShouldNotContain(purged.NarrativeDe);

        // A second start withdraws nothing again: the dates stay.
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName);
        (await WithdrawnAsync()).Select(e => (e.Id, e.WithdrawnAt)).ShouldBe(withdrawn.Select(e => (e.Id, e.WithdrawnAt)));
    }

    /// <summary>
    /// What S41 needs (S7-27a): every seeded product has a page, and its statements can be projected —
    /// the profiles, the release and the assessed criteria the seeder published are all found.
    /// </summary>
    [Fact]
    public async Task Startup_E2E_EverySeededProductHasItsPageWithEveryStatement()
    {
        await using var factory = CreateApi(TestCatalogSeedExtensions.E2EEnvironmentName);
        using var client = factory.CreateDefaultClient(IntegrationTest.BaseAddress);
        await using var directory = CreateDirectoryContext();
        // The visible ones: a withdrawn entry shows nowhere (S8-11).
        // A merged duplicate has no page of its own: its entries are its target's (S8-22b).
        var targetOf = await directory.SoftwareProducts.AsNoTracking().ToDictionaryAsync(p => p.Id, p => p.MergedIntoId ?? p.Id, Ct);
        var entriesOf = (await directory.PublishedEntries.AsNoTracking().Where(e => e.State != EntryState.Withdrawn).ToListAsync(Ct))
            .ToLookup(e => targetOf[e.SoftwareProductId]);
        entriesOf.Count.ShouldBe(TestDirectoryData.Products.Count(p => p.MergedInto is null));

        foreach (var product in entriesOf)
        {
            using var header = await client.GetAsync($"/api/v1/directory/products/{product.Key}", Ct);
            using var response = await client.GetAsync($"/api/v1/directory/products/{product.Key}/entries", Ct);
            var body = await response.Content.ReadAsStringAsync(Ct);

            header.StatusCode.ShouldBe(HttpStatusCode.OK);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, body);
            using var json = JsonDocument.Parse(body);
            json.RootElement.GetProperty("entries").GetArrayLength()
                .ShouldBe(product.Count(e => e.OriginKind != OriginKind.DirectContribution));
            json.RootElement.GetProperty("experienceReports").GetArrayLength()
                .ShouldBe(product.Count(e => e.OriginKind == OriginKind.DirectContribution));
        }
    }

    /// <summary>
    /// The merged product of the data (S8-22b): stored as a duplicate of its target, listed
    /// nowhere, its address answers the target, and the target shows the entries of both.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Startup_E2E_SeedsAMergedProductWhoseEntriesShowUnderItsTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Startup_E2E_SeedsAMergedProductWhoseEntriesShowUnderItsTarget()
    {
        await using var factory = CreateApi(TestCatalogSeedExtensions.E2EEnvironmentName);
        using var client = factory.CreateDefaultClient(IntegrationTest.BaseAddress);
        await using var directory = CreateDirectoryContext();
        var data = TestDirectoryData.Products.Single(p => p.MergedInto is not null);
        var duplicate = await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Name == data.Name, Ct);
        var target = await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Name == data.MergedInto!.Value.Name, Ct);

        duplicate.MergedIntoId.ShouldBe(target.Id);
        target.MergedIntoId.ShouldBeNull();
        (await directory.PublishedEntries.CountAsync(e => e.SoftwareProductId == duplicate.Id, Ct)).ShouldBe(data.Entries.Count);
        // The seeder is no administrator: it writes no log row.
        (await directory.AdministrationLog.CountAsync(Ct)).ShouldBe(0);

        using var search = JsonDocument.Parse(await client.GetStringAsync("/api/v1/directory/products?q=fortbildung", Ct));
        var listed = search.RootElement.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetGuid()).ToList();
        listed.ShouldContain(target.Id);
        listed.ShouldNotContain(duplicate.Id);
        using var entries = JsonDocument.Parse(await client.GetStringAsync($"/api/v1/directory/products/{duplicate.Id}/entries", Ct));
        entries.RootElement.GetProperty("product").GetProperty("id").GetGuid().ShouldBe(target.Id);
        entries.RootElement.GetProperty("entries").GetArrayLength().ShouldBe(
            data.Entries.Count + TestDirectoryData.Products.Single(p => p.Name == target.Name).Entries.Count);
    }

    /// <summary>Four profiles, one per kind, linked to no user (decision S7-24 3 (a)); the entries are published under them.</summary>
    [Fact]
    public async Task Startup_E2E_PublishesUnderFourProfilesWithoutUser()
    {
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName);

        await using var identity = CreateIdentityAccessContext();
        var profiles = await identity.ContributorProfiles.AsNoTracking().ToListAsync(Ct);
        profiles.Select(p => p.DisplayName).Order().ShouldBe(ProfileNames.Order());
        profiles.Select(p => p.Kind).Order().ShouldBe(Enum.GetValues<ContributorKind>().Order());
        (await identity.UserContributorLinks.CountAsync(Ct)).ShouldBe(0);

        await using var directory = CreateDirectoryContext();
        var kindOf = profiles.ToDictionary(p => p.Id, p => p.Kind);
        var entries = await directory.PublishedEntries.AsNoTracking().ToListAsync(Ct);
        entries.ShouldAllBe(e => kindOf.ContainsKey(e.ContributorProfileId));
        foreach (var entry in entries)
        {
            var expected = entry.OriginKind switch
            {
                OriginKind.WorkspacePublication => [ContributorKind.Institution],
                OriginKind.DirectContribution => [ContributorKind.Individual],
                _ => new[] { ContributorKind.Vendor, ContributorKind.Auditor },
            };
            expected.ShouldContain(kindOf[entry.ContributorProfileId]);
        }
    }

    /// <summary>A second start replays every version (PUB-06) and finds every product and profile again (TESTING §6.3: idempotent).</summary>
    [Fact]
    public async Task Startup_TestDirectoryStoredAlready_StoresNothingAgain()
    {
        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName);
        var first = await SnapshotAsync();

        await StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName);

        var second = await SnapshotAsync();
        second.Products.ShouldBe(first.Products);
        second.Versions.ShouldBe(first.Versions);
        second.Profiles.ShouldBe(first.Profiles);
    }

    /// <summary>
    /// Storing nothing again could also be a conflict for every version (an unstable hash): the
    /// seeder run once more on the started API answers every version as a replay.
    /// </summary>
    [Fact]
    public async Task Seed_SecondRun_ReplaysEveryVersionWithoutConflict()
    {
        await using var factory = CreateApi(TestCatalogSeedExtensions.E2EEnvironmentName);
        var profiles = await IdentityAccessModule.SeedTestContributorProfilesAsync(
            factory.Services,
            TestDirectorySeedExtensions.InstitutionProfileName,
            TestDirectorySeedExtensions.IndividualProfileName,
            TestDirectorySeedExtensions.VendorProfileName,
            TestDirectorySeedExtensions.AuditorProfileName,
            Ct);

        var outcomes = await DirectoryModule.SeedTestEntriesAsync(factory.Services, MiniCatalog.T1Version, profiles, Ct);

        outcomes.ShouldBe(new Dictionary<PublicationOutcome, int>
        {
            [PublicationOutcome.Replayed] = TestDirectoryData.Products.SelectMany(p => p.Entries).Sum(e => e.Versions.Count),
        });
    }

    /// <summary>
    /// A profile of a seeded name that belongs to a user is someone's pseudonym: the seeder does not
    /// publish under it and the start stops.
    /// </summary>
    [Fact]
    public async Task Startup_SeededProfileNameTakenByAUser_StopsTheStart()
    {
        await StartApiAsync("Testing"); // migrates the database, seeds nothing
        await using (var identity = CreateIdentityAccessContext())
        {
            var user = TestAccounts.WithId("taken-profile-user");
            identity.Users.Add(user);
            var profile = ContributorProfile.Create(TestDirectorySeedExtensions.VendorProfileName, ContributorKind.Vendor, api.Clock.GetUtcNow());
            identity.ContributorProfiles.Add(profile);
            identity.UserContributorLinks.Add(UserContributorLink.Create(user.Id, profile));
            await identity.SaveChangesAsync(Ct);
        }

        var start = () => StartApiAsync(TestCatalogSeedExtensions.E2EEnvironmentName);

        (await Should.ThrowAsync<InvalidOperationException>(start)).Message.ShouldContain(TestDirectorySeedExtensions.VendorProfileName);
        await using var directory = CreateDirectoryContext();
        (await directory.PublishedEntryVersions.CountAsync(Ct)).ShouldBe(0);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<(List<Guid> Products, List<Guid> Versions, List<Guid> Profiles)> SnapshotAsync()
    {
        await using var directory = CreateDirectoryContext();
        await using var identity = CreateIdentityAccessContext();
        return (
            await directory.SoftwareProducts.Select(p => p.Id).Order().ToListAsync(Ct),
            await directory.PublishedEntryVersions.Select(v => v.Id).Order().ToListAsync(Ct),
            await identity.ContributorProfiles.Select(p => p.Id).Order().ToListAsync(Ct));
    }

    /// <summary>Starts the API (Program.cs runs up to <c>app.Run()</c>) and stops it again.</summary>
    private async Task StartApiAsync(string environment, bool withTestRelease = true)
    {
        await using var factory = CreateApi(environment, withTestRelease);
        _ = factory.Services; // builds the host, which runs the startup code
    }

    private ProcureAccessApiFactory CreateApi(string environment, bool withTestRelease = true) => new(
        _connectionString,
        api.Clock,
        environment,
        new Dictionary<string, string?>
        {
            [TestCatalogSeedExtensions.PathKey] = withTestRelease ? TestReleasesPath : string.Empty,
            [TestCatalogSeedExtensions.VersionKey] = withTestRelease ? MiniCatalog.T1Version : string.Empty,
            ["RebuildDatabase"] = "false",
        });

    private DirectoryDbContext CreateDirectoryContext() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(_connectionString).Options);

    private IdentityAccessDbContext CreateIdentityAccessContext() =>
        new(new DbContextOptionsBuilder<IdentityAccessDbContext>().UseNpgsql(_connectionString).Options, FixedOrganizationContext.None);

    public async ValueTask DisposeAsync()
    {
        await using var db = CreateDirectoryContext();
        await db.Database.EnsureDeletedAsync();
    }
}
