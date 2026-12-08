// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The stable identity of one published statement about a product (ARCHITECTURE §5.5, C42): its
/// product, channel, origin, contributor profile and state. What is published lives in its
/// immutable <see cref="PublishedEntryVersion"/>s; <see cref="CurrentVersionId"/> selects the one
/// the directory shows. Reports, counter-statements, moderation and the entry's address refer to
/// this row, so they survive a republication.
/// </summary>
/// <remarks>
/// <para><b>Pseudonymity (PRV-03).</b> The entry has <b>no <c>OrganizationId</c></b>: its provenance
/// is the contributor profile and the origin kind only. <see cref="SourceCandidateProductId"/>
/// leads, in another context, to an organisation and is therefore never serialised.</para>
/// <para><b>Construction (PUB-01, ARC-07).</b> Only <c>PublishedEntryFactory</c> (S7-22) calls
/// <see cref="Create"/>; an architecture test lists the allowed call sites. The rules that span
/// entry and version (a definite test status for test-result origins, the consent of Flow E) are
/// the factory's; this type holds the one rule both of whose sides it knows: Kanal 1 exists only
/// with <see cref="OriginKind.VendorPublication"/> (PUB-10; also a CHECK constraint).</para>
/// <para><b>No keys across contexts (ADR-014).</b> <see cref="ContributorProfileId"/> names a row of
/// IdentityAccess and <see cref="SourceCandidateProductId"/> one of Workspace: ids without a
/// constraint.</para>
/// </remarks>
internal sealed class PublishedEntry
{
    private PublishedEntry()
    {
    }

    /// <summary>Random, so the identifier in the public address says nothing about other entries.</summary>
    public Guid Id { get; private set; }

    public Guid SoftwareProductId { get; private set; }

    public Channel Channel { get; private set; }

    public OriginKind OriginKind { get; private set; }

    /// <summary>The pseudonym the entry was published under (IdentityAccess; no foreign key).</summary>
    public Guid ContributorProfileId { get; private set; }

    /// <summary>Republication keeps the state (C55); withdrawal changes it, never a version.</summary>
    public EntryState State { get; private set; }

    /// <summary>
    /// The version the directory shows; set with the first version (<see cref="ShowVersion"/>) and
    /// moved by every republication. Empty only between <see cref="Create"/> and the first version,
    /// never in a stored row the factory wrote.
    /// </summary>
    public Guid? CurrentVersionId { get; private set; }

    /// <summary>
    /// The candidate product a Flow B entry was published from (Workspace; no foreign key, owner
    /// decision S7-21 2 (a)). Private: never serialised (PRV-03). The Workspace clears it through a
    /// Directory contract when the candidate is removed (<see cref="ForgetSourceCandidate"/>).
    /// </summary>
    public Guid? SourceCandidateProductId { get; private set; }

    public DateTimeOffset FirstPublishedAt { get; private set; }

    /// <summary>
    /// When the entry was withdrawn; set exactly while <see cref="State"/> is
    /// <see cref="EntryState.Withdrawn"/> (a CHECK constraint says so too). Part of the tombstone
    /// (PRV-10) and the date „Meine Beiträge“ shows (SPEC R-CTR-05).
    /// </summary>
    public DateTimeOffset? WithdrawnAt { get; private set; }

    /// <summary>
    /// A new entry in the state <see cref="EntryState.Published"/>, still without a version.
    /// Throws when channel and origin do not belong together (PUB-10) or when a source candidate
    /// is named for an origin other than <see cref="OriginKind.WorkspacePublication"/>.
    /// </summary>
    public static PublishedEntry Create(
        SoftwareProduct product,
        Channel channel,
        OriginKind originKind,
        Guid contributorProfileId,
        DateTimeOffset firstPublishedAt,
        Guid? sourceCandidateProductId = null)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (!Enum.IsDefined(channel))
        {
            throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unknown channel.");
        }

        if (!Enum.IsDefined(originKind))
        {
            throw new ArgumentOutOfRangeException(nameof(originKind), originKind, "Unknown origin kind.");
        }

        if ((channel == Channel.VendorOrAuditor) != (originKind == OriginKind.VendorPublication))
        {
            throw new ArgumentException(
                "Kanal 1 (VendorOrAuditor) exists only with the origin VendorPublication, and that origin only in Kanal 1.",
                nameof(channel));
        }

        if (contributorProfileId == Guid.Empty)
        {
            throw new ArgumentException("An entry needs a contributor profile.", nameof(contributorProfileId));
        }

        if (sourceCandidateProductId is not null
            && (originKind != OriginKind.WorkspacePublication || sourceCandidateProductId == Guid.Empty))
        {
            throw new ArgumentException(
                "Only a workspace publication names its candidate product.", nameof(sourceCandidateProductId));
        }

        return new PublishedEntry
        {
            Id = Guid.NewGuid(),
            SoftwareProductId = product.Id,
            Channel = channel,
            OriginKind = originKind,
            ContributorProfileId = contributorProfileId,
            State = EntryState.Published,
            SourceCandidateProductId = sourceCandidateProductId,
            FirstPublishedAt = firstPublishedAt,
        };
    }

    /// <summary>Makes <paramref name="version"/>, a version of this entry, the one the directory shows.</summary>
    public void ShowVersion(PublishedEntryVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        if (version.PublishedEntryId != Id)
        {
            throw new ArgumentException("The version belongs to another entry.", nameof(version));
        }

        CurrentVersionId = version.Id;
    }

    /// <summary>
    /// Withdraws the entry (ARCHITECTURE §5.5; SPEC R-PUB-08, R-CTR-06): from every other state —
    /// also a restricted one, whose moderation record stays — to <see cref="EntryState.Withdrawn"/>.
    /// Nothing leads back: a withdrawn entry is never republished (MOD-06), the next publication
    /// creates a new entry. No version changes; the personal content of an experience report is
    /// the withdrawal service's content purge (PRV-10). Throws for an entry that is withdrawn.
    /// </summary>
    public void Withdraw(DateTimeOffset withdrawnAt)
    {
        if (State == EntryState.Withdrawn)
        {
            throw new InvalidOperationException("The entry is withdrawn already.");
        }

        State = EntryState.Withdrawn;
        WithdrawnAt = withdrawnAt;
    }

    /// <summary>Drops the reference to the candidate product, when the Workspace removes it (ARCHITECTURE Y8).</summary>
    public void ForgetSourceCandidate() => SourceCandidateProductId = null;
}
