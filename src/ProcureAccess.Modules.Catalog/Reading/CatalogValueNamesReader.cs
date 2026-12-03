// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Catalog.Domain;
using ProcureAccess.Modules.Catalog.FilterOptions;

namespace ProcureAccess.Modules.Catalog.Reading;

/// <summary>
/// <see cref="ICatalogValueNames"/> from the cached filter values of <see cref="CatalogReader"/>
/// (no query after the first call).
/// </summary>
internal sealed class CatalogValueNamesReader(CatalogReader reader) : ICatalogValueNames
{
    public async Task<CatalogValueNames> GetAsync(CancellationToken cancellationToken)
    {
        var values = await reader.GetFilterValuesAsync(cancellationToken);
        return new CatalogValueNames(
            Named(values.AppTypes.OrderBy(a => a.SortOrder).ThenBy(a => a.Key, StringComparer.Ordinal)),
            // Use cases have no sort order: by name, as the filter options list them (SPEC §8.1).
            Named(values.UseCases.OrderBy(u => u.NameDe, FilterOptionsResolver.GermanNameOrder).ThenBy(u => u.Key, StringComparer.Ordinal)),
            Named(values.TestTypes.OrderBy(t => t.SortOrder).ThenBy(t => t.Key, StringComparer.Ordinal)));
    }

    private static IReadOnlyList<CatalogValueName> Named(IEnumerable<FilterValue> values) =>
        [.. values.Select(v => new CatalogValueName(v.Key, v.NameDe))];
}
