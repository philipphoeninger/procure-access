// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Catalog.Persistence;
using ProcureAccess.Modules.Catalog.Releases;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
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
    private const string T3 = "T.3";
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

    /// <summary>The criterion file <paramref name="json"/> as one that replaces <paramref name="oldKeys"/>.</summary>
    private static string Superseding(string json, params string[] oldKeys)
    {
        var criterion = JsonNode.Parse(json)!.AsObject();
        criterion.Remove("supersedes");
        if (oldKeys.Length > 0)
        {
            criterion["supersedes"] = new JsonArray([.. oldKeys.Select(k => JsonValue.Create(k))]);
        }

        return criterion.ToJsonString();
    }

    /// <summary>
    /// Stores <c>T.3</c> as the files of <c>T.2</c> after <paramref name="change"/> and activates it.
    /// The criteria of <c>T.2</c> no longer name what they replaced: those are criteria of
    /// <c>T.1</c>, and a release names only criteria of the release before it.
    /// </summary>
    private async Task ImportAndActivateT3Async(Action<Dictionary<string, string>> change)
    {
        var files = TestReleaseFolders.FilesOf(MiniCatalog.T2Version);
        files["release.json"] = files["release.json"].Replace(
            $"\"version\": \"{MiniCatalog.T2Version}\"", $"\"version\": \"{T3}\"", StringComparison.Ordinal);
        foreach (var file in files.Keys.Where(f => f.StartsWith("criteria/", StringComparison.Ordinal)).ToList())
        {
            files[file] = Superseding(files[file]);
        }

        change(files);
        foreach (var (path, content) in files)
        {
            var target = Path.Combine(_tempReleases, T3, path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            await File.WriteAllTextAsync(target, content, Cancellation);
        }

        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
            (await new CatalogReleaseImporter(db, Clock).ImportAsync(_tempReleases, T3, Cancellation)).Errors.ShouldBeEmpty();
        }

        var error = new StringWriter();
        var exitCode = await CatalogModule.RunCommandAsync(
            Api.Factory.Services, ["catalog", "activate", T3], TextWriter.Null, error, Cancellation);
        exitCode.ShouldBe(0, error.ToString());
    }
}
