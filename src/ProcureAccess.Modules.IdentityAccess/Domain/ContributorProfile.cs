// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text;

namespace ProcureAccess.Modules.IdentityAccess.Domain;

/// <summary>
/// The pseudonym under which a user contributes to the directory (ARCHITECTURE §5.2; SPEC R-CTR-01,
/// FA-13). It holds <b>no account and no organisation reference</b>: only the restricted
/// <see cref="UserContributorLink"/> knows its user, and that link never leaves the module (PRV-04).
/// </summary>
/// <remarks>
/// Tables since S4-25; created and listed through <c>/api/v1/contributor-profiles</c> since S8-12.
/// A profile has no method that changes it: name and kind are fixed after creation.
/// </remarks>
internal sealed class ContributorProfile
{
    /// <summary>
    /// Longest display name (SPEC §7.2), counted in UTF-16 code units like <see cref="string.Length"/>
    /// on the normal form (<see cref="NormalizeDisplayName"/>).
    /// </summary>
    public const int DisplayNameMaxLength = 60;

    private ContributorProfile()
    {
    }

    /// <summary>Random, so the identifier says nothing about other profiles or their order.</summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// The pseudonym in its normal form (<see cref="NormalizeDisplayName"/>), unique across all
    /// profiles regardless of case (SPEC §7.2; a unique index with a case-insensitive collation).
    /// </summary>
    public string DisplayName { get; private set; } = null!;

    public ContributorKind Kind { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Creates a profile. <paramref name="createdAt"/> comes from <see cref="TimeProvider"/>
    /// (CLAUDE.md §7). The display name is stored in its normal form
    /// (<see cref="NormalizeDisplayName"/>). Throws for an empty display name, one longer than
    /// <see cref="DisplayNameMaxLength"/>, one with a control character or an undefined kind;
    /// uniqueness is the database's.
    /// </summary>
    public static ContributorProfile Create(string displayName, ContributorKind kind, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        displayName = NormalizeDisplayName(displayName);
        if (displayName.Length > DisplayNameMaxLength)
        {
            throw new ArgumentException(
                $"A display name has at most {DisplayNameMaxLength} characters.", nameof(displayName));
        }

        if (displayName.Any(char.IsControl))
        {
            throw new ArgumentException("A display name holds no control characters.", nameof(displayName));
        }

        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown contributor kind.");
        }

        return new ContributorProfile
        {
            Id = Guid.NewGuid(),
            DisplayName = displayName,
            Kind = kind,
            CreatedAt = createdAt,
        };
    }

    /// <summary>
    /// The normal form of a display name (SPEC R-CTR-01; S8-12): no white space at either end,
    /// every run of white space inside as one space, Unicode form NFC. Two names that differ only
    /// in spaces or in composition („é“ as one code point or as „e“ with a combining accent) are
    /// the same name; the case is the unique index's. An empty or missing name is the empty string.
    /// </summary>
    public static string NormalizeDisplayName(string? displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            return string.Empty;
        }

        var words = displayName.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words).Normalize(NormalizationForm.FormC);
    }
}
