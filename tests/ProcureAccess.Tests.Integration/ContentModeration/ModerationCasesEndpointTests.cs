// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text.Json;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.ContentModeration;

/// <summary>
/// <c>GET /api/v1/moderation/cases</c> against PostgreSQL (S9-12; SPEC R-MOD-06, R-MOD-07, §8.34):
/// only the role <c>Moderator</c> reads the queue — a PlatformAdmin without it does not (TEN-06) —,
/// and the queue lists the open cases, the oldest first report first, with what S82 names and
/// nothing of a reporter.
/// </summary>
public sealed class ModerationCasesEndpointTests(ApiFixture api) : ModerationTest(api)
{
    [Theory(DisplayName = "INV:TEN-06 " + nameof(Cases_OnlyTheModerator_EveryOtherRole403_Anonymous401))]
    [Trait("Invariant", "TEN-06")]
    [InlineData("moderator", HttpStatusCode.OK)]
    [InlineData("platform-admin", HttpStatusCode.Forbidden)]
    [InlineData("catalog-editor", HttpStatusCode.Forbidden)]
    [InlineData("owner-a", HttpStatusCode.Forbidden)]
    [InlineData("member", HttpStatusCode.Forbidden)]
    [InlineData(Anonymous, HttpStatusCode.Unauthorized)]
    public async Task Cases_OnlyTheModerator_EveryOtherRole403_Anonymous401(string userName, HttpStatusCode expected)
    {
        using var client = ClientOf(userName);

        using var response = await client.GetAsync(CasesPath, Cancellation);

        response.StatusCode.ShouldBe(expected);
        if (expected == HttpStatusCode.OK)
        {
            response.Headers.CacheControl?.NoStore.ShouldBe(true, "the queue is never cached (SPEC §8.34)");
        }
    }

    [Fact(DisplayName = nameof(Cases_ReportedEntries_AreListedOldestFirstReportFirstWithWhatS82Names))]
    public async Task Cases_ReportedEntries_AreListedOldestFirstReportFirstWithWhatS82Names()
    {
        var report = await StoredAsync(OriginKind.DirectContribution);
        var vendor = await StoredAsync(OriginKind.VendorPublication);
        var project = await StoredAsync(OriginKind.WorkspacePublication);
        var unreported = await StoredAsync(OriginKind.VendorPublication);
        var withdrawn = await StoredAsync(OriginKind.WorkspacePublication);

        (await ReportAsync(TestUsers.EditorA, vendor.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        var firstReportOfVendor = Clock.GetUtcNow();
        Clock.Advance(TimeSpan.FromMinutes(5));
        (await ReportAsync(TestUsers.EditorA, report.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        var firstReportOfReport = Clock.GetUtcNow();
        Clock.Advance(TimeSpan.FromMinutes(5));
        (await ReportAsync(TestUsers.EditorB, vendor.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await ReportAsync(TestUsers.ReaderA, vendor.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        (await ReportAsync(TestUsers.EditorA, project.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        await MoveAsync((entries, transaction) => entries.BeginReviewAsync(project.Entry.Id, transaction, Cancellation));
        // Reported, then withdrawn by its author: no case any more.
        (await ReportAsync(TestUsers.EditorA, withdrawn.Entry.Id)).ShouldBe(HttpStatusCode.Created);
        using (var owner = CreateClient(TestUsers.OwnerA))
        {
            using var deleted = await owner.DeleteAsync($"/api/v1/directory/entries/{withdrawn.Entry.Id}", Cancellation);
            deleted.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        using var moderator = CreateClient(TestUsers.Moderator);
        using var json = JsonDocument.Parse(await moderator.GetStringAsync(CasesPath, Cancellation));

        var root = json.RootElement;
        root.EnumerateObject().Select(p => p.Name).ShouldBe(["openTotal", "restrictedTotal", "open", "restricted"]);
        root.GetProperty("openTotal").GetInt32().ShouldBe(3);
        root.GetProperty("restrictedTotal").GetInt32().ShouldBe(0);
        root.GetProperty("restricted").GetArrayLength().ShouldBe(0);
        var open = root.GetProperty("open").EnumerateArray().ToList();
        open.Select(c => c.GetProperty("id").GetGuid()).ShouldBe([vendor.Entry.Id, report.Entry.Id, project.Entry.Id]);
        open.ShouldNotContain(c => c.GetProperty("id").GetGuid() == unreported.Entry.Id);

        // Exactly the members of SPEC §8.34: nothing of a reporter, no account, no profile id.
        open[0].EnumerateObject().Select(p => p.Name).ShouldBe(
            ["kind", "id", "entryKind", "productName", "publisher", "state", "openReports", "firstReportAt"]);
        open[0].GetProperty("publisher").EnumerateObject().Select(p => p.Name).ShouldBe(["displayName", "kind"]);
        open[0].ShouldSatisfyAllConditions(
            c => c.GetProperty("kind").GetString().ShouldBe("entry"),
            c => c.GetProperty("entryKind").GetString().ShouldBe("testResult"),
            c => c.GetProperty("productName").GetString().ShouldBe(vendor.Product.Name),
            c => c.GetProperty("publisher").GetProperty("displayName").GetString().ShouldBe(VendorProfile.DisplayName),
            c => c.GetProperty("publisher").GetProperty("kind").GetString().ShouldBe("vendor"),
            c => c.GetProperty("state").GetString().ShouldBe("flagged"),
            c => c.GetProperty("openReports").GetInt32().ShouldBe(3),
            c => c.GetProperty("firstReportAt").GetDateTimeOffset().ShouldBe(firstReportOfVendor));
        open[1].ShouldSatisfyAllConditions(
            c => c.GetProperty("entryKind").GetString().ShouldBe("experienceReport"),
            c => c.GetProperty("publisher").GetProperty("kind").GetString().ShouldBe("individual"),
            c => c.GetProperty("openReports").GetInt32().ShouldBe(1),
            c => c.GetProperty("firstReportAt").GetDateTimeOffset().ShouldBe(firstReportOfReport));
        open[2].ShouldSatisfyAllConditions(
            c => c.GetProperty("entryKind").GetString().ShouldBe("projectEntry"),
            c => c.GetProperty("state").GetString().ShouldBe("underReview"));
    }

    [Fact(DisplayName = nameof(Cases_NoReport_AreEmptyLists))]
    public async Task Cases_NoReport_AreEmptyLists()
    {
        await StoredAsync(OriginKind.VendorPublication);
        using var moderator = CreateClient(TestUsers.Moderator);

        using var json = JsonDocument.Parse(await moderator.GetStringAsync(CasesPath, Cancellation));

        json.RootElement.GetProperty("openTotal").GetInt32().ShouldBe(0);
        json.RootElement.GetProperty("open").GetArrayLength().ShouldBe(0);
    }
}
