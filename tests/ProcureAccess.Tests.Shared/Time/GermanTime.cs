// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Tests.Shared.Time;

/// <summary>
/// The day of 🔧 <c>App:TimeZone</c> as <c>appsettings.json</c> sets it, Europe/Berlin (owner decision
/// O-S7-9, S7-16), for tests that check a date the API names.
/// </summary>
public static class GermanTime
{
    /// <summary>The application's zone as the API registers it.</summary>
    public static readonly AppTimeZone Zone = new(TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin"));

    /// <summary>The German day of <paramref name="moment"/>.</summary>
    public static DateOnly DayOf(DateTimeOffset moment) => Zone.DayOf(moment);

    /// <summary>
    /// 0:30 German time of the first German day that starts after <paramref name="now"/>: the UTC day is
    /// still the day before then (22:30 or 23:30 UTC), so a date counted in UTC would be one day short.
    /// For a fake clock, which never goes back.
    /// </summary>
    public static DateTimeOffset HalfPastMidnightAfter(DateTimeOffset now) =>
        Zone.StartOf(DayOf(now).AddDays(1)).AddMinutes(30);
}
