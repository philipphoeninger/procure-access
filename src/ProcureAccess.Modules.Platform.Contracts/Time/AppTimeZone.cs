// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Platform.Contracts.Time;

/// <summary>
/// The one time zone of the application, 🔧 <c>App:TimeZone</c> (<c>Europe/Berlin</c>; owner decision
/// O-S7-9, S7-16, TD-47): every calendar day the API names or checks is a day of this zone — the date
/// in the file names of the criteria export and of the personal data export, the date on the „Info“
/// sheet, the expiry days of share links and „today“ for the date of a test evidence. The Platform
/// module reads the setting at the start and registers one instance; the other modules take it from
/// the services. The moments stay UTC: only a day is counted in the zone.
/// </summary>
public sealed class AppTimeZone
{
    /// <summary>The setting's key.</summary>
    public const string Setting = "App:TimeZone";

    public AppTimeZone(TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        Zone = zone;
    }

    public TimeZoneInfo Zone { get; }

    /// <summary>The calendar day of <paramref name="moment"/> in <see cref="Zone"/>.</summary>
    public DateOnly DayOf(DateTimeOffset moment) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, Zone).DateTime);

    /// <summary>The start of <paramref name="day"/> in <see cref="Zone"/> (its midnight), as a UTC moment.</summary>
    /// <remarks>
    /// Midnight is never skipped or repeated in the zones of the DACH region (their clocks change at
    /// 2 and 3 a.m.).
    /// </remarks>
    public DateTimeOffset StartOf(DateOnly day)
    {
        var midnight = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(midnight, Zone), TimeSpan.Zero);
    }
}
