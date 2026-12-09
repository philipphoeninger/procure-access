// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Catalog.Criteria;
using ProcureAccess.Modules.Catalog.Domain;
using ProcureAccess.Modules.Catalog.Reading;

namespace ProcureAccess.Modules.Catalog.Selection;

/// <summary>
/// <see cref="ICatalogFilterCheck"/>: the filters of the directory search checked with the same
/// key and exclusion rules as a criteria selection (<see cref="CriteriaSelectionReader"/>), minus
/// the rules of a complete selection (S7-25).
/// </summary>
internal sealed class CatalogFilterCheck(CatalogReader reader) : ICatalogFilterCheck
{
    private const string AppTypesField = "appTypeIds";
    private const string TestTypesField = "testTypeIds";

    public async Task<CatalogFilterCheckResult> CheckAsync(CatalogFilterQuery filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var values = await reader.GetFilterValuesAsync(cancellationToken);
        IReadOnlyList<CatalogValueName> appTypeNames = [.. values.AppTypes
            .OrderBy(a => a.SortOrder).ThenBy(a => a.Key, StringComparer.Ordinal)
            .Select(a => new CatalogValueName(a.Key, a.NameDe))];

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var useCase = CriteriaSelectionReader.ReadUseCase(values, filter.UseCase is null ? [] : [filter.UseCase], errors);
        var appTypes = SelectionKeys.Read(filter.AppTypeIds, values.AppTypes, AppTypesField, "app type", errors);
        var testTypes = SelectionKeys.Read(filter.TestTypeIds, values.TestTypes, TestTypesField, "test type", errors);
        if (errors.Count > 0)
        {
            return new CatalogFilterCheckResult(CatalogFilterCheckOutcome.UnknownValue, errors, null, [], [], appTypeNames);
        }

        // The rules of the active release; which release is active is read on every call (C106).
        var active = await reader.GetActiveReleaseAsync(cancellationToken);
        if (active is not null)
        {
            var selected = appTypes.Select(k => new FilterValueRef(FilterLayer.AppType, k.Key)).ToHashSet();
            if (useCase is not null)
            {
                selected.Add(new FilterValueRef(FilterLayer.UseCase, useCase));
            }

            var excluders = active.Exclusions
                .Where(rule => selected.Contains(rule.Source))
                .ToLookup(rule => rule.Target, rule => rule.Source);
            CriteriaSelectionReader.CheckExcluded(appTypes, FilterLayer.AppType, AppTypesField, excluders, errors);
            CriteriaSelectionReader.CheckExcluded(testTypes, FilterLayer.TestType, TestTypesField, excluders, errors);
            if (errors.Count > 0)
            {
                return new CatalogFilterCheckResult(CatalogFilterCheckOutcome.ExcludedValue, errors, null, [], [], appTypeNames);
            }
        }

        return new CatalogFilterCheckResult(
            CatalogFilterCheckOutcome.Valid,
            errors,
            useCase,
            [.. appTypes.Select(k => k.Key)],
            [.. testTypes.Select(k => k.Key)],
            appTypeNames)
        {
            ActiveReleaseVersion = active?.Version,
        };
    }
}
