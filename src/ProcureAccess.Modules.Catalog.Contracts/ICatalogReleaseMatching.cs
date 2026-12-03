// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Catalog.Contracts;

/// <summary>
/// Matches the criteria of two stored catalog releases (ARCHITECTURE §5.1 „Cross-release
/// matching“, ADR-002; CAT-03): what the directory needs to show a statement that is pinned to one
/// release against a criteria list that is pinned to another. The catalog only says which
/// criterion is compared with which; the caller reads the assessed values.
/// </summary>
public interface ICatalogReleaseMatching
{
    /// <summary>
    /// For every criterion of the release <paramref name="listReleaseVersion"/> (the criteria
    /// list's), the criterion of <paramref name="statementReleaseVersion"/> (the published
    /// statement's) it is compared with, or none. <c>null</c> when one of the releases is not
    /// stored. The same version twice matches every criterion with itself.
    /// </summary>
    /// <remarks>
    /// <para>A criterion is compared with the criterion of the same key, else with the one a chain
    /// of 1:1 replacements links it to — in either direction, because the statement can be older
    /// or newer than the list. A replacement is 1:1 when the replaced criterion has exactly one
    /// successor and that successor replaces nothing else (a rename). A split or a merge anywhere
    /// on the way ends the chain: the criterion has no match
    /// (owner decisions S7-20 4 (a), S7-23 5 (a)).</para>
    /// <para>A criterion of the statement's release that the list's release no longer has does not
    /// appear: it is left out of the comparison entirely.</para>
    /// </remarks>
    Task<CatalogReleaseMatch?> MatchAsync(
        string statementReleaseVersion,
        string listReleaseVersion,
        CancellationToken cancellationToken);
}

/// <summary>The criteria of the list's release in list order, each with its match in the statement's release.</summary>
public sealed record CatalogReleaseMatch(IReadOnlyList<CatalogCriterionMatch> Criteria);

/// <summary>
/// One criterion of the list's release and the criterion of the statement's release it is compared
/// with. <paramref name="MatchedKey"/> and <paramref name="MatchedRevisionId"/> are <c>null</c>
/// together: the statement's release does not cover this criterion („Damals nicht im Katalog“) —
/// which is not „Nicht eingeschätzt“ and not a barrier (CAT-04).
/// </summary>
public sealed record CatalogCriterionMatch(string Key, int RevisionId, string? MatchedKey, int? MatchedRevisionId);
