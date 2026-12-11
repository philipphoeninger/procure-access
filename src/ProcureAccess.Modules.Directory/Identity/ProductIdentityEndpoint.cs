// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Directory.Identity;

/// <summary>
/// <c>GET /api/v1/directory/products/{id}/identity</c> (SPEC §8.30; owner decision S8-22 2 (a);
/// S8-22a): the name and vendor of a stored product for the signed-in user — what the report form
/// S51 needs to say which product a report is about.
/// </summary>
/// <remarks>
/// <para><b>Why beside the product page.</b> The public header (<c>…/products/{id}</c>) exists
/// only for a product with a visible entry (owner decision S7-27 5 (a)). A product the
/// administration accepted from a request has none until its first report, and the requester's
/// e-mail links to S51 for it — so S51 reads here.</para>
/// <para><b>Through the resolver</b> (PUB-07): the id of a merged duplicate answers its target,
/// as the report itself would be stored for the target. Identity only: no count, no entry, no
/// statement about the product. Signed in, so it leaves with the platform's <c>no-store</c>.</para>
/// <para><b><c>hasPage</c></b> (owner decision S8-22 P1 (a)): whether the product page exists —
/// the product has a visible entry (<see cref="EntryVisibility"/>) —, so the form links to S41
/// only then and to the search otherwise. A fact about the directory, not about the product.</para>
/// </remarks>
internal static class ProductIdentityEndpoint
{
    public const string Path = "/products/{id:guid}/identity";

    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet(Path, HandleAsync)
            .RequireAuthorization()
            .WithName("GetDirectoryProductIdentity")
            .WithSummary("The name and vendor of a stored product, also of one without a visible entry, for the report form")
            .WithDescription(
                "Signed in. id, name and vendor — nothing about the product's accessibility — and hasPage, whether the " +
                "product page exists (the product has a visible entry). The id of a product merged into another answers " +
                "that product. 401; 404 not-found for an id that is not stored.")
            .Produces<ProductIdentityResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<IResult> HandleAsync(
        Guid id, ProductIdentityResolver resolver, DirectoryDbContext db, CancellationToken cancellationToken)
    {
        if (await resolver.ResolveAsync(id, cancellationToken) is not { } product)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound);
        }

        // As the product page decides it (ProductPage): a visible entry of this product or of one merged into it.
        var products = MergedProducts.CountingAs(db, product.Id);
        var hasPage = await db.PublishedEntries.AsNoTracking()
            .Where(entry => products.Contains(entry.SoftwareProductId))
            .AnyAsync(EntryVisibility.IsVisible, cancellationToken);
        return TypedResults.Ok(new ProductIdentityResponse(product.Id, product.Name, product.VendorName, hasPage));
    }
}

/// <summary>A stored product by what names it. The id is the product's own, or its target's for a merged duplicate.</summary>
/// <param name="HasPage">Whether <c>GET …/products/{id}</c> answers for it: it has a visible entry.</param>
internal sealed record ProductIdentityResponse(Guid Id, string Name, string? Vendor, bool HasPage);
