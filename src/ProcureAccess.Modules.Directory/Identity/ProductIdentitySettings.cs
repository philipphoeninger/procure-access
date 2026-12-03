// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace ProcureAccess.Modules.Directory.Identity;

/// <summary>
/// The settings of the product identity resolver (S7-23; PUB-07), read from the section
/// <see cref="SectionName"/>: <c>NameSimilarity</c> 🔧 0.3, from which trigram similarity of the
/// names a stored product is offered, and <c>MaxMatches</c> 🔧 10, how many are offered at most.
/// Never hard-code them (CLAUDE §6.6); a missing or unusable value stops the start.
/// </summary>
/// <remarks>
/// <b>Why not below 0.3.</b> The trigram index answers PostgreSQL's <c>%</c> comparison, which
/// uses the server setting <c>pg_trgm.similarity_threshold</c> (default 0.3). The resolver asks the
/// index with <c>%</c> and then applies <see cref="NameSimilarity"/>, so a value below the server's
/// would silently have no effect. A server whose setting was raised above this value loses matches
/// (docs/TECHNICAL.md §4.3).
/// </remarks>
internal sealed record ProductIdentitySettings(double NameSimilarity, int MaxMatches)
{
    public const string SectionName = "Directory:Identity";

    /// <summary>The default of <c>pg_trgm.similarity_threshold</c>, below which the index filters.</summary>
    public const double LowestNameSimilarity = 0.3;

    public const int HighestMaxMatches = 50;

    public static ProductIdentitySettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var section = configuration.GetSection(SectionName);

        var similaritySetting = $"{SectionName}:{nameof(NameSimilarity)}";
        if (!double.TryParse(section[nameof(NameSimilarity)], NumberStyles.Float, CultureInfo.InvariantCulture, out var similarity)
            || similarity is not (>= LowestNameSimilarity and <= 1))
        {
            throw new InvalidOperationException(
                $"The setting '{similaritySetting}' must be a number from {LowestNameSimilarity.ToString(CultureInfo.InvariantCulture)} to 1.");
        }

        var maxSetting = $"{SectionName}:{nameof(MaxMatches)}";
        if (!int.TryParse(section[nameof(MaxMatches)], NumberStyles.None, CultureInfo.InvariantCulture, out var max)
            || max is not (>= 1 and <= HighestMaxMatches))
        {
            throw new InvalidOperationException($"The setting '{maxSetting}' must be a whole number from 1 to {HighestMaxMatches}.");
        }

        return new ProductIdentitySettings(similarity, max);
    }
}
