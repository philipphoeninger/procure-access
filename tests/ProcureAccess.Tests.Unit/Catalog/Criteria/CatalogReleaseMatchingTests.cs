// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Criteria;
using ProcureAccess.Modules.Catalog.Domain;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;

namespace ProcureAccess.Tests.Unit.Catalog.Criteria;

/// <summary>
/// Which criterion of a statement's release a criterion of a list's release is compared with
/// (ARCHITECTURE §5.1 „Cross-release matching“; CAT-03; S7-23): one test per row of the table on
/// the MiniCatalog, the rename, the merge and the split, both directions, and chains over a third
/// release (owner decisions S7-20 4 (a), S7-23 5 (a)).
/// </summary>
public class CatalogReleaseMatchingTests
{
    private static readonly MiniCatalog Catalog = MiniCatalog.Build(MiniCatalogValues.InMemory());

    /// <summary>The list is pinned to T.2, the statement was published under T.1.</summary>
    private static readonly Dictionary<string, string?> OlderStatement =
        CatalogReleaseMatching.MatchKeys(KeysOf(Catalog.T2), KeysOf(Catalog.T1), Replacements());

    /// <summary>The list is pinned to T.1, the statement was published under T.2.</summary>
    private static readonly Dictionary<string, string?> NewerStatement =
        CatalogReleaseMatching.MatchKeys(KeysOf(Catalog.T1), KeysOf(Catalog.T2), Replacements());

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_KeyInBothReleases_IsComparedWithItself))]
    [Trait("Invariant", "CAT-03")]
    public void Match_KeyInBothReleases_IsComparedWithItself()
    {
        OlderStatement[Keys.DefaultOnly].ShouldBe(Keys.DefaultOnly);
        // A new revision of the same criterion is still the same key.
        OlderStatement[Keys.Changed].ShouldBe(Keys.Changed);
        OlderStatement[Keys.ProcedureSoftwareTest].ShouldBe(Keys.ProcedureSoftwareTest);
        NewerStatement[Keys.Changed].ShouldBe(Keys.Changed);
    }

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_KeyAddedAfterTheStatement_HasNoMatch))]
    [Trait("Invariant", "CAT-03")]
    public void Match_KeyAddedAfterTheStatement_HasNoMatch() =>
        OlderStatement[Keys.Added].ShouldBeNull();

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_KeyRemovedInTheListsRelease_IsLeftOutEntirely))]
    [Trait("Invariant", "CAT-03")]
    public void Match_KeyRemovedInTheListsRelease_IsLeftOutEntirely()
    {
        OlderStatement.ShouldNotContainKey(Keys.Removed);
        OlderStatement.Values.ShouldNotContain(Keys.Removed);
        OlderStatement.Keys.ShouldBe(KeysOf(Catalog.T2), ignoreOrder: true);
    }

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_CriterionRenamedOneToOne_IsComparedWithItsPredecessor))]
    [Trait("Invariant", "CAT-03")]
    public void Match_CriterionRenamedOneToOne_IsComparedWithItsPredecessor() =>
        OlderStatement[Keys.RenamedNew].ShouldBe(Keys.RenamedOld);

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_MergedCriterion_HasNoMatch))]
    [Trait("Invariant", "CAT-03")]
    public void Match_MergedCriterion_HasNoMatch() =>
        OlderStatement[Keys.Merged].ShouldBeNull();

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_PartsOfASplit_HaveNoMatchSoNoAssessmentIsCopied))]
    [Trait("Invariant", "CAT-03")]
    public void Match_PartsOfASplit_HaveNoMatchSoNoAssessmentIsCopied()
    {
        OlderStatement[Keys.SplitA].ShouldBeNull();
        OlderStatement[Keys.SplitB].ShouldBeNull();
        OlderStatement.Values.ShouldNotContain(Keys.SplitOld);
    }

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_StatementNewerThanTheList_FollowsTheSameRulesForwards))]
    [Trait("Invariant", "CAT-03")]
    public void Match_StatementNewerThanTheList_FollowsTheSameRulesForwards()
    {
        NewerStatement[Keys.RenamedOld].ShouldBe(Keys.RenamedNew);
        // The statement's release no longer has it, was merged or was split: not covered there.
        NewerStatement[Keys.Removed].ShouldBeNull();
        NewerStatement[Keys.MergedA].ShouldBeNull();
        NewerStatement[Keys.MergedB].ShouldBeNull();
        NewerStatement[Keys.SplitOld].ShouldBeNull();
        NewerStatement.ShouldNotContainKey(Keys.Added);
    }

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_SameRelease_MatchesEveryCriterionWithItself))]
    [Trait("Invariant", "CAT-03")]
    public void Match_SameRelease_MatchesEveryCriterionWithItself()
    {
        var same = CatalogReleaseMatching.MatchKeys(KeysOf(Catalog.T2), KeysOf(Catalog.T2), []);

        same.ShouldAllBe(pair => pair.Value == pair.Key);
    }

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Match_ChainOfRenames_IsFollowedInBothDirections))]
    [Trait("Invariant", "CAT-03")]
    public void Match_ChainOfRenames_IsFollowedInBothDirections()
    {
        CriterionReplacement[] renamedTwice = [new("a", "b"), new("b", "c")];

        CatalogReleaseMatching.MatchKeys(["c"], ["a"], renamedTwice)["c"].ShouldBe("a");
        CatalogReleaseMatching.MatchKeys(["a"], ["c"], renamedTwice)["a"].ShouldBe("c");
        // The release in between is matched after one step.
        CatalogReleaseMatching.MatchKeys(["c"], ["b"], renamedTwice)["c"].ShouldBe("b");
    }

    [Theory(DisplayName = "INV:CAT-03 " + nameof(Match_ChainWithASplitOrAMergeOnTheWay_HasNoMatch))]
    [Trait("Invariant", "CAT-03")]
    [InlineData("split, then a part renamed")]
    [InlineData("renamed, then split")]
    [InlineData("merged, then renamed")]
    [InlineData("renamed, then merged")]
    public void Match_ChainWithASplitOrAMergeOnTheWay_HasNoMatch(string chain)
    {
        // Each case leads from the old key "a" to the new key "z" over one step that is not 1:1.
        CriterionReplacement[] replacements = chain switch
        {
            "split, then a part renamed" => [new("a", "b1"), new("a", "b2"), new("b1", "z")],
            "renamed, then split" => [new("a", "b"), new("b", "z"), new("b", "y")],
            "merged, then renamed" => [new("a", "b"), new("x", "b"), new("b", "z")],
            "renamed, then merged" => [new("a", "b"), new("b", "z"), new("x", "z")],
            _ => throw new ArgumentOutOfRangeException(nameof(chain)),
        };

        CatalogReleaseMatching.MatchKeys(["z"], ["a", "x"], replacements)["z"].ShouldBeNull();
        CatalogReleaseMatching.MatchKeys(["a"], ["z", "y"], replacements)["a"].ShouldBeNull();
    }

    [Fact]
    public void Match_ReplacementsThatFormACircle_EndWithoutAMatch()
    {
        // The importer refuses this; a circle in the rows must still not hang a request.
        CriterionReplacement[] circle = [new("a", "b"), new("b", "a")];

        CatalogReleaseMatching.MatchKeys(["a"], ["z"], circle)["a"].ShouldBeNull();
    }

    private static List<string> KeysOf(CatalogRelease release) =>
        [.. release.Criteria.Select(c => c.Revision.Criterion.Key)];

    /// <summary>Every successor row of the MiniCatalog, as the database would hold them.</summary>
    private static List<CriterionReplacement> Replacements() =>
        [.. Catalog.Releases
            .SelectMany(r => r.Criteria.Select(c => c.Revision.Criterion))
            .Distinct()
            .SelectMany(c => c.SuccessorKeys.Select(successor => new CriterionReplacement(c.Key, successor)))];
}
