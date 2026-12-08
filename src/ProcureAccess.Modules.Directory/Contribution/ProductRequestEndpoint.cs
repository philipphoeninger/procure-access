// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.RateLimiting;

namespace ProcureAccess.Modules.Directory.Contribution;

/// <summary>
/// <c>POST /api/v1/directory/product-identity-requests</c> (SPEC R-CTR-04, §8.24; ARCHITECTURE
/// §4.5, §5.5, §7.2; PUB-03; S8-13b): a signed-in user proposes a product that is not in the
/// directory (S52). The request is stored for the PlatformAdmin's list (S81, S8-22); it creates
/// no product and publishes nothing. Antiforgery by the middleware, a confirmed address — the
/// answer to a request comes by e-mail (owner decision S8-13 5 (a)) — and the rate limit of SPEC
/// §7.3 (API-05).
/// </summary>
/// <remarks>
/// <para><b>No profile, no organisation.</b> The row names the account that asked (owner decision
/// S8-13 2 (a)) and nothing else about the person.</para>
/// <para><b>Every request is stored</b> (owner decision S8-13b 2 (a)): the same proposal sent twice
/// is two rows; the limit bounds it, and the PlatformAdmin rejects the duplicate.</para>
/// </remarks>
internal static class ProductRequestEndpoint
{
    public const string Path = "/product-identity-requests";

    private const string NameField = "name";
    private const string VendorField = "vendor";
    private const string WebsiteField = "website";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapPost(Path, CreateAsync)
            .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
            .RequireRateLimiting(RateLimitPolicies.ProductIdentityRequest)
            .WithName("RequestDirectoryProduct")
            .WithSummary("Proposes a product that is not in the directory, for the review of the platform's administration")
            .WithDescription(
                "201 with the id of the request and reviewWorkingDays, the working days a review usually takes. Body " +
                "{ name, vendor, website? }: name and vendor 1 – 200 characters after trimming, website an https address " +
                "of at most 2 048 characters. Nothing is published and no product is created. 400 validation at name, " +
                "vendor or website; 400 antiforgery; 401; 403 email-unconfirmed; 429.")
            .Accepts<ProductRequestBody>("application/json")
            .Produces<ProductRequestResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);
    }

    private static async Task<IResult> CreateAsync(
        ProductRequestBody body,
        ClaimsPrincipal user,
        ProductRequestSettings settings,
        DirectoryDbContext db,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        var (errors, name, vendor, website) = Read(body);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation);
        }

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The signed-in user has no id.");
        var request = ProductIdentityRequest.Create(name!, vendor!, website, userId, time.GetUtcNow());
        db.ProductIdentityRequests.Add(request);
        await db.SaveChangesAsync(cancellationToken);

        // No address to read the request at: only S81 lists requests (S8-22).
        return TypedResults.Json(
            new ProductRequestResponse(request.Id, settings.ReviewWorkingDays), statusCode: StatusCodes.Status201Created);
    }

    /// <summary>The field errors of a body, keyed as the client sends the fields, and its texts trimmed; an empty website is none.</summary>
    internal static (Dictionary<string, string[]> Errors, string? Name, string? Vendor, string? Website) Read(ProductRequestBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var name = Name(body.Name, NameField, errors);
        var vendor = Name(body.Vendor, VendorField, errors);

        var website = body.Website?.Trim();
        if (string.IsNullOrEmpty(website))
        {
            website = null;
        }
        else if (website.Length > Text.UrlMaxLength)
        {
            errors[WebsiteField] = [$"At most {Text.UrlMaxLength} characters."];
        }
        else if (website.Any(char.IsWhiteSpace)
                 || !Uri.TryCreate(website, UriKind.Absolute, out var uri)
                 || uri.Scheme != Uri.UriSchemeHttps
                 || string.IsNullOrEmpty(uri.Host))
        {
            errors[WebsiteField] = ["An address that starts with https:// is required."];
        }

        return (errors, name, vendor, website);
    }

    private static string? Name(string? value, string field, Dictionary<string, string[]> errors)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            errors[field] = ["Required."];
        }
        else if (trimmed.Length > SoftwareProduct.NameMaxLength)
        {
            errors[field] = [$"At most {SoftwareProduct.NameMaxLength} characters."];
        }
        else if (trimmed.Any(char.IsControl))
        {
            // A U+0000 never reaches PostgreSQL (as the identity matches, S8-14a).
            errors[field] = ["No control characters."];
        }

        return trimmed;
    }
}

/// <param name="Name">The product's name; required, at most 200 characters after trimming (SPEC §7.2).</param>
/// <param name="Vendor">The vendor; required, at most 200 characters after trimming.</param>
/// <param name="Website">Optional; an <c>https</c> address of at most 2 048 characters.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record ProductRequestBody(string? Name, string? Vendor, string? Website);

/// <summary>The stored request. Nothing of the requester.</summary>
/// <param name="ReviewWorkingDays">🔧 The working days a review usually takes, for <c>contribute.productRequest.sent</c>.</param>
internal sealed record ProductRequestResponse(Guid Id, int ReviewWorkingDays);

/// <summary>
/// The setting of the product request (S8-13b), from the section <see cref="SectionName"/>:
/// <c>ReviewWorkingDays</c> 🔧 5 (SPEC R-CTR-04) — the working days within which a request is
/// usually reviewed, served with the answer so the client does not keep a copy. Never hard-code
/// it (CLAUDE §6.6); a missing or unusable value stops the start.
/// </summary>
internal sealed record ProductRequestSettings(int ReviewWorkingDays)
{
    public const string SectionName = "Directory:ProductRequests";

    public const int HighestReviewWorkingDays = 60;

    public static ProductRequestSettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var setting = $"{SectionName}:{nameof(ReviewWorkingDays)}";
        if (!int.TryParse(configuration[setting], NumberStyles.None, CultureInfo.InvariantCulture, out var days)
            || days is not (>= 1 and <= HighestReviewWorkingDays))
        {
            throw new InvalidOperationException(
                $"The setting '{setting}' must be a whole number of working days from 1 to {HighestReviewWorkingDays}.");
        }

        return new ProductRequestSettings(days);
    }
}
