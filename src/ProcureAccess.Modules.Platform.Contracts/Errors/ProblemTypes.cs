// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Platform.Contracts.Errors;

/// <summary>
/// Names of the problem types of the API (SPEC §8.6, ARCHITECTURE §7.1, C78). The client maps each
/// type to a UX key, so a name never changes once it is in use.
/// </summary>
/// <remarks>
/// Set the name as <c>ProblemDetails.Type</c>, e.g. <c>Problem(statusCode: 409, type: ProblemTypes.Conflict)</c>;
/// Platform writes it as <c>&lt;base&gt;/problems/&lt;name&gt;</c> with the configured base URI.
/// Validation errors and 404 responses get <see cref="Validation"/> and <see cref="NotFound"/>
/// without being set.
/// </remarks>
public static class ProblemTypes
{
    public const string Validation = "validation";
    public const string Antiforgery = "antiforgery";

    /// <summary>429; carries the extension <c>retryAfterMinutes</c> (SPEC §7.3).</summary>
    public const string RateLimit = "rate-limit";

    /// <summary>409; carries the extension <c>editorDisplayName</c> (ARCHITECTURE §7.1).</summary>
    public const string Conflict = "conflict";

    public const string LockedCriteriaList = "locked-criteria-list";
    public const string TestStatusUnknown = "test-status-unknown";
    public const string NoCriteriaList = "no-criteria-list";
    public const string ProfileMismatch = "profile-mismatch";
    public const string EntryWithdrawn = "entry-withdrawn";
    public const string SelectionExcluded = "selection-excluded";
    public const string ReleaseMismatch = "release-mismatch";

    /// <summary>403 for actions that need a confirmed e-mail address (ARCHITECTURE §7.1, C72).</summary>
    public const string EmailUnconfirmed = "email-unconfirmed";

    public const string NotFound = "not-found";

    /// <summary>
    /// 503: an e-mail could not be sent after its retry, while the action itself is kept (SPEC §7.6,
    /// §8.6 v2.21; S5-12a); the client shows <c>errors.email.sendFailed</c> with a retry.
    /// </summary>
    public const string EmailDelivery = "email-delivery";

    /// <summary>
    /// 409: the change would leave an organisation without an Owner — demoting, removing or the
    /// leaving of its last Owner (SPEC §8.6 v2.27, R-ORG-03, R-ORG-04; TEN-11; S5-16a); the client
    /// shows <c>org.members.lastOwner</c>.
    /// </summary>
    public const string LastOwner = "last-owner";

    /// <summary>
    /// 403: the invitation is for another e-mail address than the signed-in account's (SPEC §8.6
    /// v2.29, R-ORG-02; ARCHITECTURE C80; S5-17a); carries the extension <c>invitedEmail</c>, which the
    /// client shows in <c>org.invite.mismatch</c>.
    /// </summary>
    public const string InvitationMismatch = "invitation-mismatch";

    /// <summary>
    /// 409: the account cannot be deleted while the user is the only Owner of an organisation with
    /// other members (SPEC §8.6 v2.45, R-AUTH-10; TEN-11; S5-28a); carries the extension
    /// <c>organizations</c>, the names of these organisations, which the client shows in
    /// <c>account.delete.soleOwner</c>.
    /// </summary>
    public const string SoleOwner = "sole-owner";

    /// <summary>
    /// 409: a change of an archived procurement project that is more than a change of its status
    /// (SPEC §8.6 v2.49, R-PRJ-05; S6-11); the client shows <c>projects.archived.note</c>.
    /// </summary>
    public const string ProjectArchived = "project-archived";

    /// <summary>
    /// 409 with a field error at <c>testStatus</c>: the test status of a candidate product and its
    /// test evidences do not fit — the status is to leave „Ja“ while evidences exist, or an evidence
    /// is to be added while the status is not „Ja“ (SPEC §8.6 v2.53, R-CAN-05; WSP-01; S6-15).
    /// Carries the extension <c>evidenceCount</c>; with evidences the client asks
    /// <c>candidate.evidence.list.statusChange</c> and repeats the change with
    /// <c>removeEvidences</c>.
    /// </summary>
    public const string TestStatusConflict = "test-status-conflict";

    /// <summary>
    /// 409: an action that only an organisation list allows, asked of a procurement project's copy
    /// of a list — changing its selection, deleting it, copying it to the active release or sharing
    /// it by link (SPEC §8.6 v2.54, R-PRJ-06, R-SAV-04; ARCHITECTURE C53, C59; WSP-03, TEN-08; S6-12,
    /// owner decision D2 (a)). No screen offers these actions on a copy, so the client has no text of
    /// its own for it.
    /// </summary>
    public const string ProjectCopy = "project-copy";

    /// <summary>
    /// 428: a change of a shared resource without <c>If-Match</c> (SPEC §8.6, R-PRJ-07; API-03;
    /// S6-20, owner decision D3 (a)). The client always sends the header, so no screen reaches it
    /// and the client has no text of its own for it.
    /// </summary>
    public const string PreconditionRequired = "precondition-required";

    /// <summary>
    /// 409: a contributor profile with this display name exists — the same name apart from case,
    /// spaces or Unicode composition (SPEC §8.6, R-CTR-01; S8-12, owner decision 2 (a)); the client
    /// shows <c>contribute.profile.name.taken</c> at the field.
    /// </summary>
    public const string DisplayNameTaken = "display-name-taken";

    /// <summary>
    /// 409: the <c>clientRequestId</c> of a publication was used before for another request
    /// (SPEC §8.6, §8.19; ARCHITECTURE C64; PUB-06; S8-10, owner decision 2 (a)). A form sends a
    /// new id per instance, so no screen reaches it and the client has no text of its own for it.
    /// </summary>
    public const string RequestConflict = "request-conflict";

    /// <summary>
    /// 422: an experience report without the consent of its author (SPEC §8.6, §8.23, R-CTR-02;
    /// ARCHITECTURE C48; PRV-09; S8-13). Carries a field error at <c>consent</c>; the client shows
    /// <c>contribute.report.consent.error</c> at the checkbox.
    /// </summary>
    public const string ConsentRequired = "consent-required";

    /// <summary>
    /// 403: a test result of the vendor side under a contributor profile of the caller that is
    /// neither a vendor's nor an auditor's (SPEC §8.6, §8.26, R-VEN-01; PUB-08; S8-17). The client
    /// offers only such profiles and leads to the profile creation first, so it has no text of its
    /// own (owner decision S8-17 2 (a)).
    /// </summary>
    public const string ProfileKind = "profile-kind";

    /// <summary>
    /// 409: a product of the directory that the procurement project already has as a candidate —
    /// added from the directory („Merken“) or linked on S33 a second time (SPEC §8.6, R-CAN-01,
    /// R-CAN-02; S8-21a). The client shows <c>candidate.duplicate</c>.
    /// </summary>
    public const string CandidateDuplicate = "candidate-duplicate";

    /// <summary>
    /// 409: a state-changing request names another session than the one its cookie belongs to
    /// (SPEC §8.6, §8.8; ARCHITECTURE §9.1; S9-06, owner decision O-S9-4, #543). Somebody signed in
    /// again in another tab of the browser since the page was loaded, so the request would run for
    /// the session of that sign-in — maybe another user's. Nothing was changed; the client asks the
    /// session probe and never sends the request again by itself.
    /// </summary>
    public const string SessionChanged = "session-changed";

    /// <summary>
    /// 409: a report of an item published under one of the caller's own contributor profiles
    /// (SPEC §8.6, §8.33, R-MOD-03; S9-12); with the counter-statements (S9-16) also a statement
    /// under the profile its entry was published under. The dialog S90 shows
    /// <c>moderation.report.own</c> itself, so the client has no general text for it.
    /// </summary>
    public const string OwnContent = "own-content";

    /// <summary>
    /// 409: the caller has an open report of the item already (SPEC §8.6, §8.33, R-MOD-03; S9-12).
    /// The dialog S90 shows <c>moderation.report.exists</c> itself.
    /// </summary>
    public const string ReportExists = "report-exists";

    /// <summary>Every name above.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Validation, Antiforgery, RateLimit, Conflict, LockedCriteriaList, TestStatusUnknown,
        NoCriteriaList, ProfileMismatch, EntryWithdrawn, SelectionExcluded, ReleaseMismatch,
        EmailUnconfirmed, NotFound, EmailDelivery, LastOwner, InvitationMismatch, SoleOwner,
        ProjectArchived, TestStatusConflict, ProjectCopy, PreconditionRequired,
        DisplayNameTaken, RequestConflict, ConsentRequired, ProfileKind, CandidateDuplicate,
        SessionChanged,
        OwnContent, ReportExists,
    ];
}
