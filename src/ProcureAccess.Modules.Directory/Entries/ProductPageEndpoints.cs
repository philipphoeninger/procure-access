// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using HttpJsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// <c>GET /api/v1/directory/products/{id}</c> and <c>…/{id}/entries</c>: the product page S41
/// (ARCHITECTURE §7.2, §7.3; SPEC R-ENT-01 – R-ENT-08). Anonymous and read only; cached as public
/// directory answers (<see cref="DirectoryJsonAnswer"/>, TEN-04). A product that is merged, unknown
/// or without a visible entry answers 404 (owner decision S7-27 5 (a)).
/// </summary>
/// <remarks>
/// <b>The comparison with a criteria list</b> (R-ENT-04) is the same path with
/// <see cref="ConfigurationParameter"/> and is never the public answer (owner decision S7-27 6 (a);
/// TEN-03): a request that names a list is the authenticated, <c>no-store</c> variant — anonymous
/// it answers 401, so the id of a private list never sits in a cacheable URL. The variant itself
/// comes with S7-27b; until then a signed-in request with the parameter is refused as 400.
/// </remarks>
internal static class ProductPageEndpoints
{
    public const string ProductPath = "/products/{id:guid}";

    public const string EntriesPath = "/products/{id:guid}/entries";

    /// <summary>The query parameter that names the criteria list to compare with.</summary>
    public const string ConfigurationParameter = "configurationId";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet(ProductPath, GetProductAsync)
            .WithName("GetDirectoryProduct")
            .WithSummary("The header of a product page: the identity and the number of visible statements of each kind")
            .WithDescription(
                "Public. Facts only: no value says anything about the accessibility of the product. " +
                "404 for a product that is unknown, merged into another or has no visible entry.")
            .Produces<DirectoryProductResponse>(StatusCodes.Status200OK, "application/json")
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status404NotFound);

        routes.MapGet(EntriesPath, GetEntriesAsync)
            .WithName("GetDirectoryProductEntries")
            .WithSummary("The visible statements about a product: test-result entries of both channels and, apart, the experience reports")
            .WithDescription(
                "Public. Every entry names its channel (vendorOrAuditor first) and always carries wasTested; documentation " +
                "(stored evidence) and fulfillment (the eight counts against the entry's own criterion scope, null without " +
                "assessments) are separate branches. Experience reports have no test status, no documentation and no counts. " +
                "No score, rating, percentage or total exists. With configurationId the request is the authenticated " +
                "comparison (401 when anonymous) and is never cached.")
            .Produces<ProductEntriesResponse>(StatusCodes.Status200OK, "application/json")
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();
    }

    private static async Task<IResult> GetProductAsync(
        Guid id,
        ProductPage page,
        IOptions<HttpJsonOptions> jsonOptions,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var product = await page.FindProductAsync(id, cancellationToken);
        return product is null ? NotFound() : DirectoryJsonAnswer.Create(product, jsonOptions.Value.SerializerOptions, context);
    }

    private static async Task<IResult> GetEntriesAsync(
        Guid id,
        ProductPage page,
        IOptions<HttpJsonOptions> jsonOptions,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        // A named list makes this the private variant, whatever else the request says: it must never
        // fall through to the public, cacheable answer. Both refusals leave with the platform's no-store.
        if (context.Request.Query.ContainsKey(ConfigurationParameter))
        {
            return context.User.Identity?.IsAuthenticated == true
                ? TypedResults.ValidationProblem(new Dictionary<string, string[]>(StringComparer.Ordinal)
                {
                    [ConfigurationParameter] = ["The comparison with a criteria list is not available yet."],
                })
                : TypedResults.Problem(statusCode: StatusCodes.Status401Unauthorized);
        }

        var entries = await page.FindEntriesAsync(id, cancellationToken);
        return entries is null ? NotFound() : DirectoryJsonAnswer.Create(entries, jsonOptions.Value.SerializerOptions, context);
    }

    private static IResult NotFound() =>
        TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound);
}
