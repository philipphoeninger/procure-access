// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;

namespace ProcureAccess.Modules.Catalog.Domain;

/// <summary>
/// Stable identity of a criterion across releases (ARCHITECTURE §5.1). Its content lives in
/// <see cref="CriterionRevision"/>; releases are matched by <see cref="Key"/> (ADR-002).
/// </summary>
/// <remarks>
/// A procedure criterion („Geprüft nach …“, <see cref="CriterionKind.TestProcedure"/>) names its
/// <see cref="TestType"/>; a requirement criterion never does (ARCHITECTURE §5.1, C30; also a CHECK
/// constraint). Key, kind and test type never change: cross-release matching depends on them.
/// </remarks>
internal sealed class Criterion : CatalogEntity
{
    public const int KeyMaxLength = 64;
    public const int CategoryMaxLength = 128;

    private readonly List<CriterionSuccessor> _successors = [];

    private Criterion()
    {
    }

    /// <summary>
    /// Stable key (owner, S3-15 decision 1a): the EN 301 549 number as Kriterienkatalog Teil A/B
    /// writes it (<c>11.1.3.1c</c>), a PDF/UA-1 clause with a hyphen (<c>UA1-7.10</c>) or
    /// <c>PROC-&lt;testTypeKey&gt;</c>. The release folder validation enforces it; it is the file name
    /// in <c>catalog/releases/&lt;version&gt;/criteria/</c>.
    /// </summary>
    public string Key { get; private set; } = null!;

    public CriterionKind Kind { get; private set; }

    public string? Category { get; private set; }

    /// <summary>
    /// The criteria that replace this one in a later release (CAT-03, CAT-22): none, one (a rename
    /// or one part of a merge) or several (a split; owner decision O-S7-10).
    /// </summary>
    public IReadOnlyCollection<CriterionSuccessor> Successors => _successors;

    /// <summary>The keys of <see cref="Successors"/>.</summary>
    public IEnumerable<string> SuccessorKeys => _successors.Select(s => s.SuccessorKey);

    /// <summary>Set exactly for <see cref="CriterionKind.TestProcedure"/>.</summary>
    public int? TestTypeId { get; private set; }

    public TestType? TestType { get; private set; }

    /// <summary>
    /// Creates a criterion. <paramref name="testType"/> is required for
    /// <see cref="CriterionKind.TestProcedure"/> and not allowed for
    /// <see cref="CriterionKind.Requirement"/>. <paramref name="supersededByKeys"/> names its
    /// successors when they are known at once (fixtures; the import names them later).
    /// </summary>
    public static Criterion Create(
        string key,
        CriterionKind kind,
        string? category = null,
        IReadOnlyCollection<string>? supersededByKeys = null,
        TestType? testType = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown criterion kind.");
        }

        if ((kind == CriterionKind.TestProcedure) != (testType is not null))
        {
            throw new ArgumentException(
                $"A test type is required for a procedure criterion and not allowed for a requirement ('{key}').",
                nameof(testType));
        }

        var criterion = new Criterion
        {
            Key = key,
            Kind = kind,
            Category = category,
            TestType = testType,
        };
        if (supersededByKeys is { Count: > 0 })
        {
            criterion.MarkSupersededBy(supersededByKeys);
        }

        return criterion;
    }

    /// <summary>
    /// Names the criteria that replace this one (CAT-03): set once and all together, when
    /// <c>catalog import</c> stores the release whose criteria list this key in <c>supersedes</c>
    /// (owner, S3-16 decision 4; several for a split, O-S7-10). Repeating the same keys does
    /// nothing; other keys throw <see cref="PublishedCatalogChangeException"/>, because releases
    /// already point to the stored ones.
    /// </summary>
    /// <remarks>
    /// A stored criterion must be loaded with its <see cref="Successors"/> (<c>Include</c>), as the
    /// importer does: without them this method cannot see that it has some.
    /// </remarks>
    public void MarkSupersededBy(IReadOnlyCollection<string> successorKeys)
    {
        ArgumentNullException.ThrowIfNull(successorKeys);
        if (successorKeys.Count == 0)
        {
            throw new ArgumentException($"Criterion '{Key}' needs at least one successor.", nameof(successorKeys));
        }

        var keys = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var successorKey in successorKeys)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(successorKey, nameof(successorKeys));
            if (successorKey == Key)
            {
                throw new ArgumentException($"Criterion '{Key}' cannot supersede itself.", nameof(successorKeys));
            }

            keys.Add(successorKey);
        }

        if (_successors.Count == 0)
        {
            _successors.AddRange(keys.Select(k => new CriterionSuccessor(this, k)));
        }
        else if (!keys.SetEquals(SuccessorKeys))
        {
            throw new PublishedCatalogChangeException(
                $"Criterion '{Key}' is already superseded by {Quoted(SuccessorKeys.Order(StringComparer.Ordinal))} and cannot be superseded by {Quoted(keys)}.");
        }

        static string Quoted(IEnumerable<string> names) => string.Join(", ", names.Select(n => $"'{n}'"));
    }
}
