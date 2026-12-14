// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Organizations;
using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Modules.IdentityAccess.Accounts;

/// <summary>
/// The personal data export <c>GET /api/v1/account/export</c> (SPEC R-AUTH-09, §8.4, SD14;
/// ARCHITECTURE §7.2, C79; PRV-07; S5-27): the signed-in user's own data as a JSON file. The
/// address, its confirmation and the creation time come from the <see cref="User"/>, the
/// memberships and contributor profiles through <see cref="IAccountDataExport"/>, the settings
/// through <see cref="IUserPreferences"/> (S5-25a). The criteria lists the user created come from
/// the Configurator module, which implements <see cref="ICriteriaListDataExport"/> of this
/// module's contracts (S5-19; inverted in S6-10, because IdentityAccess depends on no module),
/// the procurement projects the user created from the Workspace module in the same way
/// (<see cref="IProjectDataExport"/>, S6-25).
/// </summary>
/// <remarks>
/// <para><b>Only the user's own data (PRV-07).</b> No id of any kind and nothing of another user:
/// memberships name the organisation, the role and since when; profiles their display name, kind
/// and creation time; criteria lists their name, organisation, release, selection and criteria
/// with the user's decisions (owner decision S5-19 4), for the organisations the user still
/// belongs to; projects their name, organisation, status, criteria list by name and release, and
/// every candidate with its private section, test evidences (owner decisions S6-25 D1 (a),
/// D2 (a)) and stored assessments (S7-05, O-S7-1), for the same organisations.</para>
/// <para><b>Settings</b> (S5-25a, owner decision S5-25 4): <c>preferences</c> holds the effective
/// values — the defaults for a user who never saved any —, spelled as the settings API does, with
/// the state of the S34b rating legend since S6-19b (format still 1).</para>
/// <para><b>Contributions</b> (S8-24; PRV-07 complete): what was published under the user's own
/// contributor profiles — project entries, test results and experience reports in every state,
/// with every version and its content — from <see cref="IContributionDataExport"/>, which gets
/// the profiles of the signed-in user and nothing else. Each names its profile by display name;
/// the content of a withdrawn report is <c>null</c> where it was purged (PRV-10); a consent
/// record is the user's own statement and is listed. The format stays <c>formatVersion</c> 1.
/// <c>account.createdAt</c> is <c>null</c> for accounts created before S5-27 (decision 2a).</para>
/// <para><b>Answer.</b> Generated synchronously; <c>Cache-Control: no-store</c> on every answer of
/// the handler; the file name carries the UTC day of <c>generatedAt</c>, as the criteria export
/// does. Needs a sign-in (401), but no confirmed address: an unconfirmed account may read its data
/// too. A GET, so no antiforgery; no rate limit (SPEC §7.3 sets none; decision 4a).</para>
/// </remarks>
internal static class AccountExportEndpoints
{
    public const string Path = "/account/export";

    public const int FormatVersion = 1;

    private const string NoStore = "no-store";

    private const string ContentType = "application/json";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    /// <summary>Maps the export on <paramref name="routes"/>, the versioned group.</summary>
    public static IEndpointRouteBuilder MapAccountExportEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(Path, ExportAsync)
              .RequireAuthorization()
              .WithTags("Account")
              .WithName("GetAccountExport")
              .WithSummary("The signed-in user's personal data as a JSON file")
              .WithDescription(
                  "200 application/json as an attachment ProcureAccess_Daten_<YYYY-MM-DD>.json (SPEC §8.4), Cache-Control: no-store; " +
                  "401; 404 when the account no longer exists.")
              .Produces<AccountExportDocument>(StatusCodes.Status200OK, ContentType)
              .ProducesProblem(StatusCodes.Status404NotFound);
        return routes;
    }

    /// <summary>
    /// The file name of an export generated at <paramref name="generatedAt"/> (SPEC §8.4): the day in
    /// 🔧 <c>App:TimeZone</c> (S7-16, TD-47), so an export at 0:30 German time names that day.
    /// </summary>
    public static string FileNameOf(DateTimeOffset generatedAt, AppTimeZone timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);
        return $"ProcureAccess_Daten_{timeZone.DayOf(generatedAt).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.json";
    }

    private static async Task<Results<FileContentHttpResult, ProblemHttpResult>> ExportAsync(
        ClaimsPrincipal principal,
        UserManager<User> users,
        IAccountDataExport accountData,
        IUserPreferences preferences,
        ICriteriaListDataExport criteriaLists,
        IProjectDataExport projects,
        ICallerContributorProfiles ownProfiles,
        IContributionDataExport contributions,
        TimeProvider clock,
        AppTimeZone timeZone,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = NoStore;

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("A signed-in principal without a user id reached the account export.");
        var user = await users.FindByIdAsync(userId);
        if (user is null)
        {
            // Soft-deleted accounts are hidden by the context's query filter.
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
        }

        var part = await accountData.GetAsync(userId, cancellationToken);
        var settings = await preferences.GetAsync(userId, cancellationToken);
        var lists = await criteriaLists.GetCreatedByAsync(userId, cancellationToken);
        var createdProjects = await projects.GetCreatedByAsync(userId, cancellationToken);
        // The user's own profiles and what was published under them — never another profile (PRV-04, PRV-07).
        var profiles = await ownProfiles.OfCallerAsync(principal, cancellationToken);
        var published = await contributions.GetOfProfilesAsync([.. profiles.Keys], cancellationToken);
        var generatedAt = clock.GetUtcNow();
        var document = new AccountExportDocument(
            generatedAt,
            FormatVersion,
            new AccountExportAccount(user.Email, user.CreatedAt, user.EmailConfirmed, PreferencesOf(settings)),
            [.. part.Memberships.Select(m => new AccountExportMembership(m.Organization, OrganizationEndpoints.NameOf(m.Role), m.Since))],
            [.. part.ContributorProfiles.Select(p => new AccountExportContributorProfile(p.DisplayName, p.Kind, p.CreatedAt))],
            [.. published.Select(c => ContributionOf(c, profiles[c.ContributorProfileId].DisplayName))],
            new AccountExportCreatedByMe([.. lists.Select(ListOf)], [.. createdProjects.Select(ProjectOf)]));

        return TypedResults.File(JsonSerializer.SerializeToUtf8Bytes(document, Json), ContentType, FileNameOf(generatedAt, timeZone));
    }

    private static AccountExportCriteriaList ListOf(ExportedCriteriaList list) => new(
        list.Name,
        list.Organization,
        list.Release,
        list.CreatedAt,
        new AccountExportListSelection(list.Selection.UseCase, list.Selection.AppTypes, list.Selection.ProductParts, list.Selection.TestTypes),
        [.. list.Criteria.Select(c => new AccountExportListCriterion(
            c.Number, c.Title, c.IsIncluded, c.RecommendedLevel, c.EffectiveLevel, c.Weight, c.Note))]);

    private static AccountExportProject ProjectOf(ExportedProject project) => new(
        project.Name,
        project.Organization,
        project.Status,
        project.CreatedAt,
        project.CriteriaList is { } list ? new AccountExportProjectCriteriaList(list.Name, list.Release) : null,
        [.. project.Candidates.Select(c => new AccountExportCandidate(
            c.Name, c.Vendor, c.Website, c.FunctionalSummary, c.TestStatus, c.ContactNotes, c.InternalNotes, c.CreatedAt,
            [.. c.TestEvidences.Select(e => new AccountExportTestEvidence(
                e.TestKind, e.TestType, e.OtherTestTypeName, e.TestedBy, e.TestDate, e.TestedVersion, e.EvidenceUrl, e.QualificationNote))],
            [.. c.Assessments.Select(a => new AccountExportAssessment(a.Number, a.Title, a.Value, a.Note))]))]);

    private static AccountExportContribution ContributionOf(ExportedContribution contribution, string profile) => new(
        contribution.Product,
        contribution.Kind,
        profile,
        contribution.State,
        contribution.WithdrawnAt,
        [.. contribution.Versions.Select(v => new AccountExportContributionVersion(v.VersionNumber, v.PublishedAt, ContentOf(v)))]);

    /// <summary>The content by the kind of the entry: a report's or a test result's.</summary>
    private static object ContentOf(ExportedContributionVersion version) => version switch
    {
        { Report: { } report } => new AccountExportReportContent(
            report.Release,
            report.Narrative,
            report.AssistiveTechnologyContext,
            report.ProductVersionUsed,
            report.AppTypes,
            [.. report.Assessments.Select(AssessmentOf)],
            new AccountExportReportConsent(report.Consent.ConsentedAt, report.Consent.TextVersion)),
        { TestResult: { } result } => new AccountExportTestResultContent(
            result.Release,
            result.Tested,
            [.. result.TestEvidences.Select(e => new AccountExportPublishedEvidence(
                e.TestKind, e.TestType, e.OtherTestTypeName, e.TestedBy, e.TestDate, e.TestedVersion, e.EvidenceUrl))],
            result.AppTypes,
            result.UseCases,
            [.. result.Assessments.Select(AssessmentOf)],
            result.Consent is { } consent
                ? new AccountExportPublicationConsent(consent.GivenBy, consent.OnBehalfOf, consent.ConsentedAt, consent.Note)
                : null),
        _ => throw new InvalidOperationException("A version of a contribution has neither a report nor a test result."),
    };

    private static AccountExportAssessment AssessmentOf(ExportedAssessment assessment) =>
        new(assessment.Number, assessment.Title, assessment.Value, assessment.Note);

    private static AccountExportPreferences PreferencesOf(UserPreferencesValues settings) =>
        new(settings.Language, settings.Appearance, settings.Motion, settings.Contrast, settings.AssessmentLegend);
}

/// <summary>The export file of SPEC §8.4, its properties in the order of the SPEC.</summary>
internal sealed record AccountExportDocument(
    DateTimeOffset GeneratedAt,
    int FormatVersion,
    AccountExportAccount Account,
    IReadOnlyList<AccountExportMembership> Memberships,
    IReadOnlyList<AccountExportContributorProfile> ContributorProfiles,
    IReadOnlyList<AccountExportContribution> Contributions,
    AccountExportCreatedByMe CreatedByMe);

/// <summary>The account: address, creation time (<c>null</c> before S5-27), confirmation, settings.</summary>
internal sealed record AccountExportAccount(string? Email, DateTimeOffset? CreatedAt, bool EmailConfirmed, AccountExportPreferences Preferences);

/// <summary>
/// The settings (S5-25a): language <c>de</c>; appearance <c>system</c> / <c>light</c> / <c>dark</c>;
/// motion <c>system</c> / <c>reduced</c>; contrast <c>system</c> / <c>high</c>.
/// </summary>
internal sealed record AccountExportPreferences(string Language, string Appearance, string Motion, string Contrast, string AssessmentLegend);

/// <summary>A membership: organisation name, role (<c>owner</c>, <c>editor</c>, <c>reader</c>) and since when.</summary>
internal sealed record AccountExportMembership(string Organization, string Role, DateTimeOffset Since);

/// <summary>A contributor profile of the user.</summary>
internal sealed record AccountExportContributorProfile(string DisplayName, string Kind, DateTimeOffset CreatedAt);

/// <summary>What the user created: criteria lists (S5-19) and procurement projects (S6-25).</summary>
/// <summary>One published entry of the user (SPEC §8.4): the product by name, kind and state as §8.28, the profile by its display name.</summary>
internal sealed record AccountExportContribution(
    string Product,
    string Kind,
    string Profile,
    string State,
    DateTimeOffset? WithdrawnAt,
    IReadOnlyList<AccountExportContributionVersion> Versions);

/// <param name="Content">An <see cref="AccountExportReportContent"/> or an <see cref="AccountExportTestResultContent"/>, by the kind of the entry.</param>
internal sealed record AccountExportContributionVersion(int VersionNumber, DateTimeOffset PublishedAt, object Content);

internal sealed record AccountExportTestResultContent(
    string Release,
    bool Tested,
    IReadOnlyList<AccountExportPublishedEvidence> TestEvidences,
    IReadOnlyList<string> AppTypes,
    IReadOnlyList<string> UseCases,
    IReadOnlyList<AccountExportAssessment> Assessments,
    AccountExportPublicationConsent? Consent);

internal sealed record AccountExportPublishedEvidence(
    string TestKind,
    string? TestType,
    string? OtherTestTypeName,
    string? TestedBy,
    DateOnly? TestDate,
    string? TestedVersion,
    string? EvidenceUrl);

internal sealed record AccountExportPublicationConsent(string GivenBy, string OnBehalfOf, DateTimeOffset ConsentedAt, string? Note);

/// <summary>The text and its context are <c>null</c> once the report was withdrawn (PRV-10).</summary>
internal sealed record AccountExportReportContent(
    string Release,
    string? Narrative,
    string? AssistiveTechnologyContext,
    string? ProductVersionUsed,
    IReadOnlyList<string> AppTypes,
    IReadOnlyList<AccountExportAssessment> Assessments,
    AccountExportReportConsent Consent);

internal sealed record AccountExportReportConsent(DateTimeOffset ConsentedAt, string TextVersion);

internal sealed record AccountExportCreatedByMe(
    IReadOnlyList<AccountExportCriteriaList> CriteriaLists, IReadOnlyList<AccountExportProject> Projects);

/// <summary>A criteria list the user created, with its current content (owner decision S5-19 4).</summary>
internal sealed record AccountExportCriteriaList(
    string Name,
    string Organization,
    string Release,
    DateTimeOffset CreatedAt,
    AccountExportListSelection Selection,
    IReadOnlyList<AccountExportListCriterion> Criteria);

/// <summary>The selection of a list by the names of its values.</summary>
internal sealed record AccountExportListSelection(
    string? UseCase, IReadOnlyList<string> AppTypes, IReadOnlyList<string> ProductParts, IReadOnlyList<string> TestTypes);

/// <summary>
/// A criterion of a list with the user's decision: levels as <c>A</c>, <c>B</c>, <c>Info</c>; the
/// weight only while B applies; the number is <c>null</c> for a „Geprüft nach …“ criterion.
/// </summary>
internal sealed record AccountExportListCriterion(
    string? Number, string Title, bool IsIncluded, string RecommendedLevel, string EffectiveLevel, int? Weight, string? Note);

/// <summary>
/// A procurement project the user created, with its current content (owner decision S6-25 D1 (a)):
/// status as <c>open</c>, <c>done</c>, <c>archived</c>; the criteria list by name and release, or
/// <c>null</c> (D2 (a)); the candidates in the order they were added.
/// </summary>
internal sealed record AccountExportProject(
    string Name,
    string Organization,
    string Status,
    DateTimeOffset CreatedAt,
    AccountExportProjectCriteriaList? CriteriaList,
    IReadOnlyList<AccountExportCandidate> Candidates);

/// <summary>The criteria list of a project.</summary>
internal sealed record AccountExportProjectCriteriaList(string Name, string Release);

/// <summary>
/// A candidate product with its private section: test status as <c>tested</c>, <c>notTested</c>,
/// <c>unknown</c>.
/// </summary>
internal sealed record AccountExportCandidate(
    string Name,
    string? Vendor,
    string? Website,
    string? FunctionalSummary,
    string TestStatus,
    string? ContactNotes,
    string? InternalNotes,
    DateTimeOffset CreatedAt,
    IReadOnlyList<AccountExportTestEvidence> TestEvidences,
    IReadOnlyList<AccountExportAssessment> Assessments);

/// <summary>
/// A stored assessment of a candidate (S7-05, owner decision O-S7-1): the criterion by number and
/// title, the value as <c>fulfilled</c>, <c>slightRestriction</c>, <c>restriction</c>,
/// <c>barrier</c>, <c>blockade</c>, <c>notApplicable</c> or <c>unknown</c>, and the note. Stored
/// values only: no count and no sum (SIG-01).
/// </summary>
internal sealed record AccountExportAssessment(string? Number, string Title, string Value, string? Note);

/// <summary>
/// A test evidence with its private note: kind as <c>procedure</c>, <c>other</c>, <c>own</c>; the
/// test type is the catalog key of a procedure.
/// </summary>
internal sealed record AccountExportTestEvidence(
    string TestKind,
    string? TestType,
    string? OtherTestTypeName,
    string TestedBy,
    DateOnly TestDate,
    string? TestedVersion,
    string? EvidenceUrl,
    string? QualificationNote);
