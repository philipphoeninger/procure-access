// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Domain;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.Catalog.CatalogData;

namespace ProcureAccess.Tests.Unit.Catalog;

/// <summary>
/// <see cref="Criterion.MarkSupersededBy"/> (owner, S3-16 decision 4; several successors since
/// O-S7-10, S7-20): the import sets the successors of a stored criterion once and all together;
/// other successors afterwards are a change of published data (CAT-05).
/// </summary>
public class CriterionSuccessorTests
{
    [Fact]
    public void MarkSupersededBy_NoSuccessorYet_SetsIt()
    {
        var criterion = ACriterion().WithKey("99.8").Build();

        criterion.MarkSupersededBy(["99.9"]);
        criterion.MarkSupersededBy(["99.9"]);

        criterion.SuccessorKeys.ShouldBe(["99.9"]);
        criterion.Successors.ShouldAllBe(s => s.Criterion == criterion);
    }

    [Fact]
    public void MarkSupersededBy_SeveralSuccessors_StoresTheSplit()
    {
        var criterion = ACriterion().WithKey("99.12").Build();

        criterion.MarkSupersededBy(["99.12b", "99.12a", "99.12b"]);
        criterion.MarkSupersededBy(["99.12a", "99.12b"]);

        criterion.SuccessorKeys.ShouldBe(["99.12a", "99.12b"]);
    }

    [Fact(DisplayName = "INV:CAT-05 " + nameof(MarkSupersededBy_OtherSuccessor_ThrowsPublishedCatalogChange))]
    [Trait("Invariant", "CAT-05")]
    public void MarkSupersededBy_OtherSuccessor_ThrowsPublishedCatalogChange()
    {
        var criterion = ACriterion().WithKey("99.8").SupersededBy("99.9").Build();

        Should.Throw<PublishedCatalogChangeException>(() => criterion.MarkSupersededBy(["99.10"]));

        criterion.SuccessorKeys.ShouldBe(["99.9"]);
    }

    [Theory(DisplayName = "INV:CAT-05 " + nameof(MarkSupersededBy_AnotherSetOfSuccessors_ThrowsPublishedCatalogChange))]
    [Trait("Invariant", "CAT-05")]
    [InlineData("99.9", "99.10")] // one more: a later import cannot turn a rename into a split
    [InlineData("99.12a")] // one fewer
    public void MarkSupersededBy_AnotherSetOfSuccessors_ThrowsPublishedCatalogChange(params string[] later)
    {
        var stored = later.Length == 1 ? new[] { "99.12a", "99.12b" } : ["99.9"];
        var criterion = ACriterion().WithKey("99.8").SupersededBy(stored).Build();

        Should.Throw<PublishedCatalogChangeException>(() => criterion.MarkSupersededBy(later));

        criterion.SuccessorKeys.ShouldBe(stored);
    }

    [Fact]
    public void MarkSupersededBy_OwnKey_IsRefused()
    {
        var criterion = ACriterion().WithKey("99.8").Build();

        Should.Throw<ArgumentException>(() => criterion.MarkSupersededBy(["99.9", "99.8"]));
        Should.Throw<ArgumentException>(() => criterion.MarkSupersededBy([]));

        criterion.Successors.ShouldBeEmpty();
    }
}
