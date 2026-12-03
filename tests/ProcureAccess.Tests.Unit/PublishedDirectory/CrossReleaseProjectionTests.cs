// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Projection;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The levels of a published version projected onto a criteria list of another catalog release
/// (ARCHITECTURE §5.1; CAT-03, CAT-04; S7-23). The match is the catalog's
/// (<c>CatalogReleaseMatchingTests</c>); here: what each kind of match becomes.
/// </summary>
public class CrossReleaseProjectionTests
{
    // Revisions of the list's release (1x) and of the statement's release (2x).
    private const int Same = 10;
    private const int Renamed = 11;
    private const int Added = 12;
    private const int SplitPart = 13;
    private const int OutsideScope = 14;
    private const int OldSame = 20;
    private const int OldRenamed = 21;
    private const int OldSplit = 23;
    private const int OldOutsideScope = 24;
    private const int OldRemoved = 25;

    private static readonly CatalogReleaseMatch Match = new(
    [
        new("99.1", Same, "99.1", OldSame),
        new("99.9", Renamed, "99.8", OldRenamed),
        new("99.11", Added, null, null),
        new("99.12a", SplitPart, null, null),
        new("99.3", OutsideScope, "99.3", OldOutsideScope),
    ]);

    /// <summary>What the version stored: also the split criterion and one the list's release removed.</summary>
    private static readonly Dictionary<int, Fulfillment> Stored = new()
    {
        [OldSame] = Fulfillment.Fulfilled,
        [OldRenamed] = Fulfillment.Barrier,
        [OldSplit] = Fulfillment.Fulfilled,
        [OldRemoved] = Fulfillment.Blockade,
    };

    private static readonly IReadOnlyDictionary<int, ProjectedFulfillment> Projected =
        CrossReleaseProjection.Project([Same, Renamed, Added, SplitPart, OutsideScope], Match, Stored);

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Project_KeyInBothReleases_ShowsTheStoredLevel))]
    [Trait("Invariant", "CAT-03")]
    public void Project_KeyInBothReleases_ShowsTheStoredLevel() =>
        Projected[Same].ShouldBe(ProjectedFulfillment.Fulfilled);

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Project_RenamedCriterion_ShowsTheLevelStoredUnderItsPredecessor))]
    [Trait("Invariant", "CAT-03")]
    public void Project_RenamedCriterion_ShowsTheLevelStoredUnderItsPredecessor() =>
        Projected[Renamed].ShouldBe(ProjectedFulfillment.Barrier);

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Project_CriterionAddedLater_IsNotCovered))]
    [Trait("Invariant", "CAT-03")]
    public void Project_CriterionAddedLater_IsNotCovered() =>
        Projected[Added].ShouldBe(ProjectedFulfillment.NotCoveredByThisRelease);

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Project_PartOfASplit_IsNotCoveredAndGetsNoCopyOfTheWholesLevel))]
    [Trait("Invariant", "CAT-03")]
    public void Project_PartOfASplit_IsNotCoveredAndGetsNoCopyOfTheWholesLevel() =>
        // The version says „Erfüllt“ for the whole criterion; that proves nothing for a part.
        Projected[SplitPart].ShouldBe(ProjectedFulfillment.NotCoveredByThisRelease);

    [Fact(DisplayName = "INV:CAT-03 " + nameof(Project_CriterionRemovedInTheListsRelease_HasNoResult))]
    [Trait("Invariant", "CAT-03")]
    public void Project_CriterionRemovedInTheListsRelease_HasNoResult()
    {
        Projected.Keys.ShouldBe([Same, Renamed, Added, SplitPart, OutsideScope], ignoreOrder: true);
        Projected.Values.ShouldNotContain(ProjectedFulfillment.Blockade);
    }

    [Fact(DisplayName = "INV:CAT-04 " + nameof(Project_NotCoveredAndNotAssessed_StayTwoValues))]
    [Trait("Invariant", "CAT-04")]
    public void Project_NotCoveredAndNotAssessed_StayTwoValues()
    {
        // In the statement's release but without a stored row: „Nicht eingeschätzt“.
        Projected[OutsideScope].ShouldBe(ProjectedFulfillment.Unknown);
        // Not in the statement's release: „Damals nicht im Katalog“ — neither unknown nor a blockade.
        Projected[Added].ShouldBe(ProjectedFulfillment.NotCoveredByThisRelease);
        Projected[Added].ShouldNotBe(ProjectedFulfillment.Unknown);
        Projected[Added].ShouldNotBe(ProjectedFulfillment.Blockade);
    }

    [Fact(DisplayName = "INV:CAT-04 " + nameof(Project_AVersionWithoutAnyAssessment_NeverTurnsNotCoveredIntoUnknown))]
    [Trait("Invariant", "CAT-04")]
    public void Project_AVersionWithoutAnyAssessment_NeverTurnsNotCoveredIntoUnknown()
    {
        var projected = CrossReleaseProjection.Project([Same, Added], Match, new Dictionary<int, Fulfillment>());

        projected[Same].ShouldBe(ProjectedFulfillment.Unknown);
        projected[Added].ShouldBe(ProjectedFulfillment.NotCoveredByThisRelease);
    }

    [Fact(DisplayName = "INV:CAT-04 " + nameof(StoredLevels_ProjectedOneByOne_KeepTheirNameAndNeverBecomeNotCovered))]
    [Trait("Invariant", "CAT-04")]
    public void StoredLevels_ProjectedOneByOne_KeepTheirNameAndNeverBecomeNotCovered()
    {
        foreach (var level in Enum.GetValues<Fulfillment>())
        {
            CrossReleaseProjection.Of(level).ToString().ShouldBe(level.ToString());
        }

        // Eight projected values: the seven stored levels and „not covered“, which no stored level maps to.
        Enum.GetNames<ProjectedFulfillment>().ShouldBe(
            [.. Enum.GetNames<Fulfillment>(), nameof(ProjectedFulfillment.NotCoveredByThisRelease)], ignoreOrder: true);
        Enum.GetNames<Fulfillment>().ShouldNotContain(nameof(ProjectedFulfillment.NotCoveredByThisRelease));
    }

    [Fact]
    public void Project_CriterionThatIsNotPartOfTheMatchedRelease_Throws() =>
        Should.Throw<ArgumentException>(() => CrossReleaseProjection.Project([999], Match, Stored));
}
