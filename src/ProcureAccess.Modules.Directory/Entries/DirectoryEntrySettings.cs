// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Platform.Contracts.Configuration;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// The settings of the directory's entry reads (S7-27), from the section <see cref="SectionName"/>:
/// <c>StaleAfterMonths</c> 🔧 18 (SPEC SD7, R-ENT-07) — an entry whose current version was
/// published longer ago carries the staleness note — and <c>CacheAge</c> 🔧 <c>00:05:00</c> (owner
/// decision O-S8-4, TD-106) — how long a browser or a shared cache may answer the public product
/// page, its entries and the entry detail without asking, and so how late a withdrawal or a
/// content purge can reach an anonymous reader. Never hard-code them (CLAUDE §6.6); a missing or
/// unusable value stops the start.
/// </summary>
internal sealed record DirectoryEntrySettings(int StaleAfterMonths, TimeSpan CacheAge)
{
    public const string SectionName = "Directory:Entries";

    public const int HighestStaleAfterMonths = 120;

    /// <summary>The cache age of the search (<c>DirectoryJsonAnswer.SearchCacheAge</c>): an entry is never cached longer than the list that leads to it.</summary>
    public static readonly TimeSpan HighestCacheAge = TimeSpan.FromHours(1);

    public static DirectoryEntrySettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var setting = $"{SectionName}:{nameof(StaleAfterMonths)}";
        if (!int.TryParse(configuration[setting], NumberStyles.None, CultureInfo.InvariantCulture, out var months)
            || months is not (>= 1 and <= HighestStaleAfterMonths))
        {
            throw new InvalidOperationException(
                $"The setting '{setting}' must be a whole number of months from 1 to {HighestStaleAfterMonths}.");
        }

        var cacheSetting = $"{SectionName}:{nameof(CacheAge)}";
        var cacheAge = DurationSetting.Read(configuration[cacheSetting], cacheSetting, zeroAllowed: true);
        if (cacheAge > HighestCacheAge || cacheAge.Ticks % TimeSpan.TicksPerSecond != 0)
        {
            throw new InvalidOperationException(
                $"The setting '{cacheSetting}' must be whole seconds from 00:00:00 to 01:00:00; it is '{configuration[cacheSetting]}'.");
        }

        return new DirectoryEntrySettings(months, cacheAge);
    }
}
