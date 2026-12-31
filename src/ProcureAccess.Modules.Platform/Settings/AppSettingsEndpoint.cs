// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Modules.Platform.Settings;

/// <summary>The settings of the whole application the client takes from the server (SPEC §8.17, §8.39).</summary>
/// <param name="TimeZone">
/// 🔧 <c>App:TimeZone</c> as an IANA name (<c>Europe/Berlin</c>): the zone of every calendar day the
/// API names or checks, in which the client shows the day of a date of the server (TD-108, S8-07).
/// </param>
/// <param name="AdviceUrl">🔧 <c>Contact:Advice</c>: the target of the advice note on S40 and S32; null while empty (R-ADV-01, S9-20).</param>
/// <param name="ExternalDirectories">🔧 <c>ExternalDirectories</c>: the list of S84; empty while none is configured (R-EXT-01, S9-20).</param>
internal sealed record AppSettingsResponse(string TimeZone, string? AdviceUrl, IReadOnlyList<ExternalDirectory> ExternalDirectories);

/// <summary>
/// <c>GET /api/v1/settings</c> (SPEC §8.17; S8-07, TD-108): the application's 🔧 time zone, so the
/// client shows a date of the server on the day the server counts — the day of the export, the
/// staleness of an entry, the expiry of a share link —, wherever the browser is; since S9-20 also the
/// advice address and the external product directories (<see cref="ExternalLinkSettings"/>). Open to everyone
/// (the directory is public), no rate limit, like the catalog reads. Cacheable: the value changes
/// only with a deployment, so an anonymous answer may be kept for an hour (<see cref="CacheControl"/>);
/// a signed-in answer leaves with <c>no-cache,no-store</c> from the cookie handler (ARCHITECTURE §9.6).
/// </summary>
internal static class AppSettingsEndpoint
{
    public const string Path = "/settings";

    /// <summary><c>Cache-Control</c> of the answer: an hour, like the cacheable catalog and directory answers.</summary>
    public const string CacheControl = "public, max-age=3600, must-revalidate";

    public static IEndpointRouteBuilder Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet(Path, Handle)
              .AllowAnonymous()
              .WithTags("Settings")
              .WithName("GetAppSettings")
              .WithSummary("Reads the settings of the application: its time zone, the advice address and the external product directories")
              .WithDescription(
                  "200 { timeZone, adviceUrl, externalDirectories }: App:TimeZone as an IANA name, the zone of every calendar day the API names or checks; " +
                  "Contact:Advice, an https or mailto address or null; ExternalDirectories, a list of { name, url, description }. " +
                  "Open to everyone and cacheable for an hour; the client loads it once before a page that shows a date of the server.")
              .Produces<AppSettingsResponse>(StatusCodes.Status200OK);
        return routes;
    }

    private static AppSettingsResponse Handle(AppTimeZone timeZone, ExternalLinkSettings links, HttpContext context)
    {
        context.Response.Headers.CacheControl = CacheControl;
        return new AppSettingsResponse(IanaNameOf(timeZone.Zone), links.AdviceUrl, links.Directories);
    }

    /// <summary>
    /// The zone's IANA name, which the browser's <c>Intl.DateTimeFormat</c> needs. On Linux (the
    /// image) the id is one already; a Windows id, possible on a developer's machine, is converted.
    /// </summary>
    internal static string IanaNameOf(TimeZoneInfo zone) =>
        zone.HasIanaId || !TimeZoneInfo.TryConvertWindowsIdToIanaId(zone.Id, out var iana) ? zone.Id : iana;
}
