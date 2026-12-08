// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Catalog.Criteria;
using ProcureAccess.Modules.Catalog.Domain;
using ProcureAccess.Modules.Catalog.Reading;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using Keys = ProcureAccess.Tests.Shared.Fixtures.MiniCatalog.Keys;

namespace ProcureAccess.Tests.Unit.Catalog.Criteria;

/// <summary>
/// The criteria an experience report may assess (SPEC R-CTR-03; ARCHITECTURE §4.5, C57; CAT-15;
/// S8-13): the requirement criteria of the stated app types across all product parts with the
/// union of the levels their procedures allow, and without a statement every requirement
/// criterion with all six levels. Over the MiniCatalog; the path through the endpoint is in
/// <c>ContributionEndpointTests</c>.
/// </summary>
public class CatalogReportCriteriaReaderTests
{
    private static readonly MiniCatalogValues V = MiniCatalogValues.InMemory();
    private static readonly MiniCatalog Catalog = MiniCatalog.Build(V);
    private static readonly CatalogFilterValues Values = new(
        [V.Hr, V.DatabaseApplication],
        [V.Web, V.SoftwareOpen, V.MobileOpen, V.Hardware],
        [V.Base, V.Audio, V.Video],
        V.TestTypes);

    private static readonly string[] RequirementsOfT1 =
    [
        Keys.PriorityAllLevels, Keys.PriorityAppTypes, Keys.DefaultOnly, Keys.AudioOnly, Keys.VideoOnly, Keys.Changed,
        Keys.Removed, Keys.RenamedOld, Keys.MergedA, Keys.MergedB, Keys.SplitOld,
    ];

    [Fact(DisplayName = "INV:CAT-15 " + nameof(Resolve_StatedAppType_OffersItsRequirementCriteriaAcrossAllProductParts))]
    [Trait("Invariant", "CAT-15")]
    public void Resolve_StatedAppType_OffersItsRequirementCriteriaAcrossAllProductParts()
    {
        var web = Resolve(Catalog.T1, "web");
        var software = Resolve(Catalog.T1, "softwareOpen");

        // Audio and video criteria are offered without anyone selecting a product part; the
        // criterion of Mobile with Video is not Web's, and no procedure criterion is ever offered.
        web.Select(c => c.Key).ShouldBe(RequirementsOfT1.Except([Keys.SplitOld]));
        software.Select(c => c.Key).ShouldBe([Keys.PriorityAllLevels, Keys.PriorityAppTypes, Keys.DefaultOnly, Keys.AudioOnly]);
    }

    /// <summary>
    /// Table-driven (CAT-15): Web is tested with the Software-Test, Mobile in T.1 with App-Test
    /// and Software-Test, whose texts allow different levels; a criterion without a text of a
    /// mapped procedure allows all six.
    /// </summary>
    [Theory(DisplayName = "INV:CAT-15 " + nameof(Resolve_StatedAppTypes_AllowTheUnionOfTheirProcedures))]
    [Trait("Invariant", "CAT-15")]
    [InlineData("web", Keys.PriorityAllLevels, Rating.All & ~Rating.NotApplicable)]
    [InlineData("mobileOpen", Keys.PriorityAllLevels, Rating.All)]
    [InlineData("web,mobileOpen", Keys.PriorityAllLevels, Rating.All)]
    [InlineData("web", Keys.AudioOnly, Rating.Fulfilled | Rating.Restriction | Rating.Blockade)]
    [InlineData("web", Keys.Changed, Rating.Fulfilled | Rating.Blockade)]
    [InlineData("web", Keys.VideoOnly, Rating.All)]
    [InlineData("web", Keys.PriorityAppTypes, Rating.All)]
    public void Resolve_StatedAppTypes_AllowTheUnionOfTheirProcedures(string appTypes, string criterion, Rating expected)
    {
        var criteria = Resolve(Catalog.T1, appTypes.Split(','));

        criteria.Single(c => c.Key == criterion).AllowedRatings.ShouldBe(expected);
    }

    [Fact(DisplayName = "INV:CAT-15 INV:PUB-16 " + nameof(Resolve_NoStatement_OffersEveryRequirementCriterionWithAllSixLevels))]
    [Trait("Invariant", "CAT-15")]
    [Trait("Invariant", "PUB-16")]
    public void Resolve_NoStatement_OffersEveryRequirementCriterionWithAllSixLevels()
    {
        var criteria = Resolve(Catalog.T1);

        // Also the criteria whose procedure texts allow fewer levels under every single app type.
        criteria.Select(c => c.Key).ShouldBe(RequirementsOfT1);
        criteria.ShouldAllBe(c => c.AllowedRatings == Rating.All);
    }

    [Fact]
    public void Resolve_Criterion_CarriesNumberTitlesAndTheProductPartItIsListedUnder()
    {
        var criteria = Resolve(Catalog.T1, "web");

        var first = criteria.Single(c => c.Key == Keys.PriorityAllLevels);
        first.Number.ShouldBe(Keys.PriorityAllLevels);
        first.Title.ShouldBe("Testkriterium mit Regeln auf allen vier Ebenen");
        first.ProductPart.ShouldBeNull("it applies with every product part");
        criteria.Single(c => c.Key == Keys.DefaultOnly).ProductPart.ShouldBe(new CatalogValueName(V.Base.Key, V.Base.NameDe));
        criteria.Single(c => c.Key == Keys.AudioOnly).ProductPart.ShouldBe(new CatalogValueName(V.Audio.Key, V.Audio.NameDe));
        // Without a statement the part comes from the rules of all app types.
        Resolve(Catalog.T1).Single(c => c.Key == Keys.SplitOld).ProductPart.ShouldBe(new CatalogValueName(V.Video.Key, V.Video.NameDe));
    }

    [Fact]
    public void Resolve_AppTypeWithoutCriteria_OffersNothing()
    {
        // No requirement criterion applies to Hardware (CAT-20): stating it alone is no „no statement“.
        Resolve(Catalog.T1, "hardware").ShouldBeEmpty();
        Resolve(Catalog.T1, "unknown-key").ShouldBeEmpty();
    }

    [Fact]
    public void Resolve_SameAppTypeTwice_IsTheSameAsOnce()
    {
        Resolve(Catalog.T1, "web", "web").ShouldBe(Resolve(Catalog.T1, "web"));
    }

    [Fact]
    public void Resolve_AnotherRelease_UsesItsCriteriaAndMapping()
    {
        // T.2 drops Mobile → Software-Test (CAT-21): only the App-Test text decides now.
        var criteria = Resolve(Catalog.T2, "mobileOpen");

        criteria.Single(c => c.Key == Keys.PriorityAllLevels).AllowedRatings
            .ShouldBe(Rating.Fulfilled | Rating.Barrier | Rating.Blockade | Rating.NotApplicable);
        criteria.Select(c => c.Key).ShouldContain(Keys.SplitA);
        criteria.Select(c => c.Key).ShouldNotContain(Keys.SplitOld);
    }

    private static IReadOnlyList<CatalogReportCriterion> Resolve(CatalogRelease release, params string[] appTypes) =>
        CatalogReportCriteriaReader.Resolve(Values, CatalogReleaseSnapshot.From(release, V.TestTypes.Select(t => t.Key)), appTypes);
}
