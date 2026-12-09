// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Contribution;

/// <summary>A checked body of the contribution endpoint: texts trimmed, an empty optional text <c>null</c>.</summary>
/// <param name="AppTypeIds">As sent, so a field error can name the position of a value; the catalog checks them.</param>
/// <param name="Assessments">In the order sent, so a refusal can name the position.</param>
internal sealed record ContributionInput(
    Guid ContributorProfileId,
    Guid ClientRequestId,
    string Narrative,
    string? AssistiveTechnologyContext,
    string? ProductVersionUsed,
    IReadOnlyList<string?> AppTypeIds,
    string ConsentTextVersion,
    IReadOnlyList<PublicationAssessment> Assessments);

/// <summary>
/// What <see cref="ContributionBodyReader.Read"/> made of a body: the input when nothing is
/// wrong, else the field errors, keyed as the client sends the fields (API-01).
/// </summary>
/// <param name="ConsentGiven">
/// <c>false</c> is no entry of <paramref name="Errors"/>: it is its own answer (422, PRV-09) when
/// it is the only thing wrong, and the endpoint adds it as one more field error among others.
/// </param>
internal sealed record ContributionReading(
    ContributionInput? Input,
    IReadOnlyDictionary<string, string[]> Errors,
    bool ConsentGiven);

/// <summary>
/// The field checks of an experience report (SPEC R-CTR-02, R-CTR-03, §7.2, §8.23; PRV-09; S8-13).
/// Pure: whether the profile is the caller's, whether the app types exist and which criteria may
/// be assessed are checked where the data is.
/// </summary>
internal static class ContributionBodyReader
{
    public const string ProfileField = "contributorProfileId";
    public const string RequestIdField = "clientRequestId";
    public const string NarrativeField = "narrative";
    public const string AssistiveTechnologyField = "assistiveTechnologyContext";
    public const string ProductVersionField = "productVersionUsed";
    public const string ContextField = "context";
    public const string ConsentField = "consent";
    public const string ConsentTextVersionField = "consent.textVersion";
    public const string AssessmentsField = "assessments";

    /// <summary>The levels a report may state, by the names of the read side (<c>EntryWireNames</c>); never <c>unknown</c>.</summary>
    private static readonly Dictionary<string, Fulfillment> Levels = new(StringComparer.Ordinal)
    {
        ["fulfilled"] = Fulfillment.Fulfilled,
        ["slightRestriction"] = Fulfillment.SlightRestriction,
        ["restriction"] = Fulfillment.Restriction,
        ["barrier"] = Fulfillment.Barrier,
        ["blockade"] = Fulfillment.Blockade,
        ["notApplicable"] = Fulfillment.NotApplicable,
    };

    public static IReadOnlyCollection<string> LevelNames => Levels.Keys;

    /// <summary>The level of its name in a body; <c>false</c> for any other text and for „unknown“, which no body states (S8-17 uses it too).</summary>
    public static bool TryReadLevel(string? name, out Fulfillment level)
    {
        level = Fulfillment.Unknown;
        return name is not null && Levels.TryGetValue(name, out level);
    }

    public static ContributionReading Read(ContributionBody body, ContributionSettings settings)
    {
        ArgumentNullException.ThrowIfNull(body);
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

        var narrative = Text(body.Narrative, NarrativeField, ExperienceReport.NarrativeMaxLength, errors);
        if (narrative is null && !errors.ContainsKey(NarrativeField))
        {
            errors[NarrativeField] = ["The report is required."];
        }

        var assistiveTechnology = Text(body.AssistiveTechnologyContext, AssistiveTechnologyField, ExperienceReport.ContextMaxLength, errors);
        var productVersion = Text(body.ProductVersionUsed, ProductVersionField, ExperienceReport.ContextMaxLength, errors);

        var consentGiven = body.Consent?.Given == true;
        // Only a consent that was given names a wording: without it the answer is about the consent.
        if (consentGiven && body.Consent!.TextVersion != settings.ConsentTextVersion)
        {
            errors[ConsentTextVersionField] =
                [$"The consent must name the version of the consent text shown now ('{settings.ConsentTextVersion}'). Load the form again."];
        }

        var assessments = Assessments(body.Assessments, errors);
        var input = errors.Count > 0 || !consentGiven
            ? null
            : new ContributionInput(
                body.ContributorProfileId!.Value,
                body.ClientRequestId!.Value,
                narrative!,
                assistiveTechnology,
                productVersion,
                body.Context?.AppTypeIds ?? [],
                settings.ConsentTextVersion,
                assessments);
        return new ContributionReading(input, errors, consentGiven);
    }

    /// <summary>One answer for a missing profile, an unknown one and one of somebody else (PRV-04).</summary>
    public const string ProfileMessage = "One of your contributor profiles is required.";

    public const string ConsentMessage = "An experience report is published only with consent.";

    /// <summary>
    /// SHA-256 of what the request publishes (PUB-06, C64): the product as the client named it, the
    /// profile, the texts as stored, the consent text, the app types and the assessments — each
    /// list in a fixed order, so sending the same choices in another order is the same request.
    /// Every text is written with its length, so no content can imitate a field boundary.
    /// </summary>
    public static byte[] RequestHashOf(Guid productId, ContributionInput input, IReadOnlyList<string> appTypeKeys)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(appTypeKeys);
        var text = new StringBuilder("experience-report/1");
        void Field(string? value) =>
            text.Append('|').Append(value is null ? "-" : string.Create(CultureInfo.InvariantCulture, $"{value.Length}:{value}"));

        Field(productId.ToString("D"));
        Field(input.ContributorProfileId.ToString("D"));
        Field(input.Narrative);
        Field(input.AssistiveTechnologyContext);
        Field(input.ProductVersionUsed);
        Field(input.ConsentTextVersion);
        text.Append("|appTypes");
        foreach (var key in appTypeKeys.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            Field(key);
        }

        text.Append("|assessments");
        foreach (var assessment in input.Assessments
                     .OrderBy(a => a.CriterionRevisionId).ThenBy(a => a.Fulfillment).ThenBy(a => a.EvidenceNote, StringComparer.Ordinal))
        {
            Field(assessment.CriterionRevisionId.ToString(CultureInfo.InvariantCulture));
            Field(((int)assessment.Fulfillment).ToString(CultureInfo.InvariantCulture));
            Field(assessment.EvidenceNote);
        }

        return SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString()));
    }

    private static List<PublicationAssessment> Assessments(
        IReadOnlyList<ContributionAssessmentBody?>? sent, Dictionary<string, string[]> errors)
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

            if (assessment.Value is null || !Levels.TryGetValue(assessment.Value, out var level))
            {
                errors[$"{field}.value"] =
                    [$"The value must be one of: {string.Join(", ", Levels.Keys)}. A criterion that is not assessed is left out."];
                level = Fulfillment.Unknown;
            }

            var note = Text(assessment.Note, $"{field}.note", PublishedAssessment.EvidenceNoteMaxLength, errors);
            if (assessment.CriterionRevisionId is { } criterion && level != Fulfillment.Unknown)
            {
                assessments.Add(new PublicationAssessment(criterion, level, note));
            }
        }

        return assessments;
    }

    /// <summary>
    /// <paramref name="value"/> trimmed, <c>null</c> when nothing is left; longer than
    /// <paramref name="maxLength"/> after trimming adds an error at <paramref name="field"/>.
    /// </summary>
    private static string? Text(string? value, string field, int maxLength, Dictionary<string, string[]> errors)
    {
        var trimmed = value?.Trim();
        if (trimmed?.Length > maxLength)
        {
            errors[field] = [$"At most {maxLength} characters."];
        }

        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}
