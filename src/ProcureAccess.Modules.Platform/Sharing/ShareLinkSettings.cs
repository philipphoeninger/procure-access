// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;

namespace ProcureAccess.Modules.Platform.Sharing;

/// <summary>
/// 🔧 <c>ShareLinks:*</c> (SPEC SD15, SD23; ARCHITECTURE C81): how far ahead an expiry date may lie
/// and the date S15 offers first (owner decisions S5-23 2a, S5-24 1a). Read once at the start; a
/// missing or impossible value stops it. The dates are days of 🔧 <c>App:TimeZone</c>
/// (<c>AppTimeZone</c>, S7-16), which replaced <c>ShareLinks:TimeZone</c>.
/// </summary>
/// <param name="MaxExpiryMonths">The latest expiry date is today plus this many months (SD15: 12, one year).</param>
/// <param name="DefaultExpiryDays">The date S15 offers is today plus this many days (SD15: 90).</param>
internal sealed record ShareLinkSettings(int MaxExpiryMonths, int DefaultExpiryDays)
{
    public const string SectionName = "ShareLinks";

    /// <summary>The fewest days a month has: a default within this many days per month always lies inside the window.</summary>
    private const int ShortestMonthDays = 28;

    public static ShareLinkSettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var section = configuration.GetSection(SectionName);
        var months = section.GetValue<int?>(nameof(MaxExpiryMonths));
        if (months is not > 0)
        {
            throw new InvalidOperationException(
                $"{SectionName}:{nameof(MaxExpiryMonths)} must be greater than 0 (SPEC SD15: 12).");
        }

        var defaultDays = section.GetValue<int?>(nameof(DefaultExpiryDays));
        if (defaultDays is not > 0 || defaultDays > months.Value * ShortestMonthDays)
        {
            throw new InvalidOperationException(
                $"{SectionName}:{nameof(DefaultExpiryDays)} must be greater than 0 and at most " +
                $"{months.Value * ShortestMonthDays} days, so it lies within {nameof(MaxExpiryMonths)} (SPEC SD15: 90).");
        }

        return new ShareLinkSettings(months.Value, defaultDays.Value);
    }
}
