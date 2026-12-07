// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text.Json;
using MODELS.ProcureAccess.Entities;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Catalog;

/// <summary>
/// The query projections of the legacy catalog lists on PostgreSQL (S3-07, ADR-015): the
/// hand-written expressions that replaced AutoMapper's <c>ProjectTo</c> must translate to SQL and
/// fill the nested lookups as before. Retired with the legacy filter (S8-31); the legacy product
/// read went with S8-25.
/// </summary>
public sealed class LegacyCatalogReadTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private const int FirstFilterId = 1;
    private const int SecondFilterId = 2;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        await StoreAsync([
            .. Api.ExistingCatalogSeed.FilterTypes(),
            .. Api.ExistingCatalogSeed.CriteriaFilters(),
            new CriteriaFilterExclusion { CriteriaFilterId = FirstFilterId, ExclusionId = SecondFilterId },
        ]);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task CriteriaFilters_GetAll_ListsExclusionsAsLookups()
    {
        var filters = await GetValuesAsync("/api/CriteriaFilters");

        var first = filters.Single(filter => filter.GetProperty("id").GetInt32() == FirstFilterId);
        var exclusion = first.GetProperty("exclusions").EnumerateArray().ShouldHaveSingleItem();
        exclusion.GetProperty("id").GetInt32().ShouldBe(SecondFilterId);
        exclusion.GetProperty("name").GetString().ShouldBe(NameOfFilter(SecondFilterId));
        first.GetProperty("filterTypeId").GetInt32().ShouldBe(Api.ExistingCatalogSeed.CriteriaFilters().Single(f => f.Id == FirstFilterId).FilterTypeId);
    }

    private string NameOfFilter(int id) => Api.ExistingCatalogSeed.CriteriaFilters().Single(filter => filter.Id == id).Name;

    /// <summary>Calls the endpoint anonymously and returns the elements of the <c>Result</c> wrapper's value.</summary>
    private async Task<List<JsonElement>> GetValuesAsync(string path)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = CreateClient();

        using var response = await client.GetAsync(path, cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        json.RootElement.GetProperty("succeeded").GetBoolean().ShouldBeTrue();
        return json.RootElement.GetProperty("value").EnumerateArray().Select(element => element.Clone()).ToList();
    }
}
