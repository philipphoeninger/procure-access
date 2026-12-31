// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Platform.Contracts.Email;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Persistence.Configurations;
using ProcureAccess.Tests.Integration.Api;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.ContentModeration;

/// <summary>
/// <c>POST /api/v1/directory/entries/{id}/reports</c> against PostgreSQL (S9-12; SPEC R-MOD-03 –
/// R-MOD-05, §8.33; ARCHITECTURE §5.6, §7.2): what is stored with a report (MOD-06), that the
/// first open report flags a published entry in the same transaction and only through the
/// Directory's interface (MOD-01, ARC-04), that nothing anybody sees changes with it (MOD-07),
/// that no content of the entry changes (PUB-13, MOD-04), who may report (SEC-10), what is
/// refused, the e-mail for a new case, and that the report's text and the reporter appear in no
/// answer, e-mail or log.
/// </summary>
public sealed class ContentReportEndpointTests(ApiFixture api) : ModerationTest(api)
{
    private const string Marker = "SENTINEL-REPORT-";
    private const string ModerationAddress = "moderation@example.test";

    public static TheoryData<OriginKind> Origins =>
        [OriginKind.WorkspacePublication, OriginKind.VendorPublication, OriginKind.DirectContribution];

    // ---- MOD-06, MOD-01: what a report stores and does -----------------------------------------

    [Theory(DisplayName = "INV:MOD-06 INV:MOD-01 " + nameof(Report_PublishedEntryOfEveryKind_StoresTheReportWithTheVersionShownAndFlagsTheEntry))]
    [Trait("Invariant", "MOD-06")]
    [Trait("Invariant", "MOD-01")]
    [MemberData(nameof(Origins))]
    public async Task Report_PublishedEntryOfEveryKind_StoresTheReportWithTheVersionShownAndFlagsTheEntry(OriginKind origin)
    {
        var published = await StoredAsync(origin);
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await client.PostAsJsonAsync(
            ReportsPath(published.Entry.Id), Body("rightsViolation", "  Das verletzt Rechte.\nZweite Zeile.  "), Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await response.Content.ReadAsStringAsync(Cancellation)).ShouldBeEmpty("nothing is answered about the entry (SPEC §8.33)");
        var report = (await ReportsAsync()).ShouldHaveSingleItem();
        report.ShouldSatisfyAllConditions(
            r => r.PublishedEntryId.ShouldBe(published.Entry.Id),
            r => r.PublishedEntryVersionId.ShouldBe(published.Version.Id),
            r => r.CounterStatementId.ShouldBeNull(),
            r => r.ReporterUserId.ShouldBe(TestUsers.EditorA.Id),
            r => r.Reason.ShouldBe(ReportReason.RightsViolation),
            r => r.Description.ShouldBe("Das verletzt Rechte.\nZweite Zeile."),
            r => r.State.ShouldBe(ReportState.Open),
            r => r.Outcome.ShouldBeNull(),
            r => r.ClosedAt.ShouldBeNull(),
            r => r.CreatedAt.ShouldBe(Clock.GetUtcNow()));
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Flagged);
    }

    [Fact(DisplayName = "INV:MOD-06 " + nameof(Report_NamedVersion_StoresThatVersion_AndAnUnknownOneIs400AtVersion))]
    [Trait("Invariant", "MOD-06")]
    public async Task Report_NamedVersion_StoresThatVersion_AndAnUnknownOneIs400AtVersion()
    {
        var published = Of(OriginKind.VendorPublication).Build();
        var second = Of(OriginKind.VendorPublication).BuildNextVersion(published, versionNumber: 2, Clock.GetUtcNow());
        published.Entry.ShowVersion(second);
        await StoreAsync([.. published.Rows, second]);

        (await ReportAsync(TestUsers.EditorA, published.Entry.Id, Body(version: 1))).ShouldBe(HttpStatusCode.Created);
        (await ReportAsync(TestUsers.EditorB, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        using var client = CreateClient(TestUsers.ReaderA);
        using var unknown = await client.PostAsJsonAsync(ReportsPath(published.Entry.Id), Body(version: 3), Cancellation);

        var problem = await ProblemResponse.ReadAsync(unknown, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.Validation);
        problem.ErrorKeys.ShouldBe(["version"]);
        var reports = await ReportsAsync();
        reports.Count.ShouldBe(2);
        reports.Single(r => r.ReporterUserId == TestUsers.EditorA.Id).PublishedEntryVersionId.ShouldBe(published.Version.Id);
        // Without a version: the current one.
        reports.Single(r => r.ReporterUserId == TestUsers.EditorB.Id).PublishedEntryVersionId.ShouldBe(second.Id);
    }

    [Fact(DisplayName = "INV:MOD-01 " + nameof(Report_FlaggedOrUnderReviewEntry_StoresTheReportAndKeepsTheState))]
    [Trait("Invariant", "MOD-01")]
    public async Task Report_FlaggedOrUnderReviewEntry_StoresTheReportAndKeepsTheState()
    {
        var published = await StoredAsync(OriginKind.DirectContribution);

        (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await ReportAsync(TestUsers.EditorB, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Flagged);

        (await MoveAsync((entries, transaction) => entries.BeginReviewAsync(published.Entry.Id, transaction, Cancellation)))
            .Outcome.ShouldBe(EntryTransitionOutcome.Done);
        (await ReportAsync(TestUsers.ReaderA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);

        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.UnderReview);
        (await ReportsAsync()).Count.ShouldBe(3);
    }

    // ---- What is refused ------------------------------------------------------------------------

    [Theory(DisplayName = "INV:SEC-10 " + nameof(Report_AnonymousOrUnconfirmed_IsRefusedAndStoresNothing))]
    [Trait("Invariant", "SEC-10")]
    [InlineData(Anonymous, HttpStatusCode.Unauthorized, null)]
    [InlineData("reader-b", HttpStatusCode.Forbidden, ProblemTypes.EmailUnconfirmed)]
    public async Task Report_AnonymousOrUnconfirmed_IsRefusedAndStoresNothing(string userName, HttpStatusCode expected, string? problemType)
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        using var client = ClientOf(userName);

        using var response = await client.PostAsJsonAsync(ReportsPath(published.Entry.Id), Body(), Cancellation);

        response.StatusCode.ShouldBe(expected);
        if (problemType is not null)
        {
            (await ProblemResponse.ReadAsync(response, Cancellation)).Property("type").ShouldEndWith("/" + problemType);
        }

        (await ReportsAsync()).ShouldBeEmpty();
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published);
    }

    [Theory(DisplayName = nameof(Report_OwnEntry_Is409OwnContent))]
    [MemberData(nameof(Origins))]
    public async Task Report_OwnEntry_Is409OwnContent(OriginKind origin)
    {
        var published = await StoredAsync(origin);
        using var client = CreateClient(AuthorOf(origin));

        using var response = await client.PostAsJsonAsync(ReportsPath(published.Entry.Id), Body(), Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.OwnContent);
        (await ReportsAsync()).ShouldBeEmpty();
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published);
    }

    [Fact(DisplayName = nameof(Report_SecondOpenReportOfTheSameUser_Is409ReportExists_AndAnotherEntryIsFree))]
    public async Task Report_SecondOpenReportOfTheSameUser_Is409ReportExists_AndAnotherEntryIsFree()
    {
        var first = await StoredAsync(OriginKind.VendorPublication);
        var other = await StoredAsync(OriginKind.DirectContribution);
        (await ReportAsync(TestUsers.EditorA, first.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        using var client = CreateClient(TestUsers.EditorA);

        using var again = await client.PostAsJsonAsync(ReportsPath(first.Entry.Id), Body("other", "Noch einmal."), Cancellation);

        var problem = await ProblemResponse.ReadAsync(again, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.ReportExists);
        (await ReportAsync(TestUsers.EditorA, other.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await ReportsAsync()).Count.ShouldBe(2);
    }

    /// <summary>A hidden entry and an unknown one answer the same 404 (SPEC §8.33).</summary>
    [Fact(DisplayName = nameof(Report_RestrictedWithdrawnOrUnknownEntry_IsTheSame404))]
    public async Task Report_RestrictedWithdrawnOrUnknownEntry_IsTheSame404()
    {
        var restricted = await StoredAsync(OriginKind.VendorPublication);
        var withdrawn = await StoredAsync(OriginKind.WorkspacePublication);
        await MoveAsync((entries, transaction) => entries.BeginReviewAsync(restricted.Entry.Id, transaction, Cancellation));
        await MoveAsync((entries, transaction) => entries.RestrictAsync(restricted.Entry.Id, transaction, Cancellation));
        using (var owner = CreateClient(TestUsers.OwnerA))
        {
            using var deleted = await owner.DeleteAsync($"/api/v1/directory/entries/{withdrawn.Entry.Id}", Cancellation);
            deleted.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        using var client = CreateClient(TestUsers.EditorA);
        var answers = new List<string>();
        foreach (var id in new[] { restricted.Entry.Id, withdrawn.Entry.Id, Guid.NewGuid() })
        {
            using var response = await client.PostAsJsonAsync(ReportsPath(id), Body(), Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
            var problem = await ProblemResponse.ReadAsync(response, Cancellation);
            problem.Property("type").ShouldEndWith("/" + ProblemTypes.NotFound);
            answers.Add($"{problem.Property("type")}|{problem.Property("title")}|{problem.Property("detail")}");
        }

        answers.Distinct().ShouldHaveSingleItem();
        (await ReportsAsync()).ShouldBeEmpty();
        (await EntryAsync(restricted.Entry.Id)).State.ShouldBe(EntryState.Restricted);
    }

    [Theory(DisplayName = "INV:API-02 " + nameof(Report_InvalidBody_Is400AtTheField))]
    [Trait("Invariant", "API-02")]
    [InlineData("""{ "description": "Text" }""", "reason")]
    [InlineData("""{ "reason": "spam", "description": "Text" }""", "reason")]
    [InlineData("""{ "reason": "FalseClaim", "description": "Text" }""", "reason")]
    [InlineData("""{ "reason": "other" }""", "description")]
    [InlineData("""{ "reason": "other", "description": "   " }""", "description")]
    [InlineData("""{ "reason": "other", "description": "Text", "version": 0 }""", "version")]
    public async Task Report_InvalidBody_Is400AtTheField(string json, string field)
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await client.PostAsync(
            ReportsPath(published.Entry.Id), new StringContent(json, System.Text.Encoding.UTF8, "application/json"), Cancellation);

        var problem = await ProblemResponse.ReadAsync(response, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.Validation);
        problem.ErrorKeys.ShouldBe([field]);
        (await ReportsAsync()).ShouldBeEmpty();
    }

    [Fact(DisplayName = nameof(Report_DescriptionAtAndAboveTheLimit_2000Stored_2001Refused_AndAnUnknownMemberIsRefused))]
    public async Task Report_DescriptionAtAndAboveTheLimit_2000Stored_2001Refused_AndAnUnknownMemberIsRefused()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        using var client = CreateClient(TestUsers.EditorA);

        using var tooLong = await client.PostAsJsonAsync(ReportsPath(published.Entry.Id), Body(description: new string('x', 2001)), Cancellation);
        using var unknownMember = await client.PostAsync(
            ReportsPath(published.Entry.Id),
            new StringContent("""{ "reason": "other", "description": "Text", "reporter": "x" }""", System.Text.Encoding.UTF8, "application/json"),
            Cancellation);
        using var atLimit = await client.PostAsJsonAsync(ReportsPath(published.Entry.Id), Body(description: new string('x', 2000)), Cancellation);

        (await ProblemResponse.ReadAsync(tooLong, Cancellation)).ErrorKeys.ShouldBe(["description"]);
        unknownMember.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        atLimit.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await ReportsAsync()).ShouldHaveSingleItem().Description.Length.ShouldBe(2000);
    }

    // ---- MOD-07: nothing anybody sees changes ---------------------------------------------------

    /// <summary>
    /// Every public answer about a reported entry — the search, the product page, its entries, the
    /// entry detail and a named version — is the same before the report, while the entry is
    /// flagged and while it is under review: status, body and every header but the date. The
    /// author's list reads „published“ throughout (SPEC R-MOD-04).
    /// </summary>
    [Theory(DisplayName = "INV:MOD-07 " + nameof(Report_EntryOfEveryKind_LeavesEveryPublicAnswerAndTheAuthorsListAsBefore))]
    [Trait("Invariant", "MOD-07")]
    [MemberData(nameof(Origins))]
    public async Task Report_EntryOfEveryKind_LeavesEveryPublicAnswerAndTheAuthorsListAsBefore(OriginKind origin)
    {
        var published = await StoredAsync(origin);
        // A second entry of another kind about the same product, so counts and order have something to change.
        var neighbour = Of(origin == OriginKind.DirectContribution ? OriginKind.VendorPublication : OriginKind.DirectContribution)
            .About(published.Product).Build();
        await StoreAsync(neighbour.RowsWithoutProduct);
        List<string> paths =
        [
            ProductsPath,
            $"{ProductsPath}?q={Uri.EscapeDataString(published.Product.Name)}",
            $"{ProductsPath}/{published.Product.Id}",
            $"{ProductsPath}/{published.Product.Id}/entries",
        ];
        if (origin != OriginKind.DirectContribution)
        {
            // The entry detail and a named version; an experience report has none (SPEC §8.16) and is read with its product.
            paths.Add($"/api/v1/directory/entries/{published.Entry.Id}");
            paths.Add($"/api/v1/directory/entries/{published.Entry.Id}?version=1");
        }

        var before = await AnswersAsync(paths, AuthorOf(origin));
        before.Values.ShouldAllBe(answer => answer.StartsWith("200", StringComparison.Ordinal));
        before[$"{ProductsPath}/{published.Product.Id}/entries"].ShouldContain(published.Entry.Id.ToString());

        (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Flagged);
        var flagged = await AnswersAsync(paths, AuthorOf(origin));
        await MoveAsync((entries, transaction) => entries.BeginReviewAsync(published.Entry.Id, transaction, Cancellation));
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.UnderReview);
        var underReview = await AnswersAsync(paths, AuthorOf(origin));

        foreach (var path in before.Keys)
        {
            flagged[path].ShouldBe(before[path], $"{path} while the entry is flagged");
            underReview[path].ShouldBe(before[path], $"{path} while the entry is under review");
        }

        before.Keys.Count(k => k.StartsWith("author:", StringComparison.Ordinal)).ShouldBe(1);
    }

    /// <summary>A report changes the entry's state and nothing else in the directory: no version, no content, no product, no row count.</summary>
    [Theory(DisplayName = "INV:PUB-13 INV:MOD-04 " + nameof(Report_EntryOfEveryKind_ChangesNoRowOfTheDirectoryButTheState))]
    [Trait("Invariant", "PUB-13")]
    [Trait("Invariant", "MOD-04")]
    [MemberData(nameof(Origins))]
    public async Task Report_EntryOfEveryKind_ChangesNoRowOfTheDirectoryButTheState(OriginKind origin)
    {
        var published = await StoredAsync(origin);
        var before = await DirectoryRowsAsync();
        before["PublishedEntryVersions"].ShouldNotBeEmpty();

        (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await ReportAsync(TestUsers.EditorB, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);

        (await DirectoryRowsAsync()).ShouldBe(before);
        (await EntryAsync(published.Entry.Id)).ShouldSatisfyAllConditions(
            e => e.State.ShouldBe(EntryState.Flagged),
            e => e.CurrentVersionId.ShouldBe(published.Version.Id),
            e => e.WithdrawnAt.ShouldBeNull());
    }

    // ---- ADR-014 rule 7: one transaction, and the waiting lock ----------------------------------

    [Fact(DisplayName = "INV:MOD-01 " + nameof(Flag_InsideAModerationTransaction_CommitsOrRollsBackWithIt))]
    [Trait("Invariant", "MOD-01")]
    public async Task Flag_InsideAModerationTransaction_CommitsOrRollsBackWithIt()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);

        var rolledBack = await MoveAsync(
            (entries, transaction) => entries.FlagAsync(published.Entry.Id, transaction, Cancellation), commit: false);

        rolledBack.ShouldBe(new EntryTransition(EntryTransitionOutcome.Done, ModeratedEntryState.Flagged, ModeratedEntryState.Published));
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Published, "the caller's transaction was rolled back");

        var committed = await MoveAsync((entries, transaction) => entries.FlagAsync(published.Entry.Id, transaction, Cancellation));

        committed.Outcome.ShouldBe(EntryTransitionOutcome.Done);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Flagged);
    }

    /// <summary>A report that meets the row lock of a republication or a withdrawal waits and then succeeds (owner decision S9-12 D2).</summary>
    [Fact(DisplayName = nameof(Report_WhileTheEntryRowIsLocked_WaitsAndSucceeds))]
    public async Task Report_WhileTheEntryRowIsLocked_WaitsAndSucceeds()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var transaction = await connection.BeginTransactionAsync(Cancellation);
        await using (var hold = new NpgsqlCommand(
            """SELECT 1 FROM directory."PublishedEntries" WHERE "Id" = @id FOR UPDATE""", connection, transaction))
        {
            hold.Parameters.AddWithValue("id", published.Entry.Id);
            await hold.ExecuteScalarAsync(Cancellation);
        }

        var report = ReportAsync(TestUsers.EditorA, published.Entry.Id);
        await WaitForLockWaitersAsync(1, "the report should wait for the entry's row lock");
        report.IsCompleted.ShouldBeFalse();
        await transaction.CommitAsync(Cancellation);

        (await report).ShouldBe(HttpStatusCode.Created);
        (await EntryAsync(published.Entry.Id)).State.ShouldBe(EntryState.Flagged);
    }

    // ---- R-MOD-05: the e-mail for a new case ----------------------------------------------------

    [Fact(DisplayName = nameof(Report_FirstOpenReport_SendsOneNewCaseEmail_FurtherReportsNone))]
    public async Task Report_FirstOpenReport_SendsOneNewCaseEmail_FurtherReportsNone()
    {
        var published = await StoredAsync(OriginKind.DirectContribution);
        await using var host = HostWithModerationAddress();

        (await ReportThroughAsync(host, TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await ReportThroughAsync(host, TestUsers.EditorB, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);

        var email = host.Emails.Sent.ShouldHaveSingleItem().ShouldBeOfType<ModerationNewCaseEmail>();
        email.ShouldSatisfyAllConditions(
            e => e.Recipient.ShouldBe(ModerationAddress),
            e => e.Kind.ShouldBe(ReportedItemKind.ExperienceReport),
            e => e.ProductName.ShouldBe(published.Product.Name),
            e => e.Link.ShouldBe(new Uri($"{ProcureAccessApiFactory.ClientBaseUrl}/verwaltung/meldungen/eintraege/{published.Entry.Id}")));
    }

    [Fact(DisplayName = nameof(Report_WithoutAModerationAddressOrWithAFailingSend_IsStoredAndAnswers201))]
    public async Task Report_WithoutAModerationAddressOrWithAFailingSend_IsStoredAndAnswers201()
    {
        var first = await StoredAsync(OriginKind.VendorPublication);
        var second = await StoredAsync(OriginKind.WorkspacePublication);

        // The shared host has no address (the default of appsettings.json): nothing is sent.
        (await ReportAsync(TestUsers.EditorA, first.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        Api.Factory.Emails.Sent.OfType<ModerationNewCaseEmail>().ShouldBeEmpty();

        await using var host = HostWithModerationAddress();
        host.Emails.Fail = true;
        (await ReportThroughAsync(host, TestUsers.EditorA, second.Entry.Id)).ShouldBe(HttpStatusCode.Created);

        host.Emails.Sent.ShouldBeEmpty();
        (await ReportsAsync()).Count.ShouldBe(2);
        (await EntryAsync(second.Entry.Id)).State.ShouldBe(EntryState.Flagged);
    }

    // ---- Sentinel: the report's text and the reporter are private -------------------------------

    /// <summary>
    /// The description and the reporter's account appear in no public answer, not in the author's
    /// list, not in the moderator's queue, not in the e-mail for the new case and in no log line
    /// (SPEC SD27, R-MOD-05, R-MOD-07; PRV-04).
    /// </summary>
    [Fact(DisplayName = "INV:MOD-07 INV:PRV-04 " + nameof(Report_DescriptionAndReporter_AppearInNoAnswerNoEmailAndNoLog))]
    [Trait("Invariant", "MOD-07")]
    [Trait("Invariant", "PRV-04")]
    public async Task Report_DescriptionAndReporter_AppearInNoAnswerNoEmailAndNoLog()
    {
        var published = await StoredAsync(OriginKind.VendorPublication);
        var reporter = TestUsers.EditorA;
        var logs = new CapturingLoggerProvider();
        var host = HostWithModerationAddress(services => services.AddLogging(logging => logging
            .AddProvider(logs)
            .AddFilter<CapturingLoggerProvider>(null, LogLevel.Trace)));
        try
        {
            (await ReportThroughAsync(host, reporter, published.Entry.Id, Body("other", Marker + "DESCRIPTION"))).ShouldBe(HttpStatusCode.Created);

            var answers = new List<string>();
            using (var anonymous = ClientOf(host, null))
            {
                foreach (var path in new[]
                         {
                             ProductsPath,
                             $"{ProductsPath}/{published.Product.Id}",
                             $"{ProductsPath}/{published.Product.Id}/entries",
                             $"/api/v1/directory/entries/{published.Entry.Id}",
                         })
                {
                    answers.Add(await anonymous.GetStringAsync(path, Cancellation));
                }
            }

            using (var author = ClientOf(host, AuthorOf(OriginKind.VendorPublication)))
            {
                answers.Add(await author.GetStringAsync("/api/v1/directory/my-contributions", Cancellation));
            }

            using (var moderator = ClientOf(host, TestUsers.Moderator))
            {
                var queue = await moderator.GetStringAsync(CasesPath, Cancellation);
                queue.ShouldContain(published.Entry.Id.ToString());
                answers.Add(queue);
            }

            answers.ShouldAllBe(a => !a.Contains(Marker, StringComparison.Ordinal) && !a.Contains(reporter.Id, StringComparison.OrdinalIgnoreCase));

            var email = host.Emails.Sent.ShouldHaveSingleItem().ShouldBeOfType<ModerationNewCaseEmail>();
            JsonSerializer.Serialize(email).ShouldSatisfyAllConditions(
                text => text.ShouldNotContain(Marker),
                text => text.ShouldNotContain(reporter.Id),
                text => text.ShouldNotContain(reporter.Email));

            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
            // The report's line names the entry, never the reporter beside it.
            logs.Events.Where(e => e.Contains(published.Entry.Id.ToString(), StringComparison.OrdinalIgnoreCase)).ShouldAllBe(e =>
                !e.Contains(reporter.Id, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            // Disposing the host flushes the batched PostgreSQL log sink.
            await host.DisposeAsync();
        }

        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);
    }

    // ---- Helpers --------------------------------------------------------------------------------

    /// <summary>Status, the headers a reader gets (all but the date) and the body of every path, and the author's own list.</summary>
    private async Task<Dictionary<string, string>> AnswersAsync(IEnumerable<string> paths, TestUser author)
    {
        var answers = new Dictionary<string, string>(StringComparer.Ordinal);
        using (var anonymous = CreateClient())
        {
            foreach (var path in paths)
            {
                using var response = await anonymous.GetAsync(path, Cancellation);
                answers[path] = await DescribeAsync(response);
            }
        }

        using var own = CreateClient(author);
        using var list = await own.GetAsync("/api/v1/directory/my-contributions", Cancellation);
        answers["author:/my-contributions"] = await DescribeAsync(list);
        return answers;
    }

    private static async Task<string> DescribeAsync(HttpResponseMessage response)
    {
        var headers = response.Headers.Concat(response.Content.Headers)
            .Where(h => !string.Equals(h.Key, "Date", StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(h.Key, "Set-Cookie", StringComparison.OrdinalIgnoreCase))
            .OrderBy(h => h.Key, StringComparer.OrdinalIgnoreCase)
            .Select(h => $"{h.Key}: {string.Join(", ", h.Value)}");
        return $"{(int)response.StatusCode}\n{string.Join("\n", headers)}\n\n{await response.Content.ReadAsStringAsync(Cancellation)}";
    }

    private ProcureAccessApiFactory HostWithModerationAddress(Action<IServiceCollection>? configureServices = null) =>
        new(
            Api.ConnectionString,
            Clock,
            settings: new Dictionary<string, string?> { ["Moderation:NotificationAddress"] = ModerationAddress },
            configureServices: configureServices);

    private static HttpClient ClientOf(ProcureAccessApiFactory host, TestUser? user)
    {
        var cookies = new CookieContainer();
        var client = host.CreateDefaultClient(BaseAddress, new AntiforgeryHandler(cookies), new CookieContainerHandler(cookies));
        if (user is not null)
        {
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, user.Name);
        }

        return client;
    }

    private static async Task<HttpStatusCode> ReportThroughAsync(ProcureAccessApiFactory host, TestUser reporter, Guid entryId, object? body = null)
    {
        using var client = ClientOf(host, reporter);
        using var response = await client.PostAsJsonAsync(ReportsPath(entryId), body ?? Body(), Cancellation);
        return response.StatusCode;
    }

    private async Task<long> StoredLogRowsWithAsync(string text)
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var command = new NpgsqlCommand(
            $"SELECT count(*) FROM \"{SeriLogEntryConfiguration.Schema}\".\"{SeriLogEntryConfiguration.Table}\" AS row WHERE row::text LIKE @pattern",
            connection);
        command.Parameters.AddWithValue("pattern", $"%{text}%");
        return (long)(await command.ExecuteScalarAsync(Cancellation))!;
    }
}
