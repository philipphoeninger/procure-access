// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// What the Workspace may read of a product identity of the directory (ARCHITECTURE §4.3, §5.5;
/// SPEC R-CAN-01, R-CAN-02, R-ENT-11; S8-21a): its name, vendor and website, to prefill a candidate
/// added from the directory („Merken“) and to name the product a candidate is linked to, and
/// which product a stored link means after a merge (S9-04). Facts
/// only — nothing about the product's entries or their accessibility.
/// </summary>
public interface IDirectoryProducts
{
    /// <summary>
    /// The product a link to <paramref name="softwareProductId"/> means — the product itself or the
    /// one it was merged into (PUB-07) —, or <c>null</c> for an unknown id.
    /// </summary>
    Task<DirectoryProduct?> FindAsync(Guid softwareProductId, CancellationToken cancellationToken);

    /// <summary>
    /// The id of the product each of <paramref name="softwareProductIds"/> means now — its own, or
    /// the id of the product it was merged into (PUB-07) —, by the id asked for, in one query. An
    /// unknown id is missing from the answer. For comparing links stored before a merge with a
    /// product as it is now: a stored link is resolved where it is used, never rewritten (owner
    /// decision O-S9-3 (b), S9-04).
    /// </summary>
    Task<IReadOnlyDictionary<Guid, Guid>> TargetsOfAsync(
        IReadOnlyCollection<Guid> softwareProductIds, CancellationToken cancellationToken);
}

/// <summary>A product identity of the directory as the Workspace sees it.</summary>
/// <param name="Id">The product's id; for a merged product the id of its target.</param>
public sealed record DirectoryProduct(Guid Id, string Name, string? VendorName, string? WebsiteUrl);
