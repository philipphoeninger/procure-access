// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>Who stated the app types and use cases of a version (ARCHITECTURE C32). Stored by name.</summary>
internal enum ContextSource
{
    /// <summary>Flow B: copied from the selection of the project's criteria list.</summary>
    ProjectSelection,

    /// <summary>Flow E: „vom Anbieter angegeben“.</summary>
    VendorDeclared,

    /// <summary>Flow D: stated by the contributor of an experience report.</summary>
    ContributorDeclared,
}
