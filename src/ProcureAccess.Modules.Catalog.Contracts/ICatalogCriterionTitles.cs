// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Catalog.Contracts;

/// <summary>
/// The criteria of a stored catalog release by revision, for a module that stored assessments by
/// <c>CriterionRevisionId</c> and shows them by title in catalog order — the published statements
/// of the directory (ARCHITECTURE §5.5, §7.3; SPEC R-ENT-06, R-ENT-09; S7-27). No selection is
/// resolved and no priority: only what names a criterion.
/// </summary>
public interface ICatalogCriterionTitles
{
    /// <summary>
    /// Every criterion of the release <paramref name="releaseVersion"/>, active or not, in list
    /// order; <c>null</c> when the release is not stored.
    /// </summary>
    Task<IReadOnlyList<CatalogCriterionTitle>?> GetAsync(string releaseVersion, CancellationToken cancellationToken);
}

/// <summary>What names one criterion of a release.</summary>
/// <param name="RevisionId">The criterion revision of the release.</param>
/// <param name="Key">The criterion's key, stable across releases (CAT-03).</param>
/// <param name="Kind">A procedure criterion („Geprüft nach …“) is never assessed and never counted (CAT-17).</param>
/// <param name="Number">The EN 301 549 number of a requirement criterion; null for a procedure criterion.</param>
/// <param name="PlainLanguageTitle">Null until the project team writes it (O-1, K-1).</param>
/// <param name="TestTypeKey">The test procedure of a procedure criterion; null for a requirement criterion.</param>
public sealed record CatalogCriterionTitle(
    int RevisionId,
    string Key,
    CriterionKind Kind,
    string? Number,
    string Title,
    string? PlainLanguageTitle,
    string? TestTypeKey);
