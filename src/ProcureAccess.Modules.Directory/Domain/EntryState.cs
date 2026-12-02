// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The state of a published entry (ARCHITECTURE §5.5):
/// <c>Published → Flagged → UnderReview → (Published | Restricted | Withdrawn)</c>. The transitions
/// come with the withdrawal (step 6) and the moderation (step 7, MOD-01). Stored by name.
/// </summary>
internal enum EntryState
{
    Published,
    Flagged,
    UnderReview,
    Restricted,
    Withdrawn,
}
