// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Contribution;

/// <summary>
/// The setting of the experience report (S8-13), from the section <see cref="SectionName"/>:
/// <c>ConsentTextVersion</c> 🔧 — the name of the wording of <c>contribute.report.consent</c> ⚖️
/// that S51 shows now. A report is stored only with this version (owner decision S8-13 3 (a)): a
/// tab that still shows an older wording cannot record consent to a text nobody is shown any
/// more. Whoever changes the wording changes this value and the client's constant together.
/// Never hard-code it (CLAUDE §6.6); a missing or unusable value stops the start.
/// </summary>
internal sealed record ContributionSettings(string ConsentTextVersion)
{
    public const string SectionName = "Directory:Contribution";

    public static ContributionSettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var setting = $"{SectionName}:{nameof(ConsentTextVersion)}";
        var version = configuration[setting];
        if (string.IsNullOrWhiteSpace(version)
            || version != version.Trim()
            || version.Length > ExperienceReport.ConsentTextVersionMaxLength)
        {
            throw new InvalidOperationException(
                $"The setting '{setting}' must name the version of the consent text: 1 to " +
                $"{ExperienceReport.ConsentTextVersionMaxLength} characters without white space at the ends.");
        }

        return new ContributionSettings(version);
    }
}
