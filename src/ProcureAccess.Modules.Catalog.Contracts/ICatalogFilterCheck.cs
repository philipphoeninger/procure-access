// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Catalog.Contracts;

/// <summary>
/// Checks the catalog filters of a directory search (SPEC R-DIR-02, TESTING DIR-02; S7-25): every
/// key must be a stored filter value, and no value may be excluded by a selected higher-layer value
/// under the rules of the active release (CAT-12). Unlike <see cref="ICatalogSelectionResolver"/>
/// nothing is required — no app type, no product part —, because each filter of the directory may
/// be empty.
/// </summary>
public interface ICatalogFilterCheck
{
    /// <summary>
    /// Checks <paramref name="filter"/>. Without an active release no exclusion applies; unknown keys
    /// are refused either way. A use case that is no longer active is accepted, because published
    /// entries may still carry it (CAT-18 concerns new selections).
    /// </summary>
    Task<CatalogFilterCheckResult> CheckAsync(CatalogFilterQuery filter, CancellationToken cancellationToken);
}

/// <summary>
/// The filters as the client sends them; empty and repeated values count once or not at all, and
/// the index of a value in its list names it in a field error (<c>appTypeIds[1]</c>).
/// </summary>
public sealed record CatalogFilterQuery(
    string? UseCase,
    IReadOnlyList<string?> AppTypeIds,
    IReadOnlyList<string?> TestTypeIds);

public enum CatalogFilterCheckOutcome
{
    /// <summary>Every key is known and nothing is excluded.</summary>
    Valid = 1,

    /// <summary>A key is not a stored filter value (problem type <c>validation</c>).</summary>
    UnknownValue = 2,

    /// <summary>A value is excluded by a selected higher-layer value (problem type <c>selection-excluded</c>, CAT-12).</summary>
    ExcludedValue = 3,
}

/// <param name="Outcome">Whether the filter may be used.</param>
/// <param name="Errors">Field errors keyed as the client sends the values; empty for <see cref="CatalogFilterCheckOutcome.Valid"/>.</param>
/// <param name="UseCase">The selected use case, when valid and set.</param>
/// <param name="AppTypeKeys">The selected app types, distinct, when valid.</param>
/// <param name="TestTypeKeys">The selected test procedures, distinct, when valid.</param>
/// <param name="AppTypes">Every app type of the catalog in its sort order with its name, so a caller can name and order the app types of its own rows.</param>
public sealed record CatalogFilterCheckResult(
    CatalogFilterCheckOutcome Outcome,
    IReadOnlyDictionary<string, string[]> Errors,
    string? UseCase,
    IReadOnlyList<string> AppTypeKeys,
    IReadOnlyList<string> TestTypeKeys,
    IReadOnlyList<CatalogValueName> AppTypes)
{
    /// <summary>
    /// The version of the active release, whose exclusion rules were applied, when the filter is
    /// valid; <c>null</c> while no release is active. A write path of the directory pins its
    /// statement to it (ADR-002; S8-17).
    /// </summary>
    public string? ActiveReleaseVersion { get; init; }
}
