// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The two channels of the directory (ARCHITECTURE §5.5; CLAUDE.md §8): they are shown alike and
/// never merged. Stored by name.
/// </summary>
internal enum Channel
{
    /// <summary>Kanal 1, „Angaben der Anbieterseite“: only through Flow E.</summary>
    VendorOrAuditor,

    /// <summary>Kanal 2, „Unabhängige Angaben“: Flows B and D.</summary>
    Independent,
}
