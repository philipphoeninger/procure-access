// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Identity;

/// <inheritdoc cref="IDirectoryProducts"/>
/// <remarks>
/// A merged product is followed to its target through <see cref="ProductIdentityResolver.ResolveAsync"/>,
/// the one place that knows how (S7-23), so a candidate is never linked to a product that no
/// longer stands for itself.
/// </remarks>
internal sealed class DirectoryProducts(ProductIdentityResolver resolver) : IDirectoryProducts
{
    public async Task<DirectoryProduct?> FindAsync(Guid softwareProductId, CancellationToken cancellationToken) =>
        await resolver.ResolveAsync(softwareProductId, cancellationToken) is { } product
            ? new DirectoryProduct(product.Id, product.Name, product.VendorName, product.WebsiteUrl)
            : null;

    public Task<IReadOnlyDictionary<Guid, Guid>> TargetsOfAsync(
        IReadOnlyCollection<Guid> softwareProductIds, CancellationToken cancellationToken) =>
        resolver.TargetsOfAsync(softwareProductIds, cancellationToken);
}
