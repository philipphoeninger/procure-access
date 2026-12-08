// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Platform.Contracts.RateLimiting;

namespace ProcureAccess.Modules.Directory.Identity;

/// <summary>
/// <c>GET /api/v1/directory/products/identity-matches?name=&amp;vendor=</c>: the stored products a
/// name may mean, as <see cref="ProductIdentityResolver"/> offers them (ARCHITECTURE §5.5, §7.2;
/// SPEC R-PUB-03, R-CAN-02; PUB-07; S8-14a). Step 1 of S35 shows them before a publication from a
/// workspace, S55 before a vendor publication and S33 as the name hint — the same input gets the
/// same products everywhere, because every caller asks this one resolver.
/// </summary>
/// <remarks>
/// <para><b>Who:</b> every signed-in user (a vendor publishes without an organisation); no
/// organisation is read, so nothing here is tenant data. Not cached: a signed-in answer leaves
/// with <c>no-store</c> from the platform's default.</para>
/// <para><b>Limits</b> (owner decision S8-14a 2): the name, trimmed, has 3 to
/// <see cref="SoftwareProduct.NameMaxLength"/> characters — trigrams help only from three — and the
/// vendor at most as many; a control character is refused, so PostgreSQL never sees one. 30
/// requests per minute per user 🔧 (<see cref="RateLimitPolicies.IdentityMatches"/>); at most
/// <see cref="ProductIdentitySettings.MaxMatches"/> matches 🔧.</para>
/// <para>A match holds what a person needs to tell whether the product is theirs: name, vendor and
/// website. No similarity, count or statement about the product.</para>
/// </remarks>
internal static class IdentityMatchesEndpoint
{
    public const string Path = "/products/identity-matches";

    public const string NameParameter = "name";

    public const string VendorParameter = "vendor";

    /// <summary>Shortest name asked about: <c>pg_trgm</c> compares trigrams, so fewer characters say nothing.</summary>
    public const int NameMinLength = 3;

    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet(Path, HandleAsync)
            .RequireAuthorization()
            .RequireRateLimiting(RateLimitPolicies.IdentityMatches)
            .WithName("FindDirectoryProductIdentityMatches")
            .WithSummary("Stored products whose name is similar to the given one, for the product choice before a publication")
            .WithDescription(
                "Signed in. name (3 – 200 characters after trimming) is compared by trigram similarity; vendor (optional, at " +
                "most 200 characters) only orders the list, the more similar vendor first. A product merged into another is " +
                "never offered. Each match holds id, name, vendor and websiteUrl — nothing about the product's accessibility. " +
                "400 validation at name or vendor; 401; 429.")
            .Produces<IdentityMatchesResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

    private static async Task<IResult> HandleAsync(
        [FromQuery(Name = NameParameter)] string? name,
        [FromQuery(Name = VendorParameter)] string? vendor,
        ProductIdentityResolver resolver,
        CancellationToken cancellationToken)
    {
        var errors = Validate(name, vendor);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var matches = await resolver.FindMatchesAsync(name!, vendor, cancellationToken);
        return TypedResults.Ok(new IdentityMatchesResponse(
            [.. matches.Select(m => new IdentityMatchResponse(m.ProductId, m.Name, m.VendorName, m.WebsiteUrl))]));
    }

    /// <summary>The field errors of a request, keyed by its query names; empty for a request the resolver may answer.</summary>
    internal static Dictionary<string, string[]> Validate(string? name, string? vendor)
    {
        var errors = new Dictionary<string, string[]>();
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length < NameMinLength)
        {
            errors[NameParameter] = [$"The name must have at least {NameMinLength} characters."];
        }
        else if (trimmed.Length > SoftwareProduct.NameMaxLength)
        {
            errors[NameParameter] = [$"The name may have at most {SoftwareProduct.NameMaxLength} characters."];
        }
        else if (trimmed.Any(char.IsControl))
        {
            errors[NameParameter] = ["The name may not contain control characters."];
        }

        var vendorTrimmed = vendor?.Trim() ?? string.Empty;
        if (vendorTrimmed.Length > SoftwareProduct.NameMaxLength)
        {
            errors[VendorParameter] = [$"The vendor may have at most {SoftwareProduct.NameMaxLength} characters."];
        }
        else if (vendorTrimmed.Any(char.IsControl))
        {
            errors[VendorParameter] = ["The vendor may not contain control characters."];
        }

        return errors;
    }
}

/// <summary>The answer of <see cref="IdentityMatchesEndpoint"/>: the offered products, the most likely first.</summary>
internal sealed record IdentityMatchesResponse(IReadOnlyList<IdentityMatchResponse> Matches);

/// <summary>A stored product offered for a name: its id for the publication's <c>productIdentity</c>, and what a person recognises it by.</summary>
internal sealed record IdentityMatchResponse(Guid Id, string Name, string? Vendor, string? WebsiteUrl);
