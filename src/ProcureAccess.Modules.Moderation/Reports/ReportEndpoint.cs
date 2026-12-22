// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.RateLimiting;

namespace ProcureAccess.Modules.Moderation.Reports;

/// <summary>
/// <c>POST /api/v1/directory/entries/{id}/reports</c> (SPEC R-MOD-03, §8.33; ARCHITECTURE §7.2;
/// S9-12): a signed-in user with a confirmed address reports an entry — a test result of either
/// channel or an experience report. Antiforgery by the middleware, the confirmed address (SEC-10)
/// and the rate limit of SPEC §7.3 (API-05). The address belongs to the directory, the endpoint
/// to the Moderation module, which owns reports.
/// </summary>
/// <remarks>
/// <b>Nothing is answered about the entry</b>: 201 without a body — not whether others reported
/// it, not its state (SPEC §8.33; MOD-07). The report of a counter-statement comes with S9-16.
/// </remarks>
internal static class ReportEndpoint
{
    public const string Path = "/entries/{id}/reports";

    private const string VersionField = "version";
    private const string ReasonField = "reason";
    private const string DescriptionField = "description";

    /// <summary>The reasons as the client sends them, in the order of S90 (SPEC §8.33).</summary>
    internal static readonly IReadOnlyDictionary<string, ReportReason> Reasons = new Dictionary<string, ReportReason>(StringComparer.Ordinal)
    {
        ["falseClaim"] = ReportReason.FalseClaim,
        ["rightsViolation"] = ReportReason.RightsViolation,
        ["missingConsent"] = ReportReason.MissingConsent,
        ["wrongProductOrSpam"] = ReportReason.WrongProductOrSpam,
        ["other"] = ReportReason.Other,
    };

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapPost(Path, ReportAsync)
            .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
            .RequireRateLimiting(RateLimitPolicies.ContentReport)
            .WithName("ReportDirectoryEntry")
            .WithSummary("Reports an entry of the directory to the moderation")
            .WithDescription(
                "201 without a body. Body { version?, reason, description }: version is the version of the entry that was " +
                "shown (default: the current one); reason is falseClaim, rightsViolation, missingConsent, wrongProductOrSpam " +
                "or other; description 1 – 2 000 characters after trimming. Nothing is answered about the entry, and no " +
                "public answer changes. 400 validation at version, reason or description; 400 antiforgery; 401; 403 " +
                "email-unconfirmed; 404 not-found for an unknown entry and one the directory does not show; 409 own-content " +
                "for an entry of one of the caller's contributor profiles; 409 report-exists while the caller has an open " +
                "report of the entry; 429.")
            .Accepts<ReportBody>("application/json")
            .Produces(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);
    }

    private static async Task<IResult> ReportAsync(
        Guid id, ReportBody body, ClaimsPrincipal user, ContentReports reports, CancellationToken cancellationToken)
    {
        var (errors, reason, description) = Read(body);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation);
        }

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The signed-in user has no id.");
        var result = await reports.ReportEntryAsync(user, userId, id, body.Version, reason!.Value, description!, cancellationToken);
        return result switch
        {
            ReportResult.Stored => TypedResults.StatusCode(StatusCodes.Status201Created),
            ReportResult.NotFound => TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound),
            ReportResult.UnknownVersion => TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(StringComparer.Ordinal) { [VersionField] = ["The entry has no such version."] },
                type: ProblemTypes.Validation),
            ReportResult.OwnContent => TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.OwnContent,
                title: "Own content",
                detail: "The entry was published under one of your contributor profiles."),
            ReportResult.ReportExists => TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.ReportExists,
                title: "Reported already",
                detail: "You have an open report of this entry."),
            _ => throw new InvalidOperationException($"Unknown result {result} of a report."),
        };
    }

    /// <summary>The field errors of a body, keyed as the client sends the fields, with the reason and the trimmed description.</summary>
    internal static (Dictionary<string, string[]> Errors, ReportReason? Reason, string? Description) Read(ReportBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        if (body.Version is < 1)
        {
            errors[VersionField] = ["The entry has no such version."];
        }

        ReportReason? reason = null;
        if (string.IsNullOrEmpty(body.Reason))
        {
            errors[ReasonField] = ["Required."];
        }
        else if (Reasons.TryGetValue(body.Reason, out var known))
        {
            reason = known;
        }
        else
        {
            errors[ReasonField] = [$"One of {string.Join(", ", Reasons.Keys)}."];
        }

        var description = body.Description?.Trim();
        if (string.IsNullOrEmpty(description))
        {
            errors[DescriptionField] = ["Required."];
        }
        else if (description.Length > ContentReport.DescriptionMaxLength)
        {
            errors[DescriptionField] = [$"At most {ContentReport.DescriptionMaxLength} characters."];
        }
        else if (description.Any(c => char.IsControl(c) && c is not ('\n' or '\r' or '\t')))
        {
            // Line breaks belong to a description; a U+0000 never reaches PostgreSQL.
            errors[DescriptionField] = ["No control characters."];
        }

        return (errors, reason, description);
    }
}

/// <param name="Version">The version of the entry that was shown; optional, default the current one.</param>
/// <param name="Reason">One of <c>falseClaim</c>, <c>rightsViolation</c>, <c>missingConsent</c>, <c>wrongProductOrSpam</c>, <c>other</c>.</param>
/// <param name="Description">Required, 1 – 2 000 characters after trimming (SPEC §7.2).</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record ReportBody(int? Version, string? Reason, string? Description);
