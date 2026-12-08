// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using HttpJsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace ProcureAccess.Modules.Directory.Search;

/// <summary>
/// <c>GET /api/v1/directory/products</c>: the public product search of S40 (ARCHITECTURE §7.2; SPEC
/// R-DIR-01 – R-DIR-06; DIR-01, DIR-02). Anonymous and read only; cached as a public directory
/// answer (<see cref="DirectoryJsonAnswer"/>, TEN-04).
/// </summary>
internal static class DirectorySearchEndpoint
{
    public const string Path = "/products";

    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet(Path, HandleAsync)
            .WithName("SearchDirectoryProducts")
            .WithSummary("Products with at least one visible entry that meets the filters, by name, latest publication or number of entries")
            .WithDescription(
                "Public. q searches name and vendor; useCase, appTypeIds[], testTypeIds[] / testKinds[] (other, own) and channel " +
                "(vendorOrAuditor, independent) filter on the context of one visible entry; sort is name (default), recent or " +
                "entries — never fulfilment; page from 1, pageSize 1 – 20 (default 20). A filter combination the exclusion rules " +
                "of the active release forbid answers 400 selection-excluded. The result items hold facts only. " +
                "Honours Accept-Language (de, en) and names the language served in Content-Language; German while the catalog " +
                "has no texts in the requested language.")
            .Produces<DirectorySearchResponse>(StatusCodes.Status200OK, "application/json")
            .Produces(StatusCodes.Status304NotModified)
            .ProducesValidationProblem();

    private static async Task<IResult> HandleAsync(
        [FromQuery(Name = DirectorySearchRequest.SearchParameter)] string? q,
        [FromQuery(Name = DirectorySearchRequest.UseCaseParameter)] string? useCase,
        [FromQuery(Name = DirectorySearchRequest.AppTypesParameter)] string?[]? appTypeIds,
        [FromQuery(Name = DirectorySearchRequest.TestTypesParameter)] string?[]? testTypeIds,
        [FromQuery(Name = DirectorySearchRequest.TestKindsParameter)] string?[]? testKinds,
        [FromQuery(Name = DirectorySearchRequest.ChannelParameter)] string? channel,
        [FromQuery(Name = DirectorySearchRequest.SortParameter)] string? sort,
        [FromQuery(Name = DirectorySearchRequest.PageParameter)] string? page,
        [FromQuery(Name = DirectorySearchRequest.PageSizeParameter)] string? pageSize,
        ICatalogFilterCheck filterCheck,
        DirectorySearch search,
        IOptions<HttpJsonOptions> jsonOptions,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var (request, errors) = DirectorySearchRequest.Read(q, testKinds, channel, sort, page, pageSize);
        var filter = await filterCheck.CheckAsync(
            new CatalogFilterQuery(string.IsNullOrEmpty(useCase) ? null : useCase, appTypeIds ?? [], testTypeIds ?? []),
            cancellationToken);

        // Every field error at once; an exclusion is reported only for an otherwise readable request.
        foreach (var (field, messages) in filter.Errors)
        {
            errors[field] = messages;
        }

        if (request is null || filter.Outcome == CatalogFilterCheckOutcome.UnknownValue)
        {
            return TypedResults.ValidationProblem(errors);
        }

        if (filter.Outcome == CatalogFilterCheckOutcome.ExcludedValue)
        {
            return TypedResults.ValidationProblem(
                errors, detail: "A filter value is excluded by a higher filter.", type: ProblemTypes.SelectionExcluded);
        }

        var response = await search.SearchAsync(request, filter, cancellationToken);
        return DirectoryJsonAnswer.Create(response, jsonOptions.Value.SerializerOptions, context, DirectoryJsonAnswer.SearchCacheAge);
    }
}
