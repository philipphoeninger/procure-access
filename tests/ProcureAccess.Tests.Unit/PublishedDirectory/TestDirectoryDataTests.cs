// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Directory.Seeding;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The test directory of the development and E2E stacks (TESTING §6.3; S7-24): what S40 needs to
/// show, invented names only, and every version a request the factory accepts. The integration
/// tests (<c>TestDirectorySeedTests</c>) publish it on the test release.
/// </summary>
public class TestDirectoryDataTests
{
    private static readonly IReadOnlyList<TestProduct> Products = TestDirectoryData.Products;

    private static IEnumerable<TestEntry> Entries => Products.SelectMany(p => p.Entries);

    private static IEnumerable<(TestEntry Entry, TestVersion Version)> Versions =>
        Entries.SelectMany(e => e.Versions.Select(v => (e, v)));

    [Fact]
    public void Products_MoreThanOnePageOfTwenty() =>
        Products.Count.ShouldBeGreaterThan(20);

    [Fact]
    public void Products_NameAndVendorIdentifyEach() =>
        Products.Select(p => (p.Name, p.VendorName)).ShouldBeUnique();

    [Fact]
    public void Entries_KeysAreUnique_SoEveryVersionHasItsOwnRequestId()
    {
        Entries.Select(e => e.Key).ShouldBeUnique();
        Entries.SelectMany(e => e.Versions.Select((_, i) => TestDirectorySeeder.RequestIdOf(e.Key, i))).ShouldBeUnique();
    }

    [Fact]
    public void Entries_CoverAllThreeOriginsAndAllFourProfiles()
    {
        Entries.Select(e => e.Origin).Distinct().Order().ShouldBe(Enum.GetValues<OriginKind>().Order());
        Entries.Select(e => e.Publisher).Distinct().Order().ShouldBe(Enum.GetValues<TestPublisher>().Order());
    }

    [Fact]
    public void Entries_PublisherFitsTheOrigin()
    {
        foreach (var entry in Entries)
        {
            var expected = entry.Origin switch
            {
                OriginKind.WorkspacePublication => [TestPublisher.Institution],
                OriginKind.DirectContribution => [TestPublisher.Individual],
                _ => new[] { TestPublisher.Vendor, TestPublisher.Auditor },
            };
            expected.ShouldContain(entry.Publisher, entry.Key);
        }
    }

    [Fact]
    public void Versions_ShowBothTestStatusesOfBothTestResultOrigins()
    {
        foreach (var origin in new[] { OriginKind.WorkspacePublication, OriginKind.VendorPublication })
        {
            Versions.Where(v => v.Entry.Origin == origin).Select(v => v.Version.WasTested).Distinct().Order().ToList()
                .ShouldBe([false, true], origin.ToString());
        }
    }

    [Fact]
    public void Versions_ShowEvidencesOfEveryTestKind() =>
        Versions.SelectMany(v => v.Version.Evidences).Select(e => e.TestKind).Distinct().Order()
            .ShouldBe(Enum.GetValues<TestKind>().Order());

    [Fact]
    public void Data_HasARepublishedEntry_AProductWithoutVendor_AndProductsWithSeveralEntries()
    {
        Entries.ShouldContain(e => e.Versions.Count > 1);
        Products.ShouldContain(p => p.VendorName == null);
        Products.Max(p => p.Entries.Count).ShouldBeGreaterThan(2);
    }

    /// <summary>
    /// S8-11: one withdrawn test-result entry and one withdrawn report, each on a product that
    /// keeps visible entries, withdrawn after its publication.
    /// </summary>
    [Fact]
    public void Data_HasAWithdrawnEntryAndAWithdrawnReport_BesideVisibleOnes()
    {
        var withdrawn = Entries.Where(e => e.WithdrawnOn is not null).ToList();

        withdrawn.Count(e => e.Origin == OriginKind.DirectContribution).ShouldBe(1);
        withdrawn.Count(e => e.Origin != OriginKind.DirectContribution).ShouldBe(1);
        withdrawn.ShouldAllBe(e => e.WithdrawnOn > e.Versions.Max(v => v.PublishedOn));
        withdrawn.Single(e => e.Origin == OriginKind.DirectContribution).Versions.ShouldAllBe(v => v.Report != null && v.Assessed > 0);
        Products.Where(p => p.Entries.Any(e => e.WithdrawnOn != null))
            .ShouldAllBe(p => p.Entries.Any(e => e.WithdrawnOn == null));
    }

    /// <summary>The cases of the ProductIdentities fixture (TESTING §6.2): one name of two vendors, a similar name without a vendor.</summary>
    [Fact]
    public void Data_HoldsTheIdentityCases()
    {
        Products.Where(p => p.Name == "Beispiel Office").Select(p => p.VendorName).Distinct().Count().ShouldBe(2);
        Products.ShouldContain(p => p.Name == "Beispiel Office Pro" && p.VendorName == null);
        Products.ShouldContain(p => p.Name == "Zeiterfassung Kontor" && p.VendorName == "Beispiel GmbH");
    }

    /// <summary>One duplicate merged into a product of the data that is not merged itself (S8-22b); both have a visible entry.</summary>
    [Fact]
    public void Data_HasOneMergedProductWhoseTargetIsAProductOfTheData()
    {
        var merged = Products.Where(p => p.MergedInto is not null).ShouldHaveSingleItem();
        var target = Products.Single(p => (p.Name, p.VendorName) == merged.MergedInto!.Value);

        target.MergedInto.ShouldBeNull();
        merged.Entries.ShouldContain(e => e.WithdrawnOn == null);
        target.Entries.ShouldContain(e => e.WithdrawnOn == null);
    }

    [Fact]
    public void Data_EmptySearchTermMatchesNoProductOrVendor() =>
        Products.ShouldAllBe(p =>
            !p.Name.Contains(TestDirectoryData.EmptySearchTerm, StringComparison.OrdinalIgnoreCase)
            && (p.VendorName == null || !p.VendorName.Contains(TestDirectoryData.EmptySearchTerm, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Invented vendors only, and every address under the reserved top-level domain <c>.example</c> (RFC 2606).</summary>
    [Fact]
    public void Data_IsClearlyFictional()
    {
        string[] markers = ["Beispiel", "Muster", "Fiktiv"];
        Products.Where(p => p.VendorName != null)
            .ShouldAllBe(p => markers.Any(m => p.VendorName!.Contains(m, StringComparison.Ordinal)));
        var addresses = Products.Select(p => p.WebsiteUrl)
            .Concat(Versions.SelectMany(v => v.Version.Evidences).Select(e => e.EvidenceUrl))
            .OfType<string>();
        addresses.ShouldAllBe(url => new Uri(url).Host.EndsWith(".example", StringComparison.Ordinal));
    }

    /// <summary>
    /// Every version is a request the factory accepts, with a scope like the test release's (all
    /// levels for one criterion, two for another, none for a third), so a mistake in the data stops
    /// a unit test and not the start of a stack.
    /// </summary>
    [Fact]
    public void Versions_AreRequestsTheFactoryAccepts()
    {
        IReadOnlyList<PublicationScopeCriterion> scope =
        [
            ScopeRatings.ScopeCriterionOf(Criterion(1, Rating.All)),
            ScopeRatings.ScopeCriterionOf(Criterion(2, Rating.Fulfilled | Rating.Blockade)),
            ScopeRatings.ScopeCriterionOf(Criterion(3, Rating.None)),
            ScopeRatings.ScopeCriterionOf(Criterion(4, Rating.Restriction)),
        ];
        foreach (var (entry, version) in Versions)
        {
            var index = entry.Versions.ToList().IndexOf(version);
            var request = TestDirectorySeeder.RequestOf(
                entry, index, version, Guid.NewGuid(), Guid.NewGuid(), "T.1", scope, index > 0 ? Guid.NewGuid() : null);

            PublishedEntryFactory.Check(request).ShouldBeEmpty($"{entry.Key} version {index + 1}");
            request.Assessments.ShouldAllBe(a => a.Fulfillment != Fulfillment.Unknown);
        }
    }

    [Fact]
    public void RequestOf_SameVersionTwice_SameIdAndHash()
    {
        var entry = Entries.First();
        var productId = Guid.NewGuid();
        var profileId = Guid.NewGuid();
        IReadOnlyList<PublicationScopeCriterion> scope = [ScopeRatings.ScopeCriterionOf(Criterion(1, Rating.All))];

        var first = TestDirectorySeeder.RequestOf(entry, 0, entry.Versions[0], productId, profileId, "T.1", scope, null);
        var second = TestDirectorySeeder.RequestOf(entry, 0, entry.Versions[0], productId, profileId, "T.1", scope, null);

        second.ClientRequestId.ShouldBe(first.ClientRequestId);
        second.RequestHash.ToArray().ShouldBe(first.RequestHash.ToArray());
        first.RequestHash.Length.ShouldBe(32);
    }

    [Fact]
    public void RequestOf_ChangedContent_OtherHash()
    {
        var entry = Entries.First();
        var productId = Guid.NewGuid();
        var profileId = Guid.NewGuid();
        IReadOnlyList<PublicationScopeCriterion> scope = [ScopeRatings.ScopeCriterionOf(Criterion(1, Rating.All))];

        var stored = TestDirectorySeeder.RequestOf(entry, 0, entry.Versions[0], productId, profileId, "T.1", scope, null);
        var changed = TestDirectorySeeder.RequestOf(
            entry, 0, entry.Versions[0] with { WasTested = !entry.Versions[0].WasTested }, productId, profileId, "T.1", scope, null);

        changed.ClientRequestId.ShouldBe(stored.ClientRequestId);
        changed.RequestHash.ToArray().ShouldNotBe(stored.RequestHash.ToArray());
    }

    [Theory]
    [InlineData(Rating.None, new Fulfillment[0])]
    [InlineData(Rating.Fulfilled | Rating.Blockade, new[] { Fulfillment.Fulfilled, Fulfillment.Blockade })]
    [InlineData(
        Rating.All,
        new[]
        {
            Fulfillment.Fulfilled, Fulfillment.SlightRestriction, Fulfillment.Restriction,
            Fulfillment.Barrier, Fulfillment.Blockade, Fulfillment.NotApplicable,
        })]
    public void ScopeRatings_CatalogFlags_TheLevelsInScaleOrder(Rating ratings, Fulfillment[] expected) =>
        ScopeRatings.Of(ratings).ShouldBe(expected);

    private static ResolvedCatalogCriterion Criterion(int revisionId, Rating allowed) => new(
        revisionId, $"99.{revisionId}", CriterionKind.Requirement, null, "Titel", null, null, null, null,
        new CatalogPriority(PriorityLevel.B, null, "Begründung"), null, allowed, null);
}
