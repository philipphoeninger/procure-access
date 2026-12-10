// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// The merge of a duplicate product on the server against PostgreSQL (S8-22b; SPEC R-ADM-02,
/// §8.31; ARCHITECTURE §5.5, §7.2, ADR-005): <c>POST /api/v1/admin/products/{id}/merge</c> for the
/// PlatformAdmin (TEN-06), its rules — once, not into itself, a merged target means its target,
/// earlier duplicates follow —, the administration log, and that the reads outside the product
/// page fold a duplicate into its target (PUB-07): „Meine Beiträge“, the identity read and the
/// Workspace's view of a candidate's entry. The search, the product page, the entry detail and
/// the comparison are in <c>DirectorySearchTests</c>, <c>ProductPageTests</c> and
/// <c>DirectoryComparisonTests</c>.
/// </summary>
public sealed class ProductMergeTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const string ProductsPath = "/api/v1/directory/products";

    private ContributorProfile _individual = null!;

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await ImportBothAndActivateAsync(Api.Factory.Services, Clock, MiniCatalog.T1Version, Cancellation);
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: true))]);
        _individual = ContributorProfile.Create("Nutzerin 42", ContributorKind.Individual, Clock.GetUtcNow());
        await StoreAsync(_individual, UserContributorLink.Create(TestUsers.Member.Id, _individual));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- Who may (TEN-06) ------------------------------------------------------------------------

    [Theory(DisplayName = "INV:TEN-06 " + nameof(Merge_EveryRole_OnlyPlatformAdminMerges))]
    [Trait("Invariant", "TEN-06")]
    [InlineData("anonymous", HttpStatusCode.Unauthorized)]
    [InlineData("member", HttpStatusCode.Forbidden)]
    [InlineData("owner-a", HttpStatusCode.Forbidden)]
    [InlineData("moderator", HttpStatusCode.Forbidden)]
    [InlineData("catalog-editor", HttpStatusCode.Forbidden)]
    [InlineData("platform-admin", HttpStatusCode.OK)]
    public async Task Merge_EveryRole_OnlyPlatformAdminMerges(string userName, HttpStatusCode expected)
    {
        var (duplicate, target) = await TwoProductsAsync();
        using var client = CreateClient(TestUsers.ByName.GetValueOrDefault(userName));

        using var response = await client.PostAsJsonAsync(MergePath(duplicate.Id), new { targetProductId = target.Id }, Cancellation);

        response.StatusCode.ShouldBe(expected, await response.Content.ReadAsStringAsync(Cancellation));
        response.Headers.CacheControl?.NoStore.ShouldBe(true);
        await using var directory = Directory();
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == duplicate.Id, Cancellation)).MergedIntoId
            .ShouldBe(expected == HttpStatusCode.OK ? target.Id : null);
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(expected == HttpStatusCode.OK ? 1 : 0);
    }

    // ---- The merge -------------------------------------------------------------------------------

    [Fact(DisplayName = "INV:PUB-07 INV:PUB-13 " + nameof(Merge_Duplicate_MarksItLogsItAndRewritesNoEntry))]
    [Trait("Invariant", "PUB-07")]
    [Trait("Invariant", "PUB-13")]
    public async Task Merge_Duplicate_MarksItLogsItAndRewritesNoEntry()
    {
        var (duplicate, target) = await TwoProductsAsync();
        var report = AnExperienceReport().PublishedBy(_individual.Id).About(duplicate).Build();
        await StoreAsync(report.RowsWithoutProduct);
        Clock.Advance(TimeSpan.FromHours(2));
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.PostAsJsonAsync(MergePath(duplicate.Id), new { targetProductId = target.Id }, Cancellation);

        var json = await OkAsync(response);
        json.EnumerateObject().Select(p => p.Name).ShouldBe(["softwareProductId", "targetProductId"]);
        json.GetProperty("softwareProductId").GetGuid().ShouldBe(duplicate.Id);
        json.GetProperty("targetProductId").GetGuid().ShouldBe(target.Id);

        await using var directory = Directory();
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == duplicate.Id, Cancellation)).ShouldSatisfyAllConditions(
            p => p.MergedIntoId.ShouldBe(target.Id),
            p => p.Name.ShouldBe(duplicate.Name));
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == target.Id, Cancellation)).MergedIntoId.ShouldBeNull();
        // The entry and its version stay what they were (PUB-13): only reads fold.
        (await directory.PublishedEntries.AsNoTracking().SingleAsync(Cancellation)).SoftwareProductId.ShouldBe(duplicate.Id);
        (await directory.PublishedEntryVersions.AsNoTracking().SingleAsync(Cancellation)).Id.ShouldBe(report.Version.Id);
        (await directory.AdministrationLog.AsNoTracking().SingleAsync(Cancellation)).ShouldSatisfyAllConditions(
            l => l.Action.ShouldBe(AdministrationAction.ProductMerged),
            l => l.PerformedByUserId.ShouldBe(TestUsers.PlatformAdmin.Id),
            l => l.PerformedAt.ShouldBe(Clock.GetUtcNow()),
            l => l.SoftwareProductId.ShouldBe(duplicate.Id),
            l => l.TargetSoftwareProductId.ShouldBe(target.Id),
            l => l.ProductIdentityRequestId.ShouldBeNull(),
            l => l.Reason.ShouldBeNull());

        // The directory shows the report under the target, at either address.
        using var anonymous = CreateClient();
        foreach (var id in new[] { target.Id, duplicate.Id })
        {
            var header = await OkAsync(await anonymous.GetAsync($"{ProductsPath}/{id}", Cancellation));
            header.GetProperty("id").GetGuid().ShouldBe(target.Id);
            header.GetProperty("reportCount").GetInt32().ShouldBe(1);
        }
    }

    /// <summary>Owner decision S8-22 5 (a): no chain is stored — the earlier duplicates of a merged product follow it.</summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Merge_ProductWithItsOwnDuplicates_RepointsThemSoNoChainIsStored))]
    [Trait("Invariant", "PUB-07")]
    public async Task Merge_ProductWithItsOwnDuplicates_RepointsThemSoNoChainIsStored()
    {
        var first = ASoftwareProduct().Named("Beispiel Ofice").Build();
        var second = ASoftwareProduct().Named("Beispiel Office").Build();
        var third = ASoftwareProduct().Named("Beispiel Office Suite").Build();
        await StoreAsync(first, second, third);
        await StoreAsync(AnExperienceReport().PublishedBy(_individual.Id).About(first).Build().RowsWithoutProduct);
        using var client = CreateClient(TestUsers.PlatformAdmin);

        (await client.PostAsJsonAsync(MergePath(first.Id), new { targetProductId = second.Id }, Cancellation)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await client.PostAsJsonAsync(MergePath(second.Id), new { targetProductId = third.Id }, Cancellation)).StatusCode.ShouldBe(HttpStatusCode.OK);

        await using var directory = Directory();
        var merged = await directory.SoftwareProducts.AsNoTracking().Where(p => p.MergedIntoId != null).ToListAsync(Cancellation);
        merged.Select(p => p.Id).ShouldBe([first.Id, second.Id], ignoreOrder: true);
        merged.ShouldAllBe(p => p.MergedIntoId == third.Id);
        // One log row per merge the administrator made; the re-pointing is part of the second.
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(2);

        using var anonymous = CreateClient();
        var search = await OkAsync(await anonymous.GetAsync(ProductsPath, Cancellation));
        var item = search.GetProperty("items").EnumerateArray().ShouldHaveSingleItem();
        item.GetProperty("id").GetGuid().ShouldBe(third.Id);
        item.GetProperty("reportCount").GetInt32().ShouldBe(1);
        (await OkAsync(await anonymous.GetAsync($"{ProductsPath}/{first.Id}", Cancellation))).GetProperty("id").GetGuid().ShouldBe(third.Id);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Merge_IntoATargetThatIsMerged_EndsAtItsTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Merge_IntoATargetThatIsMerged_EndsAtItsTarget()
    {
        var last = ASoftwareProduct().Named("Beispiel Office Suite").Build();
        var merged = ASoftwareProduct().Named("Beispiel Office").Build();
        merged.MergeInto(last);
        var duplicate = ASoftwareProduct().Named("Beispiel Ofice").Build();
        await StoreAsync(last, merged, duplicate);
        using var client = CreateClient(TestUsers.PlatformAdmin);

        using var response = await client.PostAsJsonAsync(MergePath(duplicate.Id), new { targetProductId = merged.Id }, Cancellation);

        (await OkAsync(response)).GetProperty("targetProductId").GetGuid().ShouldBe(last.Id);
        await using var directory = Directory();
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == duplicate.Id, Cancellation)).MergedIntoId.ShouldBe(last.Id);
        (await directory.AdministrationLog.AsNoTracking().SingleAsync(Cancellation)).TargetSoftwareProductId.ShouldBe(last.Id);
    }

    [Fact]
    public async Task Merge_IntoItselfOrItsOwnDuplicateOrAnUnknownTarget_Returns400AtTargetAndMergesNothing()
    {
        var product = ASoftwareProduct().Named("Beispiel Office").Build();
        var itsDuplicate = ASoftwareProduct().Named("Beispiel Ofice").Build();
        itsDuplicate.MergeInto(product);
        await StoreAsync(product, itsDuplicate);
        using var client = CreateClient(TestUsers.PlatformAdmin);

        foreach (var body in new object[]
        {
            new { targetProductId = product.Id },
            new { targetProductId = itsDuplicate.Id },
            new { targetProductId = Guid.NewGuid() },
            new { },
            new { targetProductId = (Guid?)null },
        })
        {
            using var response = await client.PostAsJsonAsync(MergePath(product.Id), body, Cancellation);

            var problem = await ProblemAsync(response, HttpStatusCode.BadRequest, ProblemTypes.Validation);
            problem.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(["targetProductId"]);
        }

        using var unknownMember = await client.PostAsJsonAsync(
            MergePath(product.Id), new { targetProductId = Guid.NewGuid(), reason = "x" }, Cancellation);
        unknownMember.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        await using var directory = Directory();
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == product.Id, Cancellation)).MergedIntoId.ShouldBeNull();
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(0);
    }

    [Fact]
    public async Task Merge_UnknownProduct_Returns404_AndAProductMergedAlready409()
    {
        var (duplicate, target) = await TwoProductsAsync();
        var other = ASoftwareProduct().Named("Ganz anderes Werkzeug").Build();
        await StoreAsync(other);
        using var client = CreateClient(TestUsers.PlatformAdmin);
        (await client.PostAsJsonAsync(MergePath(duplicate.Id), new { targetProductId = target.Id }, Cancellation)).StatusCode.ShouldBe(HttpStatusCode.OK);

        using var unknown = await client.PostAsJsonAsync(MergePath(Guid.NewGuid()), new { targetProductId = target.Id }, Cancellation);
        using var again = await client.PostAsJsonAsync(MergePath(duplicate.Id), new { targetProductId = other.Id }, Cancellation);

        await ProblemAsync(unknown, HttpStatusCode.NotFound, ProblemTypes.NotFound);
        // A merge cannot be undone or redirected (admin.merge.note).
        await ProblemAsync(again, HttpStatusCode.Conflict, ProblemTypes.Conflict);
        await using var directory = Directory();
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == duplicate.Id, Cancellation)).MergedIntoId.ShouldBe(target.Id);
        (await directory.AdministrationLog.CountAsync(Cancellation)).ShouldBe(1);
    }

    /// <summary>
    /// A into B while B goes into C: at the serializable level PostgreSQL refuses the second
    /// commit, so no chain A → B → C is stored; the merge action runs it again on the new state.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Merge_TwoMergesThatWouldFormAChain_TheSecondTransactionIsRefused))]
    [Trait("Invariant", "PUB-07")]
    public async Task Merge_TwoMergesThatWouldFormAChain_TheSecondTransactionIsRefused()
    {
        var a = ASoftwareProduct().Named("A").Build();
        var b = ASoftwareProduct().Named("B").Build();
        var c = ASoftwareProduct().Named("C").Build();
        await StoreAsync(a, b, c);
        await using var first = Directory();
        await using var second = Directory();
        await using var firstTransaction = await first.Database.BeginTransactionAsync(IsolationLevel.Serializable, Cancellation);
        await using var secondTransaction = await second.Database.BeginTransactionAsync(IsolationLevel.Serializable, Cancellation);

        // Each reads what the merge action reads: the product, its target and the duplicates of the product.
        var firstA = await first.SoftwareProducts.SingleAsync(p => p.Id == a.Id, Cancellation);
        var firstB = await first.SoftwareProducts.SingleAsync(p => p.Id == b.Id, Cancellation);
        (await first.SoftwareProducts.Where(p => p.MergedIntoId == a.Id).ToListAsync(Cancellation)).ShouldBeEmpty();
        var secondB = await second.SoftwareProducts.SingleAsync(p => p.Id == b.Id, Cancellation);
        var secondC = await second.SoftwareProducts.SingleAsync(p => p.Id == c.Id, Cancellation);
        (await second.SoftwareProducts.Where(p => p.MergedIntoId == b.Id).ToListAsync(Cancellation)).ShouldBeEmpty();

        firstA.MergeInto(firstB);
        await first.SaveChangesAsync(Cancellation);
        await firstTransaction.CommitAsync(Cancellation);
        secondB.MergeInto(secondC);

        var refused = await Should.ThrowAsync<Exception>(async () =>
        {
            await second.SaveChangesAsync(Cancellation);
            await secondTransaction.CommitAsync(Cancellation);
        });
        refused.GetBaseException().ShouldBeOfType<Npgsql.PostgresException>().SqlState.ShouldBe(Npgsql.PostgresErrorCodes.SerializationFailure);
        await using var directory = Directory();
        (await directory.SoftwareProducts.AsNoTracking().SingleAsync(p => p.Id == b.Id, Cancellation)).MergedIntoId.ShouldBeNull();
    }

    // ---- The reads outside the product page fold too (PUB-07) --------------------------------------

    [Fact(DisplayName = "INV:PUB-07 " + nameof(MergedDuplicate_MyContributionsIdentityAndCandidateView_NameTheTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task MergedDuplicate_MyContributionsIdentityAndCandidateView_NameTheTarget()
    {
        var target = ASoftwareProduct().Named("Beispiel Office").Build();
        var duplicate = ASoftwareProduct().Named("Beispiel Ofice").Build();
        duplicate.MergeInto(target);
        await StoreAsync(target, duplicate);
        var candidateId = Guid.NewGuid();
        var report = AnExperienceReport().PublishedBy(_individual.Id).About(duplicate).Build();
        var fromProject = APublishedEntry().PublishedBy(_individual.Id).FromCandidate(candidateId).About(duplicate).Build();
        await StoreAsync([.. report.RowsWithoutProduct, .. fromProject.RowsWithoutProduct]);
        using var client = CreateClient(TestUsers.Member);

        // „Meine Beiträge“: the product the directory shows the contribution under.
        var mine = await OkAsync(await client.GetAsync("/api/v1/directory/my-contributions", Cancellation));
        var items = mine.GetProperty("items").EnumerateArray().ToList();
        items.Count.ShouldBe(2);
        items.ShouldAllBe(i => i.GetProperty("softwareProductId").GetGuid() == target.Id
            && i.GetProperty("productName").GetString() == "Beispiel Office");

        // The identity read: the target has a page through its duplicate's entries.
        var identity = await OkAsync(await client.GetAsync($"{ProductsPath}/{duplicate.Id}/identity", Cancellation));
        identity.GetProperty("id").GetGuid().ShouldBe(target.Id);
        identity.GetProperty("hasPage").GetBoolean().ShouldBeTrue();

        // What the Workspace learns about the entry of its candidate: where the directory shows it.
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var entries = await scope.ServiceProvider.GetRequiredService<ICandidateEntries>().FindAsync([candidateId], Cancellation);
        entries[candidateId].SoftwareProductId.ShouldBe(target.Id);
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    private static string MergePath(Guid productId) => $"/api/v1/admin/products/{productId}/merge";

    private async Task<(SoftwareProduct Duplicate, SoftwareProduct Target)> TwoProductsAsync()
    {
        var target = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH").Build();
        var duplicate = ASoftwareProduct().Named("Beispiel Ofice").ByVendor("Beispiel GmbH").Build();
        await StoreAsync(target, duplicate);
        return (duplicate, target);
    }

    private static async Task<JsonElement> OkAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);
        using var body = JsonDocument.Parse(text);
        return body.RootElement.Clone();
    }

    private static async Task<JsonElement> ProblemAsync(HttpResponseMessage response, HttpStatusCode status, string type)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(status, text);
        using var body = JsonDocument.Parse(text);
        body.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/problems/" + type);
        return body.RootElement.Clone();
    }

    private DirectoryDbContext Directory() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(Api.ConnectionString).Options);
}
