// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Directory.Administration;

/// <summary>
/// <c>POST /api/v1/admin/products/{id}/merge</c> (SPEC R-ADM-02, §8.31; ARCHITECTURE §7.2; TEN-06;
/// S8-22b): a PlatformAdmin merges the duplicate product <c>id</c> into
/// <c>targetProductId</c>. Mapped into the group <c>/admin</c>, which requires the role;
/// antiforgery by the middleware; never cached.
/// </summary>
internal static class ProductMergeEndpoint
{
    /// <summary>Without a route constraint, like every write endpoint: an id that is no GUID answers 400 <c>validation</c> (API-01).</summary>
    public const string Path = "/products/{id}/merge";

    private const string TargetField = "targetProductId";

    public static void Map(IEndpointRouteBuilder routes) =>
        routes.MapPost(Path, MergeAsync)
            .WithName("MergeDirectoryProduct")
            .WithSummary("Merges a duplicate product into its target; every read of the directory then shows its entries under the target")
            .WithDescription(
                "PlatformAdmin. Body { targetProductId }. The entries of the product are not changed: the search, the product " +
                "page and the entry detail show them under the target, and the product's own address answers the target. A " +
                "target that is itself merged means the product it was merged into; the answer names the product the merge " +
                "ended at. A merge cannot be undone. The action is stored with user and time. 400 validation at " +
                "targetProductId (missing, not stored, or the product itself); 400 antiforgery; 401; 403; 404 not-found for " +
                "a product that is not stored; 409 conflict for a product that is merged already, or while another merge runs.")
            .Accepts<MergeProductBody>("application/json")
            .Produces<MergedProductResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<IResult> MergeAsync(
        Guid id, MergeProductBody body, ClaimsPrincipal user, ProductMergeAdministration administration, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (body.TargetProductId is not { } targetId)
        {
            return Invalid("Required.");
        }

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The signed-in user has no id.");
        var result = await administration.MergeAsync(id, targetId, userId, cancellationToken);
        return result.Outcome switch
        {
            ProductMergeOutcome.Merged => TypedResults.Ok(new MergedProductResponse(id, result.TargetProductId!.Value)),
            ProductMergeOutcome.NotFound => TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound),
            ProductMergeOutcome.TargetUnknown => Invalid("Not a product of the directory."),
            ProductMergeOutcome.TargetIsTheProduct => Invalid("A product cannot be merged into itself."),
            ProductMergeOutcome.AlreadyMerged => Conflict("This product is merged into another one already."),
            ProductMergeOutcome.Busy => Conflict("Another merge of these products ran at the same time. Try again."),
            _ => throw new InvalidOperationException($"Unknown outcome {result.Outcome} of a merge."),
        };
    }

    private static IResult Invalid(string message) =>
        TypedResults.ValidationProblem(
            new Dictionary<string, string[]>(StringComparer.Ordinal) { [TargetField] = [message] }, type: ProblemTypes.Validation);

    private static IResult Conflict(string detail) =>
        TypedResults.Problem(
            statusCode: StatusCodes.Status409Conflict, type: ProblemTypes.Conflict, title: "Product not merged", detail: detail);
}

/// <param name="TargetProductId">The product the duplicate goes into; required.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record MergeProductBody(Guid? TargetProductId);

/// <param name="SoftwareProductId">The merged duplicate.</param>
/// <param name="TargetProductId">The product its entries are shown under from now on.</param>
internal sealed record MergedProductResponse(Guid SoftwareProductId, Guid TargetProductId);
