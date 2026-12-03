// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Linq.Expressions;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Search;

/// <summary>
/// Which entries the public directory shows (owner decision S7-25 3 (a)): a reported entry stays
/// visible while it is flagged or under review — a report alone hides nothing (PRD §7, „Recht auf
/// Gegendarstellung statt Löschung“) —, a restricted or withdrawn one is hidden. The one place that
/// says so; the moderation of step 7 revisits it with its state transitions (MOD-01).
/// </summary>
internal static class EntryVisibility
{
    /// <summary>The states of a visible entry.</summary>
    public static IReadOnlyList<EntryState> VisibleStates { get; } =
        [EntryState.Published, EntryState.Flagged, EntryState.UnderReview];

    /// <summary>
    /// <see cref="VisibleStates"/> as a query condition. Written out instead of <c>Contains</c>,
    /// because the state is stored by name and the comparison should stay a plain SQL condition.
    /// </summary>
    public static Expression<Func<PublishedEntry, bool>> IsVisible { get; } = entry =>
        entry.CurrentVersionId != null
        && (entry.State == EntryState.Published
            || entry.State == EntryState.Flagged
            || entry.State == EntryState.UnderReview);
}
