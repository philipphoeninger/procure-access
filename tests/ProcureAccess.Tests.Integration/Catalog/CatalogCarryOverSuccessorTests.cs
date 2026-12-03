// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Integration.Catalog.ThirdRelease;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;

namespace ProcureAccess.Tests.Integration.Catalog;

/// <summary>
/// The successors <see cref="ICatalogReleaseCarryOver"/> names for a split criterion (S7-20, owner
/// decision O-S7-10; CAT-22): every part that the active selection holds, each branch followed
/// across releases. <c>T.1</c> has <c>99.12</c>, which <c>T.2</c> splits into <c>99.12a</c> and
/// <c>99.12b</c>; each test adds a third release that changes the parts again.
/// </summary>
public sealed class CatalogCarryOverSuccessorTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Later = "99.13";

    /// <summary>The only selection the split criterion applies to (MiniCatalog).</summary>
    private static readonly CatalogSelectionQuery MobileVideo = new(null, ["mobileOpen"], ["base", "video"], []);

    private readonly string _tempReleases = Directory.CreateTempSubdirectory("releases-").FullName;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T2Version, Cancellation);
    }

    public ValueTask DisposeAsync()
    {
        Directory.Delete(_tempReleases, recursive: true);
        return ValueTask.CompletedTask;
    }

    [Fact(DisplayName = "INV:CAT-22 " + nameof(CarryOver_SplitCriterion_ContinuesInEveryPartInListOrder))]
    [Trait("Invariant", "CAT-22")]
    public async Task CarryOver_SplitCriterion_ContinuesInEveryPartInListOrder()
    {
        var result = await CarryOverFromT1Async();

        SuccessorKeysOf(result, Keys.SplitOld).ShouldBe([Keys.SplitA, Keys.SplitB]);
        // A criterion with its own key continues in exactly that one.
        SuccessorKeysOf(result, Keys.VideoOnly).ShouldBe([Keys.VideoOnly]);
        result.Successors.Values.ShouldAllBe(revisions => revisions.Count > 0);
    }

    [Fact(DisplayName = "INV:CAT-22 " + nameof(CarryOver_PartRenamedInALaterRelease_FollowsEachBranchOfTheSplit))]
    [Trait("Invariant", "CAT-22")]
    public async Task CarryOver_PartRenamedInALaterRelease_FollowsEachBranchOfTheSplit()
    {
        // T.3 renames the part 99.12a to 99.13 and keeps 99.12b.
        await ImportAndActivateT3Async(files =>
        {
            files[$"criteria/{Later}.json"] = Superseding(files[$"criteria/{Keys.SplitA}.json"], Keys.SplitA);
            files.Remove($"criteria/{Keys.SplitA}.json");
        });

        var result = await CarryOverFromT1Async();

        SuccessorKeysOf(result, Keys.SplitOld).ShouldBe([Later, Keys.SplitB]);
    }

    [Fact(DisplayName = "INV:CAT-22 " + nameof(CarryOver_PartsMergedAgainInALaterRelease_NamesTheMergedCriterionOnce))]
    [Trait("Invariant", "CAT-22")]
    public async Task CarryOver_PartsMergedAgainInALaterRelease_NamesTheMergedCriterionOnce()
    {
        // T.3 merges both parts into 99.13: both branches of the split end in the same criterion.
        await ImportAndActivateT3Async(files =>
        {
            files[$"criteria/{Later}.json"] = Superseding(files[$"criteria/{Keys.SplitA}.json"], Keys.SplitA, Keys.SplitB);
            files.Remove($"criteria/{Keys.SplitA}.json");
            files.Remove($"criteria/{Keys.SplitB}.json");
        });

        var result = await CarryOverFromT1Async();

        SuccessorKeysOf(result, Keys.SplitOld).ShouldBe([Later]);
    }

    private static IEnumerable<string> SuccessorKeysOf(CatalogCarryOverResult result, string oldKey)
    {
        var old = result.Previous.ShouldNotBeNull().Criteria.Single(c => c.Key == oldKey);
        var keys = result.Selection.ShouldNotBeNull().Criteria.ToDictionary(c => c.RevisionId, c => c.Key);
        return result.Successors[old.RevisionId].Select(id => keys[id]);
    }

    private async Task<CatalogCarryOverResult> CarryOverFromT1Async()
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<ICatalogReleaseCarryOver>()
            .CarryOverAsync(MiniCatalog.T1Version, MobileVideo, Cancellation);
        result.Outcome.ShouldBe(CatalogCarryOverOutcome.CarriedOver);
        return result;
    }

    private Task ImportAndActivateT3Async(Action<Dictionary<string, string>> change) =>
        ThirdRelease.ImportAsync(Api.Factory.Services, Clock, _tempReleases, change, activate: true, Cancellation);
}
