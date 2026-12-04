// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Modules.Platform.Settings;

/// <summary>The settings of the whole application the client takes from the server (SPEC §8.17).</summary>
/// <param name="TimeZone">
/// 🔧 <c>App:TimeZone</c> as an IANA name (<c>Europe/Berlin</c>): the zone of every calendar day the
/// API names or checks, in which the client shows the day of a date of the server (TD-108, S8-07).
/// </param>
internal sealed record AppSettingsResponse(string TimeZone);

/// <summary>
/// <c>GET /api/v1/settings</c> (SPEC §8.17; S8-07, TD-108): the application's 🔧 time zone, so the
/// client shows a date of the server on the day the server counts — the day of the export, the
/// staleness of an entry, the expiry of a share link —, wherever the browser is. Open to everyone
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
              .WithSummary("Reads the settings of the application: its time zone")
              .WithDescription(
                  "200 { timeZone }: App:TimeZone as an IANA name, the zone of every calendar day the API names or checks. " +
                  "Open to everyone and cacheable for an hour; the client loads it once before a page that shows a date of the server.")
              .Produces<AppSettingsResponse>(StatusCodes.Status200OK);
        return routes;
    }

    private static AppSettingsResponse Handle(AppTimeZone timeZone, HttpContext context)
    {
        context.Response.Headers.CacheControl = CacheControl;
        return new AppSettingsResponse(IanaNameOf(timeZone.Zone));
    }

    /// <summary>
    /// The zone's IANA name, which the browser's <c>Intl.DateTimeFormat</c> needs. On Linux (the
    /// image) the id is one already; a Windows id, possible on a developer's machine, is converted.
    /// </summary>
    internal static string IanaNameOf(TimeZoneInfo zone) =>
        zone.HasIanaId || !TimeZoneInfo.TryConvertWindowsIdToIanaId(zone.Id, out var iana) ? zone.Id : iana;
}
