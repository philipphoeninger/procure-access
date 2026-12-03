// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// <see cref="ProductIdentityResolver"/> against PostgreSQL with <c>pg_trgm</c> (ARCHITECTURE §5.5,
/// ADR-005; PUB-07; S7-23) on the canonical product identities: the same product in another
/// spelling, the same name from another vendor, a missing vendor on either side, merged
/// duplicates — and that the resolver only offers: it never links, refuses or merges by itself.
/// </summary>
public sealed class ProductIdentityResolverTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private readonly ProductIdentities _products = new();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    /// <summary>Every test starts without products: the matches of one must not depend on another's.</summary>
    public async ValueTask InitializeAsync() => await Api.ResetDatabaseAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public static TheoryData<string> OtherSpellings => [.. ProductIdentities.OtherSpellings];

    [Theory(DisplayName = "INV:PUB-07 " + nameof(FindMatches_SameProductInAnotherSpelling_IsOfferedFirst))]
    [Trait("Invariant", "PUB-07")]
    [MemberData(nameof(OtherSpellings))]
    public async Task FindMatches_SameProductInAnotherSpelling_IsOfferedFirst(string spelling)
    {
        await StoreAsync(_products.Rows);

        var matches = await FindMatchesAsync(spelling, ProductIdentities.Vendor);

        matches[0].ShouldBe(new ProductIdentityMatch(
            _products.Office.Id, ProductIdentities.OfficeName, ProductIdentities.Vendor, _products.Office.WebsiteUrl));
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(FindMatches_SameNameOfDifferentVendors_OffersBothAsTwoProductsTheStatedVendorFirst))]
    [Trait("Invariant", "PUB-07")]
    public async Task FindMatches_SameNameOfDifferentVendors_OffersBothAsTwoProductsTheStatedVendorFirst()
    {
        await StoreAsync(_products.Rows);

        var forVendor = await FindMatchesAsync(ProductIdentities.OfficeName, ProductIdentities.Vendor);
        var forOtherVendor = await FindMatchesAsync(ProductIdentities.OfficeName, "andere software");

        // The vendor orders the list and excludes nothing: a person decides which product is meant.
        forVendor.Select(m => m.ProductId).ShouldBe(
            [_products.Office.Id, _products.OfficeOfOtherVendor.Id, _products.OfficeWithoutVendor.Id]);
        forOtherVendor.Select(m => m.ProductId).ShouldBe(
            [_products.OfficeOfOtherVendor.Id, _products.Office.Id, _products.OfficeWithoutVendor.Id]);
        // Nothing was linked or merged by the search.
        (await ProductsAsync()).ShouldAllBe(p => p.MergedIntoId == null);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(FindMatches_WithoutAVendor_OffersEveryProductOfThatNameTheNearestNameFirst))]
    [Trait("Invariant", "PUB-07")]
    public async Task FindMatches_WithoutAVendor_OffersEveryProductOfThatNameTheNearestNameFirst()
    {
        await StoreAsync(_products.Rows);

        foreach (var noVendor in new[] { null, "", "   " })
        {
            var matches = await FindMatchesAsync(ProductIdentities.OfficeName, noVendor);

            matches.Count.ShouldBe(3);
            matches.Take(2).Select(m => m.ProductId).ShouldBe(
                [_products.Office.Id, _products.OfficeOfOtherVendor.Id], ignoreOrder: true);
            matches[2].ProductId.ShouldBe(_products.OfficeWithoutVendor.Id);
        }
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(FindMatches_ProductStoredWithoutAVendor_IsOfferedForASearchWithVendor))]
    [Trait("Invariant", "PUB-07")]
    public async Task FindMatches_ProductStoredWithoutAVendor_IsOfferedForASearchWithVendor()
    {
        await StoreAsync(_products.Rows);

        var matches = await FindMatchesAsync("Beispiel Office Pro", ProductIdentities.Vendor);

        // The same vendor comes first. A missing vendor and an unrelated vendor both say nothing
        // for the product, so the nearer name decides between them: here the product without a vendor.
        matches.Select(m => m.ProductId).ShouldBe(
            [_products.Office.Id, _products.OfficeWithoutVendor.Id, _products.OfficeOfOtherVendor.Id]);
        matches[1].VendorName.ShouldBeNull();
    }

    [Theory(DisplayName = "INV:PUB-07 " + nameof(FindMatches_NameThatIsNotSimilar_IsNotOfferedEvenForTheSameVendor))]
    [Trait("Invariant", "PUB-07")]
    [InlineData("Tabellenwerk")]
    [InlineData("Zeiterfassung")] // a product of the same vendor is not offered for another name — see below
    [InlineData("?!")]
    [InlineData("   ")]
    public async Task FindMatches_NameThatIsNotSimilar_IsNotOfferedEvenForTheSameVendor(string name)
    {
        await StoreAsync(_products.Rows);

        var matches = await FindMatchesAsync(name, ProductIdentities.Vendor);

        // „Zeiterfassung“ finds the product of that name and none of the vendor's other products.
        matches.Select(m => m.ProductId).ShouldBe(name == "Zeiterfassung" ? [_products.Unrelated.Id] : []);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(FindMatches_SameInputTwice_ReturnsTheSameCandidatesInTheSameOrder))]
    [Trait("Invariant", "PUB-07")]
    public async Task FindMatches_SameInputTwice_ReturnsTheSameCandidatesInTheSameOrder()
    {
        // Flows B and E both ask this one resolver; ties are ordered by name and id, not by chance.
        await StoreAsync(_products.Rows);

        var first = await FindMatchesAsync(ProductIdentities.OfficeName, null);
        var second = await FindMatchesAsync(ProductIdentities.OfficeName, null);

        second.ShouldBe(first);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(FindMatches_MoreSimilarProductsThanTheLimit_ReturnsTheConfiguredNumber))]
    [Trait("Invariant", "PUB-07")]
    public async Task FindMatches_MoreSimilarProductsThanTheLimit_ReturnsTheConfiguredNumber()
    {
        await StoreAsync(_products.Rows);
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>();
        var configured = scope.ServiceProvider.GetRequiredService<ProductIdentitySettings>();

        var limited = await new ProductIdentityResolver(db, configured with { MaxMatches = 2 }, Clock)
            .FindMatchesAsync(ProductIdentities.OfficeName, ProductIdentities.Vendor, Cancellation);
        var strict = await new ProductIdentityResolver(db, configured with { NameSimilarity = 1 }, Clock)
            .FindMatchesAsync(ProductIdentities.OfficeName, ProductIdentities.Vendor, Cancellation);

        limited.Select(m => m.ProductId).ShouldBe([_products.Office.Id, _products.OfficeOfOtherVendor.Id]);
        // The threshold is the setting, not pg_trgm's own 0.3: only the exact names are left.
        strict.Select(m => m.ProductId).ShouldBe([_products.Office.Id, _products.OfficeOfOtherVendor.Id]);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(MergedProduct_IsNeverOfferedAndResolvesToItsTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task MergedProduct_IsNeverOfferedAndResolvesToItsTarget()
    {
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice").ByVendor(ProductIdentities.Vendor);
        duplicate.MergeInto(_products.Office);
        await StoreAsync([.. _products.Rows, duplicate]);

        var matches = await FindMatchesAsync("Beispiel Ofice", ProductIdentities.Vendor);
        var resolved = await ResolveAsync(duplicate.Id);

        matches.ShouldNotContain(m => m.ProductId == duplicate.Id);
        matches[0].ProductId.ShouldBe(_products.Office.Id);
        resolved.ShouldBe(_products.Office.Id);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Resolve_TargetMergedAgainLater_FollowsToTheLastTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Resolve_TargetMergedAgainLater_FollowsToTheLastTarget()
    {
        // First → second, then second → Office: a target that became a duplicate itself.
        SoftwareProduct first = ASoftwareProduct().Named("Beispiel Ofice");
        SoftwareProduct second = ASoftwareProduct().Named("Beispiel Offize");
        first.MergeInto(second);
        second.MergeInto(_products.Office);
        await StoreAsync(_products.Office, second, first);

        (await ResolveAsync(first.Id)).ShouldBe(_products.Office.Id);
        (await ResolveAsync(second.Id)).ShouldBe(_products.Office.Id);
        (await ResolveAsync(_products.Office.Id)).ShouldBe(_products.Office.Id);
        (await ResolveAsync(Guid.NewGuid())).ShouldBeNull();
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Create_NameOfAStoredProduct_AddsASecondProductAndMergesNothing))]
    [Trait("Invariant", "PUB-07")]
    public async Task Create_NameOfAStoredProduct_AddsASecondProductAndMergesNothing()
    {
        await StoreAsync(_products.Rows);
        Guid createdId;
        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var created = scope.ServiceProvider.GetRequiredService<ProductIdentityResolver>()
                .Create($"  {ProductIdentities.OfficeName} ", ProductIdentities.Vendor, null);
            createdId = created.Id;
            created.CreatedAt.ShouldBe(Clock.GetUtcNow());

            // Not stored by the resolver: the product is saved with the entry it is created for.
            (await ProductsAsync()).Count.ShouldBe(4);
            var result = await scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>()
                .PublishAsync(PublicationRequests.WorkspacePublication(created.Id), Cancellation);
            result.Outcome.ShouldBe(PublicationOutcome.Published);
        }

        var products = await ProductsAsync();
        products.Count.ShouldBe(5);
        products.Single(p => p.Id == createdId).Name.ShouldBe(ProductIdentities.OfficeName);
        products.ShouldAllBe(p => p.MergedIntoId == null);
        (await FindMatchesAsync(ProductIdentities.OfficeName, ProductIdentities.Vendor))
            .Take(2).Select(m => m.ProductId).ShouldBe([_products.Office.Id, createdId], ignoreOrder: true);
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Create_ForARequestTheFactoryRefuses_LeavesNoProductBehind))]
    [Trait("Invariant", "PUB-07")]
    public async Task Create_ForARequestTheFactoryRefuses_LeavesNoProductBehind()
    {
        await using (var scope = Api.Factory.Services.CreateAsyncScope())
        {
            var created = scope.ServiceProvider.GetRequiredService<ProductIdentityResolver>().Create("Neues Produkt", null, null);
            var refused = PublicationRequests.WorkspacePublication(created.Id) with { WasTested = null };

            var result = await scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>().PublishAsync(refused, Cancellation);

            result.Outcome.ShouldBe(PublicationOutcome.Rejected);
        }

        // ADR-005: no product exists that nobody has written about.
        (await ProductsAsync()).ShouldBeEmpty();
    }

    private async Task<IReadOnlyList<ProductIdentityMatch>> FindMatchesAsync(string name, string? vendorName)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ProductIdentityResolver>()
            .FindMatchesAsync(name, vendorName, Cancellation);
    }

    private async Task<Guid?> ResolveAsync(Guid productId)
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        var product = await scope.ServiceProvider.GetRequiredService<ProductIdentityResolver>().ResolveAsync(productId, Cancellation);
        return product?.Id;
    }

    private async Task<List<SoftwareProduct>> ProductsAsync()
    {
        await using var scope = Api.Factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<DirectoryDbContext>()
            .SoftwareProducts.AsNoTracking().ToListAsync(Cancellation);
    }
}
