// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Cryptography;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Tests.Shared.Builders.PublishedDirectory;

/// <summary>
/// A valid <see cref="PublicationRequest"/> per write path, as the path fills it (ARCHITECTURE
/// §4.4 – §4.6; S7-22). A test changes what it is about with a <c>with</c> expression. Every call
/// gets a new client request id with its hash.
/// </summary>
public static class PublicationRequests
{
    /// <summary>The criterion revisions of the default scope; catalog ids without a foreign key.</summary>
    public const int FirstCriterion = 1;
    public const int SecondCriterion = 2;
    public const int ThirdCriterion = 3;

    public static readonly IReadOnlyList<OriginKind> OriginKinds =
        [OriginKind.WorkspacePublication, OriginKind.DirectContribution, OriginKind.VendorPublication];

    /// <summary>The valid request of <paramref name="origin"/>.</summary>
    public static PublicationRequest Of(OriginKind origin, Guid softwareProductId, Guid? contributorProfileId = null) => origin switch
    {
        OriginKind.WorkspacePublication => WorkspacePublication(softwareProductId, contributorProfileId),
        OriginKind.DirectContribution => ExperienceReport(softwareProductId, contributorProfileId),
        OriginKind.VendorPublication => VendorPublication(softwareProductId, contributorProfileId),
        _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, "Unknown origin kind."),
    };

    /// <summary>
    /// Flow B: tested with one procedure evidence, the context of the project's list (one app
    /// type, one use case), a scope of three criteria of which two are assessed.
    /// </summary>
    public static PublicationRequest WorkspacePublication(Guid softwareProductId, Guid? contributorProfileId = null) =>
        Basis(OriginKind.WorkspacePublication, softwareProductId, contributorProfileId) with
        {
            SourceCandidateProductId = Guid.NewGuid(),
            WasTested = true,
            AppTypeKeys = ["web"],
            UseCaseTemplateKeys = ["hr"],
            Scope = DefaultScope,
            Assessments =
            [
                new PublicationAssessment(FirstCriterion, Fulfillment.Fulfilled, "Laut Prüfbericht."),
                new PublicationAssessment(SecondCriterion, Fulfillment.Barrier),
            ],
            TestEvidences = [ProcedureEvidence],
        };

    /// <summary>Flow D: a report with its consent, one stated app type and one assessed criterion with a note.</summary>
    public static PublicationRequest ExperienceReport(Guid softwareProductId, Guid? contributorProfileId = null) =>
        Basis(OriginKind.DirectContribution, softwareProductId, contributorProfileId) with
        {
            AppTypeKeys = ["web"],
            Scope = DefaultScope,
            Assessments = [new PublicationAssessment(FirstCriterion, Fulfillment.Barrier, "Der Dialog ist nicht erreichbar.")],
            ExperienceReport = new PublicationExperienceReport(
                "Mit dem Screenreader gut bedienbar.", "Screenreader", "Version 12", "2026-1"),
        };

    /// <summary>
    /// Flow E: tested with one procedure evidence, a declared context (two app types, two use
    /// cases), the consent record, and a scope of three criteria of which one is assessed.
    /// </summary>
    public static PublicationRequest VendorPublication(Guid softwareProductId, Guid? contributorProfileId = null) =>
        Basis(OriginKind.VendorPublication, softwareProductId, contributorProfileId) with
        {
            WasTested = true,
            AppTypeKeys = ["web", "mobile"],
            UseCaseTemplateKeys = ["hr", "finance"],
            Scope = DefaultScope,
            Assessments = [new PublicationAssessment(ThirdCriterion, Fulfillment.SlightRestriction)],
            TestEvidences = [ProcedureEvidence],
            Consent = new PublicationConsentRecord("Erika Beispiel", "Beispiel GmbH", TestData.DefaultCreatedAt, "per E-Mail"),
        };

    /// <summary>Three criteria that allow all six levels.</summary>
    public static IReadOnlyList<PublicationScopeCriterion> DefaultScope =>
    [
        new(FirstCriterion, Allowing(Rating.All)),
        new(SecondCriterion, Allowing(Rating.All)),
        new(ThirdCriterion, Allowing(Rating.All)),
    ];

    /// <summary>
    /// The catalog's rating flags as the values a scope criterion lists — what a write path does
    /// with <c>ResolvedCatalogCriterion.AllowedRatings</c>.
    /// </summary>
    public static IReadOnlyCollection<Fulfillment> Allowing(Rating ratings) =>
    [
        .. new (Rating Flag, Fulfillment Value)[]
        {
            (Rating.Fulfilled, Fulfillment.Fulfilled),
            (Rating.SlightRestriction, Fulfillment.SlightRestriction),
            (Rating.Restriction, Fulfillment.Restriction),
            (Rating.Barrier, Fulfillment.Barrier),
            (Rating.Blockade, Fulfillment.Blockade),
            (Rating.NotApplicable, Fulfillment.NotApplicable),
        }.Where(level => ratings.HasFlag(level.Flag)).Select(level => level.Value),
    ];

    public static PublicationTestEvidence ProcedureEvidence => new(
        TestKind.Procedure, TestTypeKey: "bitv-software", TestedByName: "Prüfstelle Beispiel",
        TestDate: DateOnly.FromDateTime(TestData.DefaultCreatedAt.UtcDateTime), TestedVersion: "12",
        EvidenceUrl: "https://example.invalid/bericht");

    /// <summary>The same request as a client would send it again: a new id with its hash.</summary>
    public static PublicationRequest AsNewRequest(this PublicationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var clientRequestId = Guid.NewGuid();
        return request with { ClientRequestId = clientRequestId, RequestHash = HashOf(clientRequestId) };
    }

    /// <summary>A stand-in for the hash of a request body: SHA-256 of <paramref name="seed"/>.</summary>
    public static byte[] HashOf(Guid seed) => SHA256.HashData(seed.ToByteArray());

    private static PublicationRequest Basis(OriginKind origin, Guid softwareProductId, Guid? contributorProfileId)
    {
        var clientRequestId = Guid.NewGuid();
        return new PublicationRequest
        {
            OriginKind = origin,
            SoftwareProductId = softwareProductId,
            ContributorProfileId = contributorProfileId ?? Guid.NewGuid(),
            CatalogReleaseVersion = "T.1",
            ClientRequestId = clientRequestId,
            RequestHash = HashOf(clientRequestId),
        };
    }
}
