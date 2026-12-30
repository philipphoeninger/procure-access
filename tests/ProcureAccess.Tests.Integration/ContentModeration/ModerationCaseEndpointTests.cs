// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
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
/// <c>GET /api/v1/moderation/entries/{id}</c> — the case S83 (SPEC R-MOD-08, R-MOD-14, R-MOD-15,
/// §8.34) —, the restricted entries of the queue (R-MOD-07) and the sentinels of MOD-09: the
/// description of a report is in the case and nowhere else — in no other answer, no e-mail and no
/// log line —, and no answer at all, the moderator's included, names a reporter.
/// </summary>
public sealed class ModerationCaseEndpointTests(ApiFixture api) : ModerationTest(api)
{
    private const string Marker = "SENTINEL-CASE-";

    /// <summary>The card of the case is the card the product page answers for the same entry (SPEC §8.15, R-MOD-08).</summary>
    [Theory(DisplayName = "INV:MOD-06 " + nameof(Case_EntryOfEveryKind_HasTheCardOfTheProductPageItsReportsItsLogAndTheAllowedActions))]
    [Trait("Invariant", "MOD-06")]
    [InlineData(OriginKind.WorkspacePublication, "entries")]
    [InlineData(OriginKind.VendorPublication, "entries")]
    [InlineData(OriginKind.DirectContribution, "experienceReports")]
    public async Task Case_EntryOfEveryKind_HasTheCardOfTheProductPageItsReportsItsLogAndTheAllowedActions(OriginKind origin, string list)
    {
        var published = Of(origin).Build();
        var first = published.Rows.OfType<PublishedEntryVersion>().Single();
        Clock.Advance(TimeSpan.FromDays(3));
        var second = Of(origin).BuildNextVersion(published, versionNumber: 2, Clock.GetUtcNow());
        second.PublishedAt.ShouldNotBe(first.PublishedAt);
        published.Entry.ShowVersion(second);
        await StoreAsync([.. published.Rows, second]);
        (await ReportAsync(TestUsers.EditorA, published.Entry.Id, Body("falseClaim", "Zur ersten Fassung.", version: 1))).ShouldBe(HttpStatusCode.Created);
        var firstReportAt = Clock.GetUtcNow();
        Clock.Advance(TimeSpan.FromMinutes(5));
        (await ReportAsync(TestUsers.EditorB, published.Entry.Id, Body("other", "Zur aktuellen Fassung."))).ShouldBe(HttpStatusCode.Created);
        Clock.Advance(TimeSpan.FromMinutes(5));
        await WalkAsync(published.Entry.Id, "beginReview");
        var reviewAt = Clock.GetUtcNow();

        using var anonymous = CreateClient();
        using var page = JsonDocument.Parse(await anonymous.GetStringAsync($"{ProductsPath}/{published.Product.Id}/entries", Cancellation));
        var card = page.RootElement.GetProperty(list).EnumerateArray().Single(e => e.GetProperty("id").GetGuid() == published.Entry.Id);
        using var moderator = CreateClient(TestUsers.Moderator);
        using var json = JsonDocument.Parse(await moderator.GetStringAsync(CasePath(published.Entry.Id), Cancellation));

        var root = json.RootElement;
        // Exactly the members of SPEC §8.34.
        root.EnumerateObject().Select(p => p.Name).ShouldBe(
            [
                "kind", "id", "state", "softwareProductId", "productName", "entry", "currentVersion", "versionSinceRestriction",
                "statements", "statement", "reports", "log", "actions",
            ]);
        root.ShouldSatisfyAllConditions(
            c => c.GetProperty("kind").GetString().ShouldBe("entry"),
            c => c.GetProperty("id").GetGuid().ShouldBe(published.Entry.Id),
            c => c.GetProperty("state").GetString().ShouldBe("underReview"),
            c => c.GetProperty("softwareProductId").GetGuid().ShouldBe(published.Product.Id),
            c => c.GetProperty("productName").GetString().ShouldBe(published.Product.Name),
            c => c.GetProperty("currentVersion").GetInt32().ShouldBe(2),
            c => c.GetProperty("versionSinceRestriction").ValueKind.ShouldBe(JsonValueKind.Null),
            c => c.GetProperty("statements").GetArrayLength().ShouldBe(0),
            c => c.GetProperty("statement").ValueKind.ShouldBe(JsonValueKind.Null),
            c => c.GetProperty("actions").EnumerateArray().Select(a => a.GetString()).ShouldBe(["keep", "restrict", "withdraw"]));
        root.GetProperty("entry").GetRawText().ShouldBe(card.GetRawText(), "the case shows the entry as the directory shows it");

        var reports = root.GetProperty("reports").EnumerateArray().ToList();
        reports.Count.ShouldBe(2);
        reports[0].EnumerateObject().Select(p => p.Name).ShouldBe(["reason", "description", "createdAt", "version", "versionPublishedAt", "open"]);
        reports[0].ShouldSatisfyAllConditions(
            r => r.GetProperty("reason").GetString().ShouldBe("falseClaim"),
            r => r.GetProperty("description").GetString().ShouldBe("Zur ersten Fassung."),
            r => r.GetProperty("createdAt").GetDateTimeOffset().ShouldBe(firstReportAt),
            r => r.GetProperty("version").GetInt32().ShouldBe(1),
            r => r.GetProperty("versionPublishedAt").GetDateTimeOffset().ShouldBe(first.PublishedAt),
            r => r.GetProperty("open").GetBoolean().ShouldBeTrue());
        reports[1].ShouldSatisfyAllConditions(
            r => r.GetProperty("reason").GetString().ShouldBe("other"),
            r => r.GetProperty("version").GetInt32().ShouldBe(2),
            r => r.GetProperty("versionPublishedAt").GetDateTimeOffset().ShouldBe(second.PublishedAt));

        var log = root.GetProperty("log").EnumerateArray().ShouldHaveSingleItem();
        log.EnumerateObject().Select(p => p.Name).ShouldBe(["action", "createdAt", "reason", "version", "versionPublishedAt"]);
        log.ShouldSatisfyAllConditions(
            a => a.GetProperty("action").GetString().ShouldBe("beginReview"),
            a => a.GetProperty("createdAt").GetDateTimeOffset().ShouldBe(reviewAt),
            a => a.GetProperty("reason").ValueKind.ShouldBe(JsonValueKind.Null),
            a => a.GetProperty("version").GetInt32().ShouldBe(2),
            a => a.GetProperty("versionPublishedAt").GetDateTimeOffset().ShouldBe(second.PublishedAt));
    }

    /// <summary>R-MOD-15, R-MOD-08: any entry has a case — one nobody reported, a hidden one, a withdrawn one; an unknown id is 404.</summary>
    [Fact(DisplayName = nameof(Case_UnreportedRestrictedAndWithdrawnEntry_IsReadWithTheActionsOfItsState_AndAnUnknownOneIs404))]
    public async Task Case_UnreportedRestrictedAndWithdrawnEntry_IsReadWithTheActionsOfItsState_AndAnUnknownOneIs404()
    {
        var published = await StoredAsync(OriginKind.DirectContribution);
        using var moderator = CreateClient(TestUsers.Moderator);

        async Task<JsonElement> CaseAsync() =>
            await moderator.GetFromJsonAsync<JsonElement>(CasePath(published.Entry.Id), Cancellation);

        var unreported = await CaseAsync();
        unreported.GetProperty("state").GetString().ShouldBe("published");
        unreported.GetProperty("reports").GetArrayLength().ShouldBe(0);
        unreported.GetProperty("log").GetArrayLength().ShouldBe(0);
        unreported.GetProperty("actions").EnumerateArray().Select(a => a.GetString()).ShouldBe(["beginReview"]);
        var card = unreported.GetProperty("entry").GetRawText();

        (await ReportAsync(TestUsers.EditorA, published.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await CaseAsync()).GetProperty("actions").EnumerateArray().Select(a => a.GetString()).ShouldBe(["beginReview"]);
        await WalkAsync(published.Entry.Id, "beginReview", "restrict");

        // Hidden from the public, still read in full by the moderator.
        using (var anonymous = CreateClient())
        {
            using var page = await anonymous.GetAsync($"{ProductsPath}/{published.Product.Id}", Cancellation);
            page.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        var restricted = await CaseAsync();
        restricted.GetProperty("state").GetString().ShouldBe("restricted");
        restricted.GetProperty("entry").GetRawText().ShouldBe(card);
        restricted.GetProperty("actions").EnumerateArray().Select(a => a.GetString()).ShouldBe(["reinstate", "withdraw"]);
        restricted.GetProperty("reports").EnumerateArray().ShouldHaveSingleItem().GetProperty("open").GetBoolean().ShouldBeFalse();
        restricted.GetProperty("log").EnumerateArray().Select(a => a.GetProperty("action").GetString()).ShouldBe(["beginReview", "restrict"]);
        restricted.GetProperty("log")[1].GetProperty("reason").GetString().ShouldBe("Die Angabe ist nicht belegt.");
        restricted.GetProperty("versionSinceRestriction").ValueKind.ShouldBe(JsonValueKind.Null);

        await WalkAsync(published.Entry.Id, "withdraw");
        var withdrawn = await CaseAsync();
        withdrawn.GetProperty("state").GetString().ShouldBe("withdrawn");
        withdrawn.GetProperty("actions").GetArrayLength().ShouldBe(0);
        // A moderator's withdrawal keeps the text of an experience report (R-MOD-14).
        withdrawn.GetProperty("entry").GetRawText().ShouldBe(card);

        using var unknown = await moderator.GetAsync(CasePath(Guid.NewGuid()), Cancellation);
        var problem = await ProblemResponse.ReadAsync(unknown, Cancellation);
        problem.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        problem.Property("type").ShouldEndWith("/" + ProblemTypes.NotFound);
    }

    /// <summary>
    /// R-MOD-07: the list „Eingeschränkte Einträge“ with the moment of the restriction from the
    /// log, the newest first; a restricted entry with a newer version is an open case again
    /// (<c>restrictedNewVersion</c>) and the case names that version; a reinstated and a withdrawn
    /// entry are not listed.
    /// </summary>
    [Fact(DisplayName = nameof(Cases_RestrictedEntries_AreListedNewestFirst_AndANewVersionMakesAnOpenCase))]
    public async Task Cases_RestrictedEntries_AreListedNewestFirst_AndANewVersionMakesAnOpenCase()
    {
        var older = Of(OriginKind.VendorPublication).Build();
        await StoreAsync(older.Rows);
        var newer = await StoredAsync(OriginKind.DirectContribution);
        var reinstated = await StoredAsync(OriginKind.WorkspacePublication);
        var withdrawn = await StoredAsync(OriginKind.WorkspacePublication);
        var reported = await StoredAsync(OriginKind.WorkspacePublication);

        await WalkAsync(older.Entry.Id, "beginReview", "restrict");
        var olderAt = Clock.GetUtcNow();
        Clock.Advance(TimeSpan.FromHours(1));
        await WalkAsync(reinstated.Entry.Id, "beginReview", "restrict", "reinstate");
        await WalkAsync(withdrawn.Entry.Id, "beginReview", "restrict", "withdraw");
        // Restricted, reinstated and restricted again: the last restriction counts.
        await WalkAsync(newer.Entry.Id, "beginReview", "restrict", "reinstate", "beginReview");
        Clock.Advance(TimeSpan.FromHours(1));
        await WalkAsync(newer.Entry.Id, "restrict");
        var newerAt = Clock.GetUtcNow();
        Clock.Advance(TimeSpan.FromHours(1));
        (await ReportAsync(TestUsers.EditorA, reported.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        Clock.Advance(TimeSpan.FromHours(1));

        using var moderator = CreateClient(TestUsers.Moderator);
        var before = await moderator.GetFromJsonAsync<JsonElement>(CasesPath, Cancellation);

        before.GetProperty("restrictedTotal").GetInt32().ShouldBe(2);
        var restricted = before.GetProperty("restricted").EnumerateArray().ToList();
        restricted.Select(r => r.GetProperty("id").GetGuid()).ShouldBe([newer.Entry.Id, older.Entry.Id]);
        restricted[0].EnumerateObject().Select(p => p.Name).ShouldBe(
            ["id", "entryKind", "productName", "publisher", "restrictedAt", "hasNewVersion"]);
        restricted[0].ShouldSatisfyAllConditions(
            r => r.GetProperty("entryKind").GetString().ShouldBe("experienceReport"),
            r => r.GetProperty("productName").GetString().ShouldBe(newer.Product.Name),
            r => r.GetProperty("publisher").GetProperty("displayName").GetString().ShouldBe(Individual.DisplayName),
            r => r.GetProperty("restrictedAt").GetDateTimeOffset().ShouldBe(newerAt),
            r => r.GetProperty("hasNewVersion").GetBoolean().ShouldBeFalse());
        restricted[1].GetProperty("restrictedAt").GetDateTimeOffset().ShouldBe(olderAt);
        before.GetProperty("openTotal").GetInt32().ShouldBe(1);
        before.GetProperty("open").EnumerateArray().Select(c => c.GetProperty("id").GetGuid()).ShouldBe([reported.Entry.Id]);

        // The author publishes a new version of the restricted test result: the state is kept (C55).
        var second = Of(OriginKind.VendorPublication).BuildNextVersion(older, versionNumber: 2, Clock.GetUtcNow());
        await using (var directory = Directory())
        {
            var entry = await directory.PublishedEntries.FindAsync([older.Entry.Id], Cancellation);
            directory.Add(second);
            await directory.SaveChangesAsync(Cancellation);
            entry!.ShowVersion(second);
            await directory.SaveChangesAsync(Cancellation);
        }

        var after = await moderator.GetFromJsonAsync<JsonElement>(CasesPath, Cancellation);

        after.GetProperty("restrictedTotal").GetInt32().ShouldBe(2);
        after.GetProperty("restricted").EnumerateArray().Single(r => r.GetProperty("id").GetGuid() == older.Entry.Id)
            .GetProperty("hasNewVersion").GetBoolean().ShouldBeTrue();
        after.GetProperty("openTotal").GetInt32().ShouldBe(2);
        var open = after.GetProperty("open").EnumerateArray().ToList();
        // The reported one by its first report, the new version by its day, which is later.
        open.Select(c => c.GetProperty("id").GetGuid()).ShouldBe([reported.Entry.Id, older.Entry.Id]);
        open[1].ShouldSatisfyAllConditions(
            c => c.GetProperty("state").GetString().ShouldBe("restrictedNewVersion"),
            c => c.GetProperty("openReports").GetInt32().ShouldBe(0),
            c => c.GetProperty("firstReportAt").ValueKind.ShouldBe(JsonValueKind.Null));

        var theCase = await moderator.GetFromJsonAsync<JsonElement>(CasePath(older.Entry.Id), Cancellation);
        theCase.GetProperty("state").GetString().ShouldBe("restricted");
        theCase.GetProperty("currentVersion").GetInt32().ShouldBe(2);
        theCase.GetProperty("versionSinceRestriction").GetInt32().ShouldBe(2);
        theCase.GetProperty("log").EnumerateArray().Last().GetProperty("version").GetInt32().ShouldBe(1);
    }

    // ---- MOD-09: the sentinels --------------------------------------------------------------------

    /// <summary>
    /// A report with a marked description and a decision with a marked reason, then every answer
    /// this server gives about the entry. The description is in the moderator's case and in
    /// nothing else: no public answer, not the author's list, not the queue, not the answer of an
    /// action, no e-mail, no log line at any level, no stored log row. The reporter's account and
    /// address are in no answer at all — the case included — and in no e-mail to anybody else.
    /// The reason reaches the author and no reporter (R-MOD-13).
    /// </summary>
    [Fact(DisplayName = "INV:MOD-09 INV:PRV-04 " + nameof(Description_AndReporter_AreInNoAnswerOutsideTheCaseNoEmailAndNoLog))]
    [Trait("Invariant", "MOD-09")]
    [Trait("Invariant", "PRV-04")]
    public async Task Description_AndReporter_AreInNoAnswerOutsideTheCaseNoEmailAndNoLog()
    {
        const string description = Marker + "DESCRIPTION";
        const string reason = Marker + "REASON";
        var published = await StoredAsync(OriginKind.VendorPublication);
        var reporter = TestUsers.EditorA;
        var author = AuthorOf(OriginKind.VendorPublication);
        var logs = new CapturingLoggerProvider();
        var host = HostWith(
            new Dictionary<string, string?>
            {
                ["Moderation:NotificationAddress"] = "moderation@example.test",
                ["Moderation:ContactAddress"] = "kontakt@example.test",
            },
            services => services.AddLogging(logging => logging.AddProvider(logs).AddFilter<CapturingLoggerProvider>(null, LogLevel.Trace)));
        try
        {
            var outside = new List<string>();
            var moderation = new List<string>();

            async Task ReadEverythingAsync(bool visible)
            {
                using (var anonymous = ClientOn(host, null))
                {
                    foreach (var path in new[]
                             {
                                 ProductsPath,
                                 $"{ProductsPath}/{published.Product.Id}",
                                 $"{ProductsPath}/{published.Product.Id}/entries",
                                 $"/api/v1/directory/entries/{published.Entry.Id}",
                             })
                    {
                        using var response = await anonymous.GetAsync(path, Cancellation);
                        if (visible)
                        {
                            response.StatusCode.ShouldBe(HttpStatusCode.OK, path);
                        }

                        outside.Add(await response.Content.ReadAsStringAsync(Cancellation));
                    }
                }

                foreach (var user in new[] { author, reporter })
                {
                    using var own = ClientOn(host, user);
                    outside.Add(await own.GetStringAsync("/api/v1/directory/my-contributions", Cancellation));
                }

                using var moderator = ClientOn(host, TestUsers.Moderator);
                moderation.Add(await moderator.GetStringAsync(CasesPath, Cancellation));
                var theCase = await moderator.GetStringAsync(CasePath(published.Entry.Id), Cancellation);
                // The one place that shows the description (R-MOD-08).
                theCase.ShouldContain(description);
                moderation.Add(theCase.Replace(description, string.Empty, StringComparison.Ordinal));
            }

            using (var reporting = ClientOn(host, reporter))
            {
                using var reported = await reporting.PostAsJsonAsync(ReportsPath(published.Entry.Id), Body("other", description), Cancellation);
                reported.StatusCode.ShouldBe(HttpStatusCode.Created);
                outside.Add(await reported.Content.ReadAsStringAsync(Cancellation));
            }

            await ReadEverythingAsync(visible: true);
            using (var moderator = ClientOn(host, TestUsers.Moderator))
            {
                foreach (var (action, why) in new[] { ("beginReview", null), ("restrict", reason), ("reinstate", reason) })
                {
                    using var decided = await moderator.PostAsJsonAsync(ActionsPath(published.Entry.Id), ActionBody(action, why), Cancellation);
                    decided.StatusCode.ShouldBe(HttpStatusCode.OK, action);
                    moderation.Add(await decided.Content.ReadAsStringAsync(Cancellation));
                    await ReadEverythingAsync(visible: action != "restrict");
                }
            }

            // No answer outside the moderation endpoints holds the description — and none the reason of somebody else's item.
            outside.ShouldAllBe(answer => !answer.Contains(Marker, StringComparison.Ordinal));
            // The moderation's own answers hold the description only where the case shows it.
            moderation.ShouldAllBe(answer => !answer.Contains(description, StringComparison.Ordinal));
            // No answer at all names a reporter: not by account, not by address, not by name.
            outside.ShouldAllBe(answer =>
                !answer.Contains(reporter.Id, StringComparison.OrdinalIgnoreCase)
                && !answer.Contains(reporter.Email, StringComparison.OrdinalIgnoreCase));
            moderation.ShouldAllBe(answer =>
                !answer.Contains(reporter.Id, StringComparison.OrdinalIgnoreCase)
                && !answer.Contains(reporter.Email, StringComparison.OrdinalIgnoreCase)
                && !answer.Contains(TestUsers.Moderator.Id, StringComparison.OrdinalIgnoreCase)
                && !answer.Contains(VendorProfile.Id.ToString(), StringComparison.OrdinalIgnoreCase));

            // The e-mails: new case, the author's two, the reporter's one.
            var sent = host.Emails.Sent.ToList();
            sent.Select(email => email.GetType()).ShouldBe(
                [
                    typeof(ModerationNewCaseEmail), typeof(ModerationEntryRestrictedEmail), typeof(ModerationReportClosedEmail),
                    typeof(ModerationEntryReinstatedEmail),
                ],
                ignoreOrder: true);
            foreach (var email in sent)
            {
                var text = JsonSerializer.Serialize(email, email.GetType());
                text.ShouldNotContain(description);
                text.ShouldNotContain(reporter.Id);
                if (email is ModerationReportClosedEmail closed)
                {
                    closed.Recipient.ShouldBe(reporter.Email);
                    // The outcome, never the reason (R-MOD-13).
                    text.ShouldNotContain(Marker);
                    text.ShouldNotContain(author.Email);
                }
                else
                {
                    text.ShouldNotContain(reporter.Email);
                }
            }

            sent.OfType<ModerationDecisionEmail>().ShouldAllBe(email => email.Recipient == author.Email && email.Reason == reason);

            // No log line at any level holds the description or the reason, and none names an
            // account beside the entry (PRV-04).
            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
            logs.Events.Where(e => e.Contains(published.Entry.Id.ToString(), StringComparison.OrdinalIgnoreCase)).ShouldAllBe(e =>
                !e.Contains(reporter.Id, StringComparison.OrdinalIgnoreCase)
                && !e.Contains(author.Id, StringComparison.OrdinalIgnoreCase)
                && !e.Contains(TestUsers.Moderator.Id, StringComparison.OrdinalIgnoreCase));
            logs.Events.ShouldContain(e => e.Contains("Moderation action", StringComparison.Ordinal));
        }
        finally
        {
            // Disposing the host flushes the batched PostgreSQL log sink.
            await host.DisposeAsync();
        }

        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);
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
