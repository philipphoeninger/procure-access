// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The state of a published entry (ARCHITECTURE §5.5). The transitions are those of SPEC FA-18
/// „States“ and nothing else (MOD-01): <see cref="PublishedEntry.Allows"/> lists them. Stored by
/// name. What each state shows to whom: <c>Search.EntryVisibility</c>.
/// </summary>
internal enum EntryState
{
    Published,
    Flagged,
    UnderReview,
    Restricted,
    Withdrawn,
}
