// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Identity;

/// <summary>
/// How a read folds a merged duplicate into its target (SPEC R-ADM-02; PUB-07; S7-25 open point 4;
/// S8-22b): the entries of a duplicate count for the product it was merged into, and nothing of
/// an entry or a version is rewritten for it — an entry keeps the product it was published for.
/// The one place that says which entries a product has; every directory read asks here.
/// </summary>
/// <remarks>
/// <b>One step is enough.</b> The merge action re-points the earlier duplicates of a product it
/// merges (<see cref="SoftwareProduct.FollowMergeOf"/>, owner decision S8-22 5 (a)), so a stored
/// duplicate names its last target and no read needs a recursive query. An id a caller holds is
/// still resolved through <see cref="ProductIdentityResolver.ResolveAsync"/>, which follows a
/// chain should one ever be stored past the merge action.
/// </remarks>
internal static class MergedProducts
{
    /// <summary>
    /// The ids of the products whose entries are the entries of the product
    /// <paramref name="productId"/> — itself and its duplicates —, as a query to filter entries
    /// with (<c>ids.Contains(entry.SoftwareProductId)</c>). For a product that is not merged.
    /// </summary>
    public static IQueryable<Guid> CountingAs(DirectoryDbContext db, Guid productId) =>
        db.SoftwareProducts.Where(p => p.Id == productId || p.MergedIntoId == productId).Select(p => p.Id);

    /// <summary>
    /// The entries of <paramref name="entries"/> with the id of the product each one counts for:
    /// the product it names, or the one that product was merged into.
    /// </summary>
    public static IQueryable<FoldedEntry> Fold(DirectoryDbContext db, IQueryable<PublishedEntry> entries) =>
        entries.Join(
            db.SoftwareProducts,
            entry => entry.SoftwareProductId,
            product => product.Id,
            (entry, product) => new FoldedEntry { Entry = entry, ProductId = product.MergedIntoId ?? product.Id });
}

/// <summary>An entry and the product it counts for. A class with an initializer, so EF Core can translate access to its members.</summary>
internal sealed class FoldedEntry
{
    public required PublishedEntry Entry { get; init; }

    /// <summary>The entry's product, or its target when that product is a merged duplicate.</summary>
    public required Guid ProductId { get; init; }
}
