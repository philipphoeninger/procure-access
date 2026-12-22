// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Catalog.Contracts;

/// <summary>
/// The criteria an experience report may assess (ARCHITECTURE §4.5 Flow D, C57; SPEC R-CTR-03;
/// CAT-15; S8-13): the requirement criteria of the active release that apply to the app types the
/// report states, <b>across all product parts</b> — a report selects no product part —, each with
/// the levels an assessment of it may have.
/// </summary>
/// <remarks>
/// <see cref="ICatalogSelectionResolver"/> cannot answer this: it resolves a complete selection of
/// the criteria list (at least one app type, the always-selected parts, the exclusions between
/// the layers), and a report has none. The rules for which criterion applies and which levels it
/// allows are the same code.
/// </remarks>
public interface ICatalogReportCriteria
{
    /// <summary>
    /// The criteria for a report that states <paramref name="appTypeKeys"/>, in list order;
    /// <c>null</c> while no release is active. Which release is active is read on every call.
    /// </summary>
    /// <param name="appTypeKeys">
    /// App types by key, already checked by the caller (<see cref="ICatalogFilterCheck"/>); a key
    /// the catalog does not know applies to nothing. <b>Empty</b> means the report states none:
    /// then every requirement criterion that applies to any app type is offered, each with all
    /// six levels.
    /// </param>
    Task<CatalogReportCriteria?> GetAsync(IReadOnlyList<string> appTypeKeys, CancellationToken cancellationToken);
}

/// <summary>The active release, by its version, and the criteria it offers a report.</summary>
/// <param name="ReleaseVersion">The version of the active release.</param>
/// <param name="Criteria">The criteria offered for the stated app types, in list order.</param>
/// <param name="ReleaseCriterionCount">
/// Every criterion of the release, procedure criteria included, as
/// <see cref="CatalogReleaseSummary.CriterionCount"/>: the most assessments one body may carry
/// (SPEC §7.2).
/// </param>
public sealed record CatalogReportCriteria(
    string ReleaseVersion, IReadOnlyList<CatalogReportCriterion> Criteria, int ReleaseCriterionCount);

/// <summary>A requirement criterion a report may assess, with what a list of it shows (S51, K6).</summary>
/// <param name="RevisionId">The criterion revision of the release, which an assessment names.</param>
/// <param name="Number">The EN 301 549 number.</param>
/// <param name="PlainLanguageTitle">Null until the project team writes it (O-1, K-1).</param>
/// <param name="ProductPart">
/// The product part the criterion is listed under: of the applicability rules that match the app
/// types, the named part with the lowest sort order; null when none names a part.
/// </param>
/// <param name="AllowedRatings">
/// With stated app types the union over the procedure texts of the procedures mapped to them, all
/// six without such a text (C31); without a statement always all six. „Nicht eingeschätzt“ has
/// no flag, and a report never stores it.
/// </param>
public sealed record CatalogReportCriterion(
    int RevisionId,
    string Key,
    string? Number,
    string Title,
    string? PlainLanguageTitle,
    CatalogValueName? ProductPart,
    Rating AllowedRatings);
