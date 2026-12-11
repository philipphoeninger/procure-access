// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// One action of the platform's administration on the product identities (SPEC R-ADM-02 „every
/// action is logged with user and timestamp“; owner decision O-S8-5 (a) of 2026-12-10; S8-22a):
/// who did what, and when. A row is written in the same save as the action it records, so there
/// is no action without its row and no row without its action.
/// </summary>
/// <remarks>
/// <para><b>Append-only.</b> <c>DirectoryImmutabilityInterceptor</c> refuses a save that changes
/// or deletes a row. No endpoint reads the log; an operator reads it in the database
/// (<c>docs/TECHNICAL.md</c>).</para>
/// <para><b>Not public, and it names an account</b> — the administrator, never the requester or a
/// contributor profile: it says nothing about who wrote which statement (PRV-04). No foreign key
/// to the account, the request or the products: the row stays what it was when the action
/// happened (ADR-014 for the account).</para>
/// <para>Role grants and revokes are not here: they stay in the console log until step 7
/// (TECH_DEBT TD-43).</para>
/// </remarks>
internal sealed class AdministrationLogEntry
{
    /// <summary>Longest reason of a rejection (owner decision S8-22 6).</summary>
    public const int ReasonMaxLength = 1000;

    private AdministrationLogEntry()
    {
    }

    public Guid Id { get; private set; }

    public AdministrationAction Action { get; private set; }

    /// <summary>The account of the PlatformAdmin who acted.</summary>
    public string PerformedByUserId { get; private set; } = null!;

    /// <summary>From <see cref="TimeProvider"/>.</summary>
    public DateTimeOffset PerformedAt { get; private set; }

    /// <summary>The request that was accepted or rejected.</summary>
    public Guid? ProductIdentityRequestId { get; private set; }

    /// <summary>The product an accepted request created, or the duplicate that was merged.</summary>
    public Guid? SoftwareProductId { get; private set; }

    /// <summary>The product a duplicate was merged into (<see cref="AdministrationAction.ProductMerged"/>).</summary>
    public Guid? TargetSoftwareProductId { get; private set; }

    /// <summary>The reason of a rejection, as it was sent to the requester.</summary>
    public string? Reason { get; private set; }

    /// <summary>A request was accepted and <paramref name="softwareProductId"/> created for it.</summary>
    public static AdministrationLogEntry RequestAccepted(
        Guid requestId, Guid softwareProductId, string performedByUserId, DateTimeOffset performedAt)
    {
        var entry = New(AdministrationAction.ProductRequestAccepted, performedByUserId, performedAt);
        entry.ProductIdentityRequestId = requestId;
        entry.SoftwareProductId = softwareProductId;
        return entry;
    }

    /// <summary>A request was rejected with <paramref name="reason"/>.</summary>
    public static AdministrationLogEntry RequestRejected(
        Guid requestId, string reason, string performedByUserId, DateTimeOffset performedAt)
    {
        var entry = New(AdministrationAction.ProductRequestRejected, performedByUserId, performedAt);
        entry.ProductIdentityRequestId = requestId;
        entry.Reason = Text.Required(reason, ReasonMaxLength, nameof(reason));
        return entry;
    }

    /// <summary>The duplicate <paramref name="softwareProductId"/> was merged into <paramref name="targetSoftwareProductId"/> (S8-22b).</summary>
    public static AdministrationLogEntry ProductMerged(
        Guid softwareProductId, Guid targetSoftwareProductId, string performedByUserId, DateTimeOffset performedAt)
    {
        if (softwareProductId == targetSoftwareProductId)
        {
            throw new ArgumentException("A product is not merged into itself.", nameof(targetSoftwareProductId));
        }

        var entry = New(AdministrationAction.ProductMerged, performedByUserId, performedAt);
        entry.SoftwareProductId = softwareProductId;
        entry.TargetSoftwareProductId = targetSoftwareProductId;
        return entry;
    }

    private static AdministrationLogEntry New(AdministrationAction action, string performedByUserId, DateTimeOffset performedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(performedByUserId);
        return new AdministrationLogEntry
        {
            Id = Guid.NewGuid(),
            Action = action,
            PerformedByUserId = performedByUserId,
            PerformedAt = performedAt,
        };
    }
}

/// <summary>What the administration did. Stored by name; a name is never changed.</summary>
internal enum AdministrationAction
{
    /// <summary>A product request was accepted and its product created.</summary>
    ProductRequestAccepted,

    /// <summary>A product request was rejected with a reason.</summary>
    ProductRequestRejected,

    /// <summary>A duplicate product was merged into its target (S8-22b).</summary>
    ProductMerged,
}
