// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Contribution;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Time;

namespace ProcureAccess.Modules.Directory.VendorPublications;

/// <summary>
/// A vendor publication as the body states it, checked against the field limits (SPEC §7.2, §8.26):
/// texts trimmed, an empty optional text <c>null</c>. The catalog keys — app types, use cases,
/// procedures, product parts — and the criteria are not checked yet: the service asks the catalog.
/// </summary>
/// <param name="SoftwareProductId">The chosen product of the directory, or <c>null</c> with <paramref name="NewProduct"/>; both <c>null</c> for a republication, whose entry has its product.</param>
/// <param name="UseCaseTemplateIds">As sent, so an error can name the position; an empty or repeated key counts once.</param>
/// <param name="ProductPartIds">Empty without assessments.</param>
internal sealed record VendorPublicationInput(
    Guid ContributorProfileId,
    Guid ClientRequestId,
    Guid? SoftwareProductId,
    NewProductIdentity? NewProduct,
    IReadOnlyList<string?> AppTypeIds,
    IReadOnlyList<string?> UseCaseTemplateIds,
    bool WasTested,
    IReadOnlyList<PublicationTestEvidence> TestEvidences,
    IReadOnlyList<string?> ProductPartIds,
    IReadOnlyList<PublicationAssessment> Assessments,
    PublicationConsentRecord Consent);

/// <param name="Input">The publication, or <c>null</c> when a field is wrong or the product parts are missing.</param>
/// <param name="Errors">Field errors keyed by the path of the body; empty when nothing is wrong.</param>
/// <param name="ProductPartsMissing">Assessments were sent without product parts (PUB-14: 422 when nothing else is wrong).</param>
internal sealed record VendorPublicationReading(
    VendorPublicationInput? Input,
    IReadOnlyDictionary<string, string[]> Errors,
    bool ProductPartsMissing);

/// <summary>
/// Reads the body of a vendor publication (S8-17; SPEC §8.26). Pure: the caller gives the day of
/// 🔧 <c>App:TimeZone</c> no date may lie after.
/// </summary>
internal static class VendorPublicationBodyReader
{
    public const string ProfileField = "contributorProfileId";
    public const string RequestIdField = "clientRequestId";
    public const string ProductField = "productIdentity";
    public const string AppTypesField = "context.appTypeIds";
    public const string UseCasesField = "context.useCaseTemplateIds";
    public const string WasTestedField = "wasTested";
    public const string EvidencesField = "testEvidences";
    public const string ScopeField = "scope";
    public const string ProductPartsField = "scope.productPartIds";
    public const string AssessmentsField = "assessments";
    public const string ConsentField = "consent";

    public const string ProfileMessage = "One of your contributor profiles is required.";

    public const string ProductPartsMessage = "With assessments the product parts are required.";

    private static readonly Dictionary<string, TestKind> Kinds = new(StringComparer.Ordinal)
    {
        ["procedure"] = TestKind.Procedure,
        ["other"] = TestKind.Other,
        ["own"] = TestKind.Own,
    };

    /// <param name="body">The body as sent.</param>
    /// <param name="republishing"><c>true</c> for the <c>PUT</c>: <c>productIdentity</c> is not read.</param>
    /// <param name="today">The current day of 🔧 <c>App:TimeZone</c>.</param>
    /// <param name="timeZone">Turns the day of the consent into the moment that is stored: the start of that day.</param>
    /// <param name="settings">The 🔧 limit on the test evidences of one body (SPEC §7.2).</param>
    public static VendorPublicationReading Read(
        VendorPublicationBody body, bool republishing, DateOnly today, AppTimeZone timeZone, VendorPublicationSettings settings)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(timeZone);
        ArgumentNullException.ThrowIfNull(settings);
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        if (body.ContributorProfileId is null || body.ContributorProfileId == Guid.Empty)
        {
            errors[ProfileField] = [ProfileMessage];
        }

        if (body.ClientRequestId is null || body.ClientRequestId == Guid.Empty)
        {
            errors[RequestIdField] = ["The id of the form instance is required."];
        }

        var (productId, newProduct) = republishing ? (null, null) : Product(body.ProductIdentity, errors);

        if (body.Context?.AppTypeIds is not { } appTypeIds || !appTypeIds.Any(id => !string.IsNullOrEmpty(id)))
        {
            errors[AppTypesField] = ["At least one app type is required."];
            appTypeIds = [];
        }

        if (body.WasTested is null)
        {
            errors[WasTestedField] = ["Whether the product was tested for accessibility is required."];
        }

        var evidences = Evidences(body, today, settings.MaxTestEvidences, errors);
        var assessments = Assessments(body.Assessments, errors);

        var productParts = body.Scope?.ProductPartIds ?? [];
        var hasProductParts = productParts.Any(id => !string.IsNullOrEmpty(id));
        var productPartsMissing = assessments.Count > 0 && !hasProductParts;
        if (body.Scope is not null && (body.Assessments?.Count ?? 0) == 0)
        {
            // No assessment, no scope: the entry then shows no comparison at all instead of a row of „Nicht eingeschätzt“ (owner decision S8-17 5 (a)).
            errors[ScopeField] = ["Product parts are stated only together with assessments."];
        }

        var consent = Consent(body.Consent, today, timeZone, errors);

        var input = errors.Count > 0 || productPartsMissing
            ? null
            : new VendorPublicationInput(
                body.ContributorProfileId!.Value,
                body.ClientRequestId!.Value,
                productId,
                newProduct,
                appTypeIds,
                body.Context?.UseCaseTemplateIds ?? [],
                body.WasTested!.Value,
                evidences,
                productParts,
                assessments,
                consent!);
        return new VendorPublicationReading(input, errors, productPartsMissing);
    }

    /// <summary>
    /// The hash that tells a request sent again from another one under the same id (PUB-06): the
    /// entry of a republication, the profile, the product as the client named it, and every field
    /// that is stored — the consent too —, in a fixed order, so the same choices in another order
    /// are the same request. Every text is length-prefixed, so two fields cannot run into each other.
    /// </summary>
    /// <param name="entryId">The entry a <c>PUT</c> names; <c>null</c> for a new entry.</param>
    /// <param name="input">The publication as read.</param>
    /// <param name="appTypeKeys">The app types the catalog accepted, distinct.</param>
    /// <param name="productPartKeys">The product parts the catalog accepted, distinct; empty without assessments.</param>
    public static byte[] RequestHashOf(
        Guid? entryId, VendorPublicationInput input, IReadOnlyList<string> appTypeKeys, IReadOnlyList<string> productPartKeys)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(appTypeKeys);
        ArgumentNullException.ThrowIfNull(productPartKeys);
        var text = new StringBuilder("vendor-publication/1");
        void Field(string? value) =>
            text.Append('|').Append(value is null ? "-" : string.Create(CultureInfo.InvariantCulture, $"{value.Length}:{value}"));
        void Keys(string name, IEnumerable<string> keys)
        {
            text.Append('|').Append(name);
            foreach (var key in keys.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
            {
                Field(key);
            }
        }

        Field(entryId?.ToString("D"));
        Field(input.ContributorProfileId.ToString("D"));
        Field(input.SoftwareProductId?.ToString("D"));
        Field(input.NewProduct?.Name);
        Field(input.NewProduct?.VendorName);
        Field(input.NewProduct?.WebsiteUrl);
        Keys("appTypes", appTypeKeys);
        Keys("useCases", input.UseCaseTemplateIds.Where(id => !string.IsNullOrEmpty(id)).Select(id => id!));
        Field(input.WasTested ? "tested" : "notTested");

        text.Append("|evidences");
        foreach (var evidence in input.TestEvidences
                     .OrderBy(e => e.TestKind)
                     .ThenBy(e => e.TestTypeKey, StringComparer.Ordinal)
                     .ThenBy(e => e.OtherTestTypeName, StringComparer.Ordinal)
                     .ThenBy(e => e.TestedByName, StringComparer.Ordinal)
                     .ThenBy(e => e.TestDate)
                     .ThenBy(e => e.TestedVersion, StringComparer.Ordinal)
                     .ThenBy(e => e.EvidenceUrl, StringComparer.Ordinal))
        {
            Field(((int)evidence.TestKind).ToString(CultureInfo.InvariantCulture));
            Field(evidence.TestTypeKey);
            Field(evidence.OtherTestTypeName);
            Field(evidence.TestedByName);
            Field(evidence.TestDate?.ToString("O", CultureInfo.InvariantCulture));
            Field(evidence.TestedVersion);
            Field(evidence.EvidenceUrl);
        }

        Keys("productParts", productPartKeys);
        text.Append("|assessments");
        foreach (var assessment in input.Assessments
                     .OrderBy(a => a.CriterionRevisionId).ThenBy(a => a.Fulfillment).ThenBy(a => a.EvidenceNote, StringComparer.Ordinal))
        {
            Field(assessment.CriterionRevisionId.ToString(CultureInfo.InvariantCulture));
            Field(((int)assessment.Fulfillment).ToString(CultureInfo.InvariantCulture));
            Field(assessment.EvidenceNote);
        }

        text.Append("|consent");
        Field(input.Consent.ConsentGivenBy);
        Field(input.Consent.OnBehalfOf);
        Field(input.Consent.ConsentedAt.ToString("O", CultureInfo.InvariantCulture));
        Field(input.Consent.EvidenceNote);
        return SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString()));
    }

    private static (Guid? ProductId, NewProductIdentity? NewProduct) Product(
        VendorProductIdentityBody? identity, Dictionary<string, string[]> errors)
    {
        var namesNew = identity is { Name: not null } or { Vendor: not null } or { Website: not null };
        if (identity is null || (identity.SoftwareProductId is null) == !namesNew)
        {
            errors[ProductField] =
                ["Either softwareProductId (a product of the directory) or name, vendor and website (a new product) is required, not both."];
            return (null, null);
        }

        if (identity.SoftwareProductId is { } productId)
        {
            if (productId == Guid.Empty)
            {
                errors[$"{ProductField}.softwareProductId"] = ["This product is not in the directory."];
            }

            return (productId, null);
        }

        var name = Line(identity.Name, $"{ProductField}.name", SoftwareProduct.NameMaxLength, errors, required: true);
        var vendor = Line(identity.Vendor, $"{ProductField}.vendor", SoftwareProduct.NameMaxLength, errors, required: true);
        var website = Url(identity.Website, $"{ProductField}.website", errors);
        return (null, name is null || vendor is null ? null : new NewProductIdentity(name, vendor, website));
    }

    private static List<PublicationTestEvidence> Evidences(
        VendorPublicationBody body, DateOnly today, int maxEvidences, Dictionary<string, string[]> errors)
    {
        var sent = body.TestEvidences ?? [];
        var evidences = new List<PublicationTestEvidence>();
        if (sent.Count > maxEvidences)
        {
            // SPEC §7.2 (S9-06, TD-122): refused as a whole, without a look at the single evidences.
            errors[EvidencesField] = [$"At most {maxEvidences} test evidences; the request lists {sent.Count}."];
            return evidences;
        }

        if (body.WasTested == true && sent.Count == 0)
        {
            errors[EvidencesField] = ["A tested product needs at least one test evidence."];
        }
        else if (body.WasTested == false && sent.Count > 0)
        {
            errors[EvidencesField] = ["Only a tested product has test evidences."];
        }

        var procedures = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < sent.Count; index++)
        {
            var field = $"{EvidencesField}[{index}]";
            if (sent[index] is not { } evidence)
            {
                errors[field] = ["A test evidence names its kind, who tested and when."];
                continue;
            }

            var known = Kinds.TryGetValue(evidence.TestKind ?? string.Empty, out var kind);
            if (!known)
            {
                errors[$"{field}.testKind"] = [$"The test kind must be one of: {string.Join(", ", Kinds.Keys)}."];
            }

            // The kind decides which of the two names exists (C46), as in the Workspace.
            var testType = Line(evidence.TestTypeId, $"{field}.testTypeId", Text.ValueKeyMaxLength, errors, required: known && kind == TestKind.Procedure);
            if (known && kind != TestKind.Procedure && testType is not null)
            {
                errors[$"{field}.testTypeId"] = ["Only an evidence of the kind procedure names a test type."];
            }
            else if (testType is not null && !procedures.Add(testType))
            {
                errors[$"{field}.testTypeId"] = ["Each procedure has one test evidence."];
            }

            var otherName = Line(
                evidence.OtherTestTypeName, $"{field}.otherTestTypeName", PublishedTestEvidence.OtherTestTypeNameMaxLength, errors,
                required: known && kind == TestKind.Other);
            if (known && kind != TestKind.Other && otherName is not null)
            {
                errors[$"{field}.otherTestTypeName"] = ["Only an evidence of the kind other names its procedure."];
            }

            var testedBy = Line(evidence.TestedBy, $"{field}.testedBy", PublishedTestEvidence.FactMaxLength, errors, required: true);
            if (evidence.TestDate is null)
            {
                errors[$"{field}.testDate"] = ["The test date is required."];
            }
            else if (evidence.TestDate > today)
            {
                errors[$"{field}.testDate"] = ["The test date lies in the future."];
            }

            var version = Line(evidence.TestedVersion, $"{field}.testedVersion", PublishedTestEvidence.FactMaxLength, errors);
            var url = Url(evidence.EvidenceUrl, $"{field}.evidenceUrl", errors);
            if (known)
            {
                evidences.Add(new PublicationTestEvidence(kind, testType, otherName, testedBy, evidence.TestDate, version, url));
            }
        }

        return evidences;
    }

    private static List<PublicationAssessment> Assessments(
        IReadOnlyList<VendorAssessmentBody?>? sent, Dictionary<string, string[]> errors)
    {
        var assessments = new List<PublicationAssessment>();
        for (var index = 0; index < (sent?.Count ?? 0); index++)
        {
            var field = $"{AssessmentsField}[{index}]";
            if (sent![index] is not { } assessment)
            {
                errors[field] = ["An assessment names a criterion and a value."];
                continue;
            }

            if (assessment.CriterionRevisionId is null)
            {
                errors[$"{field}.criterionRevisionId"] = ["The criterion is required."];
            }

            if (!ContributionBodyReader.TryReadLevel(assessment.Value, out var level))
            {
                errors[$"{field}.value"] =
                    [$"The value must be one of: {string.Join(", ", ContributionBodyReader.LevelNames)}. A criterion that is not assessed is left out."];
            }

            var note = Note(assessment.Note, $"{field}.note", errors);
            if (assessment.CriterionRevisionId is { } criterion && level != Fulfillment.Unknown)
            {
                assessments.Add(new PublicationAssessment(criterion, level, note));
            }
        }

        return assessments;
    }

    private static PublicationConsentRecord? Consent(
        VendorConsentBody? consent, DateOnly today, AppTimeZone timeZone, Dictionary<string, string[]> errors)
    {
        // A missing consent names each of its required fields, so a form shows them all (PUB-08).
        var givenBy = Line(consent?.GivenBy, $"{ConsentField}.givenBy", PublicationConsent.FieldMaxLength, errors, required: true);
        var onBehalfOf = Line(consent?.OnBehalfOf, $"{ConsentField}.onBehalfOf", PublicationConsent.FieldMaxLength, errors, required: true);
        var note = Line(consent?.EvidenceNote, $"{ConsentField}.evidenceNote", PublicationConsent.FieldMaxLength, errors);
        if (consent?.ConsentedAt is not { } day)
        {
            errors[$"{ConsentField}.consentedAt"] = ["The date of the consent is required."];
        }
        else if (day > today)
        {
            errors[$"{ConsentField}.consentedAt"] = ["The date of the consent lies in the future."];
        }
        else if (day <= DateOnly.MinValue.AddDays(1))
        {
            // The start of the first day of the calendar has no moment in a zone east of UTC.
            errors[$"{ConsentField}.consentedAt"] = ["The date of the consent cannot be stored."];
        }

        if (consent?.Confirmed != true)
        {
            errors[$"{ConsentField}.confirmed"] = ["A test result is published only with the confirmed consent of the commissioning party."];
        }

        return givenBy is null || onBehalfOf is null || consent?.ConsentedAt is not { } consentedOn || errors.ContainsKey($"{ConsentField}.consentedAt")
            ? null
            : new PublicationConsentRecord(givenBy, onBehalfOf, timeZone.StartOf(consentedOn), note);
    }

    /// <summary>A text of one line: trimmed, within its limit, without control characters (a U+0000 never reaches PostgreSQL); empty is none.</summary>
    private static string? Line(string? value, string field, int maxLength, Dictionary<string, string[]> errors, bool required = false)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            if (required)
            {
                errors[field] = ["Required."];
            }

            return null;
        }

        if (trimmed.Length > maxLength)
        {
            errors[field] = [$"At most {maxLength} characters."];
        }
        else if (trimmed.Any(char.IsControl))
        {
            errors[field] = ["No control characters."];
        }

        return trimmed;
    }

    /// <summary>The note of an assessment: may have several lines, but no U+0000 (Platform's rule, #528; the JSON reader refuses it first).</summary>
    private static string? Note(string? value, string field, Dictionary<string, string[]> errors)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        if (trimmed.Length > PublishedAssessment.EvidenceNoteMaxLength)
        {
            errors[field] = [$"At most {PublishedAssessment.EvidenceNoteMaxLength} characters."];
        }
        else if (RequestText.HasNul(trimmed))
        {
            errors[field] = [RequestText.NulMessage];
        }

        return trimmed;
    }

    /// <summary>An optional <c>https</c> address within its limit (SPEC §7.2), as the product request reads it.</summary>
    private static string? Url(string? value, string field, Dictionary<string, string[]> errors)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        if (trimmed.Length > Text.UrlMaxLength)
        {
            errors[field] = [$"At most {Text.UrlMaxLength} characters."];
        }
        else if (trimmed.Any(char.IsWhiteSpace)
                 || trimmed.Any(char.IsControl)
                 || !Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
                 || uri.Scheme != Uri.UriSchemeHttps
                 || string.IsNullOrEmpty(uri.Host))
        {
            errors[field] = ["An address that starts with https:// is required."];
        }

        return trimmed;
    }
}
