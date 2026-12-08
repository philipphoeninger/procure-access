// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Persistence.Configurations;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;
using Fulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <c>DELETE /api/v1/directory/entries/{id}</c> against PostgreSQL (S8-11; ARCHITECTURE §5.5, §7.2;
/// SPEC R-PUB-08, R-CTR-06, §8.21): who may withdraw an entry of each kind (TEN-10), that nothing
/// is deleted (MOD-04), that a withdrawn entry is never published again (MOD-06), that the
/// withdrawal of an experience report purges its personal content on every version and leaves a
/// tombstone (PRV-10), that a withdrawal and a republication of one entry never interleave (the
/// row lock, sprint 08 risk R3), and that the public reads show nothing of a withdrawn entry.
/// </summary>
/// <remarks>
/// The Tenants fixture with its accounts, and four contributor profiles: the institution's is
/// linked to Owner A, the vendor's to Owner B, the individual's to the user without organisation,
/// the auditor's to nobody. Entries are stored through the builders; where a test is about the
/// factory, through the factory. Flow B's own path (a new entry after a withdrawal, the candidate
/// view) is in <c>CandidatePublicationTests</c>, the matrix row in <c>AuthorizationMatrixTests</c>.
/// </remarks>
public sealed class EntryWithdrawalTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Marker = "SENTINEL-";
    private const string ProductsPath = "/api/v1/directory/products";
    private const string Anonymous = "anonymous";

    private Tenants _tenants = null!;
    private ContributorProfile _institution = null!;
    private ContributorProfile _individual = null!;
    private ContributorProfile _vendor = null!;
    private ContributorProfile _auditor = null!;
    private IReadOnlyList<CatalogCriterionTitle> _requirements = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        var now = Clock.GetUtcNow();
        _tenants = Tenants.Build(now);
        // The accounts first: organisations, memberships and profile links reference them (S6-10b).
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: true))]);
        await StoreAsync(_tenants.Entities);
        _institution = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        _individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        _vendor = ContributorProfile.Create("Beispiel Software", ContributorKind.Vendor, now);
        _auditor = ContributorProfile.Create("Prüfstelle Nord", ContributorKind.Auditor, now);
        await StoreAsync(
            _institution,
            _individual,
            _vendor,
            _auditor,
            UserContributorLink.Create(TestUsers.OwnerA.Id, _institution),
            UserContributorLink.Create(TestUsers.OwnerB.Id, _vendor),
            UserContributorLink.Create(TestUsers.Member.Id, _individual));

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T1Version, Cancellation);
        _requirements = [.. titles.ShouldNotBeNull().Where(c => c.Kind == CriterionKind.Requirement)];
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- TEN-10: who may withdraw -------------------------------------------------------------

    /// <summary>
    /// An entry published from a project of A under the institution's profile (Owner A): the
    /// profile's user, and an Editor or Owner of the organisation also without the profile
    /// (PUB-15, R-PUB-07); a Reader 403; everyone else the 404 of an unknown entry.
    /// </summary>
    [Theory(DisplayName = "INV:TEN-10 INV:PUB-15 " + nameof(Withdraw_EntryOfAProject_ProfileUserEditorAndOwnerMay_Reader403_Others404))]
    [Trait("Invariant", "TEN-10")]
    [Trait("Invariant", "PUB-15")]
    [InlineData("owner-a", HttpStatusCode.NoContent)]
    [InlineData("editor-a", HttpStatusCode.NoContent)]
    [InlineData("reader-a", HttpStatusCode.Forbidden)]
    [InlineData("owner-b", HttpStatusCode.NotFound)]
    [InlineData("editor-b", HttpStatusCode.NotFound)]
    [InlineData("member", HttpStatusCode.NotFound)]
    [InlineData(Anonymous, HttpStatusCode.Unauthorized)]
    public async Task Withdraw_EntryOfAProject_ProfileUserEditorAndOwnerMay_Reader403_Others404(string userName, HttpStatusCode expected)
    {
        var candidate = await CandidateOfAAsync();
        var published = Workspace().FromCandidate(candidate.Id).Build();
        await StoreAsync(published.Rows);
        using var client = ClientOf(userName);

        using var response = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);

        response.StatusCode.ShouldBe(expected);
        var entry = await EntryAsync(published.Entry.Id);
        if (expected == HttpStatusCode.NoContent)
        {
            entry.State.ShouldBe(EntryState.Withdrawn);
            entry.WithdrawnAt.ShouldBe(Clock.GetUtcNow());
        }
        else
        {
            entry.State.ShouldBe(EntryState.Published);
            entry.WithdrawnAt.ShouldBeNull();
        }
    }

    /// <summary>
    /// The profile's user withdraws an entry of the project also without any role in it: here the
    /// profile of the vendor (Owner B, no member of A) published from A's candidate.
    /// </summary>
    [Fact(DisplayName = "INV:TEN-10 " + nameof(Withdraw_EntryOfAProject_ByTheProfilesUserOutsideTheOrganisation_IsWithdrawn))]
    [Trait("Invariant", "TEN-10")]
    public async Task Withdraw_EntryOfAProject_ByTheProfilesUserOutsideTheOrganisation_IsWithdrawn()
    {
        var candidate = await CandidateOfAAsync();
        var published = APublishedEntry().PublishedBy(_vendor.Id).FromCandidate(candidate.Id).Build();
        await StoreAsync(published.Rows);
        using var client = CreateClient(TestUsers.OwnerB);

        using var response = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Withdrawn);
    }

    /// <summary>
    /// R-CAN-09: once the candidate is removed, only the publishing profile is left — whether the
    /// entry has forgotten its candidate or still names one that no longer exists.
    /// </summary>
    [Theory(DisplayName = "INV:TEN-10 " + nameof(Withdraw_EntryOfARemovedCandidate_OnlyTheProfilesUser))]
    [Trait("Invariant", "TEN-10")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Withdraw_EntryOfARemovedCandidate_OnlyTheProfilesUser(bool forgotten)
    {
        var published = (forgotten ? Workspace() : Workspace().FromCandidate(Guid.NewGuid())).Build();
        await StoreAsync(published.Rows);
        using var editor = CreateClient(TestUsers.EditorA);
        using var owner = CreateClient(TestUsers.OwnerA);

        using var refused = await editor.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);
        refused.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published);

        using var response = await owner.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Withdrawn);
    }

    /// <summary>
    /// A vendor's test result and an experience report have no organisation: only the user of
    /// their profile withdraws them, whatever role somebody else has anywhere.
    /// </summary>
    [Theory(DisplayName = "INV:TEN-10 " + nameof(Withdraw_VendorEntryOrReport_OnlyTheProfilesUser))]
    [Trait("Invariant", "TEN-10")]
    [InlineData(nameof(OriginKind.VendorPublication), "owner-b", HttpStatusCode.NoContent)]
    [InlineData(nameof(OriginKind.VendorPublication), "owner-a", HttpStatusCode.NotFound)]
    [InlineData(nameof(OriginKind.VendorPublication), "member", HttpStatusCode.NotFound)]
    [InlineData(nameof(OriginKind.VendorPublication), Anonymous, HttpStatusCode.Unauthorized)]
    [InlineData(nameof(OriginKind.DirectContribution), "member", HttpStatusCode.NoContent)]
    [InlineData(nameof(OriginKind.DirectContribution), "owner-a", HttpStatusCode.NotFound)]
    [InlineData(nameof(OriginKind.DirectContribution), "owner-b", HttpStatusCode.NotFound)]
    [InlineData(nameof(OriginKind.DirectContribution), Anonymous, HttpStatusCode.Unauthorized)]
    public async Task Withdraw_VendorEntryOrReport_OnlyTheProfilesUser(string originName, string userName, HttpStatusCode expected)
    {
        var published = Of(Enum.Parse<OriginKind>(originName)).Build();
        await StoreAsync(published.Rows);
        using var client = ClientOf(userName);

        using var response = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);

        response.StatusCode.ShouldBe(expected);
        (await EntryAsync(published.Entry.Id)).State
            .ShouldBe(expected == HttpStatusCode.NoContent ? EntryState.Withdrawn : EntryState.Published);
    }

    /// <summary>An entry under a profile that has no user (the auditor's) is nobody's to withdraw.</summary>
    [Fact(DisplayName = "INV:TEN-10 " + nameof(Withdraw_EntryOfAProfileWithoutUser_Returns404ForEveryone))]
    [Trait("Invariant", "TEN-10")]
    public async Task Withdraw_EntryOfAProfileWithoutUser_Returns404ForEveryone()
    {
        var published = AVendorPublication().PublishedBy(_auditor.Id).Build();
        await StoreAsync(published.Rows);

        foreach (var user in new[] { TestUsers.OwnerA, TestUsers.OwnerB, TestUsers.Member })
        {
            using var client = CreateClient(user);
            using var response = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.NotFound, user.Name);
        }

        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published);
    }

    /// <summary>Somebody else's entry answers exactly as an entry that does not exist: which it is would say whose it is (PRV-04).</summary>
    [Fact(DisplayName = "INV:TEN-10 INV:PRV-04 " + nameof(Withdraw_ForeignEntryAndUnknownEntry_AnswerTheSame404))]
    [Trait("Invariant", "TEN-10")]
    [Trait("Invariant", "PRV-04")]
    public async Task Withdraw_ForeignEntryAndUnknownEntry_AnswerTheSame404()
    {
        var published = Report().Build();
        await StoreAsync(published.Rows);
        using var client = CreateClient(TestUsers.OwnerA);

        using var foreign = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);
        using var unknown = await client.DeleteAsync(EntryPath(Guid.NewGuid()), Cancellation);

        foreign.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        unknown.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var first = await ProblemFieldsAsync(foreign);
        first.ShouldBe(await ProblemFieldsAsync(unknown));
        first["type"].ShouldEndWith($"/{ProblemTypes.NotFound}");
    }

    // ---- MOD-04: nothing is deleted ---------------------------------------------------------------

    /// <summary>
    /// Every row is still there; of a test-result entry nothing changed but the entry's state and
    /// its date — its notes too, which no purge may touch (PRV-10, PUB-13).
    /// </summary>
    [Theory(DisplayName = "INV:MOD-04 INV:PRV-10 " + nameof(Withdraw_EntryOfEveryKind_DeletesNoRow_AndATestResultKeepsItsContent))]
    [Trait("Invariant", "MOD-04")]
    [Trait("Invariant", "PRV-10")]
    [InlineData(nameof(OriginKind.WorkspacePublication))]
    [InlineData(nameof(OriginKind.VendorPublication))]
    [InlineData(nameof(OriginKind.DirectContribution))]
    public async Task Withdraw_EntryOfEveryKind_DeletesNoRow_AndATestResultKeepsItsContent(string originName)
    {
        var origin = Enum.Parse<OriginKind>(originName);
        var published = Of(origin).WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier, "Dialog nicht erreichbar.").Build();
        await StoreAsync(published.Rows);
        var rowsBefore = await RowCountsAsync();
        var valuesBefore = await DirectoryValuesAsync();
        using var client = CreateClient(UserOf(origin));

        using var response = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await RowCountsAsync()).ShouldBe(rowsBefore);
        var entry = await EntryAsync(published.Entry.Id);
        entry.ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(EntryState.Withdrawn),
            e => e.WithdrawnAt.ShouldBe(Clock.GetUtcNow()),
            e => e.CurrentVersionId.ShouldBe(published.Version.Id),
            e => e.ContributorProfileId.ShouldBe(published.Entry.ContributorProfileId),
            e => e.FirstPublishedAt.ShouldBe(published.Entry.FirstPublishedAt));
        if (origin != OriginKind.DirectContribution)
        {
            string[] changed = ["PublishedEntries.State", "PublishedEntries.WithdrawnAt"];
            (await DirectoryValuesAsync()).Where(v => !changed.Contains(v.Column)).Order()
                .ShouldBe(valuesBefore.Where(v => !changed.Contains(v.Column)).Order());
        }
    }

    [Fact]
    public async Task Withdraw_Twice_Answers204AgainAndKeepsTheFirstDate()
    {
        var published = Vendor().Build();
        await StoreAsync(published.Rows);
        using var client = CreateClient(TestUsers.OwnerB);
        using var first = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);
        var withdrawnAt = Clock.GetUtcNow();
        Clock.Advance(TimeSpan.FromHours(3));

        using var second = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);

        first.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        second.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await EntryAsync(published.Entry.Id)).WithdrawnAt.ShouldBe(withdrawnAt);

        // Still nobody else's: a withdrawn entry answers a stranger as before.
        using var stranger = CreateClient(TestUsers.OwnerA);
        (await stranger.DeleteAsync(EntryPath(published.Entry.Id), Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    // ---- PRV-10: the content purge of a report ---------------------------------------------------

    /// <summary>
    /// Withdrawing a report withdraws the consent (C56): narrative, assistive-technology context,
    /// product version and the notes of the assessments are gone on <b>both</b> versions — from
    /// every table, from the public answer and from the log — while the tombstone stays: entry and
    /// versions with ids and dates, the consent's moment and text version, the assessed values.
    /// Another report and a test result beside it keep every word.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-10 INV:PUB-13 " + nameof(Withdraw_Report_PurgesThePersonalContentOfEveryVersionAndKeepsTheTombstone))]
    [Trait("Invariant", "PRV-10")]
    [Trait("Invariant", "PUB-13")]
    public async Task Withdraw_Report_PurgesThePersonalContentOfEveryVersionAndKeepsTheTombstone()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        var day = Clock.GetUtcNow().AddDays(-20);
        var report = Report().About(product).PublishedAt(day)
            .Saying(Text("NARRATIVE-1"), Text("AT-1"), Text("VERSION-1"))
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier, Text("NOTE-1"))
            .WithAssessment(_requirements[1].RevisionId, Fulfillment.Fulfilled)
            .Build();
        var second = Report().Saying(Text("NARRATIVE-2"), Text("AT-2"), Text("VERSION-2"))
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Restriction, Text("NOTE-2"))
            .BuildNextVersion(report, 2, day.AddDays(5));
        report.Entry.ShowVersion(second);
        var kept = Report().About(product).Saying("KEEP-NARRATIVE", "KEEP-AT", "KEEP-VERSION")
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier, "KEEP-NOTE").Build();
        var result = Vendor().About(product).WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier, "KEEP-RESULT-NOTE").Build();
        await StoreAsync([.. report.Rows, second, .. kept.RowsWithoutProduct, .. result.RowsWithoutProduct]);
        (await DirectoryValuesAsync()).Count(v => v.Value.Contains(Marker, StringComparison.Ordinal)).ShouldBe(8);
        using (var reader = CreateClient())
        {
            (await reader.GetStringAsync($"{ProductsPath}/{product.Id}/entries", Cancellation)).ShouldContain(Text("NARRATIVE-2"));
        }

        var logs = new CapturingLoggerProvider();
        var host = new ProcureAccessApiFactory(
            Api.ConnectionString,
            Clock,
            configureServices: services => services.AddLogging(logging => logging
                .AddProvider(logs)
                .AddFilter<CapturingLoggerProvider>(null, LogLevel.Trace)));
        try
        {
            var cookies = new CookieContainer();
            using var client = host.CreateDefaultClient(BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, TestUsers.Member.Name);

            using var response = await client.DeleteAsync(EntryPath(report.Entry.Id), Cancellation);

            response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
            (await client.GetStringAsync($"{ProductsPath}/{product.Id}/entries", Cancellation)).ShouldSatisfyAllConditions(
                body => body.ShouldNotContain(Marker),
                body => body.ShouldNotContain(report.Entry.Id.ToString()),
                body => body.ShouldContain("KEEP-NARRATIVE"));
            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
            // PRV-03, PRV-04: the withdrawal's line names the entry, never the user or the profile beside it.
            logs.Events.Where(e => e.Contains(report.Entry.Id.ToString(), StringComparison.OrdinalIgnoreCase)).ShouldAllBe(e =>
                !e.Contains(TestUsers.Member.Id, StringComparison.OrdinalIgnoreCase)
                && !e.Contains(_individual.Id.ToString(), StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            // Disposing the host flushes the batched PostgreSQL log sink.
            await host.DisposeAsync();
        }

        var stored = await DirectoryValuesAsync();
        stored.Where(v => v.Value.Contains(Marker, StringComparison.Ordinal)).ShouldBeEmpty();
        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);

        // The tombstone.
        await using var directory = Directory();
        var entry = await directory.PublishedEntries.AsNoTracking().SingleAsync(e => e.Id == report.Entry.Id, Cancellation);
        entry.ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(EntryState.Withdrawn),
            e => e.WithdrawnAt.ShouldBe(Clock.GetUtcNow()),
            e => e.CurrentVersionId.ShouldBe(second.Id),
            e => e.FirstPublishedAt.ShouldBe(day));
        var versions = await directory.PublishedEntryVersions.AsNoTracking()
            .Include(v => v.ExperienceReport).Include(v => v.Assessments).Include(v => v.AppTypes)
            .Where(v => v.PublishedEntryId == report.Entry.Id).OrderBy(v => v.VersionNumber).ToListAsync(Cancellation);
        versions.Select(v => (v.Id, v.VersionNumber, v.PublishedAt)).ShouldBe([(report.Version.Id, 1, day), (second.Id, 2, day.AddDays(5))]);
        versions.ShouldAllBe(v => v.AppTypes.Count == 1);
        versions.Select(v => v.ExperienceReport.ShouldNotBeNull()).ShouldAllBe(r =>
            r.NarrativeDe == null && r.AssistiveTechnologyContext == null && r.ProductVersionUsed == null && r.ConsentTextVersion == "2026-1");
        versions.Select(v => v.ExperienceReport!.ConsentedAt).ShouldBe([day, day.AddDays(5)]);
        versions[0].Assessments.OrderBy(a => a.CriterionRevisionId).Select(a => (a.Fulfillment, a.EvidenceNote))
            .ShouldBe(new[] { _requirements[0], _requirements[1] }.OrderBy(r => r.RevisionId)
                .Select(r => (r.RevisionId == _requirements[0].RevisionId ? Fulfillment.Barrier : Fulfillment.Fulfilled, (string?)null)));
        versions[1].Assessments.ShouldHaveSingleItem().ShouldSatisfyAllConditions(
            a => a.Fulfillment.ShouldBe(Fulfillment.Restriction),
            a => a.EvidenceNote.ShouldBeNull());

        // Beside it nothing changed.
        foreach (var text in new[] { "KEEP-NARRATIVE", "KEEP-AT", "KEEP-VERSION", "KEEP-NOTE", "KEEP-RESULT-NOTE" })
        {
            stored.ShouldContain(v => v.Value == text, text);
        }
    }

    // ---- The read side ----------------------------------------------------------------------------

    /// <summary>
    /// R-PUB-08, R-CTR-06: a withdrawn entry or report is in no public answer — not counted by the
    /// search, not on the product page, no detail — and a product whose last entry went has no
    /// page and is not found. No public answer shows a tombstone.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-04 " + nameof(Withdrawn_EntriesAndReports_ShowInNoPublicRead))]
    [Trait("Invariant", "MOD-04")]
    public async Task Withdrawn_EntriesAndReports_ShowInNoPublicRead()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        var candidate = await CandidateOfAAsync();
        var vendor = Vendor().About(product).Build();
        var report = Report().About(product).WithoutAssessments().Build();
        var project = Workspace().About(product).FromCandidate(candidate.Id).WithoutAssessments().Build();
        await StoreAsync([.. vendor.Rows, .. report.RowsWithoutProduct, .. project.RowsWithoutProduct]);
        using var reader = CreateClient();

        (await DeleteAsync(TestUsers.OwnerB, vendor.Entry.Id)).ShouldBe(HttpStatusCode.NoContent);
        (await DeleteAsync(TestUsers.Member, report.Entry.Id)).ShouldBe(HttpStatusCode.NoContent);

        using (var search = JsonDocument.Parse(await reader.GetStringAsync(ProductsPath, Cancellation)))
        {
            var item = search.RootElement.GetProperty("items").EnumerateArray().ShouldHaveSingleItem();
            item.GetProperty("vendorEntryCount").GetInt32().ShouldBe(0);
            item.GetProperty("reportCount").GetInt32().ShouldBe(0);
            item.GetProperty("independentEntryCount").GetInt32().ShouldBe(1);
        }

        using (var entries = JsonDocument.Parse(await reader.GetStringAsync($"{ProductsPath}/{product.Id}/entries", Cancellation)))
        {
            entries.RootElement.GetProperty("entries").EnumerateArray().ShouldHaveSingleItem()
                .GetProperty("id").GetGuid().ShouldBe(project.Entry.Id);
            entries.RootElement.GetProperty("experienceReports").GetArrayLength().ShouldBe(0);
        }

        (await reader.GetAsync(EntryPath(vendor.Entry.Id), Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await reader.GetAsync($"{EntryPath(vendor.Entry.Id)}?version=1", Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await reader.GetAsync(EntryPath(project.Entry.Id), Cancellation)).StatusCode.ShouldBe(HttpStatusCode.OK);

        // The last one, by an Editor of the organisation.
        (await DeleteAsync(TestUsers.EditorA, project.Entry.Id)).ShouldBe(HttpStatusCode.NoContent);

        (await reader.GetAsync($"{ProductsPath}/{product.Id}", Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await reader.GetAsync($"{ProductsPath}/{product.Id}/entries", Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await reader.GetAsync(EntryPath(project.Entry.Id), Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        using var empty = JsonDocument.Parse(await reader.GetStringAsync(ProductsPath, Cancellation));
        empty.RootElement.GetProperty("items").GetArrayLength().ShouldBe(0);
    }

    // ---- MOD-06 and the row lock ------------------------------------------------------------------

    /// <summary>A withdrawn entry gets no further version on any path: the factory, which every path uses, refuses it.</summary>
    [Theory(DisplayName = "INV:MOD-06 " + nameof(Republish_EntryWithdrawnThroughTheEndpoint_IsRefusedByTheFactoryForEveryOrigin))]
    [Trait("Invariant", "MOD-06")]
    [InlineData(nameof(OriginKind.WorkspacePublication))]
    [InlineData(nameof(OriginKind.VendorPublication))]
    [InlineData(nameof(OriginKind.DirectContribution))]
    public async Task Republish_EntryWithdrawnThroughTheEndpoint_IsRefusedByTheFactoryForEveryOrigin(string originName)
    {
        var origin = Enum.Parse<OriginKind>(originName);
        var product = ASoftwareProduct().Build();
        await StoreAsync(product);
        var request = PublicationRequests.Of(origin, product.Id, ProfileOf(origin).Id);
        var first = await PublishAsync(request);
        first.Outcome.ShouldBe(PublicationOutcome.Published);
        (await DeleteAsync(UserOf(origin), first.PublishedEntryId!.Value)).ShouldBe(HttpStatusCode.NoContent);

        var again = await PublishAsync((request with { RepublishedEntryId = first.PublishedEntryId }).AsNewRequest());

        again.Outcome.ShouldBe(PublicationOutcome.Rejected);
        again.Errors.ShouldBe([new PublicationError(PublicationRule.EntryWithdrawn, "republishedEntryId")]);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(v => v.PublishedEntryId == first.PublishedEntryId, Cancellation)).ShouldBe(1);
        (await EntryAsync(first.PublishedEntryId.Value)).ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(EntryState.Withdrawn),
            e => e.CurrentVersionId.ShouldBe(first.PublishedEntryVersionId));
    }

    /// <summary>
    /// Sprint 08 risk R3 (S7-22 R4), deterministic: a republication is under way — it holds the
    /// row lock of the entry and has stored version 2, not yet committed. The withdrawal that
    /// arrives now is answered 409 at once and changes nothing. After the commit the entry is
    /// published with version 2; the withdrawal sent again withdraws exactly that. At no moment is
    /// there a withdrawn entry that gains a version.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-06 INV:PUB-15 " + nameof(Withdraw_WhileARepublicationHoldsTheEntry_Returns409_ThenWithdrawsTheRepublishedEntry))]
    [Trait("Invariant", "MOD-06")]
    [Trait("Invariant", "PUB-15")]
    public async Task Withdraw_WhileARepublicationHoldsTheEntry_Returns409_ThenWithdrawsTheRepublishedEntry()
    {
        var product = ASoftwareProduct().Build();
        await StoreAsync(product);
        var request = PublicationRequests.VendorPublication(product.Id, _vendor.Id);
        var first = await PublishAsync(request);
        var entryId = first.PublishedEntryId!.Value;
        using var client = CreateClient(TestUsers.OwnerB);
        PublicationResult? second = null;

        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
            var factory = scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>();
            await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                await using var republication = await db.Database.BeginTransactionAsync(Cancellation);
                (await EntryRowLock.TryLockAsync(db, entryId, Cancellation)).ShouldBeTrue();
                second = await factory.PublishAsync((request with { RepublishedEntryId = entryId }).AsNewRequest(), Cancellation);
                second.Outcome.ShouldBe(PublicationOutcome.Published);

                using var busy = await client.DeleteAsync(EntryPath(entryId), Cancellation);

                busy.StatusCode.ShouldBe(HttpStatusCode.Conflict);
                using var problem = JsonDocument.Parse(await busy.Content.ReadAsStringAsync(Cancellation));
                problem.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith($"/{ProblemTypes.Conflict}");
                problem.RootElement.GetProperty("editorDisplayName").ValueKind.ShouldBe(JsonValueKind.Null);
                await republication.CommitAsync(Cancellation);
            });
        }

        (await EntryAsync(entryId)).ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(EntryState.Published),
            e => e.WithdrawnAt.ShouldBeNull(),
            e => e.CurrentVersionId.ShouldBe(second!.PublishedEntryVersionId));

        using var response = await client.DeleteAsync(EntryPath(entryId), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await EntryAsync(entryId)).ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(EntryState.Withdrawn),
            e => e.CurrentVersionId.ShouldBe(second!.PublishedEntryVersionId));
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.Where(v => v.PublishedEntryId == entryId).Select(v => v.VersionNumber).Order().ToListAsync(Cancellation))
            .ShouldBe([1, 2]);
    }

    /// <summary>
    /// The other order: a withdrawal is under way (another transaction holds the entry). A second
    /// withdrawal is told 409 and nothing changed; released, it goes through.
    /// </summary>
    [Fact]
    public async Task Withdraw_WhileAnotherRequestHoldsTheEntry_Returns409ConflictAndChangesNothing()
    {
        var published = Report().Saying(Text("NARRATIVE")).Build();
        await StoreAsync(published.Rows);
        using var client = CreateClient(TestUsers.Member);

        await using (var connection = new NpgsqlConnection(Api.ConnectionString))
        {
            await connection.OpenAsync(Cancellation);
            await using var other = await connection.BeginTransactionAsync(Cancellation);
            await using (var hold = new NpgsqlCommand(
                             $"""SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = '{published.Entry.Id}' FOR UPDATE""", connection, other))
            {
                await hold.ExecuteScalarAsync(Cancellation);
            }

            using var busy = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);

            busy.StatusCode.ShouldBe(HttpStatusCode.Conflict);
            await other.RollbackAsync(Cancellation);
        }

        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published);
        (await DirectoryValuesAsync()).ShouldContain(v => v.Value == Text("NARRATIVE"), "a refused withdrawal purges nothing");

        using var response = await client.DeleteAsync(EntryPath(published.Entry.Id), Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    // ---- Helpers ----------------------------------------------------------------------------------

    private static string EntryPath(Guid entryId) => $"/api/v1/directory/entries/{entryId}";

    private static string Text(string field) => Marker + field;

    private PublishedEntryBuilder Workspace() => APublishedEntry().PublishedBy(_institution.Id);

    private PublishedEntryBuilder Vendor() => AVendorPublication().PublishedBy(_vendor.Id).InContext(["web"], []);

    private PublishedEntryBuilder Report() => AnExperienceReport().PublishedBy(_individual.Id);

    private PublishedEntryBuilder Of(OriginKind origin) => origin switch
    {
        OriginKind.WorkspacePublication => Workspace(),
        OriginKind.VendorPublication => Vendor(),
        _ => Report(),
    };

    private ContributorProfile ProfileOf(OriginKind origin) => origin switch
    {
        OriginKind.WorkspacePublication => _institution,
        OriginKind.VendorPublication => _vendor,
        _ => _individual,
    };

    /// <summary>The user linked to the profile the entries of <paramref name="origin"/> are stored under here.</summary>
    private static TestUser UserOf(OriginKind origin) => origin switch
    {
        OriginKind.WorkspacePublication => TestUsers.OwnerA,
        OriginKind.VendorPublication => TestUsers.OwnerB,
        _ => TestUsers.Member,
    };

    private HttpClient ClientOf(string userName) => CreateClient(userName == Anonymous ? null : TestUsers.ByName[userName]);

    private async Task<HttpStatusCode> DeleteAsync(TestUser user, Guid entryId)
    {
        using var client = CreateClient(user);
        using var response = await client.DeleteAsync(EntryPath(entryId), Cancellation);
        return response.StatusCode;
    }

    /// <summary>A candidate product of organisation A in a project of its own.</summary>
    private async Task<CandidateProduct> CandidateOfAAsync()
    {
        var now = Clock.GetUtcNow();
        var project = ProcurementProject.Create(_tenants.A.Id, "Projekt von A", TestUsers.OwnerA.Id, now);
        var candidate = CandidateProduct.Create(project, new CandidateFacts("Produkt von A", null, null, null), now);
        await StoreAsync(project, candidate, CandidatePrivateSection.Of(candidate, null, null));
        return candidate;
    }

    private async Task<PublicationResult> PublishAsync(PublicationRequest request)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>().PublishAsync(request, Cancellation);
    }

    private async Task<PublishedEntry> EntryAsync(Guid id)
    {
        await using var directory = Directory();
        return await directory.PublishedEntries.AsNoTracking().SingleAsync(e => e.Id == id, Cancellation);
    }

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);

    /// <summary>What says which problem it is, without the trace of the single request.</summary>
    private static async Task<Dictionary<string, string>> ProblemFieldsAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
        return json.RootElement.EnumerateObject()
            .Where(p => p.Name is not ("traceId" or "instance"))
            .ToDictionary(p => p.Name, p => p.Value.ToString(), StringComparer.Ordinal);
    }

    private async Task<Dictionary<string, long>> RowCountsAsync()
    {
        var counts = new Dictionary<string, long>(StringComparer.Ordinal);
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        foreach (var table in await DirectoryTablesAsync(connection))
        {
            await using var command = new NpgsqlCommand($"SELECT count(*) FROM {DirectoryDbContext.Schema}.\"{table}\"", connection);
            counts[table] = (long)(await command.ExecuteScalarAsync(Cancellation))!;
        }

        return counts;
    }

    /// <summary>Every value of every row of the <c>directory</c> schema as text, with its <c>table.column</c>.</summary>
    private async Task<List<(string Column, string Value)>> DirectoryValuesAsync()
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        var values = new List<(string, string)>();
        foreach (var table in await DirectoryTablesAsync(connection))
        {
            await using var command = new NpgsqlCommand(
                $"SELECT pair.key, pair.value FROM {DirectoryDbContext.Schema}.\"{table}\" t, jsonb_each_text(to_jsonb(t)) AS pair WHERE pair.value IS NOT NULL",
                connection);
            await using var reader = await command.ExecuteReaderAsync(Cancellation);
            while (await reader.ReadAsync(Cancellation))
            {
                values.Add(($"{table}.{reader.GetString(0)}", reader.GetString(1)));
            }
        }

        return values;
    }

    private static async Task<List<string>> DirectoryTablesAsync(NpgsqlConnection connection)
    {
        var tables = new List<string>();
        await using var list = new NpgsqlCommand(
            $"SELECT table_name FROM information_schema.tables WHERE table_schema = '{DirectoryDbContext.Schema}' ORDER BY table_name", connection);
        await using var reader = await list.ExecuteReaderAsync(Cancellation);
        while (await reader.ReadAsync(Cancellation))
        {
            if (reader.GetString(0) != DirectoryDbContext.HistoryTable)
            {
                tables.Add(reader.GetString(0));
            }
        }

        return tables;
    }

    private async Task<long> StoredLogRowsWithAsync(string text)
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var command = new NpgsqlCommand(
            $"SELECT count(*) FROM \"{SeriLogEntryConfiguration.Schema}\".\"{SeriLogEntryConfiguration.Table}\" AS row WHERE row::text LIKE @pattern",
            connection);
        command.Parameters.AddWithValue("pattern", $"%{text}%");
        return (long)(await command.ExecuteScalarAsync(Cancellation))!;
    }
}
