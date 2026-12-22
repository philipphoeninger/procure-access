// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.IdentityAccess.Session;

/// <summary>
/// Refuses the write of a tab whose session is no longer the browser's (ARCHITECTURE §9.1; SPEC
/// §8.8; SEC-07; S9-06, owner decision O-S9-4, #543). All tabs of a browser share the session
/// cookie, so a page loaded for one user would otherwise store its next change under the account
/// that signed in in another tab since.
/// </summary>
/// <remarks>
/// <para>The client sends the marker it last saw (<see cref="SessionCookieEvents.MarkerHeader"/>)
/// with every request. A signed-in, state-changing request whose marker differs from the one in the
/// session's ticket is answered 409 Problem Details of type
/// <see cref="ProblemTypes.SessionChanged"/> before anything else runs: no authorization, no rate
/// limit counted, no antiforgery check, no endpoint. The answer carries the session headers of the
/// cookie's session like any signed-in answer, so the tab learns the new marker and asks the probe
/// whose session it is.</para>
/// <para>What passes: a request without the header (a tab's first request, its own sign-in, a
/// client that is not the SPA), a request without a session (it is answered by its endpoint's own
/// rule, mostly 401), and every GET, HEAD, OPTIONS and TRACE — a read changes nothing, and the tab
/// ends the previous user's page with its answer (S8-05). The marker is compared whether or not
/// the user is the same: it names the session, not the user, and stays opaque.</para>
/// <para><b>The sign-out is never refused</b> (<see cref="EndsAnySessionMetadata"/>): „Abmelden“
/// must end the browser's session whichever tab asks. The client forgets its session also when
/// the request fails (R-AUTH-08), so a refused sign-out would leave the browser signed in behind
/// a page that says it is not — on a shared computer the worst outcome.</para>
/// <para>Add it directly after authentication (<c>UseIdentityAccessSessionMarker</c>).</para>
/// </remarks>
internal sealed class SessionMarkerMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (IsRefused(context))
        {
            await Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.SessionChanged,
                detail: "The session changed since this page was loaded: somebody signed in again in this browser. " +
                        "Nothing was changed. Ask GET /api/v1/auth/session who is signed in before sending the request again.")
                .ExecuteAsync(context);
            return;
        }

        await next(context);
    }

    private static bool IsRefused(HttpContext context)
    {
        var method = context.Request.Method;
        if (HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method) || HttpMethods.IsTrace(method))
        {
            return false;
        }

        if (context.GetEndpoint()?.Metadata.GetMetadata<EndsAnySessionMetadata>() is not null)
        {
            return false;
        }

        if (!context.Request.Headers.TryGetValue(SessionCookieEvents.MarkerHeader, out var sent)
            || sent.Count != 1
            || string.IsNullOrEmpty(sent[0]))
        {
            return false;
        }

        // The result of the authentication middleware; null or failed without a valid session.
        var ticket = context.Features.Get<IAuthenticateResultFeature>()?.AuthenticateResult;
        if (ticket is not { Succeeded: true, Properties: { } properties })
        {
            return false;
        }

        // A ticket from before the marker existed has none to compare with; it gets one with the
        // renewal of this request (SessionCookieEvents.SigningIn, S8-05).
        return properties.Items.TryGetValue(SessionCookieEvents.MarkerKey, out var marker)
               && !string.IsNullOrEmpty(marker)
               && !string.Equals(marker, sent[0], StringComparison.Ordinal);
    }
}

/// <summary>
/// Marks the sign-out, which ends the browser's session also for a tab that names an earlier one
/// (<see cref="SessionMarkerMiddleware"/>).
/// </summary>
internal sealed class EndsAnySessionMetadata;
