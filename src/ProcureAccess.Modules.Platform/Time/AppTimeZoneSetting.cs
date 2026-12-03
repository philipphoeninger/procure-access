// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Modules.Platform.Time;

/// <summary>
/// Reads 🔧 <c>App:TimeZone</c> once at the start (owner decision O-S7-9, S7-16): a missing value or a
/// zone the system does not know stops it, and so does one of the two settings it replaced, still set
/// — <c>ShareLinks:TimeZone</c> (S5-23) and <c>Workspace:TimeZone</c> (S6-15). Those are not read as a
/// fallback (owner, 2026-12-03): a deployment that still sets one learns at the start that its value
/// would be ignored, not later from a wrong date.
/// </summary>
internal static class AppTimeZoneSetting
{
    /// <summary>The settings <see cref="AppTimeZone.Setting"/> replaced.</summary>
    internal static readonly string[] ReplacedSettings = ["ShareLinks:TimeZone", "Workspace:TimeZone"];

    public static AppTimeZone From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        foreach (var replaced in ReplacedSettings)
        {
            if (configuration[replaced] is not null)
            {
                throw new InvalidOperationException(
                    $"{replaced} is no longer read: the one time zone of the application is {AppTimeZone.Setting} " +
                    $"(Europe/Berlin). Remove {replaced} (environment variable {EnvironmentNameOf(replaced)}) and set " +
                    $"{AppTimeZone.Setting} instead if the zone must differ.");
            }
        }

        var zoneId = configuration[AppTimeZone.Setting];
        if (string.IsNullOrWhiteSpace(zoneId))
        {
            throw new InvalidOperationException($"{AppTimeZone.Setting} is required (Europe/Berlin).");
        }

        try
        {
            return new AppTimeZone(TimeZoneInfo.FindSystemTimeZoneById(zoneId));
        }
        catch (TimeZoneNotFoundException ex)
        {
            throw new InvalidOperationException(
                $"{AppTimeZone.Setting} '{zoneId}' is not a time zone of this system (is tzdata installed?).", ex);
        }
    }

    private static string EnvironmentNameOf(string setting) => setting.Replace(":", "__", StringComparison.Ordinal);
}
