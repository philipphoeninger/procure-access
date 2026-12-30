// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Moderation.Cases;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Moderation.Decisions;

/// <summary>
/// <c>POST /api/v1/moderation/entries/{id}/actions</c> (SPEC R-MOD-09, R-MOD-15, §8.34; TEN-06;
/// S9-13a): a moderator begins the review of an entry or decides about it. The group requires the
/// policy <c>ModerationReview</c> — the role <c>Moderator</c> alone; antiforgery by the
/// middleware; no rate limit (SPEC §7.3 names none). The two statement actions come with S9-16
/// on their own address.
/// </summary>
internal static partial class DecisionEndpoint
{
    public const string Path = "/entries/{id}/actions";

    private const string ActionField = "action";
    private const string ReasonField = "reason";

    /// <summary>The actions on an entry as the client sends them (SPEC §8.34 „Actions“).</summary>
    internal static readonly IReadOnlyDictionary<string, ModerationActionKind> Actions =
        new Dictionary<string, ModerationActionKind>(StringComparer.Ordinal)
        {
            ["beginReview"] = ModerationActionKind.BeginReview,
            ["keep"] = ModerationActionKind.Keep,
            ["restrict"] = ModerationActionKind.Restrict,
            ["reinstate"] = ModerationActionKind.Reinstate,
            ["withdraw"] = ModerationActionKind.Withdraw,
        };

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapPost(Path, DecideAsync)
            .WithName("DecideModerationCaseOfEntry")
            .WithSummary("Begins the review of an entry or decides about it")
            .WithDescription(
                "Moderator. Body { action, reason }: action is beginReview (from published or flagged; no reason), keep, " +
                "restrict or withdraw (from underReview), reinstate or withdraw (from restricted). reason is required for " +
                "every action but beginReview: 1 – 2 000 characters; line breaks and runs of white space become one space. " +
                "In one transaction the entry's state changes, one row is appended to the log and every open report of the " +
                "entry is closed (kept after keep, hidden after restrict and withdraw). No content, version or product " +
                "changes; a withdrawal purges nothing. 200 { state, authorNotified, reportersNotified } — authorNotified is " +
                "false when the author's e-mail could not be sent or the entry has no author, reportersNotified when at " +
                "least one reporter's could not; nothing is sent again. 400 validation at action or reason; 400 " +
                "antiforgery; 401; 403 for every other user, a PlatformAdmin without the role too; 404 not-found; 409 " +
                "conflict when the entry is not in a state the action starts from.")
            .Accepts<DecisionBody>("application/json")
            .Produces<DecisionResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> DecideAsync(
        Guid id, DecisionBody body, ClaimsPrincipal user, ModerationDecisions decisions, CancellationToken cancellationToken)
    {
        var (errors, action, reason) = Read(body);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation);
        }

        var moderator = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The signed-in user has no id.");
        var result = await decisions.DecideAsync(moderator, id, action!.Value, reason, cancellationToken);
        return result.Outcome switch
        {
            DecisionOutcome.Done => TypedResults.Ok(
                new DecisionResponse(ModerationCase.StateOf(result.State!.Value), result.AuthorNotified, result.ReportersNotified)),
            DecisionOutcome.NotFound => TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound),
            DecisionOutcome.NotInState => TypedResults.Problem(
                detail: "The entry is not in a state this action starts from: it was decided meanwhile, or withdrawn.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.Conflict,
                extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["editorDisplayName"] = null }),
            _ => throw new InvalidOperationException($"Unknown outcome {result.Outcome} of a moderation action."),
        };
    }

    /// <summary>The field errors of a body, keyed as the client sends the fields, with the action and the reason as one paragraph.</summary>
    internal static (Dictionary<string, string[]> Errors, ModerationActionKind? Action, string? Reason) Read(DecisionBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        ModerationActionKind? action = null;
        if (string.IsNullOrEmpty(body.Action))
        {
            errors[ActionField] = ["Required."];
        }
        else if (Actions.TryGetValue(body.Action, out var known))
        {
            action = known;
        }
        else
        {
            errors[ActionField] = [$"One of {string.Join(", ", Actions.Keys)}."];
        }

        // One paragraph of the e-mail and of the log, as the reason of a rejected product request (SPEC §8.29).
        var reason = WhiteSpace().Replace(body.Reason ?? string.Empty, " ").Trim();
        if (action == ModerationActionKind.BeginReview)
        {
            if (reason.Length > 0)
            {
                errors[ReasonField] = ["Beginning a review has no reason."];
            }

            return (errors, action, null);
        }

        if (reason.Length == 0)
        {
            errors[ReasonField] = ["Required."];
        }
        else if (reason.Length > ModerationAction.ReasonMaxLength)
        {
            errors[ReasonField] = [$"At most {ModerationAction.ReasonMaxLength} characters."];
        }
        else if (reason.Any(char.IsControl))
        {
            // What is left after the white space: a U+0000 never reaches PostgreSQL or an e-mail.
            errors[ReasonField] = ["No control characters."];
        }

        return (errors, action, reason);
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpace();
}

/// <param name="Action">One of <c>beginReview</c>, <c>keep</c>, <c>restrict</c>, <c>withdraw</c>, <c>reinstate</c>.</param>
/// <param name="Reason">Required for every action but <c>beginReview</c>: 1 – 2 000 characters as one paragraph (SPEC §7.2).</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record DecisionBody(string? Action, string? Reason);

/// <summary>The answer of an action (SPEC §8.34).</summary>
/// <param name="State">The entry's state now.</param>
/// <param name="AuthorNotified"><c>false</c> when the author's e-mail could not be sent or the entry has no author.</param>
/// <param name="ReportersNotified"><c>false</c> when at least one reporter's e-mail could not be sent.</param>
internal sealed record DecisionResponse(string State, bool AuthorNotified, bool ReportersNotified);
