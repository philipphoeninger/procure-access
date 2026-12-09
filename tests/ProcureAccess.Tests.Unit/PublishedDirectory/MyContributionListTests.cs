// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.MyContributions;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The names „Meine Beiträge“ answers for the stored kind and state (S8-18a; SPEC §8.26): every
/// value has one, and a flagged entry or one under review — which the directory still shows — is
/// „Sichtbar“ to its author.
/// </summary>
public sealed class MyContributionListTests
{
    [Theory]
    [InlineData(OriginKind.WorkspacePublication, "projectEntry")]
    [InlineData(OriginKind.VendorPublication, "testResult")]
    [InlineData(OriginKind.DirectContribution, "experienceReport")]
    public void KindOf_EveryOriginKind_HasItsName(OriginKind originKind, string expected) =>
        MyContributionList.KindOf(originKind).ShouldBe(expected);

    [Theory]
    [InlineData("Published", "published")]
    [InlineData("Flagged", "published")]
    [InlineData("UnderReview", "published")]
    [InlineData("Restricted", "restricted")]
    [InlineData("Withdrawn", "withdrawn")]
    public void StateOf_EveryEntryState_HasTheStatusOfTheList(string state, string expected) =>
        MyContributionList.StateOf(Enum.Parse<EntryState>(state)).ShouldBe(expected);

    [Fact]
    public void KindOfAndStateOf_EveryEnumValue_IsCovered()
    {
        Enum.GetValues<OriginKind>().Select(MyContributionList.KindOf).Distinct().Count().ShouldBe(Enum.GetValues<OriginKind>().Length);
        Enum.GetValues<EntryState>().Length.ShouldBe(5, "a new state needs its status in the list (contribute.mine.state.*)");
    }
}
