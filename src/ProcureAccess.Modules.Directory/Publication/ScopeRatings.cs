// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Publication;

/// <summary>
/// The catalog's <see cref="Rating"/> flags as the <see cref="Fulfillment"/> values a
/// <see cref="PublicationScopeCriterion"/> lists (CAT-15). <c>Directory.Contracts</c> references no
/// project, so every write path that resolves a scope from the catalog converts here (S7-22, S7-24).
/// </summary>
internal static class ScopeRatings
{
    private static readonly (Rating Flag, Fulfillment Value)[] Levels =
    [
        (Rating.Fulfilled, Fulfillment.Fulfilled),
        (Rating.SlightRestriction, Fulfillment.SlightRestriction),
        (Rating.Restriction, Fulfillment.Restriction),
        (Rating.Barrier, Fulfillment.Barrier),
        (Rating.Blockade, Fulfillment.Blockade),
        (Rating.NotApplicable, Fulfillment.NotApplicable),
    ];

    /// <summary>The values <paramref name="ratings"/> allows, in the order of the scale; never <see cref="Fulfillment.Unknown"/>.</summary>
    public static IReadOnlyList<Fulfillment> Of(Rating ratings) =>
        [.. Levels.Where(level => ratings.HasFlag(level.Flag)).Select(level => level.Value)];

    /// <summary>A scope criterion of <paramref name="criterion"/>, a requirement of the pinned release.</summary>
    public static PublicationScopeCriterion ScopeCriterionOf(ResolvedCatalogCriterion criterion)
    {
        ArgumentNullException.ThrowIfNull(criterion);
        return new PublicationScopeCriterion(criterion.RevisionId, Of(criterion.AllowedRatings));
    }
}
