// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Projection;

/// <summary>
/// Projects the assessments of one published version onto the criteria of a criteria list that
/// may be pinned to another catalog release (ARCHITECTURE §5.1 „Assessment scope of a published
/// entry“ and „Cross-release matching“; CAT-03, CAT-04; S7-23). The read projections of the
/// directory (S7-27) count and serialise what it returns.
/// </summary>
/// <remarks>
/// For each criterion of the list, with the match the catalog names
/// (<see cref="ICatalogReleaseMatching"/>):
/// <list type="bullet">
/// <item>no match in the statement's release → <see cref="ProjectedFulfillment.NotCoveredByThisRelease"/>;</item>
/// <item>a match the version assessed → that level. After a 1:1 rename this is the value stored
/// under the old criterion; after a split or a merge the catalog names no match, so no value is
/// ever copied to a part;</item>
/// <item>a match the version has no row for (outside its scope, or a report that did not assess
/// it) → <see cref="ProjectedFulfillment.Unknown"/>.</item>
/// </list>
/// A criterion the list does not have gets no result, whatever the version stored for it.
/// </remarks>
internal static class CrossReleaseProjection
{
    /// <param name="listRevisionIds">The criteria of the list, as revisions of its release.</param>
    /// <param name="match">The catalog's match of the statement's release with the list's release.</param>
    /// <param name="assessments">The version's stored levels by <c>CriterionRevisionId</c>.</param>
    /// <returns>One result per criterion of the list, by its revision id.</returns>
    public static IReadOnlyDictionary<int, ProjectedFulfillment> Project(
        IEnumerable<int> listRevisionIds,
        CatalogReleaseMatch match,
        IReadOnlyDictionary<int, Fulfillment> assessments)
    {
        ArgumentNullException.ThrowIfNull(listRevisionIds);
        ArgumentNullException.ThrowIfNull(match);
        ArgumentNullException.ThrowIfNull(assessments);

        var matches = match.Criteria.ToDictionary(c => c.RevisionId);
        var projected = new Dictionary<int, ProjectedFulfillment>();
        foreach (var revisionId in listRevisionIds)
        {
            if (!matches.TryGetValue(revisionId, out var criterion))
            {
                throw new ArgumentException(
                    $"Criterion revision {revisionId} is not part of the matched release.", nameof(listRevisionIds));
            }

            projected[revisionId] = criterion.MatchedRevisionId is not { } matched
                ? ProjectedFulfillment.NotCoveredByThisRelease
                : assessments.TryGetValue(matched, out var level) ? Of(level) : ProjectedFulfillment.Unknown;
        }

        return projected;
    }

    /// <summary>A stored level as a projected one; no stored level becomes „not covered“.</summary>
    internal static ProjectedFulfillment Of(Fulfillment level) => level switch
    {
        Fulfillment.Unknown => ProjectedFulfillment.Unknown,
        Fulfillment.Fulfilled => ProjectedFulfillment.Fulfilled,
        Fulfillment.SlightRestriction => ProjectedFulfillment.SlightRestriction,
        Fulfillment.Restriction => ProjectedFulfillment.Restriction,
        Fulfillment.Barrier => ProjectedFulfillment.Barrier,
        Fulfillment.Blockade => ProjectedFulfillment.Blockade,
        Fulfillment.NotApplicable => ProjectedFulfillment.NotApplicable,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown fulfilment level."),
    };
}
