// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Moderation.Cases;

/// <summary>
/// <c>GET /api/v1/moderation/entries/{id}</c> (SPEC R-MOD-08, R-MOD-15, §8.34; TEN-06; S9-13a):
/// the case of an entry for S83 — any entry, in every state, also one nobody reported. The group
/// requires the policy <c>ModerationReview</c>. Never cached (Platform's <c>no-store</c>).
/// </summary>
internal static class CaseEndpoint
{
    public const string Path = "/entries/{id}";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet(Path, FindAsync)
            .WithName("GetModerationCaseOfEntry")
            .WithSummary("The moderation case of an entry: its card, its reports, its log and the allowed actions")
            .WithDescription(
                "Moderator. Any entry in every state, also a hidden one and one nobody reported. entry is the entry card or " +
                "the report card of the current version as the product page answers it. reports and log are the oldest " +
                "first, each with the number of the version it names. actions lists what the state allows now; none for a " +
                "withdrawn entry. versionSinceRestriction is the current version's number when a restricted entry got a " +
                "newer version. statements is empty and statement null until counter-statements exist. Never a reporter, " +
                "an account, a moderator, a profile id or a consent record. 401; 403 for every other user, a PlatformAdmin " +
                "without the role too; 404 not-found.")
            .Produces<EntryCaseResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> FindAsync(Guid id, ModerationCase cases, CancellationToken cancellationToken) =>
        await cases.FindAsync(id, cancellationToken) is { } found
            ? TypedResults.Ok(found)
            : TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound);
}
