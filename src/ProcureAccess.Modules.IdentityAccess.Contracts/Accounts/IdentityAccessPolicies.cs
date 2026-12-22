// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;

/// <summary>
/// Names of the authorization policies that other modules attach to their endpoints
/// (<c>RequireAuthorization(&lt;name&gt;)</c>; ARCHITECTURE §9.1).
/// </summary>
public static class IdentityAccessPolicies
{
    /// <summary>
    /// The e-mail confirmation gate (C72, SEC-10; SPEC R-AUTH-02, SD13): signed in and the address
    /// confirmed. Attach it to saving a list, creating an organisation, accepting an invitation,
    /// creating a contributor profile and every publication path. An unconfirmed account gets 403
    /// Problem Details <c>email-unconfirmed</c>, an anonymous request 401.
    /// </summary>
    public const string ConfirmedEmail = "ConfirmedEmail";

    /// <summary>
    /// The administration of the platform (SPEC R-ADM-02, SD22; TEN-06; S8-22a): signed in with the
    /// role <see cref="PlatformRoles.PlatformAdmin"/>, which only the <c>roles</c> command grants
    /// (R-ADM-03). Every other user gets 403, an anonymous request 401.
    /// </summary>
    public const string PlatformAdmin = "PlatformAdmin";

    /// <summary>
    /// The moderation (<c>moderation:review</c>; SPEC R-MOD-06, SD29, §8.34; TEN-06; S9-12): signed
    /// in with the role <see cref="PlatformRoles.Moderator"/>, which only the <c>roles</c> command
    /// grants. A policy of its own: <see cref="PlatformRoles.PlatformAdmin"/> does not include it,
    /// so an administrator without the role gets 403 like every other user; anonymous 401.
    /// </summary>
    public const string ModerationReview = "ModerationReview";
}
