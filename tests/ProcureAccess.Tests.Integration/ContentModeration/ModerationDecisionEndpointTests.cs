// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Moderation.Decisions;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Platform.Contracts.Email;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Tests.Integration.Api;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.ContentModeration;

/// <summary>
/// <c>POST /api/v1/moderation/entries/{id}/actions</c> (SPEC R-MOD-09, R-MOD-13 – R-MOD-15, §8.34;
/// S9-13a) on real PostgreSQL: every action changes only the entry's state and appends exactly one
/// row to the log (MOD-02), a decision closes the open reports with their outcome in the same
/// transaction, nothing is deleted (MOD-04), the log stores the version shown (MOD-06) and cannot
/// be changed (MOD-03), only the Moderator reaches the routes (TEN-06), and the e-mails of a
/// decision go to the author and the reporters as R-MOD-13 says.
/// </summary>
public sealed class ModerationDecisionEndpointTests(ApiFixture api) : ModerationTest(api)
{
    private const string Reason = "Die Angabe ist nicht belegt.";
    private const string ContactAddress = "moderation-kontakt@example.test";

    // ---- TEN-06 -----------------------------------------------------------------------------

    [Theory(DisplayName = "INV:TEN-06 " + nameof(CaseAndActions_OnlyTheModerator_EveryOtherRole403_Anonymous401))]
    [Trait("Invariant", "TEN-06")]
    [InlineData("moderator", HttpStatusCode.OK)]
    [InlineData("platform-admin", HttpStatusCode.Forbidden)]
    [InlineData("catalog-editor", HttpStatusCode.Forbidden)]
    [InlineData("owner-b", HttpStatusCode.Forbidden)]
    [InlineData("member", HttpStatusCode.Forbidden)]
    [InlineData(Anonymous, HttpStatusCode.Unauthorized)]
    public async Task CaseAndActions_OnlyTheModerator_EveryOtherRole403_Anonymous401(string userName, HttpStatusCode expected)
    {
        // owner-b is the author of the entry: the author has no way to the case either.
        var published = await StoredAsync(OriginKind.VendorPublication);
        using var client = ClientOf(userName);

        using var read = await client.GetAsync(CasePath(published.Entry.Id), Cancellation);
        using var act = await client.PostAsJsonAsync(ActionsPath(published.Entry.Id), ActionBody("beginReview"), Cancellation);

        read.StatusCode.ShouldBe(expected);
        act.StatusCode.ShouldBe(expected);
        if (expected == HttpStatusCode.OK)
        {
            read.Headers.CacheControl?.NoStore.ShouldBe(true, "the case is never cached (SPEC §8.34)");
            act.Headers.CacheControl?.NoStore.ShouldBe(true);
        }
        else
        {
            (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published);
            (await LogAsync()).ShouldBeEmpty();
        }
    }

    [Fact(DisplayName = "INV:SEC-02 " + nameof(Action_WithoutAntiforgeryToken_Is400AndStoresNothing))]
    [Trait("Invariant", "SEC-02")]
    public async Task Action_WithoutAntiforgeryToken_Is400AndStoresNothing()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        using var client = Api.Factory.CreateDefaultClient(BaseAddress);
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, TestUsers.Moderator.Name);

        using var response = await client.PostAsJsonAsync(ActionsPath(published.Entry.Id), ActionBody("beginReview"), Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.Antiforgery);
        (await LogAsync()).ShouldBeEmpty();
    }

    // ---- MOD-02, MOD-04, MOD-06: every action, compared on the directory's rows -------------

    /// <summary>
    /// Every action of SPEC §8.34 on an entry of every kind, in the two walks that cover all
    /// eight transitions of a moderator. After each action: the entry is in the new state, the log
    /// has exactly one more row — the entry, the version the directory shows, the moderator, the
    /// action, the reason, the time —, and no row of the schema <c>directory</c> differs but the
    /// entry's state (and the moment of a withdrawal): no version, no assessment, no evidence, no
    /// report text, no product. Nothing is deleted — a moderator's withdrawal of an experience
    /// report keeps its text (R-MOD-14).
    /// </summary>
    [Theory(DisplayName = "INV:MOD-02 INV:MOD-04 INV:MOD-06 INV:PUB-13 " + nameof(EveryAction_EntryOfEveryKind_ChangesOnlyTheStateAndAppendsOneLogRow))]
    [Trait("Invariant", "MOD-02")]
    [Trait("Invariant", "MOD-04")]
    [Trait("Invariant", "MOD-06")]
    [Trait("Invariant", "PUB-13")]
    [InlineData(OriginKind.WorkspacePublication)]
    [InlineData(OriginKind.VendorPublication)]
    [InlineData(OriginKind.DirectContribution)]
    public async Task EveryAction_EntryOfEveryKind_ChangesOnlyTheStateAndAppendsOneLogRow(OriginKind origin)
    {
        // The first entry has two versions: the log stores the one the directory shows (MOD-06).
        var first = Of(origin).Build();
        var second = Of(origin).BuildNextVersion(first, versionNumber: 2, Clock.GetUtcNow());
        first.Entry.ShowVersion(second);
        await StoreAsync([.. first.Rows, second]);
        var other = await StoredAsync(origin);
        (await ReportAsync(TestUsers.EditorA, first.Entry.Id)).ShouldBe(HttpStatusCode.Created);

        (string Action, Guid Entry, Guid Version, EntryState From, EntryState To)[] steps =
        [
            ("beginReview", first.Entry.Id, second.Id, EntryState.Flagged, EntryState.UnderReview),
            ("keep", first.Entry.Id, second.Id, EntryState.UnderReview, EntryState.Published),
            // A case nobody reported (R-MOD-15).
            ("beginReview", first.Entry.Id, second.Id, EntryState.Published, EntryState.UnderReview),
            ("restrict", first.Entry.Id, second.Id, EntryState.UnderReview, EntryState.Restricted),
            ("reinstate", first.Entry.Id, second.Id, EntryState.Restricted, EntryState.Published),
            ("beginReview", first.Entry.Id, second.Id, EntryState.Published, EntryState.UnderReview),
            ("restrict", first.Entry.Id, second.Id, EntryState.UnderReview, EntryState.Restricted),
            ("withdraw", first.Entry.Id, second.Id, EntryState.Restricted, EntryState.Withdrawn),
            ("beginReview", other.Entry.Id, other.Version.Id, EntryState.Published, EntryState.UnderReview),
            ("withdraw", other.Entry.Id, other.Version.Id, EntryState.UnderReview, EntryState.Withdrawn),
        ];

        var logged = 0;
        foreach (var (action, entryId, versionId, from, to) in steps)
        {
            Clock.Advance(TimeSpan.FromMinutes(1));
            var at = Clock.GetUtcNow();
            (await EntryAsync(entryId)).State.ShouldBe(from);
            var before = await DirectoryRowsAsync(alsoWithout: "WithdrawnAt");
            var withdrawnBefore = await WithdrawnAtAsync();

            using var response = await ActAsync(entryId, action, Reason);

            var step = $"{action} from {from}";
            response.StatusCode.ShouldBe(HttpStatusCode.OK, step);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
            json.RootElement.EnumerateObject().Select(p => p.Name).ShouldBe(["state", "authorNotified", "reportersNotified"]);
            json.RootElement.GetProperty("state").GetString().ShouldBe(char.ToLowerInvariant(to.ToString()[0]) + to.ToString()[1..]);

            (await EntryAsync(entryId)).State.ShouldBe(to, step);
            var after = await DirectoryRowsAsync(alsoWithout: "WithdrawnAt");
            after.Keys.ShouldBe(before.Keys);
            foreach (var table in before.Keys)
            {
                after[table].ShouldBe(before[table], $"{step}: only the state of the entry may differ in directory.\"{table}\" (MOD-02, MOD-04)");
            }

            // The moment of a withdrawal is the one other column an action sets, on its own entry only.
            var withdrawnAfter = await WithdrawnAtAsync();
            if (to == EntryState.Withdrawn)
            {
                withdrawnAfter[entryId].ShouldBe(at);
                withdrawnAfter.Where(w => w.Key != entryId).ShouldBe(withdrawnBefore.Where(w => w.Key != entryId), ignoreOrder: true);
            }
            else
            {
                withdrawnAfter.ShouldBe(withdrawnBefore, ignoreOrder: true);
            }

            var log = await LogAsync();
            log.Count.ShouldBe(++logged, $"{step}: exactly one row is appended");
            log[^1].ShouldSatisfyAllConditions(
                row => row.PublishedEntryId.ShouldBe(entryId),
                row => row.PublishedEntryVersionId.ShouldBe(versionId),
                row => row.CounterStatementId.ShouldBeNull(),
                row => row.ModeratorUserId.ShouldBe(TestUsers.Moderator.Id),
                row => row.Action.ShouldBe(Enum.Parse<ModerationActionKind>(action, ignoreCase: true)),
                row => row.ReasonDe.ShouldBe(action == "beginReview" ? null : Reason),
                row => row.CreatedAt.ShouldBe(at));
        }

        // Nothing of the moderation's own rows was deleted either: the one report is still there, closed.
        (await ReportsAsync()).ShouldHaveSingleItem().State.ShouldBe(ReportState.Closed);
    }

    /// <summary>SPEC R-MOD-09, the scenario: three open reports, one restriction.</summary>
    [Fact(DisplayName = "INV:MOD-02 INV:MOD-01 " + nameof(Restrict_EntryUnderReviewWithThreeOpenReports_RestrictsLogsOnceClosesThemAsHiddenAndSendsTheEmails))]
    [Trait("Invariant", "MOD-02")]
    [Trait("Invariant", "MOD-01")]
    public async Task Restrict_EntryUnderReviewWithThreeOpenReports_RestrictsLogsOnceClosesThemAsHiddenAndSendsTheEmails()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        var untouched = await StoredAsync(OriginKind.WorkspacePublication);
        foreach (var reporter in new[] { TestUsers.EditorA, TestUsers.EditorB, TestUsers.ReaderA })
        {
            (await ReportAsync(reporter, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        }

        (await ReportAsync(TestUsers.EditorA, untouched.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        await WalkAsync(published.Entry.Id, "beginReview");
        // Beginning the review closes nothing and tells nobody.
        (await ReportsAsync()).ShouldAllBe(r => r.State == ReportState.Open);
        Api.Factory.Emails.Sent.ShouldBeEmpty();
        Clock.Advance(TimeSpan.FromHours(1));
        var decidedAt = Clock.GetUtcNow();

        using var response = await ActAsync(published.Entry.Id, "restrict", Reason);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation)).ShouldSatisfyAllConditions(
            answer => answer.GetProperty("state").GetString().ShouldBe("restricted"),
            answer => answer.GetProperty("authorNotified").GetBoolean().ShouldBeTrue(),
            answer => answer.GetProperty("reportersNotified").GetBoolean().ShouldBeTrue());
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Restricted);
        (await LogAsync()).Select(a => a.Action).ShouldBe([ModerationActionKind.BeginReview, ModerationActionKind.Restrict]);

        var reports = await ReportsAsync();
        reports.Where(r => r.PublishedEntryId == published.Entry.Id).ShouldSatisfyAllConditions(
            own => own.Count().ShouldBe(3),
            own => own.ShouldAllBe(r => r.State == ReportState.Closed && r.Outcome == ReportOutcome.Hidden && r.ClosedAt == decidedAt));
        // The report of another entry stays open.
        reports.Single(r => r.PublishedEntryId == untouched.Entry.Id).State.ShouldBe(ReportState.Open);

        var sent = Api.Factory.Emails.Sent;
        sent.Count.ShouldBe(4);
        sent.OfType<ModerationEntryRestrictedEmail>().ShouldHaveSingleItem().ShouldSatisfyAllConditions(
            email => email.Recipient.ShouldBe(AuthorOf(OriginKind.VendorPublication).Email),
            email => email.ProductName.ShouldBe(published.Product.Name),
            email => email.Reason.ShouldBe(Reason),
            email => email.Contact.ShouldBe(string.Empty, "the shared host has no contact address (the default)"),
            email => email.Link.ShouldBe(new Uri($"{ProcureAccessApiFactory.ClientBaseUrl}/beitragen/eintraege/{published.Entry.Id}")));
        var closed = sent.OfType<ModerationReportClosedEmail>().ToList();
        closed.Select(email => email.Recipient).ShouldBe(
            [TestUsers.EditorA.Email, TestUsers.EditorB.Email, TestUsers.ReaderA.Email], ignoreOrder: true);
        closed.ShouldAllBe(email => email.Outcome == ReportClosedOutcome.Hidden && email.ProductName == published.Product.Name);
    }

    [Fact(DisplayName = nameof(Keep_EntryUnderReview_ClosesTheReportsAsKept_TellsTheReportersAndNotTheAuthor))]
    public async Task Keep_EntryUnderReview_ClosesTheReportsAsKept_TellsTheReportersAndNotTheAuthor()
    {
        var published = await StoredAsync(OriginKind.DirectContribution);
        (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await ReportAsync(TestUsers.EditorB, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        await WalkAsync(published.Entry.Id, "beginReview");

        using var response = await ActAsync(published.Entry.Id, "keep", Reason);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published);
        (await ReportsAsync()).ShouldAllBe(r => r.State == ReportState.Closed && r.Outcome == ReportOutcome.Kept);
        // The reason of „Sichtbar lassen“ is stored and sent to nobody (R-MOD-09).
        (await LogAsync()).Single(a => a.Action == ModerationActionKind.Keep).ReasonDe.ShouldBe(Reason);
        Api.Factory.Emails.Sent.ShouldAllBe(email => email is ModerationReportClosedEmail);
        Api.Factory.Emails.Sent.Cast<ModerationReportClosedEmail>().ShouldSatisfyAllConditions(
            emails => emails.Select(e => e.Recipient).ShouldBe([TestUsers.EditorA.Email, TestUsers.EditorB.Email], ignoreOrder: true),
            emails => emails.ShouldAllBe(e => e.Outcome == ReportClosedOutcome.Kept));

        // A closed report does not stand in the way of a new one, which flags the entry again.
        (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Flagged);
    }

    // ---- R-MOD-13: the author's e-mails -------------------------------------------------------

    [Fact(DisplayName = nameof(WithdrawAndReinstate_TellTheAuthorWithReasonContactAndLink))]
    public async Task WithdrawAndReinstate_TellTheAuthorWithReasonContactAndLink()
    {
        var published = await StoredAsync(OriginKind.DirectContribution);
        await using var host = HostWith(new Dictionary<string, string?> { ["Moderation:ContactAddress"] = ContactAddress });
        using var moderator = ClientOn(host, TestUsers.Moderator);
        var author = AuthorOf(OriginKind.DirectContribution).Email;

        foreach (var (action, reason) in new[]
                 {
                     ("beginReview", null), ("restrict", "Grund eins."), ("reinstate", "Grund zwei."),
                     ("beginReview", null), ("withdraw", "Grund drei."),
                 })
        {
            using var response = await moderator.PostAsJsonAsync(ActionsPath(published.Entry.Id), ActionBody(action, reason), Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, action);
        }

        var sent = host.Emails.Sent.ToList();
        sent.Select(email => email.GetType()).ShouldBe(
            [typeof(ModerationEntryRestrictedEmail), typeof(ModerationEntryReinstatedEmail), typeof(ModerationEntryWithdrawnEmail)]);
        sent.ShouldAllBe(email => email.Recipient == author);
        ((ModerationEntryRestrictedEmail)sent[0]).ShouldSatisfyAllConditions(
            email => email.Reason.ShouldBe("Grund eins."),
            email => email.Contact.ShouldBe(ContactAddress));
        ((ModerationEntryReinstatedEmail)sent[1]).ShouldSatisfyAllConditions(
            email => email.Reason.ShouldBe("Grund zwei."),
            email => email.ProductName.ShouldBe(published.Product.Name),
            email => email.Link.ShouldBe(new Uri($"{ProcureAccessApiFactory.ClientBaseUrl}/produkte/{published.Product.Id}")));
        ((ModerationEntryWithdrawnEmail)sent[2]).ShouldSatisfyAllConditions(
            email => email.Reason.ShouldBe("Grund drei."),
            email => email.Contact.ShouldBe(ContactAddress));
    }

    /// <summary>
    /// A failed send never undoes the decision and is named in the answer; an entry whose profile
    /// has no account has no author to tell (TECH_DEBT TD-103, R-MOD-15: only a moderator can
    /// withdraw it); a report whose reporter's account is gone gets no e-mail and is no failure.
    /// </summary>
    [Fact(DisplayName = nameof(Decision_FailingSendOrNoAuthorOrGoneReporter_IsStoredAndTheAnswerSaysWhoWasNotTold))]
    public async Task Decision_FailingSendOrNoAuthorOrGoneReporter_IsStoredAndTheAnswerSaysWhoWasNotTold()
    {
        var failing = await StoredAsync(OriginKind.VendorPublication);
        (await ReportAsync(TestUsers.EditorA, failing.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        await WalkAsync(failing.Entry.Id, "beginReview");
        // Published under the auditor's profile, which is linked to no account.
        var detached = Of(OriginKind.VendorPublication).PublishedBy(Auditor.Id).Build();
        await StoreAsync(detached.Rows);
        await StoreAsync(ContentReport.OfEntry(
            detached.Entry.Id, detached.Version.Id, "an-account-that-is-gone", ReportReason.Other, "Text", Clock.GetUtcNow()));
        await MoveAsync((entries, transaction) => entries.FlagAsync(detached.Entry.Id, transaction, Cancellation));
        await WalkAsync(detached.Entry.Id, "beginReview");
        Api.Factory.Emails.Clear();

        Api.Factory.Emails.Fail = true;
        JsonElement failed;
        try
        {
            using var response = await ActAsync(failing.Entry.Id, "restrict");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            failed = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        }
        finally
        {
            Api.Factory.Emails.Fail = false;
        }

        failed.GetProperty("state").GetString().ShouldBe("restricted");
        failed.GetProperty("authorNotified").GetBoolean().ShouldBeFalse();
        failed.GetProperty("reportersNotified").GetBoolean().ShouldBeFalse();
        (await EntryAsync(failing.Entry.Id)).State.ShouldBe(EntryState.Restricted);
        (await ReportsAsync()).Single(r => r.PublishedEntryId == failing.Entry.Id).Outcome.ShouldBe(ReportOutcome.Hidden);
        Api.Factory.Emails.Sent.ShouldBeEmpty("nothing is sent again");

        using var withdrawn = await ActAsync(detached.Entry.Id, "withdraw");

        withdrawn.StatusCode.ShouldBe(HttpStatusCode.OK);
        var answer = await withdrawn.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        answer.GetProperty("state").GetString().ShouldBe("withdrawn");
        answer.GetProperty("authorNotified").GetBoolean().ShouldBeFalse("the entry has no author with an account");
        answer.GetProperty("reportersNotified").GetBoolean().ShouldBeTrue("a reporter without an account gets none; that is no failed send");
        Api.Factory.Emails.Sent.ShouldBeEmpty();
        (await ReportsAsync()).Single(r => r.PublishedEntryId == detached.Entry.Id).Outcome.ShouldBe(ReportOutcome.Hidden);
    }

    // ---- 409, 404, 400 --------------------------------------------------------------------------

    /// <summary>
    /// Every action from every state it does not start from: 409 <c>conflict</c> with
    /// <c>editorDisplayName: null</c>, and nothing is stored — no state, no log row, no closed
    /// report, no e-mail. „keep“ on a restricted entry and „reinstate“ on one under review are the
    /// same transition of the Directory from the other state: taken back with the transaction.
    /// </summary>
    [Theory(DisplayName = "INV:MOD-01 " + nameof(Action_FromAStateItDoesNotStartFrom_Is409ConflictAndStoresNothing))]
    [Trait("Invariant", "MOD-01")]
    [InlineData(nameof(EntryState.Published), "keep,restrict,withdraw,reinstate")]
    [InlineData(nameof(EntryState.Flagged), "keep,restrict,withdraw,reinstate")]
    [InlineData(nameof(EntryState.UnderReview), "beginReview,reinstate")]
    [InlineData(nameof(EntryState.Restricted), "beginReview,keep,restrict")]
    [InlineData(nameof(EntryState.Withdrawn), "beginReview,keep,restrict,withdraw,reinstate")]
    public async Task Action_FromAStateItDoesNotStartFrom_Is409ConflictAndStoresNothing(string stateName, string actions)
    {
        var state = Enum.Parse<EntryState>(stateName);
        var published = await StoredAsync(OriginKind.VendorPublication);
        switch (state)
        {
            case EntryState.Flagged:
                (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
                break;
            case EntryState.UnderReview:
                (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
                await WalkAsync(published.Entry.Id, "beginReview");
                break;
            case EntryState.Restricted:
                await WalkAsync(published.Entry.Id, "beginReview", "restrict");
                break;
            case EntryState.Withdrawn:
                // Withdrawn by its author while the case was open (SPEC §8.34).
                using (var author = CreateClient(AuthorOf(OriginKind.VendorPublication)))
                {
                    using var deleted = await author.DeleteAsync($"/api/v1/directory/entries/{published.Entry.Id}", Cancellation);
                    deleted.StatusCode.ShouldBe(HttpStatusCode.NoContent);
                }

                break;
        }

        (await EntryAsync(published.Entry.Id)).State.ShouldBe(state);
        var log = (await LogAsync()).Count;
        var reports = (await ReportsAsync()).Select(r => (r.Id, r.State)).ToList();
        Api.Factory.Emails.Clear();

        foreach (var action in actions.Split(','))
        {
            using var response = await ActAsync(published.Entry.Id, action);

            var problem = await ProblemResponse.ReadAsync(response, Cancellation);
            problem.StatusCode.ShouldBe(HttpStatusCode.Conflict, action);
            problem.Property("type").ShouldEndWith("/" + ProblemTypes.Conflict);
            problem.Json!.Value.TryGetProperty("editorDisplayName", out var editor).ShouldBeTrue();
            editor.ValueKind.ShouldBe(JsonValueKind.Null);
            (await EntryAsync(published.Entry.Id)).State.ShouldBe(state, action);
            (await LogAsync()).Count.ShouldBe(log, action);
            (await ReportsAsync()).Select(r => (r.Id, r.State)).ShouldBe(reports);
        }

        Api.Factory.Emails.Sent.ShouldBeEmpty();
    }

    [Fact(DisplayName = nameof(Action_UnknownEntry_Is404))]
    public async Task Action_UnknownEntry_Is404()
    {
        using var response = await ActAsync(Guid.NewGuid(), "beginReview");

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.NotFound);
        (await LogAsync()).ShouldBeEmpty();
    }

    [Theory(DisplayName = "INV:API-02 " + nameof(Action_InvalidBody_Is400AtTheFieldAndStoresNothing))]
    [Trait("Invariant", "API-02")]
    [InlineData("""{ "reason": "Grund" }""", "action")]
    [InlineData("""{ "action": "removeStatement", "reason": "Grund" }""", "action")]
    [InlineData("""{ "action": "restrict" }""", "reason")]
    [InlineData("""{ "action": "restrict", "reason": "   " }""", "reason")]
    [InlineData("""{ "action": "beginReview", "reason": "Grund" }""", "reason")]
    public async Task Action_InvalidBody_Is400AtTheFieldAndStoresNothing(string json, string field)
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        await WalkAsync(published.Entry.Id, "beginReview");
        using var client = CreateClient(TestUsers.Moderator);
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        using var response = await client.PostAsync(ActionsPath(published.Entry.Id), content, Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.Validation);
        problem.ErrorKeys.ShouldBe([field]);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.UnderReview);
        (await LogAsync()).Count.ShouldBe(1);
    }

    [Fact(DisplayName = nameof(Action_ReasonAtTheLimitAsOneParagraph_IsStored_AndAnUnknownMemberIsRefused))]
    public async Task Action_ReasonAtTheLimitAsOneParagraph_IsStored_AndAnUnknownMemberIsRefused()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        await WalkAsync(published.Entry.Id, "beginReview");
        using var client = CreateClient(TestUsers.Moderator);

        using var unknown = await client.PostAsJsonAsync(
            ActionsPath(published.Entry.Id), new { action = "restrict", reason = "Grund", notify = false }, Cancellation);
        using var tooLong = await ActAsync(published.Entry.Id, "restrict", new string('x', 2001));
        using var stored = await ActAsync(published.Entry.Id, "restrict", "Erste Zeile.\n\n" + new string('x', 1987));

        unknown.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        tooLong.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        stored.StatusCode.ShouldBe(HttpStatusCode.OK);
        var reason = (await LogAsync()).Single(a => a.Action == ModerationActionKind.Restrict).ReasonDe.ShouldNotBeNull();
        reason.Length.ShouldBe(2000);
        reason.ShouldStartWith("Erste Zeile. xxx");
    }

    // ---- One transaction (ADR-014 rule 7) and the row lock --------------------------------------

    /// <summary>
    /// The state change, the log row and the closing of the reports are one transaction: when the
    /// log row cannot be stored, the entry keeps its state and the reports stay open.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-02 " + nameof(Decision_WhoseLogRowCannotBeStored_ChangesNeitherTheStateNorAReport))]
    [Trait("Invariant", "MOD-02")]
    public async Task Decision_WhoseLogRowCannotBeStored_ChangesNeitherTheStateNorAReport()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        await WalkAsync(published.Entry.Id, "beginReview");

        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var decisions = scope.ServiceProvider.GetRequiredService<ModerationDecisions>();
            // An account id longer than the column: the insert of the log row fails after the transition.
            await Should.ThrowAsync<DbUpdateException>(() => decisions.DecideAsync(
                new string('m', 451), published.Entry.Id, ModerationActionKind.Restrict, Reason, Cancellation));
        }

        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.UnderReview);
        (await ReportsAsync()).ShouldHaveSingleItem().State.ShouldBe(ReportState.Open);
        (await LogAsync()).Select(a => a.Action).ShouldBe([ModerationActionKind.BeginReview]);
        Api.Factory.Emails.Sent.ShouldBeEmpty();
    }

    /// <summary>The row lock of S8-10 and S8-11 holds for a moderator's action: it waits for a publication or a withdrawal at work.</summary>
    [Fact(DisplayName = nameof(Action_WhileTheEntryRowIsLocked_WaitsAndThenDecidesOnWhatItFinds))]
    public async Task Action_WhileTheEntryRowIsLocked_WaitsAndThenDecidesOnWhatItFinds()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        await WalkAsync(published.Entry.Id, "beginReview");
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var transaction = await connection.BeginTransactionAsync(Cancellation);
        await using (var hold = new NpgsqlCommand(
            """SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = @id FOR UPDATE""", connection, transaction))
        {
            hold.Parameters.AddWithValue("id", published.Entry.Id);
            await hold.ExecuteScalarAsync(Cancellation);
        }

        var action = ActAsync(published.Entry.Id, "restrict");
        await WaitForLockWaitersAsync(1, "the action should wait for the entry's row lock");
        action.IsCompleted.ShouldBeFalse();
        (await LogAsync()).Count.ShouldBe(1, "nothing is logged before the lock is taken");
        await transaction.CommitAsync(Cancellation);

        using var response = await action;
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Restricted);
    }

    // ---- MOD-03: the log is append-only -----------------------------------------------------------

    /// <summary>
    /// The integration attempt of MOD-03: a stored row of the log is changed and deleted through
    /// the context, through a bulk statement and through plain SQL — the context refuses the
    /// first, the database's trigger the others —, and the row is as it was.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-03 " + nameof(ModerationAction_UpdateOrDeleteOnAnyPath_IsRefusedAndTheRowStays))]
    [Trait("Invariant", "MOD-03")]
    public async Task ModerationAction_UpdateOrDeleteOnAnyPath_IsRefusedAndTheRowStays()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        await WalkAsync(published.Entry.Id, "beginReview", "restrict");
        var stored = await LogAsync();

        await using (var moderation = Moderation())
        {
            var row = await moderation.ModerationActions.SingleAsync(a => a.Action == ModerationActionKind.Restrict, Cancellation);
            moderation.Entry(row).Property(a => a.ReasonDe).CurrentValue = "Ein anderer Grund.";
            (await Should.ThrowAsync<InvalidOperationException>(() => moderation.SaveChangesAsync(Cancellation)))
                .Message.ShouldContain("append-only");
        }

        await using (var moderation = Moderation())
        {
            moderation.ModerationActions.Remove(await moderation.ModerationActions.FirstAsync(Cancellation));
            await Should.ThrowAsync<InvalidOperationException>(() => moderation.SaveChangesAsync(Cancellation));
            Should.Throw<InvalidOperationException>(() => moderation.SaveChanges());
        }

        await using (var moderation = Moderation())
        {
            (await Should.ThrowAsync<PostgresException>(() => moderation.ModerationActions
                .ExecuteUpdateAsync(set => set.SetProperty(a => a.ReasonDe, "Ein anderer Grund."), Cancellation)))
                .SqlState.ShouldBe(PostgresErrorCodes.RestrictViolation);
            (await Should.ThrowAsync<PostgresException>(() => moderation.ModerationActions.ExecuteDeleteAsync(Cancellation)))
                .SqlState.ShouldBe(PostgresErrorCodes.RestrictViolation);
        }

        foreach (var sql in new[]
                 {
                     """UPDATE moderation."ModerationActions" SET "ModeratorUserId" = 'somebody-else' """,
                     """UPDATE moderation."ModerationActions" SET "Action" = 'Keep' WHERE "Action" = 'Restrict' """,
                     """DELETE FROM moderation."ModerationActions" """,
                 })
        {
            await using var connection = new NpgsqlConnection(Api.ConnectionString);
            await connection.OpenAsync(Cancellation);
            await using var command = new NpgsqlCommand(sql, connection);
            var refused = await Should.ThrowAsync<PostgresException>(() => command.ExecuteNonQueryAsync(Cancellation));
            refused.SqlState.ShouldBe(PostgresErrorCodes.RestrictViolation);
            refused.MessageText.ShouldContain("append-only");
        }

        (await LogAsync()).Select(a => (a.Id, a.Action, a.ReasonDe, a.ModeratorUserId, a.CreatedAt))
            .ShouldBe(stored.Select(a => (a.Id, a.Action, a.ReasonDe, a.ModeratorUserId, a.CreatedAt)));
    }

    /// <summary>The moment of the withdrawal of every entry: the one column beside the state an action may set.</summary>
    private async Task<Dictionary<Guid, DateTimeOffset?>> WithdrawnAtAsync()
    {
        await using var directory = Directory();
        return await directory.PublishedEntries.AsNoTracking().ToDictionaryAsync(e => e.Id, e => e.WithdrawnAt, Cancellation);
    }
}
