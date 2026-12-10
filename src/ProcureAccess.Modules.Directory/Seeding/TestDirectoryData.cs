// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;

namespace ProcureAccess.Modules.Directory.Seeding;

/// <summary>Under which of the four test profiles an entry is published (S7-24).</summary>
internal enum TestPublisher
{
    /// <summary>The institution profile: Flow B, Kanal 2.</summary>
    Institution,

    /// <summary>The individual profile: Flow D, Kanal 2.</summary>
    Individual,

    /// <summary>The vendor profile: Flow E, Kanal 1.</summary>
    Vendor,

    /// <summary>The auditor profile: Flow E, Kanal 1.</summary>
    Auditor,
}

/// <summary>A product of the test directory with its entries; name and vendor identify it on a second start.</summary>
internal sealed record TestProduct(string Name, string? VendorName, string? WebsiteUrl, IReadOnlyList<TestEntry> Entries)
{
    /// <summary>
    /// Name and vendor of the product this one is merged into after its entries are published
    /// (S8-22b), as a PlatformAdmin's merge marks a duplicate: the directory then shows its
    /// entries under that product and lists it nowhere.
    /// </summary>
    public (string Name, string? VendorName)? MergedInto { get; init; }
}

/// <summary>
/// One published entry. <paramref name="Key"/> is stable: it makes the request ids of its versions,
/// so a second start replays instead of publishing again (PUB-06).
/// </summary>
internal sealed record TestEntry(string Key, OriginKind Origin, TestPublisher Publisher, IReadOnlyList<TestVersion> Versions)
{
    /// <summary>
    /// The day the entry was withdrawn again, through the directory's withdrawal (S8-11): the
    /// directory shows nothing of it, and a report has lost its personal content (PRV-10).
    /// </summary>
    public DateOnly? WithdrawnOn { get; init; }
}

/// <summary>
/// One version of a <see cref="TestEntry"/>, as its write path would state it. The scope is resolved
/// from the test release for <see cref="AppTypes"/> and <see cref="ProductParts"/>; the first
/// <see cref="Assessed"/> criteria of it get a value, starting at <see cref="Offset"/> on the scale.
/// </summary>
internal sealed record TestVersion(DateOnly PublishedOn, IReadOnlyList<string> AppTypes)
{
    public IReadOnlyList<string> ProductParts { get; init; } = [TestDirectoryData.BasePart];

    public IReadOnlyList<string> UseCases { get; init; } = [];

    public bool? WasTested { get; init; }

    public int Assessed { get; init; }

    public int Offset { get; init; }

    public IReadOnlyList<PublicationTestEvidence> Evidences { get; init; } = [];

    public PublicationExperienceReport? Report { get; init; }

    public PublicationConsentRecord? Consent { get; init; }
}

/// <summary>
/// The test directory of the development and E2E stacks (TESTING §6.3; S7-24): invented products of
/// invented vendors („Beispiel“, „Muster“, „Fiktiva“), every address under the reserved top-level
/// domain <c>.example</c>. It is written for the test release <c>T.1</c> (the MiniCatalog: app types
/// <c>web</c>, <c>softwareOpen</c>, <c>mobileOpen</c> have criteria; the procedures
/// <c>softwareTest</c>, <c>appTest</c>, <c>pdfTest</c>, <c>bikWeb</c>, <c>bikApp</c>).
/// </summary>
/// <remarks>
/// What it shows on S40: more than 20 products (two pages of 20), both channels and all three
/// origins, „geprüft: Ja“ and „Nein“, evidences of a catalog procedure, of another procedure and of
/// an own test, several use cases and app types, products with one to four entries, a republished
/// entry, a withdrawn entry and a withdrawn, purged report that show nowhere (S8-11), a product
/// without a vendor, a duplicate merged into its target (S8-22b), and the identity cases of the <c>ProductIdentities</c> fixture
/// (TESTING §6.2): the same name of two vendors, a similar name without a vendor. A search for
/// <see cref="EmptySearchTerm"/> finds nothing. No conformance report: the domain has none yet (P1).
/// Changing a published version here changes its request hash: a kept development database then
/// reports a conflict for it until it is reset (<c>docker compose … down -v</c>).
/// </remarks>
internal static class TestDirectoryData
{
    /// <summary>The product part every selection includes (always selected in the catalog).</summary>
    public const string BasePart = "base";

    /// <summary>A search term no seeded product or vendor contains.</summary>
    public const string EmptySearchTerm = "Quarkwerk";

    /// <summary>The consent text version of the seeded experience reports.</summary>
    public const string ReportConsentTextVersion = "2026-1";

    private const string Vendor1 = "Beispiel GmbH";
    private const string Vendor2 = "Muster Software AG";
    private const string Vendor3 = "Musterfirma Software KG";
    private const string Vendor4 = "Fiktiva IT GmbH";
    private const string Vendor5 = "Fiktiva Kommunikation AG";
    private const string Vendor6 = "Fiktiva Lernsysteme GmbH";
    private const string Vendor7 = "Beispielhaus Software GmbH";

    private const string Lab = "Fiktive Prüfstelle Muster";

    /// <summary>Every product of the test directory, in the order they are published.</summary>
    public static IReadOnlyList<TestProduct> Products { get; } =
    [
        new(
            "Beispiel Office",
            Vendor1,
            "https://beispiel-office.example",
            [
                Vendor(
                    "beispiel-office/vendor",
                    new TestVersion(new DateOnly(2026, 6, 15), ["web", "softwareOpen"])
                    {
                        UseCases = ["hr", "reporting"],
                        WasTested = true,
                        Assessed = 2,
                        Evidences = [Procedure("softwareTest", "15.0", "beispiel-office-15")],
                        Consent = Consent(Vendor1, new DateOnly(2026, 6, 10)),
                    },
                    new TestVersion(new DateOnly(2026, 10, 1), ["web", "softwareOpen"])
                    {
                        UseCases = ["hr", "reporting"],
                        WasTested = true,
                        Assessed = 3,
                        Offset = 1,
                        Evidences = [Procedure("softwareTest", "16.0", "beispiel-office-16")],
                        Consent = Consent(Vendor1, new DateOnly(2026, 9, 25)),
                    }),
                Workspace(
                    "beispiel-office/institution",
                    new TestVersion(new DateOnly(2026, 7, 2), ["web"])
                    {
                        UseCases = ["hr"],
                        WasTested = true,
                        Assessed = 5,
                        Offset = 2,
                        Evidences = [Procedure("softwareTest", "15.2", "beispiel-office-stadt")],
                    }),
                Report(
                    "beispiel-office/report-screenreader",
                    new TestVersion(new DateOnly(2026, 8, 20), ["web"])
                    {
                        Assessed = 2,
                        Offset = 3,
                        Report = Narrative(
                            "Die Tabellen lassen sich mit dem Screenreader gut lesen. Im Dialog zum Teilen springt der Fokus an den Anfang der Seite.",
                            "Screenreader",
                            "15.1"),
                    }),
                Report(
                    "beispiel-office/report-magnifier",
                    new TestVersion(new DateOnly(2026, 11, 5), ["softwareOpen"])
                    {
                        Assessed = 1,
                        Report = Narrative(
                            "Mit 400 % Vergrößerung bleiben die Menüs bedienbar, die Statusleiste wird abgeschnitten.",
                            "Bildschirmlupe",
                            "16.0"),
                    }),

                // Withdrawn again (S8-11): hidden everywhere, so the product still shows four statements.
                Workspace(
                    "beispiel-office/institution-withdrawn",
                    new TestVersion(new DateOnly(2026, 6, 20), ["web"])
                    {
                        UseCases = ["reporting"],
                        WasTested = false,
                        Assessed = 2,
                        Offset = 1,
                    }) with
                {
                    WithdrawnOn = new DateOnly(2026, 7, 1),
                },
                Report(
                    "beispiel-office/report-withdrawn",
                    new TestVersion(new DateOnly(2026, 9, 3), ["web"])
                    {
                        Assessed = 1,
                        Offset = 2,
                        Report = Narrative(
                            "Die Tastaturbedienung der Formeln war für mich mühsam. Dieser Bericht wurde zurückgezogen.",
                            "Sprachsteuerung",
                            "15.3"),
                    }) with
                {
                    WithdrawnOn = new DateOnly(2026, 9, 17),
                },
            ]),
        new(
            "Beispiel Office",
            Vendor2,
            "https://beispiel-office-muster.example",
            [
                Auditor(
                    "beispiel-office-muster/auditor",
                    new TestVersion(new DateOnly(2026, 9, 3), ["web"])
                    {
                        UseCases = ["internalCommunication"],
                        WasTested = true,
                        Assessed = 4,
                        Offset = 1,
                        Evidences = [Other("Prüfung nach EN 301 549 (fiktives Verfahren)", "3.1", "beispiel-office-muster")],
                        Consent = Consent(Vendor2, new DateOnly(2026, 8, 28)),
                    }),
            ]),
        new(
            "Beispiel Office Pro",
            null,
            null,
            [
                Report(
                    "beispiel-office-pro/report",
                    new TestVersion(new DateOnly(2026, 7, 14), [])
                    {
                        Report = Narrative(
                            "Die Installation war ohne Hilfe möglich. Mehr habe ich noch nicht ausprobiert.",
                            null,
                            null),
                    }),
            ]),
        new(
            "Zeiterfassung Kontor",
            Vendor1,
            "https://zeiterfassung-kontor.example",
            [
                Workspace(
                    "zeiterfassung-kontor/institution",
                    new TestVersion(new DateOnly(2026, 6, 3), ["softwareOpen"])
                    {
                        UseCases = ["travelRequests"],
                        WasTested = false,
                        Assessed = 1,
                    }),
            ]),
        new(
            "Musterportal Bürgerdienste",
            Vendor4,
            "https://musterportal.example",
            [
                Workspace(
                    "musterportal/institution",
                    new TestVersion(new DateOnly(2026, 8, 1), ["web"])
                    {
                        UseCases = ["internalCommunication"],
                        WasTested = true,
                        Assessed = 8,
                        Evidences = [Procedure("bikWeb", "2.4", "musterportal")],
                    }),
            ]),
        new(
            "Lernwelt Beispiel",
            Vendor6,
            "https://lernwelt.example",
            [
                Vendor(
                    "lernwelt/vendor",
                    new TestVersion(new DateOnly(2026, 9, 18), ["mobileOpen", "web"])
                    {
                        UseCases = ["trainingManagement"],
                        WasTested = true,
                        Assessed = 3,
                        Offset = 2,
                        Evidences =
                        [
                            Procedure("appTest", "5.0", "lernwelt-app"),
                            Procedure("softwareTest", "5.0", "lernwelt-web"),
                        ],
                        Consent = Consent(Vendor6, new DateOnly(2026, 9, 12)),
                    }),
            ]),
        new(
            "Reisekosten Muster",
            Vendor3,
            "https://reisekosten-muster.example",
            [
                Workspace(
                    "reisekosten-muster/institution",
                    new TestVersion(new DateOnly(2026, 7, 21), ["web"])
                    {
                        UseCases = ["travelRequests"],
                        WasTested = true,
                        Assessed = 3,
                        Offset = 4,
                        Evidences = [Own("8.3")],
                    }),
            ]),
        new(
            "Gehaltsrechner Beispiel",
            Vendor1,
            "https://gehaltsrechner.example",
            [
                Auditor(
                    "gehaltsrechner/auditor",
                    new TestVersion(new DateOnly(2026, 10, 12), ["web"])
                    {
                        UseCases = ["payroll"],
                        WasTested = true,
                        Assessed = 6,
                        Offset = 1,
                        Evidences = [Procedure("softwareTest", "2026.2", "gehaltsrechner")],
                        Consent = Consent(Vendor1, new DateOnly(2026, 10, 5)),
                    }),
            ]),
        new(
            "Chat Muster",
            Vendor5,
            "https://chat-muster.example",
            [
                Report(
                    "chat-muster/report",
                    new TestVersion(new DateOnly(2026, 9, 9), ["mobileOpen"])
                    {
                        Assessed = 3,
                        Offset = 2,
                        Report = Narrative(
                            "Nachrichten werden mit der Sprachausgabe angesagt, Emojis aber nur als Code vorgelesen.",
                            "Screenreader auf dem Smartphone",
                            "3.4"),
                    }),
            ]),
        new(
            "Videokonferenz Beispiel",
            Vendor5,
            "https://videokonferenz.example",
            [
                Vendor(
                    "videokonferenz/vendor",
                    new TestVersion(new DateOnly(2026, 11, 2), ["web"])
                    {
                        ProductParts = [BasePart, "video"],
                        UseCases = ["internalCommunication"],
                        WasTested = true,
                        Assessed = 4,
                        Evidences = [Procedure("softwareTest", "7.1", "videokonferenz")],
                        Consent = Consent(Vendor5, new DateOnly(2026, 10, 27)),
                    }),
            ]),
        new(
            "Personalakte Muster",
            Vendor3,
            "https://personalakte.example",
            [
                Workspace(
                    "personalakte/institution",
                    new TestVersion(new DateOnly(2026, 6, 24), ["web"])
                    {
                        UseCases = ["hr"],
                        WasTested = true,
                        Assessed = 7,
                        Offset = 3,
                        Evidences = [Procedure("softwareTest", "4.0", "personalakte")],
                    }),
                Report(
                    "personalakte/report",
                    new TestVersion(new DateOnly(2026, 10, 20), ["web"])
                    {
                        Assessed = 2,
                        Offset = 5,
                        Report = Narrative(
                            "Die Suche nach Beschäftigten funktioniert gut mit der Tastatur. Hochgeladene PDF-Dateien sind nicht zugänglich.",
                            "Tastatur ohne Maus",
                            "4.1"),
                    }),
            ]),
        new(
            "Berichtsstudio Beispiel",
            Vendor4,
            "https://berichtsstudio.example",
            [
                Vendor(
                    "berichtsstudio/vendor",
                    new TestVersion(new DateOnly(2026, 8, 12), ["web"])
                    {
                        UseCases = ["reporting"],
                        WasTested = false,
                        Assessed = 2,
                        Consent = Consent(Vendor4, new DateOnly(2026, 8, 8)),
                    }),
            ]),
        new(
            "Terminplaner Muster",
            Vendor2,
            "https://terminplaner.example",
            [
                Report(
                    "terminplaner/report",
                    new TestVersion(new DateOnly(2026, 7, 30), ["web"])
                    {
                        Assessed = 1,
                        Offset = 3,
                        Report = Narrative(
                            "Der Kalender ist nur mit der Maus zu bedienen; Termine lassen sich nicht per Tastatur verschieben.",
                            "Tastatur ohne Maus",
                            null),
                    }),
            ]),
        new(
            "Formularserver Beispiel",
            Vendor1,
            "https://formularserver.example",
            [
                Workspace(
                    "formularserver/institution",
                    new TestVersion(new DateOnly(2026, 9, 25), ["web"])
                    {
                        UseCases = ["internalCommunication"],
                        WasTested = true,
                        Assessed = 4,
                        Offset = 2,
                        Evidences = [Other("Formularprüfung nach Hausstandard (fiktiv)", "11", "formularserver")],
                    }),
            ]),
        new(
            "Wissensdatenbank Muster",
            Vendor7,
            "https://wissensdatenbank.example",
            [
                Auditor(
                    "wissensdatenbank/auditor",
                    new TestVersion(new DateOnly(2026, 6, 8), ["web"])
                    {
                        UseCases = ["internalCommunication", "trainingManagement"],
                        WasTested = true,
                        Assessed = 8,
                        Offset = 4,
                        Evidences = [Procedure("bikWeb", "9.2", "wissensdatenbank")],
                        Consent = Consent(Vendor7, new DateOnly(2026, 6, 1)),
                    }),
            ]),
        new(
            "Bewerbungsportal Beispiel",
            Vendor4,
            "https://bewerbungsportal.example",
            [
                Workspace(
                    "bewerbungsportal/institution",
                    new TestVersion(new DateOnly(2026, 10, 28), ["web"])
                    {
                        UseCases = ["hr"],
                        WasTested = true,
                        Assessed = 6,
                        Offset = 5,
                        Evidences = [Procedure("softwareTest", "1.9", "bewerbungsportal")],
                    }),
            ]),
        new(
            "Dokumentenablage Muster",
            Vendor3,
            "https://dokumentenablage.example",
            [
                Vendor(
                    "dokumentenablage/vendor",
                    new TestVersion(new DateOnly(2026, 7, 7), ["softwareOpen"])
                    {
                        WasTested = true,
                        Assessed = 3,
                        Offset = 1,
                        Evidences = [Procedure("softwareTest", "12.4", "dokumentenablage")],
                        Consent = Consent(Vendor3, new DateOnly(2026, 7, 1)),
                    }),
            ]),
        new(
            "Intranet Beispiel",
            Vendor7,
            "https://intranet.example",
            [
                Report(
                    "intranet/report",
                    new TestVersion(new DateOnly(2026, 11, 12), ["web"])
                    {
                        Assessed = 4,
                        Report = Narrative(
                            "Die Startseite ist übersichtlich, die Überschriften sind gut gegliedert. Videos haben keine Untertitel.",
                            "Screenreader",
                            null),
                    }),
            ]),
        new(
            "Telefonanlage Muster",
            Vendor5,
            "https://telefonanlage.example",
            [
                Vendor(
                    "telefonanlage/vendor",
                    new TestVersion(new DateOnly(2026, 8, 26), ["web"])
                    {
                        ProductParts = [BasePart, "audio"],
                        UseCases = ["internalCommunication"],
                        WasTested = true,
                        Assessed = 3,
                        Offset = 3,
                        Evidences = [Own("6.0")],
                        Consent = Consent(Vendor5, new DateOnly(2026, 8, 20)),
                    }),
            ]),
        new(
            "Urlaubsplaner Beispiel",
            Vendor1,
            "https://urlaubsplaner.example",
            [
                Workspace(
                    "urlaubsplaner/institution",
                    new TestVersion(new DateOnly(2026, 9, 30), ["web"])
                    {
                        UseCases = ["hr"],
                        WasTested = false,
                        Assessed = 2,
                        Offset = 1,
                    }),
            ]),
        new(
            "Fortbildungskatalog Muster",
            Vendor6,
            "https://fortbildungskatalog.example",
            [
                Workspace(
                    "fortbildungskatalog/institution",
                    new TestVersion(new DateOnly(2026, 10, 6), ["mobileOpen"])
                    {
                        UseCases = ["trainingManagement"],
                        WasTested = true,
                        Assessed = 3,
                        Offset = 4,
                        Evidences = [Procedure("appTest", "2.2", "fortbildungskatalog")],
                    }),
            ]),
        // A duplicate of the product above, merged into it (S8-22b): not listed, its entry shows under „Fortbildungskatalog Muster“.
        new(
            "Fortbildungs-Katalog Muster",
            Vendor6,
            null,
            [
                Workspace(
                    "fortbildungskatalog-duplikat/institution",
                    new TestVersion(new DateOnly(2026, 10, 20), ["web"])
                    {
                        UseCases = ["trainingManagement"],
                        WasTested = false,
                        Assessed = 2,
                        Offset = 2,
                    }),
            ])
        {
            MergedInto = ("Fortbildungskatalog Muster", Vendor6),
        },
        new(
            "Ticketsystem Beispiel",
            Vendor7,
            "https://ticketsystem.example",
            [
                Auditor(
                    "ticketsystem/auditor",
                    new TestVersion(new DateOnly(2026, 11, 18), ["web", "softwareOpen"])
                    {
                        UseCases = ["internalCommunication"],
                        WasTested = true,
                        Assessed = 5,
                        Offset = 2,
                        Evidences =
                        [
                            Procedure("softwareTest", "3.3", "ticketsystem"),
                            Other("Prüfung der Hilfetexte (fiktives Verfahren)", "3.3", "ticketsystem-hilfe"),
                        ],
                        Consent = Consent(Vendor7, new DateOnly(2026, 11, 11)),
                    }),
            ]),
        new(
            "Aktenplan Muster",
            Vendor2,
            "https://aktenplan.example",
            [
                Report(
                    "aktenplan/report",
                    new TestVersion(new DateOnly(2026, 6, 29), ["softwareOpen"])
                    {
                        Assessed = 2,
                        Offset = 1,
                        Report = Narrative(
                            "Mit Sprachsteuerung lassen sich die Akten öffnen, das Ablegen per Ziehen geht nicht.",
                            "Sprachsteuerung",
                            "2026"),
                    }),
            ]),
        new(
            "Kassenbuch Beispiel",
            Vendor4,
            "https://kassenbuch.example",
            [
                Vendor(
                    "kassenbuch/vendor",
                    new TestVersion(new DateOnly(2026, 10, 15), ["web"])
                    {
                        UseCases = ["payroll"],
                        WasTested = true,
                        Assessed = 8,
                        Offset = 3,
                        Evidences = [Procedure("softwareTest", "10.0", "kassenbuch")],
                        Consent = Consent(Vendor4, new DateOnly(2026, 10, 9)),
                    }),
            ]),
        new(
            "Umfragewerkzeug Muster",
            Vendor3,
            "https://umfragewerkzeug.example",
            [
                Workspace(
                    "umfragewerkzeug/institution",
                    new TestVersion(new DateOnly(2026, 11, 24), ["web"])
                    {
                        UseCases = ["reporting"],
                        WasTested = true,
                        Assessed = 4,
                        Offset = 4,
                        Evidences = [Procedure("bikWeb", "1.0", "umfragewerkzeug")],
                    }),
            ]),
    ];

    private static TestEntry Workspace(string key, params TestVersion[] versions) =>
        new(key, OriginKind.WorkspacePublication, TestPublisher.Institution, versions);

    private static TestEntry Report(string key, params TestVersion[] versions) =>
        new(key, OriginKind.DirectContribution, TestPublisher.Individual, versions);

    private static TestEntry Vendor(string key, params TestVersion[] versions) =>
        new(key, OriginKind.VendorPublication, TestPublisher.Vendor, versions);

    private static TestEntry Auditor(string key, params TestVersion[] versions) =>
        new(key, OriginKind.VendorPublication, TestPublisher.Auditor, versions);

    private static PublicationTestEvidence Procedure(string testTypeKey, string version, string report) =>
        new(TestKind.Procedure, TestTypeKey: testTypeKey, TestedByName: Lab, TestedVersion: version, EvidenceUrl: ReportUrl(report));

    private static PublicationTestEvidence Other(string name, string version, string report) =>
        new(TestKind.Other, OtherTestTypeName: name, TestedByName: Lab, TestedVersion: version, EvidenceUrl: ReportUrl(report));

    private static PublicationTestEvidence Own(string version) =>
        new(TestKind.Own, TestedVersion: version);

    private static string ReportUrl(string report) => $"https://pruefberichte.example/{report}";

    private static PublicationConsentRecord Consent(string vendor, DateOnly on) =>
        new("Erika Mustermann (fiktiv)", vendor, new DateTimeOffset(on.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero), "per E-Mail");

    private static PublicationExperienceReport Narrative(string text, string? assistiveTechnology, string? productVersion) =>
        new(text, assistiveTechnology, productVersion, ReportConsentTextVersion);
}
