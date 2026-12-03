// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Catalog.Domain;

/// <summary>
/// One criterion that replaces <see cref="Criterion"/> in a later release (ARCHITECTURE §5.1;
/// owner decision O-S7-10): a rename has one row, a split one row per part. Created only by
/// <see cref="Domain.Criterion"/>; a stored row never changes (CAT-05).
/// </summary>
/// <remarks>
/// The successor is named by its key, not by a foreign key, as in <see cref="Criterion.Key"/>
/// matching across releases (ADR-002). The import writes the rows: the successor is the criterion
/// of the new release whose file lists this one in <c>supersedes</c>.
/// </remarks>
internal sealed class CriterionSuccessor
{
    private CriterionSuccessor()
    {
    }

    internal CriterionSuccessor(Criterion criterion, string successorKey)
    {
        Criterion = criterion;
        SuccessorKey = successorKey;
    }

    public int CriterionId { get; private set; }

    public Criterion Criterion { get; private set; } = null!;

    public string SuccessorKey { get; private set; } = null!;
}
