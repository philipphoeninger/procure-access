// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// A user's proposal to take a product into the directory (ARCHITECTURE §4.5, §5.5, ADR-005; SPEC
/// R-CTR-04, R-ADM-02; S8-13b): the way of Flow D to a product that is not listed, because an
/// experience report cannot create a product identity (PUB-03). A PlatformAdmin accepts or
/// rejects it on S81 (<see cref="Accept"/>, <see cref="Reject"/>; S8-22a).
/// </summary>
/// <remarks>
/// <para><b>Not public, and the one Directory row that names a user</b> (owner decision S8-13 2 (a)).
/// The requester is told by e-mail what became of the proposal, so the row keeps who asked —
/// the account, not a contributor profile: nothing of a request is ever published, and proposing
/// a product needs no pseudonym. The row is linked to no profile and no entry, so it says
/// nothing about who wrote which statement (PRV-04). No read of the directory returns it.</para>
/// <para><b>No foreign key</b> to the account, which lives in another context (ADR-014).</para>
/// </remarks>
internal sealed class ProductIdentityRequest
{
    private ProductIdentityRequest()
    {
    }

    public Guid Id { get; private set; }

    public string ProposedName { get; private set; } = null!;

    public string ProposedVendor { get; private set; } = null!;

    public string? ProposedWebsiteUrl { get; private set; }

    /// <summary>The account that proposed the product; never part of an answer of the directory.</summary>
    public string RequestedByUserId { get; private set; } = null!;

    public ProductIdentityRequestState State { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// A new, open request. <paramref name="createdAt"/> comes from <see cref="TimeProvider"/>.
    /// Name and vendor are stored trimmed, with the limits of a product identity.
    /// </summary>
    public static ProductIdentityRequest Create(
        string proposedName, string proposedVendor, string? proposedWebsiteUrl, string requestedByUserId, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestedByUserId);
        return new ProductIdentityRequest
        {
            Id = Guid.NewGuid(),
            ProposedName = Text.Required(proposedName?.Trim(), SoftwareProduct.NameMaxLength, nameof(proposedName)),
            ProposedVendor = Text.Required(proposedVendor?.Trim(), SoftwareProduct.NameMaxLength, nameof(proposedVendor)),
            ProposedWebsiteUrl = Text.Optional(proposedWebsiteUrl, Text.UrlMaxLength, nameof(proposedWebsiteUrl)),
            RequestedByUserId = requestedByUserId,
            State = ProductIdentityRequestState.Open,
            CreatedAt = createdAt,
        };
    }

    /// <summary>
    /// The product was taken into the directory (SPEC R-ADM-02; S8-22a). Only an open request is
    /// decided, and only once.
    /// </summary>
    public void Accept() => Decide(ProductIdentityRequestState.Accepted);

    /// <summary>The product was not taken; the reason goes to the requester and into the administration log.</summary>
    public void Reject() => Decide(ProductIdentityRequestState.Rejected);

    private void Decide(ProductIdentityRequestState state)
    {
        if (State != ProductIdentityRequestState.Open)
        {
            throw new InvalidOperationException("The product request is decided already.");
        }

        State = state;
    }
}

/// <summary>What became of a product request. Stored as a number; the values are never renumbered.</summary>
internal enum ProductIdentityRequestState
{
    /// <summary>Waiting for a PlatformAdmin (S81).</summary>
    Open = 1,

    /// <summary>The product was taken into the directory (S8-22).</summary>
    Accepted = 2,

    /// <summary>Not taken, with a reason for the requester (S8-22).</summary>
    Rejected = 3,
}
