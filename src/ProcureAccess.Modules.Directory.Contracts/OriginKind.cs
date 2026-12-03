// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>The write path an entry came from (ARCHITECTURE §4.4 – §4.6, §5.5). Stored by name.</summary>
public enum OriginKind
{
    /// <summary>Flow B: published from a procurement project; a test-result entry of Kanal 2.</summary>
    WorkspacePublication,

    /// <summary>Flow D: an experience report without a workspace; Kanal 2, no test status.</summary>
    DirectContribution,

    /// <summary>Flow E: published by a vendor or auditor; the only origin of Kanal 1.</summary>
    VendorPublication,
}
