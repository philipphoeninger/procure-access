// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Platform.Contracts.RateLimiting;

/// <summary>
/// Names of the rate-limit policies of SPEC §7.3 that Platform registers (ARCHITECTURE §9.2). A
/// module attaches one to its endpoint with <c>RequireRateLimiting(&lt;name&gt;)</c>; a rejected
/// request gets 429 as Problem Details of type <c>rate-limit</c> with <c>retryAfterMinutes</c>
/// (API-05). The limits are 🔧 settings under <c>RateLimits:&lt;policy&gt;</c>.
/// </summary>
public static class RateLimitPolicies
{
    /// <summary><c>POST /api/v1/exports</c>: per client IP, 30 per 10 minutes 🔧.</summary>
    public const string AnonymousExport = "AnonymousExport";

    /// <summary><c>POST /api/v1/configurator/criteria-list-shown</c>: per client IP, 30 per 10 minutes 🔧 (O-S4-56 (b)).</summary>
    public const string CriteriaListShown = "CriteriaListShown";

    /// <summary><c>POST /api/v1/auth/register</c>: per client IP, 5 per hour 🔧 (S5-12a).</summary>
    public const string Registration = "Registration";

    /// <summary>
    /// <c>POST /api/v1/auth/confirm-email/resend</c>: per signed-in user, 5 per hour 🔧 (S5-12a); the
    /// first policy partitioned by user, not by client IP.
    /// </summary>
    public const string ConfirmationResend = "ConfirmationResend";

    /// <summary><c>POST /api/v1/auth/password-reset</c>: per client IP, 5 per hour 🔧 (S5-13a).</summary>
    public const string PasswordReset = "PasswordReset";

    /// <summary>
    /// <c>POST /api/v1/auth/password-reset</c>: per e-mail address, 3 per hour 🔧 (S5-13a). The address
    /// is in the body, which the rate-limit middleware cannot read, so the endpoint asks
    /// <see cref="IKeyedRateLimiter"/> with it after binding.
    /// </summary>
    public const string PasswordResetAddress = "PasswordResetAddress";

    /// <summary>
    /// <c>POST /api/v1/organizations/{orgId}/invitations</c>: per signed-in user, 5 per hour 🔧
    /// (SPEC §7.3 „invitation“; S5-17a, owner decision S5-17 D8 (a): its own counter, not the one of
    /// <see cref="ConfirmationResend"/>).
    /// </summary>
    public const string Invitation = "Invitation";

    /// <summary>
    /// <c>POST /api/v1/configurations/{id}/exports</c>: per signed-in user, 60 per 10 minutes 🔧
    /// (SPEC §7.3 „Saved export“; S5-21a).
    /// </summary>
    public const string SavedExport = "SavedExport";

    /// <summary>
    /// <c>POST /api/v1/auth/login</c>: per client IP, 30 per 10 minutes 🔧 (S6-26, owner decision
    /// O-S6-2: more than the reset's 5 per hour, so an office behind one shared address is not locked
    /// out).
    /// </summary>
    public const string SignIn = "SignIn";

    /// <summary>
    /// <c>POST /api/v1/auth/login</c>: per e-mail address, 10 per hour 🔧 (S6-26, O-S6-2). Asked by the
    /// endpoint through <see cref="IKeyedRateLimiter"/>, before it looks the address up, so the answer
    /// is the same for an address with and without an account. The per-account lockout stays.
    /// </summary>
    public const string SignInAddress = "SignInAddress";

    /// <summary>
    /// <c>POST /api/v1/organizations</c>: per signed-in user, 5 per day 🔧 (S6-26, O-S6-2).
    /// </summary>
    public const string OrganizationCreation = "OrganizationCreation";

    /// <summary>
    /// <c>POST /api/v1/candidates/{id}/publication</c>: per signed-in user, 20 per hour 🔧
    /// (SPEC §7.3 „Workspace publication“; S8-10).
    /// </summary>
    public const string WorkspacePublication = "WorkspacePublication";

    /// <summary>
    /// <c>POST /api/v1/directory/vendor-publications</c> and <c>PUT …/{entryId}</c>: per signed-in
    /// user, 20 per hour 🔧 for both together (SPEC §7.3 „Vendor publication“; S8-17).
    /// </summary>
    public const string VendorPublication = "VendorPublication";

    /// <summary>
    /// <c>GET /api/v1/directory/products/identity-matches</c>: per signed-in user, 30 per minute 🔧
    /// (owner decision S8-14a 2; SPEC §7.3 „Identity matches“).
    /// </summary>
    public const string IdentityMatches = "IdentityMatches";

    /// <summary>
    /// <c>POST /api/v1/directory/products/{id}/contributions</c>: per signed-in user, 5 per hour 🔧
    /// (SPEC §7.3 „Experience report“, first window; S8-13). Counts every request.
    /// </summary>
    public const string ExperienceReport = "ExperienceReport";

    /// <summary>
    /// <c>POST /api/v1/directory/products/{id}/contributions</c>: per signed-in user, 20 per day 🔧
    /// (SPEC §7.3 „Experience report“, second window; S8-13). An endpoint carries one policy of the
    /// rate-limit middleware, so the endpoint asks <see cref="IKeyedRateLimiter"/> with the user's
    /// id, once the body is in order.
    /// </summary>
    public const string ExperienceReportDaily = "ExperienceReportDaily";

    /// <summary>
    /// <c>POST /api/v1/directory/product-identity-requests</c>: per signed-in user, 5 per day 🔧
    /// (SPEC §7.3 „Product-identity request“; S8-13b).
    /// </summary>
    public const string ProductIdentityRequest = "ProductIdentityRequest";

    /// <summary>
    /// <c>POST /api/v1/contributor-profiles</c>: per signed-in user, 5 per day 🔧 (SPEC §7.3
    /// „Contributor profile creation“; S9-06, owner decision O-S9-4, #526). Display names are unique
    /// and permanent, so the limit keeps one account from reserving many of them.
    /// </summary>
    public const string ContributorProfileCreation = "ContributorProfileCreation";

    /// <summary>
    /// <c>POST /api/v1/directory/entries/{id}/reports</c>: per signed-in user, 10 per day 🔧
    /// (SPEC §7.3 „Content report“; R-MOD-03; S9-12). The report of a counter-statement (S9-16)
    /// carries the same policy: both count together.
    /// </summary>
    public const string ContentReport = "ContentReport";
}
