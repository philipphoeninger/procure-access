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

    /// <summary>No assessment rows: a Flow E version without assessments (C54).</summary>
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
            case OriginKind.WorkspacePublication:
                version.StateContext(ContextSource.ProjectSelection, ["web"], ["hr"]);
                break;
            case OriginKind.VendorPublication:
                version.StateContext(ContextSource.VendorDeclared, ["web", "mobile"], []);
                version.AttachConsent("Erika Beispiel", "Beispiel GmbH", publishedAt, "per E-Mail");
                break;
            default:
                version.StateContext(ContextSource.ContributorDeclared, ["web"], []);
                version.AttachExperienceReport(
                    "Mit dem Screenreader gut bedienbar.", "Screenreader", "Version 12", publishedAt, "2026-1");
                break;
        }

        if (version.WasTested == true)
        {
            version.AddTestEvidence(new PublishedTestEvidenceFacts(
                TestKind.Procedure, TestTypeKey: "bitv-software", TestedByName: "Prüfstelle Beispiel",
                TestDate: DateOnly.FromDateTime(publishedAt.UtcDateTime), TestedVersion: "12",
                EvidenceUrl: "https://example.invalid/bericht"));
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
