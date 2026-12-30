// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;

/// <summary>
/// How another module writes to a user it knows only by id (S8-22a; ARCHITECTURE §4.3): the
/// address an e-mail to the account goes to, and the absolute address of a page of the client for
/// the link in it. The first caller is the Directory, which tells the requester of a product
/// request what became of it (SPEC R-CTR-04, R-ADM-02).
/// </summary>
/// <remarks>
/// <para><b>Only for an e-mail to that account.</b> The address is personal data: never put it
/// into an answer or a log (PRV-11), and never read it to show it — what may be shown of a user is
/// <see cref="IUserDirectory"/>'s question.</para>
/// <para>This project references no other, so it returns the parts of a message and the caller
/// builds it for <c>IEmailSender</c> (ADR-017).</para>
/// </remarks>
public interface IAccountContact
{
    /// <summary>The e-mail address of the account <paramref name="userId"/>; <c>null</c> for a deleted or unknown account.</summary>
    Task<string?> FindEmailAddressAsync(string userId, CancellationToken cancellationToken);

    /// <summary>
    /// The e-mail address of the account the contributor profile <paramref name="profileId"/>
    /// belongs to; <c>null</c> for an unknown profile and for one without an account (detached by
    /// the account deletion). Only the address: the caller — the moderation, for the e-mail of a
    /// decision (SPEC R-MOD-13; S9-13a) — never learns which account stands behind a profile
    /// (PRV-04).
    /// </summary>
    Task<string?> FindEmailAddressOfProfileAsync(Guid profileId, CancellationToken cancellationToken);

    /// <summary>
    /// The absolute address of the client's page <paramref name="path"/> (starting with <c>/</c>),
    /// below the 🔧 <c>App:BaseUrl</c> every e-mail link starts with.
    /// </summary>
    Uri ClientPage(string path);
}
