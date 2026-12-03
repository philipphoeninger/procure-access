// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// How old a published version is, in calendar days of the application's time zone (SPEC R-ENT-07,
/// SD7; DIR-03): the staleness note <c>directory.entry.stale</c> names the months and appears once
/// the version is older than the 🔧 threshold. Age never orders or filters anything (C82).
/// </summary>
internal static class EntryAge
{
    /// <summary>
    /// The full months from <paramref name="published"/> to <paramref name="today"/>; 0 for a day in
    /// the future. A month is full on the day <see cref="DateOnly.AddMonths"/> names — the last day
    /// of a shorter month for a publication on the 31st —, the same rule as <see cref="IsStale"/>,
    /// so a stale entry never shows fewer months than the threshold.
    /// </summary>
    public static int Months(DateOnly published, DateOnly today)
    {
        var months = Math.Max(((today.Year - published.Year) * 12) + today.Month - published.Month, 0);
        while (months > 0 && published.AddMonths(months) > today)
        {
            months--;
        }

        return months;
    }

    /// <summary>
    /// Older than <paramref name="staleAfterMonths"/>: on the day that many months after the
    /// publication the version is not yet stale, on the next day it is.
    /// </summary>
    public static bool IsStale(DateOnly published, DateOnly today, int staleAfterMonths) =>
        today > published.AddMonths(staleAfterMonths);
}
