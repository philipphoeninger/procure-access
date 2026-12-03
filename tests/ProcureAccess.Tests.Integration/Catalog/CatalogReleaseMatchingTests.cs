// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Projection;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;

namespace ProcureAccess.Tests.Integration.Catalog;

/// <summary>
/// <see cref="ICatalogReleaseMatching"/> on the imported MiniCatalog (ARCHITECTURE §5.1; CAT-03,
/// CAT-04; S7-23): the successor rows as the import wrote them, the revisions of both releases,
/// chains over a third release, and the Directory's projection on the catalog's answer.
/// </summary>
public sealed class CatalogReleaseMatchingTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string Later = "99.13";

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

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_StatementOfT1AgainstAListOfT2_FollowsEveryRowOfTheTable))]
    [Trait("Invariant", "CAT-03")]
    public async Task Match_StatementOfT1AgainstAListOfT2_FollowsEveryRowOfTheTable()
    {
        var match = await MatchAsync(MiniCatalog.T1Version, MiniCatalog.T2Version);
        var same = await MatchAsync(MiniCatalog.T1Version, MiniCatalog.T1Version);
        var t1Revisions = same.Criteria.ToDictionary(c => c.Key, c => c.RevisionId);
        var byKey = match.Criteria.ToDictionary(c => c.Key);

        match.Criteria.Count.ShouldBe(16, "every criterion of the list's release, and only those");
        byKey.ShouldNotContainKey(Keys.Removed);
        // Unchanged: the same revision in both releases. Changed: the revision the statement's release had.
        byKey[Keys.DefaultOnly].ShouldBe(new CatalogCriterionMatch(
            Keys.DefaultOnly, t1Revisions[Keys.DefaultOnly], Keys.DefaultOnly, t1Revisions[Keys.DefaultOnly]));
        byKey[Keys.Changed].MatchedRevisionId.ShouldBe(t1Revisions[Keys.Changed]);
        byKey[Keys.Changed].RevisionId.ShouldNotBe(t1Revisions[Keys.Changed]);
        byKey[Keys.RenamedNew].ShouldSatisfyAllConditions(
            c => c.MatchedKey.ShouldBe(Keys.RenamedOld),
            c => c.MatchedRevisionId.ShouldBe(t1Revisions[Keys.RenamedOld]));
        foreach (var notCovered in new[] { Keys.Added, Keys.Merged, Keys.SplitA, Keys.SplitB })
        {
            byKey[notCovered].ShouldSatisfyAllConditions(
                c => c.MatchedKey.ShouldBeNull(notCovered),
                c => c.MatchedRevisionId.ShouldBeNull(notCovered));
        }
    }

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_RenamedAgainInAThirdRelease_FollowsTheChainOfRenames))]
    [Trait("Invariant", "CAT-03")]
    public async Task Match_RenamedAgainInAThirdRelease_FollowsTheChainOfRenames()
    {
        // T.1 99.8 → T.2 99.9 → T.3 99.13: two renames in a row.
        await ImportT3Async(files =>
        {
            files[$"criteria/{Later}.json"] = ThirdRelease.Superseding(files[$"criteria/{Keys.RenamedNew}.json"], Keys.RenamedNew);
            files.Remove($"criteria/{Keys.RenamedNew}.json");
        });

        var older = await MatchAsync(MiniCatalog.T1Version, ThirdRelease.Version);
        var newer = await MatchAsync(ThirdRelease.Version, MiniCatalog.T1Version);

        older.Criteria.Single(c => c.Key == Later).MatchedKey.ShouldBe(Keys.RenamedOld);
        newer.Criteria.Single(c => c.Key == Keys.RenamedOld).MatchedKey.ShouldBe(Later);
    }

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_PartOfASplitRenamedInAThirdRelease_StaysWithoutAMatch))]
    [Trait("Invariant", "CAT-03")]
    public async Task Match_PartOfASplitRenamedInAThirdRelease_StaysWithoutAMatch()
    {
        // T.1 99.12 → T.2 99.12a + 99.12b (split) → T.3 99.12a renamed to 99.13.
        await ImportT3Async(files =>
        {
            files[$"criteria/{Later}.json"] = ThirdRelease.Superseding(files[$"criteria/{Keys.SplitA}.json"], Keys.SplitA);
            files.Remove($"criteria/{Keys.SplitA}.json");
        });

        var fromT1 = await MatchAsync(MiniCatalog.T1Version, ThirdRelease.Version);
        var fromT2 = await MatchAsync(MiniCatalog.T2Version, ThirdRelease.Version);

        fromT1.Criteria.Single(c => c.Key == Later).MatchedKey.ShouldBeNull("a split on the way ends the chain");
        fromT2.Criteria.Single(c => c.Key == Later).MatchedKey.ShouldBe(Keys.SplitA, "the last step alone is a rename");
    }

    [Fact]
    public async Task Match_ReleaseThatIsNotStored_AnswersNull()
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var matching = scope.ServiceProvider.GetRequiredService<ICatalogReleaseMatching>();

        (await matching.MatchAsync("T.9", MiniCatalog.T2Version, Cancellation)).ShouldBeNull();
        (await matching.MatchAsync(MiniCatalog.T1Version, "T.9", Cancellation)).ShouldBeNull();
    }

    /// <summary>
    /// The whole way of S7-27: a version published under T.1 with „Erfüllt“ for every criterion of
    /// that release, shown against a list of T.2.
    /// </summary>
    [Fact(DisplayName = "INV:CAT-04 " + nameof(Projection_OlderStatementAgainstANewerList_KeepsNotCoveredApartFromEveryLevel))]
    [Trait("Invariant", "CAT-04")]
    public async Task Projection_OlderStatementAgainstANewerList_KeepsNotCoveredApartFromEveryLevel()
    {
        var match = await MatchAsync(MiniCatalog.T1Version, MiniCatalog.T2Version);
        var t1 = await MatchAsync(MiniCatalog.T1Version, MiniCatalog.T1Version);
        var stored = t1.Criteria.ToDictionary(c => c.RevisionId, _ => Fulfillment.Fulfilled);

        var projected = CrossReleaseProjection.Project(match.Criteria.Select(c => c.RevisionId), match, stored);

        var byKey = match.Criteria.ToDictionary(c => c.Key, c => projected[c.RevisionId]);
        byKey.Where(c => c.Value == ProjectedFulfillment.NotCoveredByThisRelease).Select(c => c.Key)
            .ShouldBe([Keys.Added, Keys.Merged, Keys.SplitA, Keys.SplitB], ignoreOrder: true);
        byKey.Where(c => c.Value != ProjectedFulfillment.NotCoveredByThisRelease)
            .ShouldAllBe(c => c.Value == ProjectedFulfillment.Fulfilled);
        byKey.Count.ShouldBe(16);
    }

    private async Task<CatalogReleaseMatch> MatchAsync(string statementRelease, string listRelease)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var match = await scope.ServiceProvider.GetRequiredService<ICatalogReleaseMatching>()
            .MatchAsync(statementRelease, listRelease, Cancellation);
        return match.ShouldNotBeNull();
    }

    private Task ImportT3Async(Action<Dictionary<string, string>> change) =>
        ThirdRelease.ImportAsync(Api.Factory.Services, Clock, _tempReleases, change, activate: false, Cancellation);
}
