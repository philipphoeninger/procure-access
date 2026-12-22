// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace ProcureAccess.Modules.Directory.VendorPublications;

/// <summary>
/// The setting of the vendor publication (S9-06, TD-122; owner decision O-S9-4), from the section
/// <see cref="SectionName"/>: <c>MaxTestEvidences</c> 🔧 — how many test evidences one body may
/// carry (SPEC §7.2; default 20). Evidences of the kinds „other“ and „own“ are not bounded by the
/// catalog, so without it only the size of the request would bound them. The client reads the
/// value from <c>GET /api/v1/directory/vendor-publications/settings</c> and offers no further
/// evidence at the limit. Never hard-code it (CLAUDE §6.6); a missing or unusable value stops the
/// start.
/// </summary>
internal sealed record VendorPublicationSettings(int MaxTestEvidences)
{
    public const string SectionName = "Directory:VendorPublication";

    public static VendorPublicationSettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var setting = $"{SectionName}:{nameof(MaxTestEvidences)}";
        if (!int.TryParse(configuration[setting], NumberStyles.None, CultureInfo.InvariantCulture, out var max) || max < 1)
        {
            throw new InvalidOperationException(
                $"The setting '{setting}' must be a whole number of at least 1: the most test evidences of one vendor publication.");
        }

        return new VendorPublicationSettings(max);
    }
}
