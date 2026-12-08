// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json.Serialization;

namespace ProcureAccess.Modules.Directory.Contribution;

// Body and answer of the contribution endpoint (SPEC §8.23; S8-13). Internal like the endpoint.
// An unknown member of the body is refused — also `channel` and every form of a use case: an
// experience report is always „Unabhängige Angaben“ and never carries a use case, and nothing a
// client sends can say otherwise (PUB-03, PUB-16, C57). There is no member for a test status or
// a test evidence either (SIG-12).

/// <param name="ContributorProfileId">One of the caller's contributor profiles (SPEC §8.18).</param>
/// <param name="ClientRequestId">The id of the form instance (PUB-06).</param>
/// <param name="Narrative">The report; required, at most 5 000 characters after trimming (SPEC §7.2).</param>
/// <param name="AssistiveTechnologyContext">Optional, at most 200 characters.</param>
/// <param name="ProductVersionUsed">Optional, at most 200 characters.</param>
/// <param name="Context">The app types the product was used as; optional.</param>
/// <param name="Consent">Required (PRV-09).</param>
/// <param name="Assessments">Single criteria, optional; only those the catalog offers for the stated app types (CAT-15).</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record ContributionBody(
    Guid? ContributorProfileId,
    Guid? ClientRequestId,
    string? Narrative,
    string? AssistiveTechnologyContext,
    string? ProductVersionUsed,
    ContributionContextBody? Context,
    ContributionConsentBody? Consent,
    IReadOnlyList<ContributionAssessmentBody?>? Assessments);

/// <param name="AppTypeIds">App types by catalog key; empty or missing for no statement.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record ContributionContextBody(IReadOnlyList<string?>? AppTypeIds);

/// <param name="Given">Must be <c>true</c>.</param>
/// <param name="TextVersion">The version of the consent text the form showed.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record ContributionConsentBody(bool? Given, string? TextVersion);

/// <param name="CriterionRevisionId">A requirement criterion of the active release.</param>
/// <param name="Value">
/// <c>fulfilled</c>, <c>slightRestriction</c>, <c>restriction</c>, <c>barrier</c>,
/// <c>blockade</c> or <c>notApplicable</c>, as far as the criterion allows it. Never
/// <c>unknown</c>: a criterion that is not assessed is left out.
/// </param>
/// <param name="Note">Optional, at most 1 000 characters after trimming.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record ContributionAssessmentBody(int? CriterionRevisionId, string? Value, string? Note);

/// <summary>
/// What was published: the public ids of the product and the entry, the number of the version
/// and its moment. Nothing of the profile, and nothing of the consent (PRV-09).
/// </summary>
/// <param name="SoftwareProductId">The product the report is shown under: the one named, or the one it was merged into.</param>
internal sealed record ContributionResponse(Guid SoftwareProductId, Guid EntryId, int VersionNumber, DateTimeOffset PublishedAt);
