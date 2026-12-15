// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Integration.Export.ExportTestCatalog;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// PUB-07 across the write paths, side by side (S8-26; S7-23 open point 2; ARCHITECTURE §5.5,
/// ADR-005): no path has a matching of its own. The publisher of each path is offered the same
/// products in the same order for the same name and vendor, a product one path created is what
/// the others are offered and link, and a chosen duplicate means its target in all three. The
/// products of these tests are created by Flows B and E themselves and merged by the
/// PlatformAdmin's endpoint; the rules of the resolver are <c>ProductIdentityResolverTests</c>.
/// </summary>
public sealed class WritePathIdentityContractTests(ApiFixture api) : WritePathTest(api)
{
    private const string Name = "Beispiel Office";
    private const string VendorName = "Beispiel GmbH";

    [Fact(DisplayName = "INV:PUB-07 " + nameof(IdentityMatches_SameNameAndVendor_AreTheSameProductsInTheSameOrderForThePublisherOfEachPath))]
    [Trait("Invariant", "PUB-07")]
    [Trait("Kind", "Contract")]
    public async Task IdentityMatches_SameNameAndVendor_AreTheSameProductsInTheSameOrderForThePublisherOfEachPath()
    {
        // Flow B creates one product, Flow E two: the same name by another vendor, and a longer name by the same one.
        var ofFlowB = await PublishedAsync(await PublishCandidateAsync(
            await CandidateWithListAsync(Name, VendorName, TestStatus.NotTested, WebSelection)));
        var otherVendor = await PublishedAsync(await PublishVendorResultAsync(NewProduct(Name, "Andere Software AG"), wasTested: false));
        var longerName = await PublishedAsync(await PublishVendorResultAsync(NewProduct(Name + " Pro", VendorName), wasTested: false));
        var query = $"{IdentityMatchesPath}?name={Uri.EscapeDataString("Beispiel Ofice")}&vendor={Uri.EscapeDataString(VendorName)}";

        // Who publishes through Flow B, Flow D and Flow E — and a signed-in user who has no profile at all.
        var answers = new List<string>();
        foreach (var user in new[] { TestUsers.OwnerA, TestUsers.EditorB, TestUsers.Member, TestUsers.ReaderA })
        {
            using var client = CreateClient(user);
            using var response = await client.GetAsync(query, Cancellation);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, user.Name);
            answers.Add(await response.Content.ReadAsStringAsync(Cancellation));
        }

        answers.Distinct(StringComparer.Ordinal).ShouldHaveSingleItem("every path is offered the same candidates");
        using var owner = CreateClient(TestUsers.OwnerA);
        using var json = await JsonAsync(owner, query);
        var offered = json.RootElement.GetProperty("matches").EnumerateArray().Select(m => m.GetProperty("id").GetGuid()).ToList();
        offered.ShouldBe([ofFlowB.ProductId, otherVendor.ProductId, longerName.ProductId], ignoreOrder: true);
        offered[0].ShouldBe(ofFlowB.ProductId, "the product of the named vendor first, whichever path created it");
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(ChosenProduct_EveryPath_LinksTheOfferedProductAndADuplicateMeansItsTarget))]
    [Trait("Invariant", "PUB-07")]
    [Trait("Kind", "Contract")]
    public async Task ChosenProduct_EveryPath_LinksTheOfferedProductAndADuplicateMeansItsTarget()
    {
        // Flow E creates the product; Flow B creates what turns out to be its duplicate.
        var (target, _) = await PublishedAsync(await PublishVendorResultAsync(NewProduct(Name, VendorName), wasTested: false));
        var (duplicate, _) = await PublishedAsync(await PublishCandidateAsync(
            await CandidateWithListAsync("Beispiel Ofice", VendorName, TestStatus.NotTested, WebSelection)));
        duplicate.ShouldNotBe(target);

        // Each path links the product the matches offered it …
        var linked = new List<(Guid ProductId, Guid EntryId)>
        {
            await PublishedAsync(await PublishCandidateAsync(
                await CandidateWithListAsync("Office", VendorName, TestStatus.NotTested, WebSelection), chosenProductId: target)),
            await PublishedAsync(await PublishReportAsync(target, ["web"])),
            await PublishedAsync(await PublishVendorResultAsync(ChosenProduct(target), wasTested: false, user: TestUsers.OwnerA, profileId: Auditor.Id)),
        };
        linked.ShouldAllBe(l => l.ProductId == target);

        using (var admin = CreateClient(TestUsers.PlatformAdmin))
        {
            using var merged = await admin.PostAsJsonAsync($"/api/v1/admin/products/{duplicate}/merge", new { targetProductId = target }, Cancellation);
            merged.StatusCode.ShouldBe(HttpStatusCode.OK, await merged.Content.ReadAsStringAsync(Cancellation));
        }

        // … and a duplicate that was merged meanwhile means its target, in all three (ADR-005).
        var afterTheMerge = new List<(Guid ProductId, Guid EntryId)>
        {
            await PublishedAsync(await PublishCandidateAsync(
                await CandidateWithListAsync("Ofice", VendorName, TestStatus.NotTested, WebSelection), chosenProductId: duplicate)),
            await PublishedAsync(await PublishReportAsync(duplicate, ["web"], user: TestUsers.EditorB, profileId: OtherIndividual.Id)),
            await PublishedAsync(await PublishVendorResultAsync(ChosenProduct(duplicate), wasTested: false)),
        };
        afterTheMerge.ShouldAllBe(l => l.ProductId == target);

        await using var directory = Directory();
        var entryIds = linked.Concat(afterTheMerge).Select(l => l.EntryId).ToList();
        (await directory.PublishedEntries.AsNoTracking().Where(e => entryIds.Contains(e.Id)).Select(e => e.SoftwareProductId).Distinct().ToListAsync(Cancellation))
            .ShouldBe([target]);
        // No path created a third product on the way.
        (await directory.SoftwareProducts.AsNoTracking().Select(p => p.Id).ToListAsync(Cancellation)).ShouldBe([target, duplicate], ignoreOrder: true);
    }
}
