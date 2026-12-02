// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The published value of one requirement criterion in a version (ARCHITECTURE §5.5, C43): for a
/// test-result version one row per criterion in scope, <see cref="Fulfillment.Unknown"/> where
/// nothing was assessed — the rows are the scope; for an experience report only the assessed
/// criteria. Procedure criteria never get a row (CAT-17). No count and no ratio is stored anywhere
/// (SIG-05): the fulfilment counts are computed per request.
/// </summary>
/// <remarks>
/// Immutable with its version (PUB-13). The one change: <see cref="PurgeNote"/> inside a content
/// purge, for the assessments of an experience report (C56).
/// </remarks>
internal sealed class PublishedAssessment
{
    /// <summary>Longest note (SPEC §7.2).</summary>
    public const int EvidenceNoteMaxLength = 1000;

    private PublishedAssessment()
    {
    }

    internal PublishedAssessment(Guid versionId, int criterionRevisionId, Fulfillment fulfillment, string? evidenceNote)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(criterionRevisionId, 1);
        if (!Enum.IsDefined(fulfillment))
        {
            throw new ArgumentOutOfRangeException(nameof(fulfillment), fulfillment, "Unknown fulfilment.");
        }

        PublishedEntryVersionId = versionId;
        CriterionRevisionId = criterionRevisionId;
        Fulfillment = fulfillment;
        EvidenceNote = Text.Optional(evidenceNote, EvidenceNoteMaxLength, nameof(evidenceNote));
    }

    public Guid PublishedEntryVersionId { get; private set; }

    /// <summary>The criterion revision in the version's catalog release (catalog id, no foreign key).</summary>
    public int CriterionRevisionId { get; private set; }

    public Fulfillment Fulfillment { get; private set; }

    /// <summary>„Worauf stützt sich Ihre Einschätzung?“; <c>null</c> without a note and after a purge.</summary>
    public string? EvidenceNote { get; private set; }

    /// <summary>Removes the note; saved only inside a content purge (PRV-10).</summary>
    public void PurgeNote() => EvidenceNote = null;
}
