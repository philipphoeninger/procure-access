// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Integration.Workspace.ProjectLists;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;
using PublishedFulfillment = ProcureAccess.Modules.Directory.Contracts.Fulfillment;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// One contract for the three write paths (S8-26; S7-22 open point 3, S7-24 P5; CAT-15, PUB-12):
/// the criteria a path lets a statement assess and the levels it lets each take are the
/// catalog's, converted by <see cref="ScopeRatings"/> — never the client's. Each test resolves
/// the catalog for what its path states, converts the resolution with <see cref="ScopeRatings"/>
/// and then asks the real endpoint for every criterion of the release with every level: the path
/// accepts exactly the pairs of that scope. No „Geprüft nach …“ criterion is in any scope
/// (CAT-17).
/// </summary>
/// <remarks>
/// What each path states: Flow B the selection of the project's list with its included criteria
/// (<see cref="ICatalogSelectionResolver"/>), Flow E its app types and product parts (the same
/// resolver), Flow D its app types (<see cref="ICatalogReportCriteria"/>, across all product
/// parts). The rules of each path beyond this contract are in the tests of the path.
/// </remarks>
public sealed class WritePathScopeContractTests(ApiFixture api) : WritePathTest(api)
{
    [Fact(DisplayName = "INV:CAT-15 INV:PUB-12 " + nameof(FlowB_ScopeAndLevels_AreTheIncludedRequirementsOfTheListAsScopeRatingsConvertsThem))]
    [Trait("Invariant", "CAT-15")]
    [Trait("Invariant", "PUB-12")]
    [Trait("Kind", "Contract")]
    public async Task FlowB_ScopeAndLevels_AreTheIncludedRequirementsOfTheListAsScopeRatingsConvertsThem()
    {
        // 99.3 is excluded from the list, so it is not in the scope although the catalog resolves it.
        var candidate = await CandidateWithListAsync(
            "Beispiel Zeiterfassung", "Beispiel GmbH", TestStatus.NotTested, WebAndMobileSelection,
            (key, entry) => entry["isIncluded"] = key != Keys.DefaultOnly);
        var scope = (await ResolvedScopeAsync(new CatalogSelectionQuery(null, ["web", "mobileOpen"], ["base"], ["softwareTest"])))
            .Where(c => c.CriterionRevisionId != RevisionOf(Keys.DefaultOnly)).ToList();
        ShouldBeAScopeWorthTesting(scope);
        using var owner = CreateClient(TestUsers.OwnerA);

        // The Workspace refuses a level before it is stored (S6-18), so the publication can state only what was accepted here.
        var stated = new Dictionary<int, PublishedFulfillment>();
        foreach (var criterion in scope)
        {
            foreach (var (name, value) in Levels)
            {
                using var saved = await SetAssessmentAsync(owner, candidate.Id, criterion.CriterionRevisionId, name, Cancellation);
                var allowed = criterion.AllowedRatings.Contains(value);
                saved.IsSuccessStatusCode.ShouldBe(allowed, $"{criterion.CriterionRevisionId} {name}: {await saved.Content.ReadAsStringAsync(Cancellation)}");
                if (allowed)
                {
                    stated[criterion.CriterionRevisionId] = value;
                }
                else
                {
                    saved.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
                }
            }
        }

        var (_, entryId) = await PublishedAsync(await PublishCandidateAsync(candidate));

        // A workspace entry stores a row for every criterion of its scope (PUB-12): the rows are the scope.
        await using var directory = Directory();
        var rows = (await AssessmentsOfAsync(directory, entryId)).ToDictionary(a => a.CriterionRevisionId, a => a.Fulfillment);
        rows.Keys.ShouldBe(scope.Select(c => c.CriterionRevisionId), ignoreOrder: true);
        foreach (var criterion in scope)
        {
            rows[criterion.CriterionRevisionId].ShouldBe(
                stated.GetValueOrDefault(criterion.CriterionRevisionId, PublishedFulfillment.Unknown), $"{criterion.CriterionRevisionId}");
        }
    }

    [Fact(DisplayName = "INV:CAT-15 " + nameof(FlowD_CriteriaAndLevels_AreTheCatalogsReportCriteriaAsScopeRatingsConvertsThem))]
    [Trait("Invariant", "CAT-15")]
    [Trait("Kind", "Contract")]
    public async Task FlowD_CriteriaAndLevels_AreTheCatalogsReportCriteriaAsScopeRatingsConvertsThem()
    {
        var (productId, _) = await PublishedAsync(await PublishVendorResultAsync(NewProduct("Fiktiva Planer", "Fiktiva GmbH"), wasTested: false));
        IReadOnlyList<PublicationScopeCriterion> scope;
        await using (var services = Api.Factory.Services.CreateAsyncScope())
        {
            var offered = await services.ServiceProvider.GetRequiredService<ICatalogReportCriteria>().GetAsync(["web"], Cancellation);
            scope = [.. offered.ShouldNotBeNull().Criteria.Select(c => new PublicationScopeCriterion(c.RevisionId, ScopeRatings.Of(c.AllowedRatings)))];
        }

        ShouldBeAScopeWorthTesting(scope);

        await ShouldAcceptExactlyAsync(scope, rowForEveryScopeCriterion: false, assessments => PublishReportAsync(productId, ["web"], assessments));
    }

    [Fact(DisplayName = "INV:CAT-15 INV:PUB-12 " + nameof(FlowE_ScopeAndLevels_AreTheCatalogsResolutionOfAppTypesAndProductPartsAsScopeRatingsConvertsIt))]
    [Trait("Invariant", "CAT-15")]
    [Trait("Invariant", "PUB-12")]
    [Trait("Kind", "Contract")]
    public async Task FlowE_ScopeAndLevels_AreTheCatalogsResolutionOfAppTypesAndProductPartsAsScopeRatingsConvertsIt()
    {
        var scope = await ResolvedScopeAsync(new CatalogSelectionQuery(null, ["web"], ["base"], []));
        ShouldBeAScopeWorthTesting(scope);
        var number = 0;

        // A product of its own for every publication: a second statement of one profile about one product is a republication.
        await ShouldAcceptExactlyAsync(
            scope, rowForEveryScopeCriterion: true, assessments => PublishVendorResultAsync(NewProduct($"Fiktiva Planer {++number}", "Fiktiva GmbH"), wasTested: false, assessments));
    }

    /// <summary>
    /// For every level: a statement that gives every criterion of the release that level is
    /// refused at exactly the criteria outside <paramref name="scope"/> and at the levels
    /// <paramref name="scope"/> does not allow, and the statement left without them is published
    /// with one row for each of its pairs — and, for a test result
    /// (<paramref name="rowForEveryScopeCriterion"/>), a row „Nicht eingeschätzt“ for every other
    /// criterion of the scope and for none outside it (PUB-12); a report stores only what it assessed (PUB-16).
    /// </summary>
    private async Task ShouldAcceptExactlyAsync(
        IReadOnlyList<PublicationScopeCriterion> scope, bool rowForEveryScopeCriterion, Func<JsonArray, Task<HttpResponseMessage>> publishAsync)
    {
        var allowed = scope.ToDictionary(c => c.CriterionRevisionId, c => c.AllowedRatings);
        await using var directory = Directory();
        foreach (var (name, value) in Levels)
        {
            var expected = new List<string>();
            var accepted = new List<int>();
            for (var index = 0; index < Criteria.Count; index++)
            {
                if (!allowed.TryGetValue(Criteria[index].RevisionId, out var levels))
                {
                    expected.Add($"assessments[{index}].criterionRevisionId");
                }
                else if (!levels.Contains(value))
                {
                    expected.Add($"assessments[{index}].value");
                }
                else
                {
                    accepted.Add(Criteria[index].RevisionId);
                }
            }

            // The procedure criteria and the criteria of other app types and parts make every such statement a refused one.
            expected.ShouldNotBeEmpty();
            var rowsBefore = await directory.PublishedAssessments.CountAsync(Cancellation);
            var refused = await publishAsync([.. Criteria.Select(c => (JsonNode)Assessment(c.RevisionId, name))]);
            (await ErrorKeysAsync(refused, HttpStatusCode.BadRequest)).ShouldBe(expected, ignoreOrder: true, name);
            (await directory.PublishedAssessments.CountAsync(Cancellation)).ShouldBe(rowsBefore, name);

            if (accepted.Count > 0)
            {
                var (_, entryId) = await PublishedAsync(await publishAsync([.. accepted.Select(id => (JsonNode)Assessment(id, name))]));
                var rows = await AssessmentsOfAsync(directory, entryId);
                rows.Where(a => a.Fulfillment == value).Select(a => a.CriterionRevisionId).ShouldBe(accepted, ignoreOrder: true, name);
                var silent = rows.Where(a => a.Fulfillment != value).ToList();
                silent.ShouldAllBe(a => a.Fulfillment == PublishedFulfillment.Unknown);
                silent.Select(a => a.CriterionRevisionId).ShouldBe(
                    rowForEveryScopeCriterion ? allowed.Keys.Except(accepted) : [], ignoreOrder: true, name);
            }
        }
    }

    /// <summary>The assessment rows of the versions of an entry — one version in these tests.</summary>
    private static Task<List<PublishedAssessment>> AssessmentsOfAsync(DirectoryDbContext directory, Guid entryId) =>
        directory.PublishedEntryVersions.AsNoTracking().Where(v => v.PublishedEntryId == entryId).SelectMany(v => v.Assessments).ToListAsync(Cancellation);

    /// <summary>The requirement criteria the catalog resolves for <paramref name="query"/> under <c>T.1</c>, each through <see cref="ScopeRatings.ScopeCriterionOf"/>.</summary>
    private async Task<IReadOnlyList<PublicationScopeCriterion>> ResolvedScopeAsync(CatalogSelectionQuery query)
    {
        await using var services = Api.Factory.Services.CreateAsyncScope();
        var resolved = await services.ServiceProvider.GetRequiredService<ICatalogSelectionResolver>()
            .ResolveAsync(MiniCatalog.T1Version, query, Cancellation);
        return [.. resolved.Selection.ShouldNotBeNull().Criteria.Where(c => c.Kind == CriterionKind.Requirement).Select(ScopeRatings.ScopeCriterionOf)];
    }

    /// <summary>
    /// The contract proves something only when the scope is a real part of the release and its
    /// criteria differ in their levels: some criterion outside it, a procedure criterion in the
    /// release and none in the scope, and at least one criterion that does not allow all six.
    /// </summary>
    private void ShouldBeAScopeWorthTesting(IReadOnlyList<PublicationScopeCriterion> scope)
    {
        var procedures = Criteria.Where(c => c.Kind == CriterionKind.TestProcedure).Select(c => c.RevisionId).ToList();
        procedures.ShouldNotBeEmpty();
        scope.Select(c => c.CriterionRevisionId).Intersect(procedures).ShouldBeEmpty("a „Geprüft nach …“ criterion is never assessed (CAT-17)");
        scope.Count.ShouldBeInRange(2, Criteria.Count - procedures.Count - 1);
        scope.ShouldContain(c => c.AllowedRatings.Count < Levels.Count);
        scope.ShouldContain(c => c.AllowedRatings.Count > 0);
    }
}
