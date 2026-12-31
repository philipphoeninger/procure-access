// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Moderation.Cases;
using ProcureAccess.Modules.Moderation.Decisions;
using ProcureAccess.Modules.Moderation.Domain;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Moderation;

/// <summary>
/// The moderation log's row, the closing of a report and the rules of an action that need no
/// database (SPEC R-MOD-09, R-MOD-14, §8.34, FA-18 „States“; S9-13a): which action has a reason,
/// which state an action starts from, how it closes the open reports, and what the endpoint
/// accepts as a body.
/// </summary>
public class ModerationActionTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 12, 8, 15, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(nameof(ModerationActionKind.Keep))]
    [InlineData(nameof(ModerationActionKind.Restrict))]
    [InlineData(nameof(ModerationActionKind.Withdraw))]
    [InlineData(nameof(ModerationActionKind.Reinstate))]
    public void OfEntry_Decision_StoresEntryVersionModeratorActionReasonAndTime_AndNeedsAReason(string actionName)
    {
        var action = Enum.Parse<ModerationActionKind>(actionName);
        var entry = Guid.NewGuid();
        var version = Guid.NewGuid();

        var row = ModerationAction.OfEntry(entry, version, "moderator-1", action, "Nicht belegt.", Now);

        row.ShouldSatisfyAllConditions(
            r => r.Id.ShouldNotBe(Guid.Empty),
            r => r.PublishedEntryId.ShouldBe(entry),
            r => r.PublishedEntryVersionId.ShouldBe(version),
            r => r.CounterStatementId.ShouldBeNull(),
            r => r.ModeratorUserId.ShouldBe("moderator-1"),
            r => r.Action.ShouldBe(action),
            r => r.ReasonDe.ShouldBe("Nicht belegt."),
            r => r.CreatedAt.ShouldBe(Now));
        Should.Throw<ArgumentException>(() => ModerationAction.OfEntry(entry, version, "moderator-1", action, null, Now));
        Should.Throw<ArgumentException>(() => ModerationAction.OfEntry(entry, version, "moderator-1", action, "  ", Now));
        Should.Throw<ArgumentException>(() => ModerationAction.OfEntry(
            entry, version, "moderator-1", action, new string('x', ModerationAction.ReasonMaxLength + 1), Now));
        ModerationAction.OfEntry(entry, version, "moderator-1", action, new string('x', ModerationAction.ReasonMaxLength), Now)
            .ReasonDe!.Length.ShouldBe(2000);
    }

    [Fact]
    public void OfEntry_BeginReview_HasNoReason()
    {
        ModerationAction.OfEntry(Guid.NewGuid(), Guid.NewGuid(), "moderator-1", ModerationActionKind.BeginReview, null, Now)
            .ReasonDe.ShouldBeNull();
        Should.Throw<ArgumentException>(() => ModerationAction.OfEntry(
            Guid.NewGuid(), Guid.NewGuid(), "moderator-1", ModerationActionKind.BeginReview, "Grund", Now));
    }

    [Fact]
    public void OfEntry_WithoutEntryVersionOrModerator_OrWithAStatementAction_Throws()
    {
        Should.Throw<ArgumentException>(() => ModerationAction.OfEntry(Guid.Empty, Guid.NewGuid(), "m", ModerationActionKind.Keep, "Grund", Now));
        Should.Throw<ArgumentException>(() => ModerationAction.OfEntry(Guid.NewGuid(), Guid.Empty, "m", ModerationActionKind.Keep, "Grund", Now));
        Should.Throw<ArgumentException>(() => ModerationAction.OfEntry(Guid.NewGuid(), Guid.NewGuid(), " ", ModerationActionKind.Keep, "Grund", Now));
        // The two statement actions are S9-16's, on a statement.
        Should.Throw<ArgumentOutOfRangeException>(() => ModerationAction.OfEntry(
            Guid.NewGuid(), Guid.NewGuid(), "m", ModerationActionKind.KeepStatement, "Grund", Now));
        Should.Throw<ArgumentOutOfRangeException>(() => ModerationAction.OfEntry(
            Guid.NewGuid(), Guid.NewGuid(), "m", ModerationActionKind.RemoveStatement, "Grund", Now));
    }

    /// <summary>MOD-03: nothing on the type changes a row once it is built.</summary>
    [Fact(DisplayName = "INV:MOD-03 " + nameof(ModerationAction_Type_HasNoSetterAndNoMethodThatChangesARow))]
    [Trait("Invariant", "MOD-03")]
    public void ModerationAction_Type_HasNoSetterAndNoMethodThatChangesARow()
    {
        var type = typeof(ModerationAction);

        type.GetProperties().ShouldAllBe(p => p.SetMethod == null || p.SetMethod.IsPrivate);
        type.GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                        | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .ShouldBeEmpty("a log row has no behaviour: it is built by OfEntry and read");
        type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public).ShouldBeEmpty();
    }

    [Fact]
    public void Close_OpenReport_IsClosedWithOutcomeAndMoment_AndNeverTwice()
    {
        var report = ContentReport.OfEntry(Guid.NewGuid(), Guid.NewGuid(), "user-1", ReportReason.Other, "Text", Now);

        report.Close(ReportOutcome.Hidden, Now.AddHours(1));

        report.State.ShouldBe(ReportState.Closed);
        report.Outcome.ShouldBe(ReportOutcome.Hidden);
        report.ClosedAt.ShouldBe(Now.AddHours(1));
        Should.Throw<InvalidOperationException>(() => report.Close(ReportOutcome.Kept, Now.AddHours(2)));
        report.Outcome.ShouldBe(ReportOutcome.Hidden);
    }

    /// <summary>SPEC FA-18 „States“ and §8.34 „Actions“: every pair of action and state.</summary>
    [Theory(DisplayName = "INV:MOD-01 " + nameof(StartsFrom_EveryActionAndState_IsTheTableOfTheSpec))]
    [Trait("Invariant", "MOD-01")]
    [InlineData(nameof(ModerationActionKind.BeginReview), new[] { ModeratedEntryState.Published, ModeratedEntryState.Flagged })]
    [InlineData(nameof(ModerationActionKind.Keep), new[] { ModeratedEntryState.UnderReview })]
    [InlineData(nameof(ModerationActionKind.Restrict), new[] { ModeratedEntryState.UnderReview })]
    [InlineData(nameof(ModerationActionKind.Withdraw), new[] { ModeratedEntryState.UnderReview, ModeratedEntryState.Restricted })]
    [InlineData(nameof(ModerationActionKind.Reinstate), new[] { ModeratedEntryState.Restricted })]
    [InlineData(nameof(ModerationActionKind.KeepStatement), new ModeratedEntryState[0])]
    [InlineData(nameof(ModerationActionKind.RemoveStatement), new ModeratedEntryState[0])]
    public void StartsFrom_EveryActionAndState_IsTheTableOfTheSpec(string actionName, ModeratedEntryState[] from)
    {
        var action = Enum.Parse<ModerationActionKind>(actionName);
        Enum.GetValues<ModeratedEntryState>().Where(state => ModerationDecisions.StartsFrom(action, state)).ShouldBe(from);
        ModerationDecisions.StartsFrom(action, null).ShouldBeFalse();
    }

    [Fact]
    public void ActionsFrom_EveryState_ListsWhatTheStateAllows()
    {
        ModerationCase.ActionsFrom(ModeratedEntryState.Published).ShouldBe(["beginReview"]);
        ModerationCase.ActionsFrom(ModeratedEntryState.Flagged).ShouldBe(["beginReview"]);
        ModerationCase.ActionsFrom(ModeratedEntryState.UnderReview).ShouldBe(["keep", "restrict", "withdraw"]);
        ModerationCase.ActionsFrom(ModeratedEntryState.Restricted).ShouldBe(["reinstate", "withdraw"]);
        ModerationCase.ActionsFrom(ModeratedEntryState.Withdrawn).ShouldBeEmpty();
    }

    [Fact]
    public void OutcomeOf_EveryAction_ClosesReportsAsTheSpecSays()
    {
        ModerationDecisions.OutcomeOf(ModerationActionKind.BeginReview).ShouldBeNull();
        ModerationDecisions.OutcomeOf(ModerationActionKind.Keep).ShouldBe(ReportOutcome.Kept);
        ModerationDecisions.OutcomeOf(ModerationActionKind.Restrict).ShouldBe(ReportOutcome.Hidden);
        ModerationDecisions.OutcomeOf(ModerationActionKind.Withdraw).ShouldBe(ReportOutcome.Hidden);
        ModerationDecisions.OutcomeOf(ModerationActionKind.Reinstate).ShouldBeNull();
    }

    [Theory(DisplayName = "INV:API-02 " + nameof(Read_InvalidBody_NamesTheField))]
    [Trait("Invariant", "API-02")]
    [InlineData(null, "Grund", "action")]
    [InlineData("", "Grund", "action")]
    [InlineData("delete", "Grund", "action")]
    [InlineData("keepStatement", "Grund", "action")]
    [InlineData("Restrict", "Grund", "action")]
    [InlineData("restrict", null, "reason")]
    [InlineData("restrict", " \n\t ", "reason")]
    [InlineData("keep", "Grund\u0000", "reason")]
    [InlineData("beginReview", "Grund", "reason")]
    public void Read_InvalidBody_NamesTheField(string? action, string? reason, string field) =>
        DecisionEndpoint.Read(new DecisionBody(action, reason)).Errors.Keys.ShouldBe([field]);

    [Fact]
    public void Read_Reason_BecomesOneParagraph_AndIsCountedAfterwards()
    {
        var (errors, action, reason) = DecisionEndpoint.Read(new DecisionBody("withdraw", "  Erste Zeile.\r\n\r\nZweite\tZeile.  "));

        errors.ShouldBeEmpty();
        action.ShouldBe(ModerationActionKind.Withdraw);
        reason.ShouldBe("Erste Zeile. Zweite Zeile.");

        DecisionEndpoint.Read(new DecisionBody("keep", new string('x', 2000))).Errors.ShouldBeEmpty();
        DecisionEndpoint.Read(new DecisionBody("keep", new string('x', 2001))).Errors.Keys.ShouldBe(["reason"]);
        // White space around the text does not count.
        DecisionEndpoint.Read(new DecisionBody("keep", "  " + new string('x', 2000) + "\n")).Errors.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Read_BeginReviewWithoutAReason_IsValidAndHasNone(string? reason)
    {
        var (errors, action, read) = DecisionEndpoint.Read(new DecisionBody("beginReview", reason));

        errors.ShouldBeEmpty();
        action.ShouldBe(ModerationActionKind.BeginReview);
        read.ShouldBeNull();
    }
}
