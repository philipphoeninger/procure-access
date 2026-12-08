// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Directory.Withdrawal;

/// <summary>
/// <c>DELETE /api/v1/directory/entries/{id}</c>: the one withdrawal of the directory, for entries
/// of every kind — a project's entry, a vendor's or an auditor's test result, an experience report
/// (ARCHITECTURE §7.2; SPEC R-PUB-08, R-CTR-05, R-CTR-06, §8.21; S8-11). „Delete“ is the HTTP verb
/// only: nothing is deleted (MOD-04), the entry is hidden and stays as a tombstone.
/// </summary>
/// <remarks>
/// <para><b>Who may (<c>CanWithdrawEntry</c>, TEN-10; owner decision S8-11 2 (a)).</b> The user
/// linked to the contributor profile the entry was published under — for every kind. For an entry
/// published from a project that still names its candidate, also an Editor or Owner of the
/// candidate's organisation, with or without that profile (PUB-15, R-PUB-07), asked through
/// <see cref="IEntrySourceAuthorizer"/>; a member below Editor gets 403. Everyone else gets the
/// 404 of an entry that does not exist — which of the two it is would say whose entry it is
/// (PRV-04). After the candidate was removed only the profile's user is left (R-CAN-09).</para>
/// <para><b>No e-mail gate and no rate limit.</b> SEC-10 gates saving and publishing, and SPEC
/// §7.3 names no limit for a withdrawal: taking a statement back, and with a report the consent
/// (Art. 7(3) GDPR), must not be harder than giving it. Antiforgery comes from the middleware.</para>
/// <para><b>Again is fine.</b> A second withdrawal by someone who may answers 204 like the first:
/// the entry is withdrawn, which is what was asked.</para>
/// </remarks>
internal static class WithdrawalEndpoint
{
    /// <summary>
    /// Without a route constraint, as every write endpoint: an id that is no GUID is a 400
    /// <c>validation</c> from the binding (API-01), not the 404 of a route that does not match.
    /// </summary>
    public const string EntryPath = "/entries/{id}";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapDelete(EntryPath, WithdrawAsync)
            .RequireAuthorization()
            .WithName("WithdrawDirectoryEntry")
            .WithSummary("Withdraws a published entry of any kind; an experience report loses its personal content")
            .WithDescription(
                "For the user of the contributor profile the entry was published under and, for an entry published from a " +
                "project, for an Editor or Owner of that organisation (403 for a Reader). 404 for everyone else and for an " +
                "unknown entry. The entry disappears from the directory and is never published again; nothing is deleted, " +
                "except that the withdrawal of an experience report removes its text, its assistive-technology context, its " +
                "product version and the notes of its assessments on every version. 409 conflict (editorDisplayName null) " +
                "while another request publishes or withdraws the entry: send the request again.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem();
    }

    private static async Task<IResult> WithdrawAsync(
        Guid id,
        ClaimsPrincipal user,
        DirectoryDbContext db,
        ICallerContributorProfiles profiles,
        IEntrySourceAuthorizer source,
        EntryWithdrawal withdrawal,
        CancellationToken cancellationToken)
    {
        var entry = await db.PublishedEntries.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new { e.ContributorProfileId, e.SourceCandidateProductId })
            .SingleOrDefaultAsync(cancellationToken);
        if (entry is null)
        {
            return NotFound();
        }

        // Profile and candidate are identity fields of the entry or only ever cleared, so this
        // check needs no lock: a candidate removed in between leaves a withdrawal its Editor asked for.
        if (!await profiles.IsOfCallerAsync(user, entry.ContributorProfileId, cancellationToken))
        {
            var access = entry.SourceCandidateProductId is { } candidateId
                ? await source.AccessOfAsync(user, candidateId, cancellationToken)
                : EntrySourceAccess.None;
            switch (access)
            {
                case EntrySourceAccess.MayWithdraw:
                    break;
                case EntrySourceAccess.Member:
                    return TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden);
                default:
                    return NotFound();
            }
        }

        return await withdrawal.WithdrawAsync(id, cancellationToken) switch
        {
            WithdrawalOutcome.Withdrawn or WithdrawalOutcome.AlreadyWithdrawn => TypedResults.NoContent(),
            WithdrawalOutcome.NotFound => NotFound(),
            WithdrawalOutcome.EntryBusy => TypedResults.Problem(
                detail: "Another request changes the entry at this moment.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.Conflict,
                extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["editorDisplayName"] = null }),
            var outcome => throw new InvalidOperationException($"Unknown outcome {outcome} of a withdrawal."),
        };
    }

    private static IResult NotFound() =>
        TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound);
}
