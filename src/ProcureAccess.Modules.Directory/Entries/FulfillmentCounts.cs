// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Projection;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// Signal 2 of a directory entry, „Abgleich mit Kriterien“ (ARCHITECTURE §4.4 Flow C, §7.3,
/// ADR-003; UX K1): how many criteria of the scope have each level — **exactly these eight counts,
/// always all of them, in this order** (SIG-07, Option A of §16.4.1).
/// </summary>
/// <remarks>
/// <para><b>Never add</b> a total, a number of relevant or conformant criteria, a ratio, a
/// percentage or any value derived from several counts (SIG-01, SIG-02): the product shows no
/// overall verdict, and a contract test compares the serialised names with this list.</para>
/// <para><see cref="NotCovered"/> („Damals nicht im Katalog“) is its own count and is never added
/// to <see cref="Unknown"/> or <see cref="Blockade"/> (CAT-04). Against the entry's own scope it
/// is always 0. The counts are computed per request and stored nowhere (SIG-05).</para>
/// </remarks>
internal sealed record FulfillmentCounts(
    int Fulfilled,
    int SlightRestriction,
    int Restriction,
    int Barrier,
    int Blockade,
    int NotApplicable,
    int Unknown,
    int NotCovered)
{
    /// <summary>Counts <paramref name="projected"/>, one value per criterion of the scope.</summary>
    public static FulfillmentCounts Of(IEnumerable<ProjectedFulfillment> projected)
    {
        ArgumentNullException.ThrowIfNull(projected);
        var counts = projected.GroupBy(p => p).ToDictionary(g => g.Key, g => g.Count());
        return new FulfillmentCounts(
            Count(ProjectedFulfillment.Fulfilled),
            Count(ProjectedFulfillment.SlightRestriction),
            Count(ProjectedFulfillment.Restriction),
            Count(ProjectedFulfillment.Barrier),
            Count(ProjectedFulfillment.Blockade),
            Count(ProjectedFulfillment.NotApplicable),
            Count(ProjectedFulfillment.Unknown),
            Count(ProjectedFulfillment.NotCoveredByThisRelease));

        int Count(ProjectedFulfillment level) => counts.GetValueOrDefault(level);
    }
}
