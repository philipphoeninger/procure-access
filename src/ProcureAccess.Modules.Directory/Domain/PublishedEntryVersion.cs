// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// One publication or republication of a <see cref="PublishedEntry"/> (ARCHITECTURE §5.5, C42):
/// everything that is published — the pinned catalog release, the test status, the context, the
/// assessments, the test evidences, the experience report and the consent record.
/// </summary>
/// <remarks>
/// <para><b>Immutable once stored (PUB-13, C66).</b> The version and its children are built in
/// memory and saved once. After that <c>DirectoryImmutabilityInterceptor</c> refuses every change,
/// every delete and every added child; the one exception is the content purge of an experience
/// report whose consent was withdrawn (C56). A republication is a new version of the same entry.</para>
/// <para><b>Construction (PUB-01, ARC-07).</b> Only <c>PublishedEntryFactory</c> (S7-22) calls
/// <see cref="Create"/>. The rules that need the entry's origin are the factory's (C66): a definite
/// <see cref="WasTested"/> for the test-result origins and none for an experience report, the full
/// scope of assessments (C43), the consent of Flow E. This type holds the rules it can check alone.</para>
/// <para><b>Catalog data by version and key</b> (owner decision S7-21 3 (a)): the release by its
/// version, app types, use cases and test types by their keys, a criterion by its revision id —
/// as the Configurator and the Workspace store them, without foreign keys (ADR-014).</para>
/// </remarks>
internal sealed class PublishedEntryVersion
{
    /// <summary>Longest version of a catalog release, as the Configurator stores it.</summary>
    public const int CatalogReleaseVersionMaxLength = 32;

    /// <summary>Length of <see cref="RequestHash"/>: SHA-256.</summary>
    public const int RequestHashLength = 32;

    private readonly List<PublishedEntryAppType> _appTypes = [];
    private readonly List<PublishedEntryUseCase> _useCases = [];
    private readonly List<PublishedAssessment> _assessments = [];
    private readonly List<PublishedTestEvidence> _testEvidences = [];

    private PublishedEntryVersion()
    {
    }

    public Guid Id { get; private set; }

    public Guid PublishedEntryId { get; private set; }

    /// <summary>1 for the first publication, then counted up per entry (unique with the entry).</summary>
    public int VersionNumber { get; private set; }

    public DateTimeOffset PublishedAt { get; private set; }

    /// <summary>The catalog release the version is pinned to (ADR-002), by its version.</summary>
    public string CatalogReleaseVersion { get; private set; } = null!;

    /// <summary>
    /// „Auf Barrierefreiheit geprüft: Ja/Nein“. Definite for the test-result origins, <c>null</c>
    /// only for an experience report (C28, SIG-03) — a factory rule, because the origin is on the entry.
    /// </summary>
    public bool? WasTested { get; private set; }

    /// <summary>Who stated the context; set exactly when the version has app types or use cases (C32).</summary>
    public ContextSource? ContextSource { get; private set; }

    /// <summary>The id the client generated for the form instance; unique across all versions (PUB-06, C64).</summary>
    public Guid ClientRequestId { get; private set; }

    /// <summary>SHA-256 of the normalised request: the same id with another hash is a conflict (C64).</summary>
    public byte[] RequestHash { get; private set; } = null!;

    public IReadOnlyCollection<PublishedEntryAppType> AppTypes => _appTypes;

    public IReadOnlyCollection<PublishedEntryUseCase> UseCases => _useCases;

    /// <summary>Requirement criteria only; procedure criteria are derived from <see cref="TestEvidences"/> (CAT-17).</summary>
    public IReadOnlyCollection<PublishedAssessment> Assessments => _assessments;

    /// <summary>The redacted evidences; only with <see cref="WasTested"/> <c>true</c> (C46).</summary>
    public IReadOnlyCollection<PublishedTestEvidence> TestEvidences => _testEvidences;

    /// <summary>The report of a direct contribution (Flow D), otherwise <c>null</c>.</summary>
    public ExperienceReport? ExperienceReport { get; private set; }

    /// <summary>The consent record of a vendor publication (Flow E), otherwise <c>null</c>; never public (PRV-08).</summary>
    public PublicationConsent? Consent { get; private set; }

    /// <summary>A new version of <paramref name="entry"/>, still without context and content.</summary>
    public static PublishedEntryVersion Create(
        PublishedEntry entry,
        int versionNumber,
        DateTimeOffset publishedAt,
        string catalogReleaseVersion,
        bool? wasTested,
        Guid clientRequestId,
        byte[] requestHash)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(requestHash);
        ArgumentOutOfRangeException.ThrowIfLessThan(versionNumber, 1);
        if (clientRequestId == Guid.Empty)
        {
            throw new ArgumentException("A version needs the client's request id.", nameof(clientRequestId));
        }

        if (requestHash.Length != RequestHashLength)
        {
            throw new ArgumentException($"The request hash has {RequestHashLength} bytes (SHA-256).", nameof(requestHash));
        }

        return new PublishedEntryVersion
        {
            Id = Guid.NewGuid(),
            PublishedEntryId = entry.Id,
            VersionNumber = versionNumber,
            PublishedAt = publishedAt,
            CatalogReleaseVersion = Text.Required(catalogReleaseVersion, CatalogReleaseVersionMaxLength, nameof(catalogReleaseVersion)),
            WasTested = wasTested,
            ClientRequestId = clientRequestId,
            RequestHash = [.. requestHash],
        };
    }

    /// <summary>
    /// States the context once: at least one app type or use case, each key once. A version without
    /// a context never calls this, so <see cref="ContextSource"/> is set exactly when a context exists.
    /// </summary>
    public void StateContext(ContextSource source, IEnumerable<string> appTypeKeys, IEnumerable<string> useCaseTemplateKeys)
    {
        ArgumentNullException.ThrowIfNull(appTypeKeys);
        ArgumentNullException.ThrowIfNull(useCaseTemplateKeys);
        if (!Enum.IsDefined(source))
        {
            throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown context source.");
        }

        if (ContextSource is not null)
        {
            throw new InvalidOperationException("The context of a version is stated once.");
        }

        var appTypes = appTypeKeys.ToList();
        var useCases = useCaseTemplateKeys.ToList();
        if (appTypes.Count == 0 && useCases.Count == 0)
        {
            throw new ArgumentException("A context has at least one app type or use case.", nameof(appTypeKeys));
        }

        if (appTypes.Distinct(StringComparer.Ordinal).Count() != appTypes.Count
            || useCases.Distinct(StringComparer.Ordinal).Count() != useCases.Count)
        {
            throw new ArgumentException("A context names each key once.", nameof(appTypeKeys));
        }

        // Build both lists before changing anything, so a refused key leaves the version as it was.
        var appTypeRows = appTypes.Select(key => new PublishedEntryAppType(Id, key)).ToList();
        var useCaseRows = useCases.Select(key => new PublishedEntryUseCase(Id, key)).ToList();
        _appTypes.AddRange(appTypeRows);
        _useCases.AddRange(useCaseRows);
        ContextSource = source;
    }

    /// <summary>Adds the published value of one requirement criterion; one row per criterion revision.</summary>
    public PublishedAssessment AddAssessment(int criterionRevisionId, Fulfillment fulfillment, string? evidenceNote = null)
    {
        if (_assessments.Any(a => a.CriterionRevisionId == criterionRevisionId))
        {
            throw new ArgumentException("A version has one assessment per criterion.", nameof(criterionRevisionId));
        }

        var assessment = new PublishedAssessment(Id, criterionRevisionId, fulfillment, evidenceNote);
        _assessments.Add(assessment);
        return assessment;
    }

    /// <summary>
    /// Adds a redacted test evidence. Throws unless <see cref="WasTested"/> is <c>true</c> (C46) and
    /// for a second evidence of the same catalog procedure.
    /// </summary>
    public PublishedTestEvidence AddTestEvidence(PublishedTestEvidenceFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        if (WasTested != true)
        {
            throw new InvalidOperationException("Only a version with WasTested = true has test evidences.");
        }

        if (facts.TestTypeKey is not null && _testEvidences.Any(e => e.TestTypeKey == facts.TestTypeKey))
        {
            throw new ArgumentException("A version has one evidence per test procedure.", nameof(facts));
        }

        var evidence = new PublishedTestEvidence(Id, facts);
        _testEvidences.Add(evidence);
        return evidence;
    }

    /// <summary>Attaches the experience report of a direct contribution; a version has at most one.</summary>
    public ExperienceReport AttachExperienceReport(
        string narrativeDe,
        string? assistiveTechnologyContext,
        string? productVersionUsed,
        DateTimeOffset consentedAt,
        string consentTextVersion)
    {
        if (ExperienceReport is not null)
        {
            throw new InvalidOperationException("A version has one experience report.");
        }

        ExperienceReport = new ExperienceReport(
            Id, narrativeDe, assistiveTechnologyContext, productVersionUsed, consentedAt, consentTextVersion);
        return ExperienceReport;
    }

    /// <summary>Attaches the consent record of a vendor publication; a version has at most one.</summary>
    public PublicationConsent AttachConsent(string consentGivenBy, string onBehalfOf, DateTimeOffset consentedAt, string? evidenceNote)
    {
        if (Consent is not null)
        {
            throw new InvalidOperationException("A version has one consent record.");
        }

        Consent = new PublicationConsent(Id, consentGivenBy, onBehalfOf, consentedAt, evidenceNote);
        return Consent;
    }
}
