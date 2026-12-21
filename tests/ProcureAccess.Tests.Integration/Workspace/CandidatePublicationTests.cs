// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Contracts.Organizations;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Modules.Platform.Persistence.Configurations;
using ProcureAccess.Modules.Workspace.Accounts;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Modules.Workspace.Persistence;
using ProcureAccess.Modules.Workspace.Publication;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Integration.Workspace.ProjectLists;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;
using PublishedFulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;
using PublishedTestKind = ProcureAccess.Modules.Directory.Contracts.TestKind;
using WorkspaceTestKind = ProcureAccess.Modules.Workspace.Domain.TestKind;

namespace ProcureAccess.Tests.Integration.Workspace;

/// <summary>
/// Flow B through its real endpoint, <c>POST /api/v1/candidates/{id}/publication</c> (S8-10; SPEC
/// R-PUB-01 – R-PUB-07, §8.19; ARCHITECTURE §4.4): what a candidate states is copied into the
/// directory as „Unabhängige Angaben“, blocked while the test status is „Nicht bekannt“ or the
/// project has no list, with the scope of the project's list, idempotent per
/// <c>clientRequestId</c>, and published again only under the profile of the first publication.
/// Every test starts from the Tenants fixture with the accounts of its users (all confirmed but
/// Reader B) and the test releases with <c>T.1</c> active. The authorisation matrix is
/// <c>AuthorizationMatrixTests</c> (TEN-05), the rate limit <c>RateLimitTests</c> (API-05).
/// </summary>
public sealed class CandidatePublicationTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Marker = "SENTINEL-";

    private Tenants? _tenants;
    private ContributorProfile? _profileOfOwner;
    private ContributorProfile? _profileOfEditor;

    private Tenants Fixture => _tenants ?? throw new InvalidOperationException("The fixture is not stored.");

    private Guid ProfileOfOwner => _profileOfOwner!.Id;

    private Guid ProfileOfEditor => _profileOfEditor!.Id;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        _tenants = Tenants.Build(Clock.GetUtcNow());
        // The accounts first: organisations, memberships and profile links reference them (S6-10b).
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: u != TestUsers.ReaderB))]);
        await StoreAsync(_tenants.Entities);
        _profileOfOwner = ContributorProfile.Create("Beschaffung Nord", ContributorKind.Institution, Clock.GetUtcNow());
        _profileOfEditor = ContributorProfile.Create("Fachbereich IT", ContributorKind.Institution, Clock.GetUtcNow());
        await StoreAsync(
            _profileOfOwner,
            _profileOfEditor,
            UserContributorLink.Create(TestUsers.OwnerA.Id, _profileOfOwner),
            UserContributorLink.Create(TestUsers.EditorA.Id, _profileOfEditor));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact(DisplayName = "INV:PUB-09 INV:PUB-11 INV:PUB-12 INV:CAT-15 INV:SIG-10 " + nameof(Publish_TestedCandidateWithList_StoresAnIndependentEntryWithTheScopeOfTheList))]
    [Trait("Invariant", "PUB-09")]
    [Trait("Invariant", "PUB-11")]
    [Trait("Invariant", "PUB-12")]
    [Trait("Invariant", "CAT-15")]
    [Trait("Invariant", "SIG-10")]
    public async Task Publish_TestedCandidateWithList_StoresAnIndependentEntryWithTheScopeOfTheList()
    {
        // 99.3 is excluded from the list: its assessment stays in the workspace (C51).
        var (candidate, criteria) = await CandidateWithListAsync(
            WebSelection, TestStatus.Tested, "softwareTest", (key, entry) => entry["isIncluded"] = key != MiniCatalog.Keys.DefaultOnly);
        var assessed = RevisionOf(criteria, MiniCatalog.Keys.PriorityAllLevels);
        var excluded = RevisionOf(criteria, MiniCatalog.Keys.DefaultOnly);
        await StoreAsync(
            AssessmentOf(candidate, assessed, Fulfillment.Restriction, "Im Test geprüft"),
            AssessmentOf(candidate, excluded, Fulfillment.Fulfilled, "Nicht Teil der Liste"));
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);

        var published = await PublishedAsync(response);
        await using var directory = Directory();
        var product = await directory.SoftwareProducts.SingleAsync(Cancellation);
        var entry = await directory.PublishedEntries.SingleAsync(Cancellation);
        var version = await directory.PublishedEntryVersions
            .Include(v => v.AppTypes).Include(v => v.UseCases).Include(v => v.Assessments).Include(v => v.TestEvidences).Include(v => v.Consent)
            .SingleAsync(Cancellation);
        published.ShouldBe(new PublicationResponse(product.Id, entry.Id, 1, version.PublishedAt));
        product.ShouldSatisfyAllConditions(
            p => p.Name.ShouldBe(candidate.Name),
            p => p.VendorName.ShouldBe(candidate.VendorName),
            p => p.WebsiteUrl.ShouldBe(candidate.WebsiteUrl));
        entry.ShouldSatisfyAllConditions(
            e => e.Channel.ShouldBe(Channel.Independent),
            e => e.OriginKind.ShouldBe(ProcureAccess.Modules.Directory.Contracts.OriginKind.WorkspacePublication),
            e => e.ContributorProfileId.ShouldBe(ProfileOfOwner),
            e => e.SourceCandidateProductId.ShouldBe(candidate.Id),
            e => e.State.ShouldBe(EntryState.Published),
            e => e.CurrentVersionId.ShouldBe(version.Id));

        // The scope is the list's: its included requirement criteria, every one stored, no procedure criterion (CAT-17).
        var scope = RequirementKeysOf(criteria).Where(k => k != MiniCatalog.Keys.DefaultOnly).Select(k => RevisionOf(criteria, k)).ToList();
        version.ShouldSatisfyAllConditions(
            v => v.CatalogReleaseVersion.ShouldBe(MiniCatalog.T1Version),
            v => v.WasTested.ShouldBe(true),
            v => v.Consent.ShouldBeNull(),
            v => v.ContextSource.ShouldBe(ContextSource.ProjectSelection),
            v => v.AppTypes.Select(a => a.AppTypeKey).ShouldBe(["web"]),
            v => v.UseCases.Select(u => u.UseCaseTemplateKey).ShouldBe(["hr"]),
            v => v.Assessments.Select(a => a.CriterionRevisionId).ShouldBe(scope, ignoreOrder: true),
            v => v.Assessments.Where(a => a.CriterionRevisionId != assessed)
                  .ShouldAllBe(a => a.Fulfillment == PublishedFulfillment.Unknown && a.EvidenceNote == null));
        version.Assessments.Single(a => a.CriterionRevisionId == assessed).ShouldSatisfyAllConditions(
            a => a.Fulfillment.ShouldBe(PublishedFulfillment.Restriction), a => a.EvidenceNote.ShouldBe("Im Test geprüft"));
        version.TestEvidences.ShouldHaveSingleItem().ShouldSatisfyAllConditions(
            e => e.TestKind.ShouldBe(PublishedTestKind.Procedure),
            e => e.TestTypeKey.ShouldBe("softwareTest"),
            e => e.TestedByName.ShouldBe("Prüfstelle"),
            e => e.TestDate.ShouldBe(new DateOnly(2026, 1, 15)));

        // The candidate keeps the product (R-PUB-03) and is otherwise as it was.
        (await CandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(product.Id);
    }

    [Fact(DisplayName = "INV:SIG-10 INV:PUB-11 " + nameof(Publish_NotTestedCandidateWithoutUseCase_StoresGeprueftNeinAndNoEvidenceAndNoUseCase))]
    [Trait("Invariant", "SIG-10")]
    [Trait("Invariant", "PUB-11")]
    public async Task Publish_NotTestedCandidateWithoutUseCase_StoresGeprueftNeinAndNoEvidenceAndNoUseCase()
    {
        // „Keiner davon passt“: the list has no use case, so the entry has none (C32).
        var (candidate, _) = await CandidateWithListAsync(WebAndMobileSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await PublishAsync(client, candidate.Id, ProfileOfEditor, createNew: true);

        await PublishedAsync(response);
        await using var directory = Directory();
        var version = await directory.PublishedEntryVersions.Include(v => v.AppTypes).Include(v => v.UseCases).Include(v => v.TestEvidences)
            .SingleAsync(Cancellation);
        version.ShouldSatisfyAllConditions(
            v => v.WasTested.ShouldBe(false),
            v => v.TestEvidences.ShouldBeEmpty(),
            v => v.AppTypes.Select(a => a.AppTypeKey).ShouldBe(["web", "mobileOpen"], ignoreOrder: true),
            v => v.UseCases.ShouldBeEmpty());
    }

    [Fact(DisplayName = "INV:SIG-10 " + nameof(Publish_TestStatusUnknown_Returns422WithAFieldErrorAtTestStatusAndStoresNothing))]
    [Trait("Invariant", "SIG-10")]
    public async Task Publish_TestStatusUnknown_Returns422WithAFieldErrorAtTestStatusAndStoresNothing()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.Unknown);
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);

        var problem = await ProblemAsync(response, HttpStatusCode.UnprocessableEntity, ProblemTypes.TestStatusUnknown);
        problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(["testStatus"]);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:PUB-14 " + nameof(Publish_ProjectWithoutList_Returns422NoCriteriaListAndStoresNothing))]
    [Trait("Invariant", "PUB-14")]
    public async Task Publish_ProjectWithoutList_Returns422NoCriteriaListAndStoresNothing()
    {
        var (_, candidate) = await StoreCandidateAsync(TestStatus.Tested);
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);

        await ProblemAsync(response, HttpStatusCode.UnprocessableEntity, ProblemTypes.NoCriteriaList);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:PUB-09 " + nameof(Publish_BodyNamesAChannel_IsRefusedAndStoresNothing))]
    [Trait("Invariant", "PUB-09")]
    public async Task Publish_BodyNamesAChannel_IsRefusedAndStoresNothing()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        var body = Body(ProfileOfOwner, createNew: true);
        body["channel"] = "vendorOrAuditor";

        using var response = await client.PostAsJsonAsync(PublicationPath(candidate.Id), body, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync(Cancellation));
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestAgain_AnswersTheSameAndStoresOneVersion))]
    [Trait("Invariant", "PUB-06")]
    public async Task Publish_SameRequestAgain_AnswersTheSameAndStoresOneVersion()
    {
        var (candidate, criteria) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        var body = Body(ProfileOfOwner, createNew: true);
        using var first = await client.PostAsJsonAsync(PublicationPath(candidate.Id), body, Cancellation);
        var published = await PublishedAsync(first);

        // What the candidate states has changed in between: the replay answers what was stored first.
        using (var set = await SetAssessmentAsync(client, candidate.Id, RevisionOf(criteria, MiniCatalog.Keys.DefaultOnly), "fulfilled", Cancellation))
        {
            set.StatusCode.ShouldBe(HttpStatusCode.OK);
        }

        using var again = await client.PostAsJsonAsync(PublicationPath(candidate.Id), body, Cancellation);

        (await PublishedAsync(again)).ShouldBe(published);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.PublishedAssessments.CountAsync(a => a.Fulfillment != PublishedFulfillment.Unknown, Cancellation)).ShouldBe(0);
    }

    [Fact(DisplayName = "INV:PUB-06 " + nameof(Publish_SameRequestIdForAnotherRequest_Returns409RequestConflict))]
    [Trait("Invariant", "PUB-06")]
    public async Task Publish_SameRequestIdForAnotherRequest_Returns409RequestConflict()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        var (_, other) = await StoreCandidateAsync(TestStatus.NotTested, projectOf: candidate);
        using var client = CreateClient(TestUsers.OwnerA);
        var body = Body(ProfileOfOwner, createNew: true);
        using var first = await client.PostAsJsonAsync(PublicationPath(candidate.Id), body, Cancellation);
        await PublishedAsync(first);

        using var response = await client.PostAsJsonAsync(PublicationPath(other.Id), body, Cancellation);

        await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.RequestConflict);
        await using var directory = Directory();
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(1);
    }

    [Fact(DisplayName = "INV:PUB-15 INV:PUB-05 " + nameof(Republish_SameProfile_AddsAVersionToTheSameEntryAndLeavesTheFirstAsItWas))]
    [Trait("Invariant", "PUB-15")]
    [Trait("Invariant", "PUB-05")]
    public async Task Republish_SameProfile_AddsAVersionToTheSameEntryAndLeavesTheFirstAsItWas()
    {
        var (candidate, criteria) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        var revision = RevisionOf(criteria, MiniCatalog.Keys.DefaultOnly);
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);
        using (var set = await SetAssessmentAsync(client, candidate.Id, revision, "fulfilled", Cancellation))
        {
            set.StatusCode.ShouldBe(HttpStatusCode.OK);
        }

        // A change of the candidate alone publishes nothing (ADR-004).
        await using (var before = Directory())
        {
            (await before.PublishedAssessments.SingleAsync(a => a.CriterionRevisionId == revision, Cancellation))
                .Fulfillment.ShouldBe(PublishedFulfillment.Unknown);
        }

        Clock.Advance(TimeSpan.FromMinutes(5));
        // The candidate is linked now, so the request names no product (R-PUB-03).
        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner);

        var republished = await PublishedAsync(response);
        republished.ShouldSatisfyAllConditions(
            r => r.EntryId.ShouldBe(published.EntryId),
            r => r.SoftwareProductId.ShouldBe(published.SoftwareProductId),
            r => r.VersionNumber.ShouldBe(2),
            r => r.PublishedAt.ShouldBe(published.PublishedAt.AddMinutes(5)));
        await using var directory = Directory();
        var entry = await directory.PublishedEntries.SingleAsync(Cancellation);
        var versions = await directory.PublishedEntryVersions.Include(v => v.Assessments).OrderBy(v => v.VersionNumber).ToListAsync(Cancellation);
        versions.Count.ShouldBe(2);
        entry.CurrentVersionId.ShouldBe(versions[1].Id);
        versions[0].Assessments.Single(a => a.CriterionRevisionId == revision).Fulfillment.ShouldBe(PublishedFulfillment.Unknown);
        versions[1].Assessments.Single(a => a.CriterionRevisionId == revision).Fulfillment.ShouldBe(PublishedFulfillment.Fulfilled);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(1);
    }

    [Fact(DisplayName = "INV:PUB-15 " + nameof(Republish_AnotherProfile_Returns409ProfileMismatchAndAddsNoVersion))]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_AnotherProfile_Returns409ProfileMismatchAndAddsNoVersion()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var owner = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(owner, candidate.Id, ProfileOfOwner, createNew: true);
        await PublishedAsync(first);
        using var editor = CreateClient(TestUsers.EditorA);

        // Another member of the organisation, under a profile of their own.
        using var response = await PublishAsync(editor, candidate.Id, ProfileOfEditor);

        await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.ProfileMismatch);
        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(1);
    }

    [Fact(DisplayName = "INV:PUB-15 INV:MOD-06 " + nameof(Publish_AfterTheEntryWasWithdrawn_CreatesANewEntryAlsoUnderAnotherProfile))]
    [Trait("Invariant", "PUB-15")]
    [Trait("Invariant", "MOD-06")]
    public async Task Publish_AfterTheEntryWasWithdrawn_CreatesANewEntryAlsoUnderAnotherProfile()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var owner = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(owner, candidate.Id, ProfileOfOwner, createNew: true);
        var withdrawn = await PublishedAsync(first);
        // By the Editor, who does not use the profile of the entry (R-PUB-07; the rights are EntryWithdrawalTests).
        using var editor = CreateClient(TestUsers.EditorA);
        (await editor.DeleteAsync(EntryPath(withdrawn.EntryId), Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        using var response = await PublishAsync(editor, candidate.Id, ProfileOfEditor);

        var published = await PublishedAsync(response);
        published.ShouldSatisfyAllConditions(
            p => p.EntryId.ShouldNotBe(withdrawn.EntryId),
            p => p.VersionNumber.ShouldBe(1),
            p => p.SoftwareProductId.ShouldBe(withdrawn.SoftwareProductId));
        await using var directory = Directory();
        (await directory.PublishedEntries.SingleAsync(e => e.Id == withdrawn.EntryId, Cancellation)).State.ShouldBe(EntryState.Withdrawn);
        (await directory.PublishedEntryVersions.CountAsync(v => v.PublishedEntryId == withdrawn.EntryId, Cancellation)).ShouldBe(1);
        (await directory.PublishedEntries.SingleAsync(e => e.Id == published.EntryId, Cancellation)).ContributorProfileId.ShouldBe(ProfileOfEditor);
    }

    /// <summary>
    /// Sprint 08 risk R3 (S7-22 open point 1): while one request holds the entry, a second
    /// republication is answered 409 at once — it neither waits nor meets the unique index of the
    /// version number (a 500).
    /// </summary>
    [Fact(DisplayName = "INV:PUB-15 " + nameof(Republish_WhileAnotherRequestHoldsTheEntry_Returns409ConflictAndAddsNoVersion))]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_WhileAnotherRequestHoldsTheEntry_Returns409ConflictAndAddsNoVersion()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);

        await using (var connection = new NpgsqlConnection(Api.ConnectionString))
        {
            await connection.OpenAsync(Cancellation);
            await using var other = await connection.BeginTransactionAsync(Cancellation);
            await using (var hold = new NpgsqlCommand(
                             $"""SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = '{published.EntryId}' FOR UPDATE""", connection, other))
            {
                await hold.ExecuteScalarAsync(Cancellation);
            }

            using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner);

            var problem = await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.Conflict);
            problem.GetProperty("editorDisplayName").ValueKind.ShouldBe(JsonValueKind.Null);
            await other.RollbackAsync(Cancellation);
        }

        await using var directory = Directory();
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);

        // Released, the same publication goes through.
        using var afterwards = await PublishAsync(client, candidate.Id, ProfileOfOwner);
        (await PublishedAsync(afterwards)).VersionNumber.ShouldBe(2);
    }

    /// <summary>
    /// #590, owner decision O-S9-3 (b): the product of a published candidate is merged, then the
    /// candidate is published again. The version joins the same entry, which keeps its product
    /// (an identity field); the answer, the candidate's views and the directory name the target;
    /// the candidate's stored link is not rewritten and counts no version.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Republish_AfterTheProductOfTheEntryWasMerged_AddsTheVersionToTheSameEntryAndNamesTheTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Republish_AfterTheProductOfTheEntryWasMerged_AddsTheVersionToTheSameEntryAndNamesTheTarget()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Zeiterfassung Pro");
        await StoreAsync(target);
        await MergeAsync(published.SoftwareProductId, target.Id);
        var tag = await client.TagOfAsync($"/api/v1/candidates/{candidate.Id}", Cancellation);
        Clock.Advance(TimeSpan.FromMinutes(5));

        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner);

        var republished = await PublishedAsync(response);
        republished.ShouldSatisfyAllConditions(
            r => r.EntryId.ShouldBe(published.EntryId),
            r => r.SoftwareProductId.ShouldBe(target.Id),
            r => r.VersionNumber.ShouldBe(2));
        await using (var directory = Directory())
        {
            (await directory.PublishedEntries.SingleAsync(Cancellation)).SoftwareProductId.ShouldBe(published.SoftwareProductId);
            (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(2);
            (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(2);
        }

        (await CandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(published.SoftwareProductId);
        (await client.TagOfAsync($"/api/v1/candidates/{candidate.Id}", Cancellation)).ShouldBe(tag);

        // S34 and S32 name the target, and the target's page shows the entry with its new version.
        var view = await ViewAsync(client, candidate.Id);
        view["directoryProduct"]!["id"]!.GetValue<Guid>().ShouldBe(target.Id);
        view["publication"]!["softwareProductId"]!.GetValue<Guid>().ShouldBe(target.Id);
        view["publication"]!["versionNumber"]!.GetValue<int>().ShouldBe(2);
        (await ProjectViewAsync(client, candidate))["publication"]!["softwareProductId"]!.GetValue<Guid>().ShouldBe(target.Id);
        using var anonymous = CreateClient();
        var entries = (await anonymous.GetFromJsonAsync<JsonObject>($"/api/v1/directory/products/{target.Id}/entries", Cancellation)).ShouldNotBeNull();
        var shown = entries["entries"]!.AsArray().ShouldHaveSingleItem()!;
        shown["id"]!.GetValue<Guid>().ShouldBe(published.EntryId);
        shown["version"]!.GetValue<int>().ShouldBe(2);
    }

    /// <summary>
    /// #590 with the merge between the two publications while another request holds the entry (the
    /// row lock of S8-10): the republication is refused at once and adds nothing; once the entry is
    /// free, the same publication adds its version and names the target.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 INV:PUB-15 " + nameof(Republish_ProductMergedWhileAnotherRequestHoldsTheEntry_Returns409ThenNamesTheTarget))]
    [Trait("Invariant", "PUB-07")]
    [Trait("Invariant", "PUB-15")]
    public async Task Republish_ProductMergedWhileAnotherRequestHoldsTheEntry_Returns409ThenNamesTheTarget()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Zeiterfassung Pro");
        await StoreAsync(target);

        await using (var connection = new NpgsqlConnection(Api.ConnectionString))
        {
            await connection.OpenAsync(Cancellation);
            await using var other = await connection.BeginTransactionAsync(Cancellation);
            await using (var hold = new NpgsqlCommand(
                             $"""SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = '{published.EntryId}' FOR UPDATE""", connection, other))
            {
                await hold.ExecuteScalarAsync(Cancellation);
            }

            // The merge touches no entry, so the held row does not stop it.
            await MergeAsync(published.SoftwareProductId, target.Id);
            using var busy = await PublishAsync(client, candidate.Id, ProfileOfOwner);

            await ProblemAsync(busy, HttpStatusCode.Conflict, ProblemTypes.Conflict);
            await other.RollbackAsync(Cancellation);
        }

        await using (var directory = Directory())
        {
            (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(1);
        }

        using var afterwards = await PublishAsync(client, candidate.Id, ProfileOfOwner);
        (await PublishedAsync(afterwards)).ShouldSatisfyAllConditions(
            r => r.EntryId.ShouldBe(published.EntryId),
            r => r.SoftwareProductId.ShouldBe(target.Id),
            r => r.VersionNumber.ShouldBe(2));
        (await CandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(published.SoftwareProductId);
    }

    /// <summary>
    /// #562 in Flow B: a candidate linked („Merken“) before its product was merged publishes
    /// under the target, and its stored link stays the duplicate's.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Publish_CandidateLinkedBeforeItsProductWasMerged_PublishesUnderTheTargetAndKeepsTheStoredLink))]
    [Trait("Invariant", "PUB-07")]
    public async Task Publish_CandidateLinkedBeforeItsProductWasMerged_PublishesUnderTheTargetAndKeepsTheStoredLink()
    {
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        await StoreAsync(target, duplicate);
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        (await client.PatchCurrentAsync($"/api/v1/candidates/{candidate.Id}", new { softwareProductId = duplicate.Id }, Cancellation))
            .StatusCode.ShouldBe(HttpStatusCode.OK);
        await MergeAsync(duplicate.Id, target.Id);

        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner);

        (await PublishedAsync(response)).SoftwareProductId.ShouldBe(target.Id);
        await using var directory = Directory();
        (await directory.PublishedEntries.SingleAsync(Cancellation)).SoftwareProductId.ShouldBe(target.Id);
        (await CandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(duplicate.Id);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Publish_ChosenProduct_LinksItAndAMergedOneMeansItsTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Publish_ChosenProduct_LinksItAndAMergedOneMeansItsTarget()
    {
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        duplicate.MergeInto(target);
        await StoreAsync(target, duplicate);
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner, softwareProductId: duplicate.Id);

        (await PublishedAsync(response)).SoftwareProductId.ShouldBe(target.Id);
        await using var directory = Directory();
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(2);
        (await directory.PublishedEntries.SingleAsync(Cancellation)).SoftwareProductId.ShouldBe(target.Id);
        (await CandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(target.Id);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("unknown")]
    [InlineData("both")]
    public async Task Publish_NoUsableProductIdentity_Returns400AtProductIdentityAndStoresNothing(string identity)
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        var body = Body(ProfileOfOwner);
        body["productIdentity"] = identity switch
        {
            "unknown" => new JsonObject { ["softwareProductId"] = Guid.NewGuid() },
            "both" => new JsonObject { ["softwareProductId"] = Guid.NewGuid(), ["createNew"] = true },
            _ => null,
        };

        using var response = await client.PostAsJsonAsync(PublicationPath(candidate.Id), body, Cancellation);

        await ShouldBeValidationProblemAsync(response, "productIdentity");
        await ShouldHaveStoredNothingAsync();
    }

    [Theory(DisplayName = "INV:PUB-09 " + nameof(Publish_ProfileThatIsNotTheCallers_Returns400AtTheProfileAndStoresNothing))]
    [Trait("Invariant", "PUB-09")]
    [InlineData("missing")]
    [InlineData("unknown")]
    [InlineData("ofAnotherUser")]
    public async Task Publish_ProfileThatIsNotTheCallers_Returns400AtTheProfileAndStoresNothing(string profile)
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        var body = Body(ProfileOfOwner, createNew: true);
        body["contributorProfileId"] = profile switch
        {
            "unknown" => Guid.NewGuid(),
            "ofAnotherUser" => ProfileOfEditor,
            _ => null,
        };

        using var response = await client.PostAsJsonAsync(PublicationPath(candidate.Id), body, Cancellation);

        // The same answer for all three: it says nothing about somebody else's profile (PRV-04).
        await ShouldBeValidationProblemAsync(response, "contributorProfileId");
        await ShouldHaveStoredNothingAsync();
    }

    [Fact]
    public async Task Publish_WithoutClientRequestId_Returns400AtTheIdAndStoresNothing()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        var body = Body(ProfileOfOwner, createNew: true);
        body.Remove("clientRequestId");

        using var response = await client.PostAsJsonAsync(PublicationPath(candidate.Id), body, Cancellation);

        await ShouldBeValidationProblemAsync(response, "clientRequestId");
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:WSP-05 " + nameof(Publish_ArchivedProject_Returns409ProjectArchivedAndStoresNothing))]
    [Trait("Invariant", "WSP-05")]
    public async Task Publish_ArchivedProject_Returns409ProjectArchivedAndStoresNothing()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        var projectPath = $"/api/v1/projects/{candidate.ProcurementProjectId}";
        using (var archive = await client.PatchCurrentAsync(projectPath, new { status = "archived" }, Cancellation))
        {
            archive.StatusCode.ShouldBe(HttpStatusCode.OK, await archive.Content.ReadAsStringAsync(Cancellation));
        }

        using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);

        await ProblemAsync(response, HttpStatusCode.Conflict, ProblemTypes.ProjectArchived);
        await ShouldHaveStoredNothingAsync();
    }

    [Fact(DisplayName = "INV:SEC-10 " + nameof(Publish_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing))]
    [Trait("Invariant", "SEC-10")]
    public async Task Publish_UnconfirmedAddress_Returns403EmailUnconfirmedAndStoresNothing()
    {
        var profile = ContributorProfile.Create("Unbestätigt", ContributorKind.Individual, Clock.GetUtcNow());
        await StoreAsync(
            OrganizationMembership.Create(Fixture.A.Id, TestUsers.ReaderB.Id, OrganizationRole.Editor, Clock.GetUtcNow(), Clock.GetUtcNow()),
            profile,
            UserContributorLink.Create(TestUsers.ReaderB.Id, profile));
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.ReaderB);

        using var response = await PublishAsync(client, candidate.Id, profile.Id, createNew: true);

        await ProblemAsync(response, HttpStatusCode.Forbidden, ProblemTypes.EmailUnconfirmed);
        await ShouldHaveStoredNothingAsync();
    }

    /// <summary>
    /// PRV-02 through the real path: every text of a candidate is marked, the private ones too.
    /// What is published lands in exactly its column of the <c>directory</c> schema; the contacts,
    /// the internal notes, the tester's qualification note and the functional summary land
    /// nowhere in it, and no marked text is logged.
    /// </summary>
    [Fact(DisplayName = "INV:PRV-01 INV:PRV-02 INV:PRV-03 " + nameof(Publish_CandidateWithEveryTextMarked_PublishesOnlyThePublicOnesEachInItsColumnAndLogsNone))]
    [Trait("Invariant", "PRV-01")]
    [Trait("Invariant", "PRV-02")]
    [Trait("Invariant", "PRV-03")]
    public async Task Publish_CandidateWithEveryTextMarked_PublishesOnlyThePublicOnesEachInItsColumnAndLogsNone()
    {
        static string Text(string field) => $"{Marker}{field}-7f3a";
        var now = Clock.GetUtcNow();
        var project = ProcurementProject.Create(Fixture.A.Id, Text("PROJECT"), TestUsers.OwnerA.Id, now);
        var candidate = CandidateProduct.Create(
            project, new CandidateFacts(Text("NAME"), Text("VENDOR"), "https://example.invalid/" + Text("WEBSITE"), Text("SUMMARY")), now);
        candidate.ChangeTestStatus(TestStatus.Tested, removeEvidences: false, now);
        var procedure = candidate.AddEvidence(
            new TestEvidenceFacts(
                WorkspaceTestKind.Procedure, "softwareTest", null, Text("TESTER"), new DateOnly(2026, 1, 15), Text("TESTEDVERSION"),
                "https://example.invalid/" + Text("EVIDENCEURL")),
            now).Evidence!;
        var other = candidate.AddEvidence(
            new TestEvidenceFacts(WorkspaceTestKind.Other, null, Text("OTHERTEST"), Text("OTHERTESTER"), new DateOnly(2026, 1, 16), null, null), now).Evidence!;
        await StoreAsync(
            project,
            candidate,
            CandidatePrivateSection.Of(candidate, Text("CONTACTS"), Text("INTERNAL")),
            TestEvidencePrivateNote.Of(procedure, Text("QUALIFICATION")),
            TestEvidencePrivateNote.Of(other, Text("QUALIFICATION2")));
        JsonArray criteria;
        using (var owner = CreateClient(TestUsers.OwnerA))
        {
            (var listId, criteria) = await SaveAsync(owner, Fixture.A.Id, WebSelection, Cancellation);
            await AssignAsync(owner, project.Id, listId, Cancellation);
        }

        await StoreAsync(AssessmentOf(candidate, RevisionOf(criteria, MiniCatalog.Keys.DefaultOnly), Fulfillment.Barrier, Text("NOTE")));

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
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, TestUsers.OwnerA.Name);
            using var response = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
            await PublishedAsync(response);
            using var republished = await PublishAsync(client, candidate.Id, ProfileOfOwner);
            await PublishedAsync(republished);

            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
        }
        finally
        {
            // Disposing the host flushes the batched PostgreSQL log sink.
            await host.DisposeAsync();
        }

        var stored = await DirectoryValuesAsync();
        var expected = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            // The key the search reads is made of name and vendor.
            ["NAME"] = ["SoftwareProducts.Name", "SoftwareProducts.NormalizedKey"],
            ["VENDOR"] = ["SoftwareProducts.NormalizedKey", "SoftwareProducts.VendorName"],
            ["WEBSITE"] = ["SoftwareProducts.WebsiteUrl"],
            ["TESTER"] = ["PublishedTestEvidences.TestedByName"],
            ["OTHERTESTER"] = ["PublishedTestEvidences.TestedByName"],
            ["TESTEDVERSION"] = ["PublishedTestEvidences.TestedVersion"],
            ["EVIDENCEURL"] = ["PublishedTestEvidences.EvidenceUrl"],
            ["OTHERTEST"] = ["PublishedTestEvidences.OtherTestTypeName"],
            ["NOTE"] = ["PublishedAssessments.EvidenceNote"],
            // Private: never part of a published row (PRV-01, PRV-02).
            ["PROJECT"] = [],
            ["SUMMARY"] = [],
            ["CONTACTS"] = [],
            ["INTERNAL"] = [],
            ["QUALIFICATION"] = [],
            ["QUALIFICATION2"] = [],
        };
        foreach (var (field, columns) in expected)
        {
            ColumnsHolding(stored, Text(field)).ShouldBe(columns, ignoreOrder: false, field);
        }

        // Every marked value found is one of the expected ones: nothing else of the candidate got in.
        var unexpected = stored
            .Where(v => v.Value.Contains(Marker, StringComparison.OrdinalIgnoreCase))
            .Where(v => !expected.Any(e => e.Value.Contains(v.Column) && v.Value.Contains(Text(e.Key), StringComparison.OrdinalIgnoreCase)))
            .ToList();
        unexpected.ShouldBeEmpty();

        // No organisation, project or user id anywhere in the directory (PRV-03); the candidate only on its entry.
        ColumnsHolding(stored, Fixture.A.Id.ToString()).ShouldBeEmpty();
        ColumnsHolding(stored, project.Id.ToString()).ShouldBeEmpty();
        ColumnsHolding(stored, TestUsers.OwnerA.Id).ShouldBeEmpty();
        ColumnsHolding(stored, candidate.Id.ToString()).ShouldBe(["PublishedEntries.SourceCandidateProductId"]);
        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);
    }

    [Fact(DisplayName = "INV:PUB-15 INV:PRV-04 " + nameof(CandidateView_PublishedCandidate_SaysSinceWhenUnderWhichNameAndWhetherTheProfileIsTheCallers))]
    [Trait("Invariant", "PUB-15")]
    [Trait("Invariant", "PRV-04")]
    public async Task CandidateView_PublishedCandidate_SaysSinceWhenUnderWhichNameAndWhetherTheProfileIsTheCallers()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var owner = CreateClient(TestUsers.OwnerA);
        (await ViewAsync(owner, candidate.Id))["publication"].ShouldBeNull();
        (await ProjectViewAsync(owner, candidate))["publication"].ShouldBeNull();
        using var first = await PublishAsync(owner, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);

        // The publisher: the profile is theirs, so they get its id for the next publication.
        var own = (await ViewAsync(owner, candidate.Id))["publication"].ShouldNotBeNull();
        own.ShouldSatisfyAllConditions(
            p => p["softwareProductId"]!.GetValue<Guid>().ShouldBe(published.SoftwareProductId),
            p => p["entryId"]!.GetValue<Guid>().ShouldBe(published.EntryId),
            p => p["firstPublishedAt"]!.GetValue<DateTimeOffset>().ShouldBe(published.PublishedAt),
            p => p["publishedAt"]!.GetValue<DateTimeOffset>().ShouldBe(published.PublishedAt),
            p => p["versionNumber"]!.GetValue<int>().ShouldBe(1),
            p => p["profileDisplayName"]!.GetValue<string>().ShouldBe("Beschaffung Nord"),
            p => p["ownProfile"]!.GetValue<bool>().ShouldBeTrue(),
            p => p["contributorProfileId"]!.GetValue<Guid>().ShouldBe(ProfileOfOwner),
            p => p["changedSince"]!.GetValue<bool>().ShouldBeFalse());

        // Another Editor and a Reader: the name the directory shows, not the profile's id (PRV-04).
        foreach (var member in new[] { TestUsers.EditorA, TestUsers.ReaderA })
        {
            using var client = CreateClient(member);
            var other = (await ViewAsync(client, candidate.Id))["publication"].ShouldNotBeNull().AsObject();
            other["profileDisplayName"]!.GetValue<string>().ShouldBe("Beschaffung Nord");
            other["ownProfile"]!.GetValue<bool>().ShouldBeFalse();
            other.ContainsKey("contributorProfileId").ShouldBeTrue();
            other["contributorProfileId"].ShouldBeNull();
            other.Select(member => member.Key).ShouldBe(
                ["softwareProductId", "entryId", "firstPublishedAt", "publishedAt", "versionNumber", "profileDisplayName", "ownProfile",
                    "contributorProfileId", "changedSince"]);
        }

        // S32: where to look it up and since when — nothing of the profile.
        var row = (await ProjectViewAsync(owner, candidate))["publication"].ShouldNotBeNull().AsObject();
        row.Select(member => member.Key).ShouldBe(["softwareProductId", "firstPublishedAt"]);
        row["softwareProductId"]!.GetValue<Guid>().ShouldBe(published.SoftwareProductId);
        row["firstPublishedAt"]!.GetValue<DateTimeOffset>().ShouldBe(published.PublishedAt);

        // Published again later: the entry is as old as before, its version is new.
        Clock.Advance(TimeSpan.FromHours(1));
        using var again = await PublishAsync(owner, candidate.Id, ProfileOfOwner);
        await PublishedAsync(again);
        var second = (await ViewAsync(owner, candidate.Id))["publication"].ShouldNotBeNull();
        second["firstPublishedAt"]!.GetValue<DateTimeOffset>().ShouldBe(published.PublishedAt);
        second["publishedAt"]!.GetValue<DateTimeOffset>().ShouldBe(published.PublishedAt.AddHours(1));
        second["versionNumber"]!.GetValue<int>().ShouldBe(2);
    }

    /// <summary>
    /// R-PUB-09: the hint „Sie haben seit der Veröffentlichung Änderungen vorgenommen“ is for a
    /// change of what the entry says — not for the organisation's private fields, and not for the
    /// website and the summary, which no entry holds.
    /// </summary>
    [Theory]
    [InlineData("name", true)]
    [InlineData("vendor", true)]
    [InlineData("testStatus", true)]
    [InlineData("evidence", true)]
    [InlineData("assessment", true)]
    [InlineData("website", false)]
    [InlineData("functionalSummary", false)]
    [InlineData("contactNotes", false)]
    [InlineData("internalNotes", false)]
    public async Task CandidateView_ChangeAfterThePublication_IsChangedSinceOnlyForWhatTheEntrySays(string change, bool changedSince)
    {
        var (candidate, criteria) = await CandidateWithListAsync(WebSelection, TestStatus.Tested, "softwareTest");
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        await PublishedAsync(first);
        var path = $"/api/v1/candidates/{candidate.Id}";
        Clock.Advance(TimeSpan.FromMinutes(1));

        using (var changed = change switch
        {
            "testStatus" => await client.PutBelowCurrentAsync(
                $"{path}/test-status", new { testStatus = "notTested", removeEvidences = true }, Cancellation),
            "evidence" => await client.PostAsJsonAsync(
                $"{path}/test-evidences", new { testKind = "own", testedBy = "Intern", testDate = "2026-01-10" }, Cancellation),
            "assessment" => await SetAssessmentAsync(
                client, candidate.Id, RevisionOf(criteria, MiniCatalog.Keys.DefaultOnly), "fulfilled", Cancellation),
            "website" => await client.PatchCurrentAsync(path, new JsonObject { [change] = "https://neu.example" }, Cancellation),
            _ => await client.PatchCurrentAsync(path, new JsonObject { [change] = "Geändert" }, Cancellation),
        })
        {
            changed.IsSuccessStatusCode.ShouldBeTrue(await changed.Content.ReadAsStringAsync(Cancellation));
            if (change is "name" or "vendor" or "testStatus")
            {
                // The answer of the change says it already.
                var answer = (await changed.Content.ReadFromJsonAsync<JsonObject>(Cancellation)).ShouldNotBeNull();
                answer["publication"].ShouldNotBeNull()["changedSince"]!.GetValue<bool>().ShouldBeTrue();
            }
        }

        (await ViewAsync(client, candidate.Id))["publication"].ShouldNotBeNull()["changedSince"]!.GetValue<bool>().ShouldBe(changedSince);

        // Published again, the entry is up to date.
        Clock.Advance(TimeSpan.FromMinutes(1));
        using var again = await PublishAsync(client, candidate.Id, ProfileOfOwner);
        await PublishedAsync(again);
        (await ViewAsync(client, candidate.Id))["publication"].ShouldNotBeNull()["changedSince"]!.GetValue<bool>().ShouldBeFalse();
    }

    [Fact(DisplayName = "INV:PUB-05 " + nameof(CandidateView_EntryWithdrawn_IsNotPublishedAnyMore))]
    [Trait("Invariant", "PUB-05")]
    public async Task CandidateView_EntryWithdrawn_IsNotPublishedAnyMore()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);
        var before = await CandidateAsync(candidate.Id);

        // The workspace stores no copy of the state, so the withdrawal shows at once.
        (await client.DeleteAsync(EntryPath(published.EntryId), Cancellation)).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        (await ViewAsync(client, candidate.Id))["publication"].ShouldBeNull();
        (await ProjectViewAsync(client, candidate))["publication"].ShouldBeNull();

        // Withdrawing leaves the candidate untouched (PUB-05): its link to the product, its version, its dates.
        (await CandidateAsync(candidate.Id)).ShouldSatisfyAllConditions(
            c => c.SoftwareProductId.ShouldBe(published.SoftwareProductId),
            c => c.Version.ShouldBe(before.Version),
            c => c.ModifiedAt.ShouldBe(before.ModifiedAt),
            c => c.StatementChangedAt.ShouldBe(before.StatementChangedAt));
    }

    [Fact(DisplayName = "INV:WSP-04 INV:PRV-03 " + nameof(RemoveCandidate_PublishedCandidate_TheEntryStaysVisibleAndForgetsTheCandidate))]
    [Trait("Invariant", "WSP-04")]
    [Trait("Invariant", "PRV-03")]
    public async Task RemoveCandidate_PublishedCandidate_TheEntryStaysVisibleAndForgetsTheCandidate()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        var (_, neighbour) = await StoreCandidateAsync(TestStatus.NotTested, projectOf: candidate);
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);
        using var second = await PublishAsync(client, neighbour.Id, ProfileOfOwner, createNew: true);
        var kept = await PublishedAsync(second);
        var path = $"/api/v1/candidates/{candidate.Id}";

        using var removed = await client.SendWithTagAsync(HttpMethod.Delete, path, await client.TagOfAsync(path, Cancellation), Cancellation);

        removed.StatusCode.ShouldBe(HttpStatusCode.NoContent, await removed.Content.ReadAsStringAsync(Cancellation));
        await using var directory = Directory();
        var entry = await directory.PublishedEntries.SingleAsync(e => e.Id == published.EntryId, Cancellation);
        entry.ShouldSatisfyAllConditions(
            e => e.SourceCandidateProductId.ShouldBeNull(),
            e => e.State.ShouldBe(EntryState.Published),
            e => e.CurrentVersionId.ShouldNotBeNull(),
            e => e.ContributorProfileId.ShouldBe(ProfileOfOwner));
        (await directory.PublishedEntryVersions.CountAsync(v => v.PublishedEntryId == published.EntryId, Cancellation)).ShouldBe(1);
        // The public page still shows it.
        using var anonymous = CreateClient();
        using var page = await anonymous.GetAsync($"/api/v1/directory/entries/{published.EntryId}", Cancellation);
        page.StatusCode.ShouldBe(HttpStatusCode.OK);
        // Only this candidate's entry was told.
        (await directory.PublishedEntries.SingleAsync(e => e.Id == kept.EntryId, Cancellation)).SourceCandidateProductId.ShouldBe(neighbour.Id);
        (await DirectoryValuesAsync()).ShouldNotContain(v => v.Value.Contains(candidate.Id.ToString(), StringComparison.OrdinalIgnoreCase));
    }

    [Fact(DisplayName = "INV:PRV-03 " + nameof(DeleteOrganisationData_PublishedCandidates_TheirEntriesStayAndForgetThem))]
    [Trait("Invariant", "PRV-03")]
    public async Task DeleteOrganisationData_PublishedCandidates_TheirEntriesStayAndForgetThem()
    {
        var (candidate, _) = await CandidateWithListAsync(WebSelection, TestStatus.NotTested);
        using var client = CreateClient(TestUsers.OwnerA);
        using var first = await PublishAsync(client, candidate.Id, ProfileOfOwner, createNew: true);
        var published = await PublishedAsync(first);

        // As the account deletion calls it for an organisation that ends (TEN-11).
        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        await using (var workspace = Workspace())
        {
            var deletion = new ProjectDeletionService(workspace, scope.ServiceProvider.GetRequiredService<ProcureAccess.Modules.Directory.Contracts.ICandidateEntries>());
            await deletion.DeleteOfOrganizationsAsync([Fixture.A.Id], Cancellation);
        }

        await using var after = Workspace();
        (await after.CandidateProducts.CountAsync(Cancellation)).ShouldBe(0);
        await using var directory = Directory();
        var entry = await directory.PublishedEntries.SingleAsync(e => e.Id == published.EntryId, Cancellation);
        entry.SourceCandidateProductId.ShouldBeNull();
        entry.State.ShouldBe(EntryState.Published);
    }

    private static string PublicationPath(Guid candidateId) => $"/api/v1/candidates/{candidateId}/publication";

    private static string EntryPath(Guid entryId) => $"/api/v1/directory/entries/{entryId}";

    /// <summary>The candidate as <c>GET /candidates/{id}</c> answers it.</summary>
    private static async Task<JsonObject> ViewAsync(HttpClient client, Guid candidateId) =>
        (await client.GetFromJsonAsync<JsonObject>($"/api/v1/candidates/{candidateId}", Cancellation)).ShouldNotBeNull();

    /// <summary>The candidate's row in <c>GET /projects/{id}</c>.</summary>
    private static async Task<JsonObject> ProjectViewAsync(HttpClient client, CandidateProduct candidate)
    {
        var project = (await client.GetFromJsonAsync<JsonObject>($"/api/v1/projects/{candidate.ProcurementProjectId}", Cancellation)).ShouldNotBeNull();
        return project["candidates"]!.AsArray().Single(c => c!["id"]!.GetValue<Guid>() == candidate.Id)!.AsObject();
    }

    private static JsonObject Body(Guid profileId, bool createNew = false, Guid? softwareProductId = null)
    {
        var body = new JsonObject { ["contributorProfileId"] = profileId, ["clientRequestId"] = Guid.NewGuid() };
        if (createNew)
        {
            body["productIdentity"] = new JsonObject { ["createNew"] = true };
        }
        else if (softwareProductId is { } id)
        {
            body["productIdentity"] = new JsonObject { ["softwareProductId"] = id };
        }

        return body;
    }

    /// <summary>A publication as S35 sends it, with a new <c>clientRequestId</c>.</summary>
    private static Task<HttpResponseMessage> PublishAsync(
        HttpClient client, Guid candidateId, Guid profileId, bool createNew = false, Guid? softwareProductId = null) =>
        client.PostAsJsonAsync(PublicationPath(candidateId), Body(profileId, createNew, softwareProductId), Cancellation);

    private static async Task<PublicationResponse> PublishedAsync(HttpResponseMessage response)
    {
        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        return (await response.Content.ReadFromJsonAsync<PublicationResponse>(Cancellation)).ShouldNotBeNull();
    }

    private static async Task<JsonElement> ProblemAsync(HttpResponseMessage response, HttpStatusCode status, string type)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(status, text);
        using var body = JsonDocument.Parse(text);
        body.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/problems/" + type);
        return body.RootElement.Clone();
    }

    private static async Task ShouldBeValidationProblemAsync(HttpResponseMessage response, params string[] errorKeys)
    {
        var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
        problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(errorKeys, ignoreOrder: true);
    }

    private async Task ShouldHaveStoredNothingAsync()
    {
        await using var directory = Directory();
        (await directory.PublishedEntries.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.PublishedEntryVersions.CountAsync(Cancellation)).ShouldBe(0);
        (await directory.SoftwareProducts.CountAsync(Cancellation)).ShouldBe(0);
        await using var workspace = Workspace();
        (await workspace.CandidateProducts.CountAsync(c => c.SoftwareProductId != null, Cancellation)).ShouldBe(0);
    }

    private async Task<(CandidateProduct Candidate, JsonArray Criteria)> CandidateWithListAsync(
        JsonObject selection,
        TestStatus status,
        string? evidenceOf = null,
        Action<string, JsonObject>? adjust = null)
    {
        var (projectId, candidate) = await StoreCandidateAsync(status, evidenceOf);
        using var owner = CreateClient(TestUsers.OwnerA);
        var (listId, criteria) = await SaveAsync(owner, Fixture.A.Id, selection, Cancellation, adjust);
        await AssignAsync(owner, projectId, listId, Cancellation);
        return (candidate, criteria);
    }

    /// <param name="projectOf">A candidate whose project the new one joins; a new project without it.</param>
    private async Task<(Guid ProjectId, CandidateProduct Candidate)> StoreCandidateAsync(
        TestStatus status, string? evidenceOf = null, CandidateProduct? projectOf = null)
    {
        var now = Clock.GetUtcNow();
        var rows = new List<object>();
        ProcurementProject project;
        if (projectOf is null)
        {
            project = ProcurementProject.Create(Fixture.A.Id, "Projekt", TestUsers.OwnerA.Id, now);
            rows.Add(project);
        }
        else
        {
            await using var workspace = Workspace();
            project = await workspace.ProcurementProjects.AsNoTracking().SingleAsync(p => p.Id == projectOf.ProcurementProjectId, Cancellation);
        }

        var candidate = CandidateProduct.Create(
            project, new CandidateFacts("Beispiel Zeiterfassung", "Beispiel GmbH", "https://zeiterfassung.example", "Zeiten erfassen"), now);
        candidate.ChangeTestStatus(status, removeEvidences: false, now);
        rows.Add(candidate);
        rows.Add(CandidatePrivateSection.Of(candidate, "Frau Muster, intern", "Preis verhandeln"));
        if (evidenceOf is not null)
        {
            var evidence = candidate.AddEvidence(
                new TestEvidenceFacts(WorkspaceTestKind.Procedure, evidenceOf, null, "Prüfstelle", new DateOnly(2026, 1, 15), null, null), now).Evidence!;
            rows.Add(TestEvidencePrivateNote.Of(evidence, "Zertifiziert"));
        }

        await StoreAsync([.. rows]);
        return (project.Id, candidate);
    }

    private CandidateAssessment AssessmentOf(CandidateProduct candidate, int revision, Fulfillment value, string? note)
    {
        var row = CandidateAssessment.Of(candidate, revision);
        row.Change(value, note, Clock.GetUtcNow());
        return row;
    }

    private async Task<CandidateProduct> CandidateAsync(Guid id)
    {
        await using var workspace = Workspace();
        return await workspace.CandidateProducts.AsNoTracking().SingleAsync(c => c.Id == id, Cancellation);
    }

    /// <summary>A PlatformAdmin's merge of a stored product into another (SPEC §8.31): the duplicate then means the target.</summary>
    private Task MergeAsync(Guid duplicateId, Guid targetId) =>
        ProductMerges.MergeAsync(Api.ConnectionString, duplicateId, targetId, Cancellation);

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);

    private WorkspaceDbContext Workspace() => new(
        new DbContextOptionsBuilder<WorkspaceDbContext>().UseNpgsql(Api.ConnectionString).Options,
        FixedOrganizationContext.Of(Fixture.A.Id, Fixture.B.Id));

    private static List<string> ColumnsHolding(IReadOnlyList<(string Column, string Value)> stored, string text) =>
        [.. stored.Where(v => v.Value.Contains(text, StringComparison.OrdinalIgnoreCase)).Select(v => v.Column).Distinct().Order(StringComparer.Ordinal)];

    /// <summary>Every value of every row of the <c>directory</c> schema as text, with its <c>table.column</c>.</summary>
    private async Task<IReadOnlyList<(string Column, string Value)>> DirectoryValuesAsync()
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        var tables = new List<string>();
        await using (var list = new NpgsqlCommand(
                         $"SELECT table_name FROM information_schema.tables WHERE table_schema = '{DirectoryDbContext.Schema}'", connection))
        await using (var reader = await list.ExecuteReaderAsync(Cancellation))
        {
            while (await reader.ReadAsync(Cancellation))
            {
                tables.Add(reader.GetString(0));
            }
        }

        var values = new List<(string, string)>();
        foreach (var table in tables.Where(t => t != DirectoryDbContext.HistoryTable))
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
