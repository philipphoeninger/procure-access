// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// The settings of the directory's entry reads (S7-27), from the section <see cref="SectionName"/>:
/// <c>StaleAfterMonths</c> 🔧 18 (SPEC SD7, R-ENT-07) — an entry whose current version was
/// published longer ago carries the staleness note. Never hard-code it (CLAUDE §6.6); a missing or
/// unusable value stops the start.
/// </summary>
internal sealed record DirectoryEntrySettings(int StaleAfterMonths)
{
    public const string SectionName = "Directory:Entries";

    public const int HighestStaleAfterMonths = 120;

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

        return new DirectoryEntrySettings(months);
    }
}
