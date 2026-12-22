// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.RateLimiting;
using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Modules.Directory.VendorPublications;

/// <summary>
/// <c>POST /api/v1/directory/vendor-publications</c> and <c>PUT …/{entryId}</c> (ARCHITECTURE §4.6,
/// §7.2; SPEC R-VEN-01 – R-VEN-07, §8.26; S8-17): a test result of the vendor side, published by a
/// signed-in user under a contributor profile of the kind vendor or auditor.
/// </summary>
/// <remarks>
/// <para>
/// <b>Who.</b> A confirmed address (SEC-10) and a profile of the caller — a missing one, an unknown
/// one and one of somebody else answer the same 400 (PRV-04) — that is a vendor's or an auditor's:
/// any other kind answers 403 <c>profile-kind</c> (PUB-08). No organisation is read (PUB-04), so
/// the endpoints have no row in the authorization matrix.
/// </para>
/// <para>
/// <b>Order of the answers.</b> The profile first; then every field error as one 400, with
/// <c>scope.productPartIds</c> among them when assessments came without product parts; when that
/// is the only thing wrong, 422 with that field error (PUB-14); then the catalog, the entry and the
/// factory.
/// </para>
/// <para>
/// <b>Antiforgery</b> comes from the platform middleware for every unsafe method, and the rate
/// limit (20 per hour per user 🔧, both endpoints together) from <see cref="RateLimitPolicies.VendorPublication"/>.
/// </para>
/// </remarks>
internal static class VendorPublicationEndpoints
{
    public const string Path = "/vendor-publications";

    private const string PreviewAnswers =
        "200 with product { id, name, vendor } and entry — the entry of the product page's entries, as it would be shown " +
        "after the publication; an id of zeros for a product or an entry that does not exist yet. Body: the body of the " +
        "publication without consent and clientRequestId, which are refused here like every unknown member. Nothing is " +
        "stored. The checks and answers of the publication apply: 400 validation, 400 selection-excluded, 400 antiforgery, " +
        "401, 403 email-unconfirmed, 403 profile-kind, 404 while no catalog release is active, 422 validation at " +
        "scope.productPartIds.";

    private const string Answers =
        "200 with softwareProductId, entryId, versionNumber and publishedAt; the same answer again for the same " +
        "clientRequestId with the same body. Body { contributorProfileId, clientRequestId, productIdentity: " +
        "{ softwareProductId } | { name, vendor, website? }, context: { appTypeIds[], useCaseTemplateIds[]? }, wasTested, " +
        "testEvidences?: [{ testKind, testTypeId?, otherTestTypeName?, testedBy, testDate, testedVersion?, evidenceUrl? }], " +
        "scope?: { productPartIds[] }, assessments?: [{ criterionRevisionId, value, note? }], consent: { givenBy, onBehalfOf, " +
        "consentedAt, evidenceNote?, confirmed } }; the result is always a statement of the vendor side, and a channel member " +
        "is refused like every unknown member. 400 validation at the fields of the body; 400 selection-excluded; 400 " +
        "antiforgery; 401; 403 email-unconfirmed; 403 profile-kind (the profile is neither a vendor's nor an auditor's); " +
        "404 while no catalog release is active; 409 request-conflict (the clientRequestId was used for another request); " +
        "422 validation with a field error at scope.productPartIds (assessments without product parts); 429. At most " +
        "Directory:VendorPublication:MaxTestEvidences test evidences (400 at testEvidences) and at most as many assessments as the " +
        "release has criteria (400 at assessments).";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapPost(Path, PublishAsync)
            .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
            .RequireRateLimiting(RateLimitPolicies.VendorPublication)
            .WithName("PublishVendorTestResult")
            .WithSummary("Publishes a test result of the vendor side under one of the caller's vendor or auditor profiles")
            .WithDescription(Answers)
            .Accepts<VendorPublicationBody>("application/json")
            .Produces<VendorPublicationResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        // Without a :guid constraint, so a malformed id is a 400 like on every write endpoint.
        routes.MapPut(Path + "/{entryId}", RepublishAsync)
            .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
            .RequireRateLimiting(RateLimitPolicies.VendorPublication)
            .WithName("RepublishVendorTestResult")
            .WithSummary("Publishes a new version of a test result of the vendor side, under the profile of its first publication")
            .WithDescription(
                "A new version of the same entry with a consent of its own; productIdentity is not read, the entry has its " +
                "product. " + Answers + " Also: 404 for an entry that does not exist or is no test result of the vendor side; " +
                "409 profile-mismatch (published under another profile); 409 entry-withdrawn; 409 conflict with " +
                "editorDisplayName null while another request publishes or withdraws the same entry.")
            .Accepts<VendorPublicationBody>("application/json")
            .Produces<VendorPublicationResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        // What S55 needs to know before it offers another evidence (SPEC §7.2; S9-06, TD-122).
        routes.MapGet(Path + "/settings", Settings)
            .RequireAuthorization()
            .WithName("GetVendorPublicationSettings")
            .WithSummary("Reads the settings of the vendor publication: the most test evidences of one body")
            .WithDescription(
                "200 { maxTestEvidences }: Directory:VendorPublication:MaxTestEvidences, the most test evidences one " +
                "publication may carry; more are refused with 400 validation at testEvidences. Signed-in users only (401), " +
                "never cached.")
            .Produces<VendorPublicationSettingsResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        // The preview of step 5 (R-VEN-06; S8-17b). It stores nothing, so it has no rate limit of its
        // own (owner decision S8-17 6 (a)); the gate is that of the publication it previews.
        routes.MapPost(Path + "/preview", PreviewAsync)
            .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
            .WithName("PreviewVendorTestResult")
            .WithSummary("The entry card a vendor publication would show, without publishing anything")
            .WithDescription(PreviewAnswers)
            .Accepts<VendorPublicationPreviewBody>("application/json")
            .Produces<VendorPublicationPreviewResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        routes.MapPost(Path + "/{entryId}/preview", PreviewRepublicationAsync)
            .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
            .WithName("PreviewVendorTestResultRepublication")
            .WithSummary("The entry card a new version of a vendor publication would show, without publishing anything")
            .WithDescription(
                "productIdentity is not read, the entry has its product. " + PreviewAnswers + " Also: 404 for an entry that does " +
                "not exist or is no test result of the vendor side; 409 profile-mismatch; 409 entry-withdrawn.")
            .Accepts<VendorPublicationPreviewBody>("application/json")
            .Produces<VendorPublicationPreviewResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
    }

    private static VendorPublicationSettingsResponse Settings(VendorPublicationSettings settings) => new(settings.MaxTestEvidences);

    private static Task<IResult> PreviewAsync(
        VendorPublicationPreviewBody body,
        ClaimsPrincipal user,
        ICallerContributorProfiles callerProfiles,
        IContributorProfiles profiles,
        VendorPublicationService publications,
        AppTimeZone timeZone,
        VendorPublicationSettings settings,
        TimeProvider clock,
        CancellationToken cancellationToken) =>
        HandlePreviewAsync(null, body, user, callerProfiles, profiles, publications, timeZone, settings, clock, cancellationToken);

    private static Task<IResult> PreviewRepublicationAsync(
        Guid entryId,
        VendorPublicationPreviewBody body,
        ClaimsPrincipal user,
        ICallerContributorProfiles callerProfiles,
        IContributorProfiles profiles,
        VendorPublicationService publications,
        AppTimeZone timeZone,
        VendorPublicationSettings settings,
        TimeProvider clock,
        CancellationToken cancellationToken) =>
        HandlePreviewAsync(entryId, body, user, callerProfiles, profiles, publications, timeZone, settings, clock, cancellationToken);

    private static async Task<IResult> HandlePreviewAsync(
        Guid? entryId,
        VendorPublicationPreviewBody body,
        ClaimsPrincipal user,
        ICallerContributorProfiles callerProfiles,
        IContributorProfiles profiles,
        VendorPublicationService publications,
        AppTimeZone timeZone,
        VendorPublicationSettings settings,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        // The preview is read like the publication it stands for. What its body does not have is
        // filled in so that the same checks apply: an id of its own and a consent that names
        // nothing — neither is stored, and the answer shows neither.
        var today = timeZone.DayOf(clock.GetUtcNow());
        var whole = new VendorPublicationBody(
            body.ContributorProfileId,
            Guid.NewGuid(),
            body.ProductIdentity,
            body.Context,
            body.WasTested,
            body.TestEvidences,
            body.Scope,
            body.Assessments,
            new VendorConsentBody("preview", "preview", today, null, true));
        var (input, refusal) = await ReadAsync(entryId, whole, user, callerProfiles, profiles, timeZone, settings, today, cancellationToken);
        if (input is null)
        {
            return refusal!;
        }

        var result = await publications.PreviewAsync(entryId, input, cancellationToken);
        return result.Outcome == VendorPublicationOutcome.Done ? TypedResults.Ok(result.Preview) : Refusal(result.Outcome, result.Errors);
    }

    private static Task<IResult> PublishAsync(
        VendorPublicationBody body,
        ClaimsPrincipal user,
        ICallerContributorProfiles callerProfiles,
        IContributorProfiles profiles,
        VendorPublicationService publications,
        AppTimeZone timeZone,
        VendorPublicationSettings settings,
        TimeProvider clock,
        CancellationToken cancellationToken) =>
        HandleAsync(null, body, user, callerProfiles, profiles, publications, timeZone, settings, clock, cancellationToken);

    private static Task<IResult> RepublishAsync(
        Guid entryId,
        VendorPublicationBody body,
        ClaimsPrincipal user,
        ICallerContributorProfiles callerProfiles,
        IContributorProfiles profiles,
        VendorPublicationService publications,
        AppTimeZone timeZone,
        VendorPublicationSettings settings,
        TimeProvider clock,
        CancellationToken cancellationToken) =>
        HandleAsync(entryId, body, user, callerProfiles, profiles, publications, timeZone, settings, clock, cancellationToken);

    private static async Task<IResult> HandleAsync(
        Guid? entryId,
        VendorPublicationBody body,
        ClaimsPrincipal user,
        ICallerContributorProfiles callerProfiles,
        IContributorProfiles profiles,
        VendorPublicationService publications,
        AppTimeZone timeZone,
        VendorPublicationSettings settings,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        var (input, refusal) = await ReadAsync(
            entryId, body, user, callerProfiles, profiles, timeZone, settings, timeZone.DayOf(clock.GetUtcNow()), cancellationToken);
        if (input is null)
        {
            return refusal!;
        }

        var result = await publications.SubmitAsync(entryId, input, cancellationToken);
        return result.Outcome == VendorPublicationOutcome.Done ? TypedResults.Ok(result.Publication) : Refusal(result.Outcome, result.Errors);
    }

    /// <summary>
    /// The profile and the fields of a body, in the order of the answers: the publication as read,
    /// or the refusal.
    /// </summary>
    private static async Task<(VendorPublicationInput? Input, IResult? Refusal)> ReadAsync(
        Guid? entryId,
        VendorPublicationBody body,
        ClaimsPrincipal user,
        ICallerContributorProfiles callerProfiles,
        IContributorProfiles profiles,
        AppTimeZone timeZone,
        VendorPublicationSettings settings,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        var reading = VendorPublicationBodyReader.Read(body, republishing: entryId is not null, today, timeZone, settings);
        var errors = new Dictionary<string, string[]>(reading.Errors, StringComparer.Ordinal);

        if (body.ContributorProfileId is { } profileId && !errors.ContainsKey(VendorPublicationBodyReader.ProfileField))
        {
            // One answer for a missing profile, an unknown one and one of somebody else: which of
            // them it is says something about another user's profiles (PRV-04).
            if (!await callerProfiles.IsOfCallerAsync(user, profileId, cancellationToken))
            {
                errors[VendorPublicationBodyReader.ProfileField] = [VendorPublicationBodyReader.ProfileMessage];
            }
            else if (!(await profiles.GetAsync([profileId], cancellationToken)).TryGetValue(profileId, out var profile)
                     || profile.Kind is not (PublicContributorKind.Vendor or PublicContributorKind.Auditor))
            {
                // The caller's own profile, so the answer may say what is wrong with it (PUB-08).
                return (null, TypedResults.Problem(
                    detail: "A test result of the vendor side is published under a contributor profile of the kind vendor or auditor.",
                    statusCode: StatusCodes.Status403Forbidden,
                    type: ProblemTypes.ProfileKind));
            }
        }

        if (errors.Count > 0)
        {
            if (reading.ProductPartsMissing)
            {
                errors[VendorPublicationBodyReader.ProductPartsField] = [VendorPublicationBodyReader.ProductPartsMessage];
            }

            return (null, TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation));
        }

        if (reading.Input is not { } input)
        {
            // Nothing else is wrong: assessments without product parts (PUB-14, ARCHITECTURE C54).
            return (null, TypedResults.Problem(new HttpValidationProblemDetails(
                new Dictionary<string, string[]>(StringComparer.Ordinal)
                {
                    [VendorPublicationBodyReader.ProductPartsField] = [VendorPublicationBodyReader.ProductPartsMessage],
                })
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Type = ProblemTypes.Validation,
                Detail = "Assessments need the product parts they are about.",
            }));
        }

        return (input, null);
    }

    /// <summary>The answer of a publication or a preview that did not end <see cref="VendorPublicationOutcome.Done"/>.</summary>
    private static IResult Refusal(VendorPublicationOutcome outcome, IReadOnlyDictionary<string, string[]> errors) =>
        outcome switch
        {
            VendorPublicationOutcome.Invalid => TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(errors, StringComparer.Ordinal), type: ProblemTypes.Validation),
            VendorPublicationOutcome.Excluded => TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(errors, StringComparer.Ordinal),
                detail: "A selected value is excluded by another one.",
                type: ProblemTypes.SelectionExcluded),
            VendorPublicationOutcome.NoActiveRelease => TypedResults.Problem(
                detail: "No catalog release is active.",
                statusCode: StatusCodes.Status404NotFound,
                type: ProblemTypes.NotFound),
            VendorPublicationOutcome.EntryNotFound => TypedResults.Problem(
                detail: "This entry does not exist or is no test result of the vendor side.",
                statusCode: StatusCodes.Status404NotFound,
                type: ProblemTypes.NotFound),
            VendorPublicationOutcome.EntryBusy => TypedResults.Problem(
                detail: "Another request publishes or withdraws this entry right now. Send the request again.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.Conflict,
                extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["editorDisplayName"] = null }),
            VendorPublicationOutcome.ProfileMismatch => TypedResults.Problem(
                detail: "This entry was published under another contributor profile and can be updated only under that profile.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.ProfileMismatch),
            VendorPublicationOutcome.EntryWithdrawn => TypedResults.Problem(
                detail: "This entry was withdrawn and cannot be updated. Publish the test result as a new entry.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.EntryWithdrawn),
            VendorPublicationOutcome.RequestConflict => TypedResults.Problem(
                detail: "This clientRequestId was used for another request.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.RequestConflict),
            _ => throw new InvalidOperationException($"Unknown outcome {outcome} of a vendor publication."),
        };
}
