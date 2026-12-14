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
using ProcureAccess.Modules.IdentityAccess.Contracts.Organizations;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Modules.Platform.Persistence.Configurations;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Modules.Workspace.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;
using Fulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;

namespace ProcureAccess.Tests.Integration.IdentityAccess;

/// <summary>
/// The parts of the account deletion and of the personal data export that step 6 adds (S8-24; SPEC
/// R-AUTH-09, R-AUTH-10, §8.4, §8.13; ARCHITECTURE §9.3; owner decisions S8-24 D1 (a), D2 (a),
/// D3 (a)): deleting an account withdraws what was published under its contributor profiles —
/// reports with the purge of their personal content (PRV-06, PRV-10) —, detaches the profiles and
/// deletes the account's product requests; the export lists the user's contributions with every
/// version, purged content as <c>null</c>, and nothing of another user (PRV-07).
/// </summary>
/// <remarks>
/// The Tenants fixture with its accounts and the catalog release T.1. The user without an
/// organisation holds two profiles — an individual's and a vendor's —, Owner B an individual's:
/// what Owner B published is the content of another user that nothing here may touch or show.
/// </remarks>
public sealed class AccountContributionsTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Account = "/api/v1/account";
    private const string Export = "/api/v1/account/export";
    private const string Marker = "SENTINEL-";
    private const string OtherNarrative = "OTHER-USER-NARRATIVE";
    private const string OtherProfileName = "Andere Stimme";

    private Tenants _tenants = null!;
    private ContributorProfile _individual = null!;
    private ContributorProfile _vendor = null!;
    private ContributorProfile _other = null!;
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
        _individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, now);
        _vendor = ContributorProfile.Create("Beispiel Software", ContributorKind.Vendor, now);
        _other = ContributorProfile.Create(OtherProfileName, ContributorKind.Individual, now);
        await StoreAsync(
            _individual,
            _vendor,
            _other,
            UserContributorLink.Create(TestUsers.Member.Id, _individual),
            UserContributorLink.Create(TestUsers.Member.Id, _vendor),
            UserContributorLink.Create(TestUsers.OwnerB.Id, _other));

        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var titles = await scope.ServiceProvider.GetRequiredService<ICatalogCriterionTitles>().GetAsync(MiniCatalog.T1Version, Cancellation);
        _requirements = [.. titles.ShouldNotBeNull().Where(c => c.Kind == CriterionKind.Requirement)];
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- Deletion ---------------------------------------------------------------------------------

    /// <summary>
    /// R-AUTH-10 for step 6: the user's report (two versions) and test result are withdrawn with
    /// the moment of the deletion and no row is deleted; the report's text, context, product
    /// version and assessment notes are gone from every table and from the log, the test result
    /// keeps its content; the profiles stay with their names and are linked to no user; the user's
    /// product requests are gone. What another user published, requested or holds is untouched.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-06 INV:PRV-10 " + nameof(Delete_UserWithProfilesAReportAndATestResult_WithdrawsBothPurgesTheReportAndDetachesTheProfiles))]
    [Trait("Invariant", "PRV-06")]
    [Trait("Invariant", "PRV-10")]
    public async Task Delete_UserWithProfilesAReportAndATestResult_WithdrawsBothPurgesTheReportAndDetachesTheProfiles()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        var day = Clock.GetUtcNow().AddDays(-20);
        var report = Report(_individual).About(product).PublishedAt(day)
            .Saying(Text("NARRATIVE-1"), Text("AT-1"), Text("VERSION-1"))
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier, Text("NOTE-1"))
            .Build();
        var second = Report(_individual).Saying(Text("NARRATIVE-2"), Text("AT-2"), Text("VERSION-2"))
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Restriction, Text("NOTE-2"))
            .BuildNextVersion(report, 2, day.AddDays(5));
        report.Entry.ShowVersion(second);
        var result = TestResult(_vendor).About(product).PublishedAt(day)
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Fulfilled, "KEEP-RESULT-NOTE").Build();
        var others = Report(_other).About(product).Saying(OtherNarrative)
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier, "KEEP-OTHER-NOTE").Build();
        var ownOpen = ProductIdentityRequest.Create("Neues Produkt", "Neuer Anbieter", null, TestUsers.Member.Id, day);
        var ownDecided = ProductIdentityRequest.Create("Altes Produkt", "Alter Anbieter", null, TestUsers.Member.Id, day);
        ownDecided.Reject();
        var othersRequest = ProductIdentityRequest.Create("Fremdes Produkt", "Fremder Anbieter", null, TestUsers.OwnerB.Id, day);
        await StoreAsync(
        [
            .. report.Rows, second, .. result.RowsWithoutProduct, .. others.RowsWithoutProduct, ownOpen, ownDecided, othersRequest,
            AdministrationLogEntry.RequestRejected(ownDecided.Id, "Nein.", TestUsers.PlatformAdmin.Id, day),
        ]);
        var rowsBefore = await EntryRowCountsAsync();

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

            using var response = await client.DeleteAsync(Account, Cancellation);

            response.StatusCode.ShouldBe(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync(Cancellation));
            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
            // PRV-03, PRV-04: a line that names an entry names neither the user nor a profile.
            foreach (var entryId in new[] { report.Entry.Id, result.Entry.Id })
            {
                logs.Events.Where(e => e.Contains(entryId.ToString(), StringComparison.OrdinalIgnoreCase)).ShouldAllBe(e =>
                    !e.Contains(TestUsers.Member.Id, StringComparison.OrdinalIgnoreCase)
                    && !e.Contains(_individual.Id.ToString(), StringComparison.OrdinalIgnoreCase)
                    && !e.Contains(_vendor.Id.ToString(), StringComparison.OrdinalIgnoreCase));
            }
        }
        finally
        {
            // Disposing the host flushes the batched PostgreSQL log sink.
            await host.DisposeAsync();
        }

        // Withdrawn, not deleted (ARCHITECTURE §9.3, MOD-04).
        (await EntryRowCountsAsync()).ShouldBe(rowsBefore);
        await using var directory = Directory();
        var entries = await directory.PublishedEntries.AsNoTracking().ToDictionaryAsync(e => e.Id, Cancellation);
        foreach (var own in new[] { report.Entry.Id, result.Entry.Id })
        {
            entries[own].State.ShouldBe(EntryState.Withdrawn);
            entries[own].WithdrawnAt.ShouldBe(Clock.GetUtcNow());
        }

        entries[report.Entry.Id].ContributorProfileId.ShouldBe(_individual.Id);
        entries[others.Entry.Id].State.ShouldBe(EntryState.Published);

        // The purge (PRV-10): both versions of the report, nothing else.
        var stored = await DirectoryValuesAsync();
        stored.Where(v => v.Value.Contains(Marker, StringComparison.Ordinal)).ShouldBeEmpty();
        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);
        var versions = await directory.PublishedEntryVersions.AsNoTracking()
            .Include(v => v.ExperienceReport).Include(v => v.Assessments)
            .Where(v => v.PublishedEntryId == report.Entry.Id).OrderBy(v => v.VersionNumber).ToListAsync(Cancellation);
        versions.Select(v => v.ExperienceReport.ShouldNotBeNull()).ShouldAllBe(r =>
            r.NarrativeDe == null && r.AssistiveTechnologyContext == null && r.ProductVersionUsed == null && r.ConsentTextVersion == "2026-1");
        versions.SelectMany(v => v.Assessments).Select(a => (a.Fulfillment, a.EvidenceNote))
            .ShouldBe([(Fulfillment.Barrier, null), (Fulfillment.Restriction, null)]);
        foreach (var text in new[] { "KEEP-RESULT-NOTE", OtherNarrative, "KEEP-OTHER-NOTE" })
        {
            stored.ShouldContain(v => v.Value == text, text);
        }

        // The profiles are detached: they stay with their names, and no link names the account.
        await using var identity = IdentityAccess();
        (await identity.ContributorProfiles.AsNoTracking().Select(p => p.DisplayName).ToListAsync(Cancellation))
            .ShouldBe(["Nutzerin 42", "Beispiel Software", OtherProfileName], ignoreOrder: true);
        (await identity.UserContributorLinks.AsNoTracking().Select(l => l.UserId).ToListAsync(Cancellation)).ShouldBe([TestUsers.OwnerB.Id]);

        // The account's product requests are gone, decided or not; the log of the decision stays.
        (await directory.ProductIdentityRequests.AsNoTracking().Select(r => r.Id).ToListAsync(Cancellation)).ShouldBe([othersRequest.Id]);
        (await directory.AdministrationLog.AsNoTracking().CountAsync(Cancellation)).ShouldBe(1);
        stored.ShouldNotContain(v => v.Value == TestUsers.Member.Id);

        // The directory shows the other user's report alone.
        using var reader = CreateClient();
        (await reader.GetStringAsync($"/api/v1/directory/products/{product.Id}/entries", Cancellation)).ShouldSatisfyAllConditions(
            body => body.ShouldContain(OtherNarrative),
            body => body.ShouldNotContain("Nutzerin 42"),
            body => body.ShouldNotContain("Beispiel Software"));
    }

    /// <summary>
    /// TEN-11 with step 6: the last member of an organisation published a candidate of it under an
    /// own profile and deletes the account. The organisation goes with its project and candidate;
    /// the entry stays as a row, withdrawn, and names no candidate any more (WSP-04, PRV-03).
    /// </summary>
    [Fact(DisplayName = "INV:TEN-11 INV:PRV-06 " + nameof(Delete_LastMemberWhoPublishedFromAProject_DeletesTheOrganisationAndWithdrawsTheEntry))]
    [Trait("Invariant", "TEN-11")]
    [Trait("Invariant", "PRV-06")]
    public async Task Delete_LastMemberWhoPublishedFromAProject_DeletesTheOrganisationAndWithdrawsTheEntry()
    {
        var now = Clock.GetUtcNow();
        var solo = Organization.Create("Einzelbüro", OrganizationType.Company, TestUsers.Member.Id, now);
        await StoreAsync(solo, OrganizationMembership.Founder(solo, now));
        var project = ProcurementProject.Create(solo.Id, "Projekt des Einzelbüros", TestUsers.Member.Id, now);
        var candidate = CandidateProduct.Create(project, new CandidateFacts("Produkt des Einzelbüros", null, null, null), now);
        await StoreAsync(project, candidate, CandidatePrivateSection.Of(candidate, null, null));
        var published = APublishedEntry().PublishedBy(_individual.Id).FromCandidate(candidate.Id)
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Fulfilled, "KEEP-PROJECT-NOTE").Build();
        await StoreAsync(published.Rows);
        using var client = CreateClient(TestUsers.Member);

        using var response = await client.DeleteAsync(Account, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync(Cancellation));
        await using var identity = IdentityAccess();
        (await identity.Organizations.IgnoreQueryFilters().AnyAsync(o => o.Id == solo.Id, Cancellation)).ShouldBeFalse();
        await using var workspace = Workspace();
        (await workspace.CandidateProducts.IgnoreQueryFilters().AnyAsync(Cancellation)).ShouldBeFalse();
        await using var directory = Directory();
        var entry = await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation);
        entry.ShouldSatisfyAllConditions(
            e => e.Id.ShouldBe(published.Entry.Id),
            e => e.State.ShouldBe(EntryState.Withdrawn),
            e => e.WithdrawnAt.ShouldBe(now),
            e => e.SourceCandidateProductId.ShouldBeNull(),
            e => e.ContributorProfileId.ShouldBe(_individual.Id));
        // A test result keeps its content (SPEC §8.21): only a report is purged.
        (await DirectoryValuesAsync()).ShouldContain(v => v.Value == "KEEP-PROJECT-NOTE");
    }

    /// <summary>
    /// An entry of a project whose organisation lives on: the colleague who published it deletes
    /// the account. The entry is withdrawn, so the candidate reads as not published and can be
    /// published anew; organisation, project and candidate stay (owner decision S8-24 D1 (a)).
    /// </summary>
    [Fact(DisplayName = "INV:PRV-06 " + nameof(Delete_MemberWhoPublishedFromAProjectOfALivingOrganisation_WithdrawsTheEntryAndKeepsTheCandidate))]
    [Trait("Invariant", "PRV-06")]
    public async Task Delete_MemberWhoPublishedFromAProjectOfALivingOrganisation_WithdrawsTheEntryAndKeepsTheCandidate()
    {
        var now = Clock.GetUtcNow();
        var profile = ContributorProfile.Create("Stadt Beispielhausen", ContributorKind.Institution, now);
        await StoreAsync(profile, UserContributorLink.Create(TestUsers.EditorA.Id, profile));
        var project = ProcurementProject.Create(_tenants.A.Id, "Projekt von A", TestUsers.OwnerA.Id, now);
        var candidate = CandidateProduct.Create(project, new CandidateFacts("Produkt von A", null, null, null), now);
        await StoreAsync(project, candidate, CandidatePrivateSection.Of(candidate, null, null));
        var published = APublishedEntry().PublishedBy(profile.Id).FromCandidate(candidate.Id)
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Fulfilled).Build();
        await StoreAsync(published.Rows);
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await client.DeleteAsync(Account, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync(Cancellation));
        await using var directory = Directory();
        var entry = await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation);
        entry.State.ShouldBe(EntryState.Withdrawn);
        entry.SourceCandidateProductId.ShouldBe(candidate.Id);
        await using var workspace = Workspace();
        (await workspace.CandidateProducts.IgnoreQueryFilters().Select(c => c.Id).ToListAsync(Cancellation)).ShouldBe([candidate.Id]);
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        (await scope.ServiceProvider.GetRequiredService<ICandidateEntries>().FindAsync([candidate.Id], Cancellation)).ShouldBeEmpty();
    }

    /// <summary>
    /// Another request publishes or withdraws one of the user's entries at this moment: the
    /// deletion answers 409 <c>conflict</c> and withdraws and detaches nothing; the account still
    /// signs in, and the next attempt finishes (every step can be repeated).
    /// </summary>
    [Fact(DisplayName = "INV:PRV-10 " + nameof(Delete_WhileAnotherRequestHoldsAnEntry_Returns409AndTheNextAttemptFinishes))]
    [Trait("Invariant", "PRV-10")]
    public async Task Delete_WhileAnotherRequestHoldsAnEntry_Returns409AndTheNextAttemptFinishes()
    {
        var published = Report(_individual).Saying(Text("NARRATIVE"))
            .WithAssessment(_requirements[0].RevisionId, Fulfillment.Barrier).Build();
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

            using var busy = await client.DeleteAsync(Account, Cancellation);

            busy.StatusCode.ShouldBe(HttpStatusCode.Conflict);
            using var problem = JsonDocument.Parse(await busy.Content.ReadAsStringAsync(Cancellation));
            problem.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/" + ProblemTypes.Conflict);
            await other.RollbackAsync(Cancellation);
        }

        await using (var directory = Directory())
        {
            (await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation)).State.ShouldBe(EntryState.Published);
        }

        (await DirectoryValuesAsync()).ShouldContain(v => v.Value == Text("NARRATIVE"), "a refused deletion purges nothing");
        await using (var identity = IdentityAccess())
        {
            (await identity.UserContributorLinks.CountAsync(l => l.UserId == TestUsers.Member.Id, Cancellation)).ShouldBe(2);
            (await identity.Users.IgnoreQueryFilters().SingleAsync(u => u.Id == TestUsers.Member.Id, Cancellation)).IsDeleted.ShouldBeFalse();
        }

        using var response = await client.DeleteAsync(Account, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync(Cancellation));
        (await DirectoryValuesAsync()).ShouldNotContain(v => v.Value.Contains(Marker, StringComparison.Ordinal));
        await using var after = IdentityAccess();
        (await after.UserContributorLinks.AnyAsync(l => l.UserId == TestUsers.Member.Id, Cancellation)).ShouldBeFalse();
    }

    // ---- Export -----------------------------------------------------------------------------------

    /// <summary>
    /// SPEC §8.4 <c>contributions</c>: the user's report with both versions, a report withdrawn
    /// before with its purged content as <c>null</c>, and a test result with its evidence,
    /// context, assessments and consent record — the oldest first, each under the display name of
    /// its profile. No id of any kind, no counts, and nothing another user published or holds.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-07 INV:PRV-10 " + nameof(Export_UserWithContributions_ListsThemWithEveryVersionPurgedContentAsNullAndNothingOfOthers))]
    [Trait("Invariant", "PRV-07")]
    [Trait("Invariant", "PRV-10")]
    public async Task Export_UserWithContributions_ListsThemWithEveryVersionPurgedContentAsNullAndNothingOfOthers()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        var day = new DateTimeOffset(2026, 3, 2, 9, 0, 0, TimeSpan.Zero);
        var first = _requirements[0];
        var second = _requirements[1];
        var report = Report(_individual).About(product).PublishedAt(day)
            .Saying("Erster Bericht.", "Screenreader", "Version 12")
            .WithAssessment(second.RevisionId, Fulfillment.Fulfilled)
            .WithAssessment(first.RevisionId, Fulfillment.Barrier, "Der Dialog ist nicht erreichbar.")
            .Build();
        var next = Report(_individual).Saying("Zweiter Bericht.")
            .WithAssessment(first.RevisionId, Fulfillment.Restriction)
            .BuildNextVersion(report, 2, day.AddDays(5));
        report.Entry.ShowVersion(next);
        var withdrawn = Report(_individual).About(product).PublishedAt(day.AddDays(1))
            .Saying(Text("NARRATIVE"), Text("AT"), Text("VERSION"))
            .WithAssessment(first.RevisionId, Fulfillment.Blockade, Text("NOTE"))
            .Build();
        var result = TestResult(_vendor).About(product).PublishedAt(day.AddDays(2))
            .WithAssessment(first.RevisionId, Fulfillment.Fulfilled, "Laut Prüfbericht.")
            .WithAssessment(second.RevisionId, Fulfillment.Unknown)
            .Build();
        var others = Report(_other).About(product).PublishedAt(day).Saying(OtherNarrative)
            .WithAssessment(first.RevisionId, Fulfillment.Barrier).Build();
        await StoreAsync([.. report.Rows, next, .. withdrawn.RowsWithoutProduct, .. result.RowsWithoutProduct, .. others.RowsWithoutProduct]);
        using var client = CreateClient(TestUsers.Member);
        using (var withdrawal = await client.DeleteAsync($"/api/v1/directory/entries/{withdrawn.Entry.Id}", Cancellation))
        {
            withdrawal.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        using var response = await client.GetAsync(Export, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        var body = await response.Content.ReadAsStringAsync(Cancellation);
        body.ShouldSatisfyAllConditions(
            b => b.ShouldNotContain(Marker),
            b => b.ShouldNotContain(OtherNarrative),
            b => b.ShouldNotContain(OtherProfileName),
            b => b.ShouldNotContain(TestUsers.OwnerB.Email));
        foreach (var id in new[]
                 {
                     TestUsers.Member.Id, _individual.Id.ToString(), _vendor.Id.ToString(), product.Id.ToString(),
                     report.Entry.Id.ToString(), report.Version.Id.ToString(), next.Id.ToString(), result.Entry.Id.ToString(),
                 })
        {
            body.ShouldNotContain(id, Case.Insensitive);
        }

        using var json = JsonDocument.Parse(body);
        var contributions = json.RootElement.GetProperty("contributions").EnumerateArray().ToList();
        contributions.Select(c => (
                c.GetProperty("product").GetString(), c.GetProperty("kind").GetString(), c.GetProperty("profile").GetString(),
                c.GetProperty("state").GetString(), c.GetProperty("versions").GetArrayLength()))
            .ShouldBe(
            [
                ("Beispiel Office", "experienceReport", "Nutzerin 42", "published", 2),
                ("Beispiel Office", "experienceReport", "Nutzerin 42", "withdrawn", 1),
                ("Beispiel Office", "testResult", "Beispiel Software", "published", 1),
            ]);
        contributions.ShouldAllBe(c => NamesOf(c).SequenceEqual(new[] { "product", "kind", "profile", "state", "withdrawnAt", "versions" }));
        contributions[0].GetProperty("withdrawnAt").ValueKind.ShouldBe(JsonValueKind.Null);
        contributions[1].GetProperty("withdrawnAt").GetDateTimeOffset().ShouldBe(Clock.GetUtcNow());

        // The report: both versions in the order of their numbers, the assessments in catalog order.
        var versions = contributions[0].GetProperty("versions").EnumerateArray().ToList();
        NamesOf(versions[0]).ShouldBe(["versionNumber", "publishedAt", "content"]);
        versions.Select(v => (v.GetProperty("versionNumber").GetInt32(), v.GetProperty("publishedAt").GetDateTimeOffset()))
            .ShouldBe([(1, day), (2, day.AddDays(5))]);
        var content = versions[0].GetProperty("content");
        NamesOf(content).ShouldBe(
            ["release", "narrative", "assistiveTechnologyContext", "productVersionUsed", "appTypes", "assessments", "consent"]);
        content.GetProperty("release").GetString().ShouldBe(MiniCatalog.T1Version);
        content.GetProperty("narrative").GetString().ShouldBe("Erster Bericht.");
        content.GetProperty("assistiveTechnologyContext").GetString().ShouldBe("Screenreader");
        content.GetProperty("productVersionUsed").GetString().ShouldBe("Version 12");
        content.GetProperty("appTypes").EnumerateArray().Select(a => a.GetString()).ShouldBe(["Website oder Webanwendung"]);
        content.GetProperty("assessments").EnumerateArray()
            .Select(a => (a.GetProperty("number").GetString(), a.GetProperty("title").GetString(), a.GetProperty("value").GetString(), a.GetProperty("note").GetString()))
            .ShouldBe(
            [
                (first.Number, first.PlainLanguageTitle ?? first.Title, "barrier", "Der Dialog ist nicht erreichbar."),
                (second.Number, second.PlainLanguageTitle ?? second.Title, "fulfilled", null),
            ]);
        NamesOf(content.GetProperty("consent")).ShouldBe(["consentedAt", "textVersion"]);
        content.GetProperty("consent").GetProperty("consentedAt").GetDateTimeOffset().ShouldBe(day);
        content.GetProperty("consent").GetProperty("textVersion").GetString().ShouldBe("2026-1");
        versions[1].GetProperty("content").GetProperty("narrative").GetString().ShouldBe("Zweiter Bericht.");

        // The withdrawn report: purged content is null; the tombstone's facts stay (PRV-10).
        var purged = contributions[1].GetProperty("versions")[0].GetProperty("content");
        foreach (var field in new[] { "narrative", "assistiveTechnologyContext", "productVersionUsed" })
        {
            purged.GetProperty(field).ValueKind.ShouldBe(JsonValueKind.Null, field);
        }

        purged.GetProperty("assessments").EnumerateArray()
            .Select(a => (a.GetProperty("value").GetString(), a.GetProperty("note").ValueKind))
            .ShouldBe([("blockade", JsonValueKind.Null)]);
        purged.GetProperty("consent").GetProperty("consentedAt").GetDateTimeOffset().ShouldBe(day.AddDays(1));

        // The test result: evidence, context, the stored assessments (also „unknown“) and the consent record.
        var stated = contributions[2].GetProperty("versions")[0].GetProperty("content");
        NamesOf(stated).ShouldBe(["release", "tested", "testEvidences", "appTypes", "useCases", "assessments", "consent"]);
        stated.GetProperty("tested").GetBoolean().ShouldBeTrue();
        var evidence = stated.GetProperty("testEvidences").EnumerateArray().ShouldHaveSingleItem();
        NamesOf(evidence).ShouldBe(["testKind", "testType", "otherTestTypeName", "testedBy", "testDate", "testedVersion", "evidenceUrl"]);
        evidence.GetProperty("testKind").GetString().ShouldBe("procedure");
        evidence.GetProperty("testType").GetString().ShouldBe("bitv-software");
        evidence.GetProperty("testedBy").GetString().ShouldBe("Prüfstelle Beispiel");
        stated.GetProperty("appTypes").EnumerateArray().Select(a => a.GetString()).ShouldBe(["Website oder Webanwendung"]);
        stated.GetProperty("useCases").GetArrayLength().ShouldBe(0);
        stated.GetProperty("assessments").EnumerateArray().Select(a => a.GetProperty("value").GetString()).ShouldBe(["fulfilled", "unknown"]);
        var consent = stated.GetProperty("consent");
        NamesOf(consent).ShouldBe(["givenBy", "onBehalfOf", "consentedAt", "note"]);
        consent.GetProperty("givenBy").GetString().ShouldBe("Erika Beispiel");
        consent.GetProperty("onBehalfOf").GetString().ShouldBe("Beispiel GmbH");
        consent.GetProperty("note").GetString().ShouldBe("per E-Mail");

        // SIG-01: no count, sum or score anywhere in the section.
        json.RootElement.GetProperty("contributions").GetRawText().ShouldSatisfyAllConditions(
            text => text.ShouldNotContain("fulfillment", Case.Insensitive),
            text => text.ShouldNotContain("count", Case.Insensitive),
            text => text.ShouldNotContain("score", Case.Insensitive));
    }

    /// <summary>
    /// A project entry is a contribution of the profile's user, with no consent record and under
    /// the name of the product the directory shows it under; and a user who holds no profile has
    /// an empty section, whatever others published.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-07 " + nameof(Export_ProjectEntryIsListedWithoutConsent_AndAUserWithoutProfileHasNoContributions))]
    [Trait("Invariant", "PRV-07")]
    public async Task Export_ProjectEntryIsListedWithoutConsent_AndAUserWithoutProfileHasNoContributions()
    {
        // Published about a product that was merged into another since: the file names the target (R-ADM-02).
        var target = ASoftwareProduct().Named("Zielprodukt").Build();
        var duplicate = ASoftwareProduct().Named("Dublette").Build();
        duplicate.MergeInto(target);
        var published = APublishedEntry().About(duplicate).PublishedBy(_other.Id).NotTested().WithoutAssessments().Build();
        await StoreAsync([target, .. published.Rows]);

        using var ownerB = CreateClient(TestUsers.OwnerB);
        using var own = JsonDocument.Parse(await ownerB.GetStringAsync(Export, Cancellation));
        var contribution = own.RootElement.GetProperty("contributions").EnumerateArray().ShouldHaveSingleItem();
        contribution.GetProperty("kind").GetString().ShouldBe("projectEntry");
        contribution.GetProperty("product").GetString().ShouldBe("Zielprodukt");
        contribution.GetProperty("profile").GetString().ShouldBe(OtherProfileName);
        var content = contribution.GetProperty("versions")[0].GetProperty("content");
        content.GetProperty("tested").GetBoolean().ShouldBeFalse();
        content.GetProperty("testEvidences").GetArrayLength().ShouldBe(0);
        content.GetProperty("assessments").GetArrayLength().ShouldBe(0);
        content.GetProperty("useCases").GetArrayLength().ShouldBe(1);
        content.GetProperty("consent").ValueKind.ShouldBe(JsonValueKind.Null);

        using var ownerA = CreateClient(TestUsers.OwnerA);
        using var none = JsonDocument.Parse(await ownerA.GetStringAsync(Export, Cancellation));
        none.RootElement.GetProperty("contributions").GetArrayLength().ShouldBe(0);
    }

    // ---- Helpers ----------------------------------------------------------------------------------

    private static string Text(string field) => Marker + field;

    private static PublishedEntryBuilder Report(ContributorProfile profile) => AnExperienceReport().PublishedBy(profile.Id);

    private static PublishedEntryBuilder TestResult(ContributorProfile profile) =>
        AVendorPublication().PublishedBy(profile.Id).InContext(["web"], []);

    private static List<string> NamesOf(JsonElement element) => [.. element.EnumerateObject().Select(p => p.Name)];

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);

    private IdentityAccessDbContext IdentityAccess() =>
        new(new DbContextOptionsBuilder<IdentityAccessDbContext>().UseNpgsql(Api.ConnectionString).Options, FixedOrganizationContext.None);

    private WorkspaceDbContext Workspace() =>
        new(new DbContextOptionsBuilder<WorkspaceDbContext>().UseNpgsql(Api.ConnectionString).Options, FixedOrganizationContext.None);

    /// <summary>The rows of entries and versions: a withdrawal deletes none of them.</summary>
    private async Task<(int Entries, int Versions, int Reports, int Assessments)> EntryRowCountsAsync()
    {
        await using var directory = Directory();
        return (
            await directory.PublishedEntries.CountAsync(Cancellation),
            await directory.PublishedEntryVersions.CountAsync(Cancellation),
            await directory.Set<ExperienceReport>().CountAsync(Cancellation),
            await directory.Set<PublishedAssessment>().CountAsync(Cancellation));
    }

    /// <summary>Every value of every row of the <c>directory</c> schema as text, with its <c>table.column</c>.</summary>
    private async Task<List<(string Column, string Value)>> DirectoryValuesAsync()
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        var tables = new List<string>();
        await using (var list = new NpgsqlCommand(
                         $"SELECT table_name FROM information_schema.tables WHERE table_schema = '{DirectoryDbContext.Schema}' ORDER BY table_name", connection))
        await using (var reader = await list.ExecuteReaderAsync(Cancellation))
        {
            while (await reader.ReadAsync(Cancellation))
            {
                if (reader.GetString(0) != DirectoryDbContext.HistoryTable)
                {
                    tables.Add(reader.GetString(0));
                }
            }
        }

        var values = new List<(string, string)>();
        foreach (var table in tables)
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
