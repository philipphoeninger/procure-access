// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Catalog.Contracts;

/// <summary>
/// The names of the filter values a published statement carries by key (ARCHITECTURE §5.5, C32,
/// C46; S7-27): the app types and use cases of its context and the test procedures of its
/// evidences. Filter values belong to no release (C104), so a key a statement stored stays
/// readable across releases.
/// </summary>
public interface ICatalogValueNames
{
    /// <summary>Every app type, use case (also one no longer offered, CAT-18) and test procedure with its German name, each in catalog order.</summary>
    Task<CatalogValueNames> GetAsync(CancellationToken cancellationToken);
}

/// <summary>The named filter values of three layers, each in catalog order.</summary>
public sealed record CatalogValueNames(
    IReadOnlyList<CatalogValueName> AppTypes,
    IReadOnlyList<CatalogValueName> UseCases,
    IReadOnlyList<CatalogValueName> TestTypes);
