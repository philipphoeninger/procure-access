// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The rules a published entry holds itself (ARCHITECTURE §5.5, C42; S7-21): channel and origin
/// belong together, only a workspace publication names a candidate, and the entry shows only a
/// version of its own. The rules that need the version (test status, consent) are the factory's (S7-22).
/// </summary>
public class PublishedEntryTests
{
    private static readonly Guid Profile = Guid.NewGuid();
    private static readonly SoftwareProduct Product = ASoftwareProduct();

    [Theory]
    [InlineData(nameof(Channel.VendorOrAuditor), nameof(OriginKind.VendorPublication))]
    [InlineData(nameof(Channel.Independent), nameof(OriginKind.WorkspacePublication))]
    [InlineData(nameof(Channel.Independent), nameof(OriginKind.DirectContribution))]
    public void Create_ChannelAndOriginThatBelongTogether_IsPublishedWithoutAVersion(string channelName, string originKindName)
    {
        var (channel, originKind) = (Enum.Parse<Channel>(channelName), Enum.Parse<OriginKind>(originKindName));
        var entry = PublishedEntry.Create(Product, channel, originKind, Profile, DefaultPublishedAt);

        entry.ShouldSatisfyAllConditions(
            e => e.Id.ShouldNotBe(Guid.Empty),
            e => e.SoftwareProductId.ShouldBe(Product.Id),
            e => e.Channel.ShouldBe(channel),
            e => e.OriginKind.ShouldBe(originKind),
            e => e.ContributorProfileId.ShouldBe(Profile),
            e => e.State.ShouldBe(EntryState.Published),
            e => e.CurrentVersionId.ShouldBeNull(),
            e => e.SourceCandidateProductId.ShouldBeNull(),
            e => e.FirstPublishedAt.ShouldBe(DefaultPublishedAt));
    }

    // PUB-10 since S7-22: the factory derives the channel from the origin, so a wrong pair can
    // only reach the entity, which refuses it here (and the CHECK constraint in the database).
    [Theory(DisplayName = "INV:PUB-10 " + nameof(Create_Kanal1WithoutVendorPublicationOrTheReverse_Throws))]
    [Trait("Invariant", "PUB-10")]
    [InlineData(nameof(Channel.VendorOrAuditor), nameof(OriginKind.WorkspacePublication))]
    [InlineData(nameof(Channel.VendorOrAuditor), nameof(OriginKind.DirectContribution))]
    [InlineData(nameof(Channel.Independent), nameof(OriginKind.VendorPublication))]
    public void Create_Kanal1WithoutVendorPublicationOrTheReverse_Throws(string channel, string originKind) =>
        Should.Throw<ArgumentException>(() => PublishedEntry.Create(
            Product, Enum.Parse<Channel>(channel), Enum.Parse<OriginKind>(originKind), Profile, DefaultPublishedAt));

    [Fact]
    public void Create_UnknownValuesOrNoProfile_Throws()
    {
        Should.Throw<ArgumentOutOfRangeException>(() =>
            PublishedEntry.Create(Product, (Channel)9, OriginKind.DirectContribution, Profile, DefaultPublishedAt));
        Should.Throw<ArgumentOutOfRangeException>(() =>
            PublishedEntry.Create(Product, Channel.Independent, (OriginKind)9, Profile, DefaultPublishedAt));
        Should.Throw<ArgumentException>(() =>
            PublishedEntry.Create(Product, Channel.Independent, OriginKind.DirectContribution, Guid.Empty, DefaultPublishedAt));
    }

    [Fact]
    public void Create_SourceCandidate_OnlyForAWorkspacePublication()
    {
        var candidate = Guid.NewGuid();

        PublishedEntry.Create(Product, Channel.Independent, OriginKind.WorkspacePublication, Profile, DefaultPublishedAt, candidate)
                      .SourceCandidateProductId.ShouldBe(candidate);
        Should.Throw<ArgumentException>(() =>
            PublishedEntry.Create(Product, Channel.Independent, OriginKind.DirectContribution, Profile, DefaultPublishedAt, candidate));
        Should.Throw<ArgumentException>(() =>
            PublishedEntry.Create(Product, Channel.VendorOrAuditor, OriginKind.VendorPublication, Profile, DefaultPublishedAt, candidate));
        Should.Throw<ArgumentException>(() =>
            PublishedEntry.Create(Product, Channel.Independent, OriginKind.WorkspacePublication, Profile, DefaultPublishedAt, Guid.Empty));
    }

    [Fact]
    public void ShowVersion_OwnVersion_BecomesTheCurrentOne()
    {
        var builder = APublishedEntry();
        var published = builder.Build();
        var second = builder.BuildNextVersion(published, versionNumber: 2, DefaultPublishedAt.AddDays(1));

        published.Entry.CurrentVersionId.ShouldBe(published.Version.Id);
        published.Entry.ShowVersion(second);

        published.Entry.CurrentVersionId.ShouldBe(second.Id);
        published.Entry.State.ShouldBe(EntryState.Published, "a republication keeps the state (C55)");
    }

    [Fact]
    public void ShowVersion_VersionOfAnotherEntry_Throws()
    {
        var published = APublishedEntry().Build();
        var other = APublishedEntry().Build();

        Should.Throw<ArgumentException>(() => published.Entry.ShowVersion(other.Version));
        published.Entry.CurrentVersionId.ShouldBe(published.Version.Id);
    }

    [Fact]
    public void ForgetSourceCandidate_WorkspacePublication_DropsOnlyTheReference()
    {
        var published = APublishedEntry().FromCandidate(Guid.NewGuid()).Build();

        published.Entry.ForgetSourceCandidate();

        published.Entry.SourceCandidateProductId.ShouldBeNull();
        published.Entry.CurrentVersionId.ShouldBe(published.Version.Id);
        published.Entry.State.ShouldBe(EntryState.Published);
    }

    [Theory(DisplayName = "INV:MOD-06 " + nameof(Withdraw_FromEveryOtherState_IsWithdrawnWithItsDateAndKeepsEverythingElse))]
    [Trait("Invariant", "MOD-06")]
    [InlineData(nameof(EntryState.Published))]
    [InlineData(nameof(EntryState.Flagged))]
    [InlineData(nameof(EntryState.UnderReview))]
    [InlineData(nameof(EntryState.Restricted))]
    public void Withdraw_FromEveryOtherState_IsWithdrawnWithItsDateAndKeepsEverythingElse(string stateName)
    {
        var candidate = Guid.NewGuid();
        var published = APublishedEntry().FromCandidate(candidate).Build();
        typeof(PublishedEntry).GetProperty(nameof(PublishedEntry.State))!.SetValue(published.Entry, Enum.Parse<EntryState>(stateName));
        var withdrawnAt = DefaultPublishedAt.AddDays(30);

        published.Entry.Withdraw(withdrawnAt);

        published.Entry.ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(EntryState.Withdrawn),
            e => e.WithdrawnAt.ShouldBe(withdrawnAt),
            e => e.CurrentVersionId.ShouldBe(published.Version.Id),
            e => e.SourceCandidateProductId.ShouldBe(candidate),
            e => e.FirstPublishedAt.ShouldBe(DefaultPublishedAt));
    }

    [Fact(DisplayName = "INV:MOD-06 " + nameof(Withdraw_WithdrawnEntry_ThrowsAndKeepsItsDate))]
    [Trait("Invariant", "MOD-06")]
    public void Withdraw_WithdrawnEntry_ThrowsAndKeepsItsDate()
    {
        var published = APublishedEntry().Build();
        published.Entry.WithdrawnAt.ShouldBeNull();
        published.Entry.Withdraw(DefaultPublishedAt.AddDays(1));

        Should.Throw<InvalidOperationException>(() => published.Entry.Withdraw(DefaultPublishedAt.AddDays(2)));

        published.Entry.WithdrawnAt.ShouldBe(DefaultPublishedAt.AddDays(1));
    }

    // ---- MOD-01: the state machine (S9-12; SPEC FA-18 „States“) --------------------------------

    /// <summary>Every transition SPEC FA-18 lists, by the method that makes it.</summary>
    public static TheoryData<string, string, string> AllowedTransitions => new()
    {
        { nameof(EntryState.Published), nameof(PublishedEntry.Flag), nameof(EntryState.Flagged) },
        { nameof(EntryState.Flagged), nameof(PublishedEntry.BeginReview), nameof(EntryState.UnderReview) },
        { nameof(EntryState.Published), nameof(PublishedEntry.BeginReview), nameof(EntryState.UnderReview) },
        { nameof(EntryState.UnderReview), nameof(PublishedEntry.Restore), nameof(EntryState.Published) },
        { nameof(EntryState.UnderReview), nameof(PublishedEntry.Restrict), nameof(EntryState.Restricted) },
        { nameof(EntryState.UnderReview), nameof(PublishedEntry.Withdraw), nameof(EntryState.Withdrawn) },
        { nameof(EntryState.Restricted), nameof(PublishedEntry.Restore), nameof(EntryState.Published) },
        { nameof(EntryState.Restricted), nameof(PublishedEntry.Withdraw), nameof(EntryState.Withdrawn) },
        { nameof(EntryState.Published), nameof(PublishedEntry.Withdraw), nameof(EntryState.Withdrawn) },
        { nameof(EntryState.Flagged), nameof(PublishedEntry.Withdraw), nameof(EntryState.Withdrawn) },
    };

    [Theory(DisplayName = "INV:MOD-01 " + nameof(Transition_ListedInTheSpec_MovesTheEntryAndChangesNothingElse))]
    [Trait("Invariant", "MOD-01")]
    [MemberData(nameof(AllowedTransitions))]
    public void Transition_ListedInTheSpec_MovesTheEntryAndChangesNothingElse(string from, string method, string to)
    {
        var published = InState(Enum.Parse<EntryState>(from));

        Move(published.Entry, method);

        published.Entry.ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(Enum.Parse<EntryState>(to)),
            e => e.CurrentVersionId.ShouldBe(published.Version.Id),
            e => e.FirstPublishedAt.ShouldBe(DefaultPublishedAt),
            e => (e.WithdrawnAt is not null).ShouldBe(e.State == EntryState.Withdrawn));
    }

    /// <summary>
    /// All others fail: every pair of states that <see cref="AllowedTransitions"/> does not list is
    /// refused by the table, and every method throws from a state it does not start from — so
    /// nothing leaves <c>Withdrawn</c>, a flagged entry is never decided without a review, and no
    /// state leads to itself.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-01 " + nameof(Transition_NotListedInTheSpec_IsRefusedByTheTableAndByEveryMethod))]
    [Trait("Invariant", "MOD-01")]
    public void Transition_NotListedInTheSpec_IsRefusedByTheTableAndByEveryMethod()
    {
        var states = Enum.GetValues<EntryState>();
        var allowed = AllowedTransitions.Select(row => (From: Enum.Parse<EntryState>(row.Data.Item1), Method: row.Data.Item2, To: Enum.Parse<EntryState>(row.Data.Item3))).ToList();
        (string Method, EntryState To)[] methods =
        [
            (nameof(PublishedEntry.Flag), EntryState.Flagged),
            (nameof(PublishedEntry.BeginReview), EntryState.UnderReview),
            (nameof(PublishedEntry.Restore), EntryState.Published),
            (nameof(PublishedEntry.Restrict), EntryState.Restricted),
            (nameof(PublishedEntry.Withdraw), EntryState.Withdrawn),
        ];

        var allowedPairs = states.SelectMany(from => states.Select(to => (from, to))).Where(pair => PublishedEntry.Allows(pair.from, pair.to)).ToList();
        allowedPairs.ShouldBe(allowed.Select(a => (a.From, a.To)), ignoreOrder: true);
        allowedPairs.ShouldNotContain(pair => pair.from == EntryState.Withdrawn || pair.from == pair.to);

        foreach (var from in states)
        {
            foreach (var (method, to) in methods.Where(m => !allowed.Contains((from, m.Method, m.To))))
            {
                var published = InState(from);
                var withdrawnAt = published.Entry.WithdrawnAt;

                Should.Throw<InvalidOperationException>(() => Move(published.Entry, method), $"{method} from {from}");

                published.Entry.State.ShouldBe(from);
                published.Entry.WithdrawnAt.ShouldBe(withdrawnAt);
            }
        }
    }

    /// <summary>An entry brought into <paramref name="state"/> by the transitions themselves.</summary>
    private static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.PublishedDirectoryEntry InState(EntryState state)
    {
        var published = APublishedEntry().Build();
        switch (state)
        {
            case EntryState.Published:
                break;
            case EntryState.Flagged:
                published.Entry.Flag();
                break;
            case EntryState.UnderReview:
                published.Entry.BeginReview();
                break;
            case EntryState.Restricted:
                published.Entry.BeginReview();
                published.Entry.Restrict();
                break;
            case EntryState.Withdrawn:
                published.Entry.Withdraw(DefaultPublishedAt.AddDays(1));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(state));
        }

        return published;
    }

    private static void Move(PublishedEntry entry, string method)
    {
        switch (method)
        {
            case nameof(PublishedEntry.Flag):
                entry.Flag();
                break;
            case nameof(PublishedEntry.BeginReview):
                entry.BeginReview();
                break;
            case nameof(PublishedEntry.Restore):
                entry.Restore();
                break;
            case nameof(PublishedEntry.Restrict):
                entry.Restrict();
                break;
            case nameof(PublishedEntry.Withdraw):
                entry.Withdraw(DefaultPublishedAt.AddDays(30));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(method));
        }
    }
}
