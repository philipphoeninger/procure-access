// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Projection;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The counts of signal 2 (ARCHITECTURE §7.3; S7-27a): each projected value is counted in its own
/// place, a version without assessments has no counts, and every stored value has a wire name.
/// </summary>
public class FulfillmentCountsTests
{
    [Fact(DisplayName = "INV:CAT-04 " + nameof(Of_EveryProjectedValue_IsCountedInItsOwnPlace))]
    [Trait("Invariant", "CAT-04")]
    public void Of_EveryProjectedValue_IsCountedInItsOwnPlace()
    {
        // n + 1 of the n-th value, so a value counted in a wrong place changes two numbers.
        var values = Enum.GetValues<ProjectedFulfillment>();
        var projected = values.SelectMany((value, index) => Enumerable.Repeat(value, index + 1));

        var counts = FulfillmentCounts.Of(projected);

        counts.ShouldBe(new FulfillmentCounts(
            Fulfilled: Times(ProjectedFulfillment.Fulfilled),
            SlightRestriction: Times(ProjectedFulfillment.SlightRestriction),
            Restriction: Times(ProjectedFulfillment.Restriction),
            Barrier: Times(ProjectedFulfillment.Barrier),
            Blockade: Times(ProjectedFulfillment.Blockade),
            NotApplicable: Times(ProjectedFulfillment.NotApplicable),
            Unknown: Times(ProjectedFulfillment.Unknown),
            NotCovered: Times(ProjectedFulfillment.NotCoveredByThisRelease)));
        new[] { counts.Unknown, counts.Blockade, counts.NotCovered }.Distinct().Count().ShouldBe(3);

        int Times(ProjectedFulfillment value) => Array.IndexOf(values, value) + 1;
    }

    [Fact]
    public void Of_NoValue_IsEightZeros() =>
        FulfillmentCounts.Of([]).ShouldBe(new FulfillmentCounts(0, 0, 0, 0, 0, 0, 0, 0));

    [Fact(DisplayName = "INV:PUB-14 " + nameof(OwnScopeCounts_VersionWithoutAssessments_HasNoCountsInsteadOfZeros))]
    [Trait("Invariant", "PUB-14")]
    public void OwnScopeCounts_VersionWithoutAssessments_HasNoCountsInsteadOfZeros()
    {
        var without = AVendorPublication().WithoutAssessments().Build().Version;
        var with = AVendorPublication()
            .WithAssessment(PublishedEntryBuilder.FirstCriterionRevisionId, Fulfillment.Unknown)
            .WithAssessment(PublishedEntryBuilder.SecondCriterionRevisionId, Fulfillment.NotApplicable)
            .Build().Version;

        ProductPage.OwnScopeCounts(without).ShouldBeNull();
        ProductPage.OwnScopeCounts(with).ShouldBe(new FulfillmentCounts(0, 0, 0, 0, 0, NotApplicable: 1, Unknown: 1, NotCovered: 0));
    }

    [Fact]
    public void WireNames_EveryStoredValue_HasItsOwnName()
    {
        Enum.GetValues<Fulfillment>().Select(EntryWireNames.Of).ShouldBe(
            ["unknown", "fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable"], ignoreOrder: true);
        Enum.GetValues<OriginKind>().Select(EntryWireNames.Of).ShouldBe(
            ["workspacePublication", "directContribution", "vendorPublication"], ignoreOrder: true);
        Enum.GetValues<TestKind>().Select(EntryWireNames.Of).ShouldBe(["procedure", "other", "own"], ignoreOrder: true);
        Enum.GetValues<PublicContributorKind>().Select(EntryWireNames.Of).ShouldBe(
            ["individual", "institution", "vendor", "auditor"], ignoreOrder: true);
        Enum.GetValues<ProcureAccess.Modules.Directory.Domain.Channel>().Select(EntryWireNames.Of).ShouldBe(
            ["vendorOrAuditor", "independent"], ignoreOrder: true);
        Enum.GetValues<ProcureAccess.Modules.Directory.Domain.ContextSource>().Select(EntryWireNames.Of).ShouldBe(
            ["projectSelection", "vendorDeclared", "contributorDeclared"], ignoreOrder: true);
    }
}
