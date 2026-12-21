// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Identity;

/// <summary>
/// The one place that says which stored product a name may mean (ARCHITECTURE §5.5, ADR-005;
/// PUB-07; S7-23). Every path uses it — the publication from a workspace (Flow B), the vendor
/// publication (Flow E), the experience report (Flow D, which may only link) and the name hint of
/// a candidate product (SPEC R-CAN-02) — so the same input gets the same candidates everywhere.
/// </summary>
/// <remarks>
/// <para><b>It offers, it never decides.</b> <see cref="FindMatchesAsync"/> lists products with a
/// similar name; a person picks one (<see cref="ResolveAsync"/>) or states a new product
/// (<see cref="Create"/>). Nothing here links by itself, refuses a second product of the same
/// name, or merges two stored products: only a PlatformAdmin merges
/// (<see cref="SoftwareProduct.MergeInto"/>, SPEC R-ADM-02).</para>
/// <para><b>What is compared</b> (owner decision S7-23 1 (a)): the trigram similarity
/// (<c>pg_trgm</c>) of the names decides whether a product is offered
/// (<see cref="ProductIdentitySettings.NameSimilarity"/>). The vendor never excludes — a vendor is
/// written in many ways and may be missing on either side — it only orders the list: the more
/// similar vendor first. <c>pg_trgm</c> compares without case and ignores punctuation.</para>
/// <para><b>Merged products</b> (owner decision 3 (a)): a duplicate is never offered, and its id
/// resolves to the product it was merged into.</para>
/// <para>The similarity is not part of a match: it orders the list and is no statement about a
/// product.</para>
/// </remarks>
internal sealed class ProductIdentityResolver(DirectoryDbContext db, ProductIdentitySettings settings, TimeProvider time)
{
    /// <summary>
    /// The stored products whose name is similar to <paramref name="name"/>, at most
    /// <see cref="ProductIdentitySettings.MaxMatches"/>: the more similar vendor first, then the
    /// more similar name, then by name. Empty for a name without a letter or digit.
    /// </summary>
    public async Task<IReadOnlyList<ProductIdentityMatch>> FindMatchesAsync(
        string name,
        string? vendorName,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(name);
        var searchedName = name.Trim();
        if (searchedName.Length == 0)
        {
            return [];
        }

        var searchedVendor = string.IsNullOrWhiteSpace(vendorName) ? null : vendorName.Trim();
        var threshold = settings.NameSimilarity;

        // `%` (TrigramsAreSimilar) is what the index answers; the setting is applied on its rows.
        var similar = db.SoftwareProducts.AsNoTracking()
            .Where(p => p.MergedIntoId == null
                && EF.Functions.TrigramsAreSimilar(p.Name, searchedName)
                && EF.Functions.TrigramsSimilarity(p.Name, searchedName) >= threshold);

        // Without a vendor on either side there is nothing to compare: such a product comes last.
        var ordered = searchedVendor is null
            ? similar.OrderByDescending(p => EF.Functions.TrigramsSimilarity(p.Name, searchedName))
            : similar
                .OrderByDescending(p => p.VendorName == null ? 0d : EF.Functions.TrigramsSimilarity(p.VendorName, searchedVendor))
                .ThenByDescending(p => EF.Functions.TrigramsSimilarity(p.Name, searchedName));

        return await ordered
            .ThenBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Take(settings.MaxMatches)
            .Select(p => new ProductIdentityMatch(p.Id, p.Name, p.VendorName, p.WebsiteUrl))
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// The product a link to <paramref name="productId"/> means: the product itself, or the one it
    /// was merged into (followed to the end); <c>null</c> for an unknown id. The product is
    /// tracked by the context, as the factory expects it.
    /// </summary>
    public async Task<SoftwareProduct?> ResolveAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await db.SoftwareProducts.FindAsync([productId], cancellationToken);
        var seen = new HashSet<Guid>();
        while (product?.MergedIntoId is { } targetId)
        {
            // MergeInto cannot close a circle; a circle written past it must not hang a request.
            if (!seen.Add(product.Id))
            {
                throw new InvalidOperationException($"The merges of product {productId} form a circle.");
            }

            product = await db.SoftwareProducts.FindAsync([targetId], cancellationToken);
        }

        return product;
    }

    /// <summary>
    /// The id of the product each of <paramref name="productIds"/> means — its own or its merge
    /// target's —, by the id asked for; an unknown id is missing. One query and nothing tracked,
    /// for a caller that compares ids (S9-04). One step is the whole way: the merge action stores
    /// no chain (<see cref="MergedProducts"/>).
    /// </summary>
    public async Task<IReadOnlyDictionary<Guid, Guid>> TargetsOfAsync(
        IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        if (productIds.Count == 0)
        {
            return new Dictionary<Guid, Guid>();
        }

        var ids = productIds.Distinct().ToList();
        return await db.SoftwareProducts.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.MergedIntoId ?? p.Id, cancellationToken);
    }

    /// <summary>
    /// A new identity, added to the context and <b>not saved</b>: the factory stores it in the same
    /// save as the entry it is created for, so no product exists that nobody wrote about
    /// (ADR-005). After a factory result other than <c>Published</c> the caller saves nothing.
    /// Throws <see cref="ArgumentException"/> for a text the write path should have refused.
    /// </summary>
    public SoftwareProduct Create(string name, string? vendorName, string? websiteUrl)
    {
        var product = SoftwareProduct.Create(name, vendorName, websiteUrl, time.GetUtcNow());
        db.SoftwareProducts.Add(product);
        return product;
    }

    /// <summary>
    /// The identity <see cref="Create"/> would make, for a preview (R-VEN-06; S8-17b): <b>not</b>
    /// added to the context, so nothing can save it. It is no product of the directory and its id
    /// names nothing.
    /// </summary>
    public SoftwareProduct Preview(string name, string? vendorName, string? websiteUrl) =>
        SoftwareProduct.Create(name, vendorName, websiteUrl, time.GetUtcNow());
}

/// <summary>A stored product offered for a name: what a person needs to tell whether it is theirs.</summary>
internal sealed record ProductIdentityMatch(Guid ProductId, string Name, string? VendorName, string? WebsiteUrl);
