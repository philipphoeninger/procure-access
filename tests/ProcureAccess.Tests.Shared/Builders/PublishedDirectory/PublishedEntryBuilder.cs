// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Cryptography;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Tests.Shared.Builders.PublishedDirectory;

/// <summary>
/// Builds a published entry with its first version, valid for its origin kind
/// (<see cref="DirectoryData"/>): the channel follows the origin, and each origin gets the content
/// its write path produces (ARCHITECTURE §4.4 – §4.6).
/// </summary>
internal sealed class PublishedEntryBuilder(OriginKind originKind) : Builder<PublishedDirectoryEntry>
{
    /// <summary>The criterion revisions of the default assessments; catalog ids without a foreign key.</summary>
    public const int FirstCriterionRevisionId = 1;
    public const int SecondCriterionRevisionId = 2;

    private readonly List<(int CriterionRevisionId, Fulfillment Fulfillment, string? Note)> _assessments = [];
    private SoftwareProduct? _product;
    private Guid _contributorProfileId = Guid.NewGuid();
    private Guid? _sourceCandidateProductId;
    private DateTimeOffset _publishedAt = DirectoryData.DefaultPublishedAt;
    private string _catalogReleaseVersion = "T.1";
    private bool _wasTested = true;
    private bool _defaultAssessments = true;
    private (string[] AppTypes, string[] UseCases)? _context;
    private bool _withoutContext;
    private List<PublishedTestEvidenceFacts>? _evidences;
    private (string Narrative, string? AssistiveTechnology, string? ProductVersion) _report =
        ("Mit dem Screenreader gut bedienbar.", "Screenreader", "Version 12");

    /// <summary>The product the entry is about; a new one unless set. Store it once when several entries share it.</summary>
    public PublishedEntryBuilder About(SoftwareProduct product)
    {
        _product = product;
        return this;
    }

    public PublishedEntryBuilder PublishedBy(Guid contributorProfileId)
    {
        _contributorProfileId = contributorProfileId;
        return this;
    }

    public PublishedEntryBuilder PublishedAt(DateTimeOffset publishedAt)
    {
        _publishedAt = publishedAt;
        return this;
    }

    public PublishedEntryBuilder PinnedTo(string catalogReleaseVersion)
    {
        _catalogReleaseVersion = catalogReleaseVersion;
        return this;
    }

    /// <summary>The candidate product of a workspace publication.</summary>
    public PublishedEntryBuilder FromCandidate(Guid candidateProductId)
    {
        _sourceCandidateProductId = candidateProductId;
        return this;
    }

    /// <summary>„Auf Barrierefreiheit geprüft: Nein“ for a test-result entry: no evidence.</summary>
    public PublishedEntryBuilder NotTested()
    {
        _wasTested = false;
        return this;
    }

    /// <summary>Replaces the default assessments by the ones added with this method.</summary>
    public PublishedEntryBuilder WithAssessment(int criterionRevisionId, Fulfillment fulfillment, string? note = null)
    {
        _defaultAssessments = false;
        _assessments.Add((criterionRevisionId, fulfillment, note));
        return this;
    }

    /// <summary>
    /// The context of the entry's versions instead of the default of its origin (Flow B: web and
    /// hr, Flow E: web and mobile, Flow D: web). The source still follows the origin.
    /// </summary>
    public PublishedEntryBuilder InContext(string[] appTypeKeys, string[] useCaseTemplateKeys)
    {
        _context = (appTypeKeys, useCaseTemplateKeys);
        return this;
    }

    /// <summary>
    /// Replaces the default procedure evidence of a tested entry by an evidence of
    /// <paramref name="testTypeKey"/>; call it more than once for several (one per procedure).
    /// </summary>
    /// <summary>A version that states no context: no app type, no use case and no context source (C32).</summary>
    public PublishedEntryBuilder WithoutContext()
    {
        _withoutContext = true;
        return this;
    }

    public PublishedEntryBuilder WithProcedureEvidence(string testTypeKey) =>
        WithEvidence(new PublishedTestEvidenceFacts(TestKind.Procedure, TestTypeKey: testTypeKey));

    /// <summary>„Andere Prüfung“ (with its name) or „Eigene Prüfung“ instead of the default evidence (C67).</summary>
    public PublishedEntryBuilder WithEvidenceOfKind(TestKind kind) =>
        WithEvidence(kind == TestKind.Other
            ? new PublishedTestEvidenceFacts(TestKind.Other, OtherTestTypeName: "Prüfung nach Hausstandard")
            : new PublishedTestEvidenceFacts(kind));

    /// <summary>Adds an evidence with every fact a test wants to read back; replaces the default evidence.</summary>
    public PublishedEntryBuilder WithEvidence(PublishedTestEvidenceFacts facts)
    {
        _evidences ??= [];
        _evidences.Add(facts);
        return this;
    }

    /// <summary>No assessment rows: a Flow E version without assessments (C54).</summary>
    /// <summary>What an experience report says, instead of the default text (the content a purge removes, PRV-10).</summary>
    public PublishedEntryBuilder Saying(string narrative, string? assistiveTechnology = null, string? productVersion = null)
    {
        _report = (narrative, assistiveTechnology, productVersion);
        return this;
    }

    public PublishedEntryBuilder WithoutAssessments()
    {
        _defaultAssessments = false;
        _assessments.Clear();
        return this;
    }

    public override PublishedDirectoryEntry Build()
    {
        var product = _product ?? DirectoryData.ASoftwareProduct().Build();
        var channel = originKind == OriginKind.VendorPublication ? Channel.VendorOrAuditor : Channel.Independent;
        var entry = PublishedEntry.Create(product, channel, originKind, _contributorProfileId, _publishedAt, _sourceCandidateProductId);
        var version = BuildVersion(entry, versionNumber: 1, _publishedAt);
        entry.ShowVersion(version);
        return new PublishedDirectoryEntry(product, entry, version);
    }

    /// <summary>
    /// A further version of <paramref name="published"/> with this builder's content — what a
    /// republication stores. The entry is not moved to it: call
    /// <see cref="PublishedEntry.ShowVersion"/> where the test is about that.
    /// </summary>
    public PublishedEntryVersion BuildNextVersion(PublishedDirectoryEntry published, int versionNumber, DateTimeOffset publishedAt) =>
        BuildVersion(published.Entry, versionNumber, publishedAt);

    private PublishedEntryVersion BuildVersion(PublishedEntry entry, int versionNumber, DateTimeOffset publishedAt)
    {
        var clientRequestId = Guid.NewGuid();
        var isReport = originKind == OriginKind.DirectContribution;
        var version = PublishedEntryVersion.Create(
            entry, versionNumber, publishedAt, _catalogReleaseVersion,
            wasTested: isReport ? null : _wasTested,
            clientRequestId, SHA256.HashData(clientRequestId.ToByteArray()));

        switch (originKind)
        {
            case OriginKind.WorkspacePublication when !_withoutContext:
                version.StateContext(ContextSource.ProjectSelection, _context?.AppTypes ?? ["web"], _context?.UseCases ?? ["hr"]);
                break;
            case OriginKind.WorkspacePublication:
                break;
            case OriginKind.VendorPublication:
                version.StateContext(ContextSource.VendorDeclared, _context?.AppTypes ?? ["web", "mobile"], _context?.UseCases ?? []);
                version.AttachConsent("Erika Beispiel", "Beispiel GmbH", publishedAt, "per E-Mail");
                break;
            default:
                if (!_withoutContext)
                {
                    version.StateContext(ContextSource.ContributorDeclared, _context?.AppTypes ?? ["web"], _context?.UseCases ?? []);
                }

                version.AttachExperienceReport(
                    _report.Narrative, _report.AssistiveTechnology, _report.ProductVersion, publishedAt, "2026-1");
                break;
        }

        if (version.WasTested == true)
        {
            foreach (var evidence in _evidences ?? [new PublishedTestEvidenceFacts(
                TestKind.Procedure, TestTypeKey: "bitv-software", TestedByName: "Prüfstelle Beispiel",
                TestDate: DateOnly.FromDateTime(publishedAt.UtcDateTime), TestedVersion: "12",
                EvidenceUrl: "https://example.invalid/bericht")])
            {
                version.AddTestEvidence(evidence);
            }
        }

        var assessments = _defaultAssessments
            ? isReport
                ? [(FirstCriterionRevisionId, Fulfillment.Barrier, "Der Dialog ist nicht erreichbar.")]
                : [(FirstCriterionRevisionId, Fulfillment.Fulfilled, "Laut Prüfbericht."), (SecondCriterionRevisionId, Fulfillment.Unknown, null)]
            : _assessments;
        foreach (var (criterionRevisionId, fulfillment, note) in assessments)
        {
            version.AddAssessment(criterionRevisionId, fulfillment, note);
        }

        return version;
    }
}

/// <summary>
/// What a <see cref="PublishedEntryBuilder"/> builds: the entry, its first version (which carries
/// its children) and the product. <see cref="Rows"/> is what a test stores.
/// </summary>
internal sealed record PublishedDirectoryEntry(SoftwareProduct Product, PublishedEntry Entry, PublishedEntryVersion Version)
{
    /// <summary>Product, entry and version, in the order a store needs them.</summary>
    public object[] Rows => [Product, Entry, Version];

    /// <summary>Entry and version, for an entry about a product that is already stored.</summary>
    public object[] RowsWithoutProduct => [Entry, Version];
}
