// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Collections;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Platform.Persistence.Configurations;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.PublishedDirectory;

/// <summary>
/// Redaction with sentinels (TESTING §6.2; PRV-02, PRV-08, PRV-03; S7-22): every text and every id
/// a <see cref="PublicationRequest"/> can carry is a marked value of its own, for all three origin
/// kinds. After the factory stored them, each value is found in exactly the column it belongs to
/// and nowhere else in the <c>directory</c> schema, and in no log event.
/// </summary>
/// <remarks>
/// The request is the only way into an entry (PUB-01) and has no field for a private workspace
/// value (architecture test, PRV-01), so "nothing private is published" is here "nothing lands
/// where it is not expected". That a candidate's private fields never reach the request is tested
/// with the publication from the workspace (Flow B); the directory responses with the read
/// endpoints (S7-27).
/// </remarks>
public sealed class PublicationRedactionTests(ApiFixture api) : IntegrationTest(api)
{
    private const string Marker = "SENTINEL-";

    /// <summary>Where each marked text of a request is stored: <c>table.column</c>.</summary>
    private static readonly IReadOnlyDictionary<string, string> TextColumns = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["RELEASE"] = "PublishedEntryVersions.CatalogReleaseVersion",
        ["APPTYPE"] = "PublishedEntryAppTypes.AppTypeKey",
        ["USECASE"] = "PublishedEntryUseCases.UseCaseTemplateKey",
        ["NOTE"] = "PublishedAssessments.EvidenceNote",
        ["TESTTYPE"] = "PublishedTestEvidences.TestTypeKey",
        ["OTHERTEST"] = "PublishedTestEvidences.OtherTestTypeName",
        ["TESTER"] = "PublishedTestEvidences.TestedByName",
        ["TESTEDVERSION"] = "PublishedTestEvidences.TestedVersion",
        ["EVIDENCEURL"] = "PublishedTestEvidences.EvidenceUrl",
        ["NARRATIVE"] = "ExperienceReports.NarrativeDe",
        ["ASSISTIVE"] = "ExperienceReports.AssistiveTechnologyContext",
        ["USEDVERSION"] = "ExperienceReports.ProductVersionUsed",
        ["CONSENTTEXT"] = "ExperienceReports.ConsentTextVersion",
        // PRV-08: the consent record is stored in its own table and nowhere else.
        ["CONSENTBY"] = "PublicationConsents.ConsentGivenBy",
        ["ONBEHALFOF"] = "PublicationConsents.OnBehalfOf",
        ["CONSENTHOW"] = "PublicationConsents.EvidenceNote",
    };

    [Fact(DisplayName = "INV:PRV-02 INV:PRV-08 INV:PRV-03 " + nameof(Publish_EveryInputMarked_EachValueIsStoredOnlyInItsColumnAndNeverLogged))]
    [Trait("Invariant", "PRV-02")]
    [Trait("Invariant", "PRV-08")]
    [Trait("Invariant", "PRV-03")]
    public async Task Publish_EveryInputMarked_EachValueIsStoredOnlyInItsColumnAndNeverLogged()
    {
        await Api.ResetDatabaseAsync();
        SoftwareProduct product = ASoftwareProduct();
        await StoreAsync(product);
        var requests = PublicationRequests.OriginKinds.Select(origin => Marked(origin, product.Id)).ToList();
        var logs = new CapturingLoggerProvider();
        var factory = new ProcureAccessApiFactory(
            Api.ConnectionString,
            Clock,
            configureServices: services => services.AddLogging(logging => logging
                .AddProvider(logs)
                .AddFilter<CapturingLoggerProvider>(null, LogLevel.Trace)));
        try
        {
            foreach (var request in requests)
            {
                await using var scope = factory.Services.CreateAsyncScope();
                var publisher = scope.ServiceProvider.GetRequiredService<PublishedEntryFactory>();
                (await publisher.PublishAsync(request, Cancellation)).Outcome.ShouldBe(PublicationOutcome.Published);
                (await publisher.PublishAsync(request, Cancellation)).Outcome.ShouldBe(PublicationOutcome.Replayed);

                // A refused request and a conflict carry the same values and leave nothing either.
                var refused = await publisher.PublishAsync((request with { ContributorProfileId = Guid.Empty }).AsNewRequest(), Cancellation);
                refused.Outcome.ShouldBe(PublicationOutcome.Rejected);
                var conflict = await publisher.PublishAsync(request with { RequestHash = PublicationRequests.HashOf(Guid.NewGuid()) }, Cancellation);
                conflict.Outcome.ShouldBe(PublicationOutcome.RequestConflict);
            }

            logs.Events.ShouldNotBeEmpty();
            logs.Text.ShouldNotContain(Marker);
        }
        finally
        {
            // Disposing the host flushes the batched PostgreSQL log sink.
            await factory.DisposeAsync();
        }

        var stored = await DirectoryValuesAsync();
        stored.Where(v => v.Value.Contains(Marker, StringComparison.Ordinal)).ShouldNotBeEmpty();
        foreach (var request in requests)
        {
            foreach (var text in TextsOf(request))
            {
                // SENTINEL-<FIELD>-<origin>-…: the field decides the column.
                var field = text.Split('-')[1];
                ColumnsHolding(stored, text).ShouldBe([TextColumns[field]], $"{request.OriginKind}: {text}");
            }

            // The ids that lead elsewhere stay on the entry (PRV-03); no organisation, user or project id exists to store.
            ColumnsHolding(stored, request.ContributorProfileId.ToString()).ShouldBe(["PublishedEntries.ContributorProfileId"]);
            ColumnsHolding(stored, request.ClientRequestId.ToString()).ShouldBe(["PublishedEntryVersions.ClientRequestId"]);
            if (request.SourceCandidateProductId is { } candidate)
            {
                ColumnsHolding(stored, candidate.ToString()).ShouldBe(["PublishedEntries.SourceCandidateProductId"]);
            }
        }

        (await StoredLogRowsWithAsync(Marker)).ShouldBe(0);
    }

    [Fact(DisplayName = "INV:PRV-02 " + nameof(MarkedRequests_EveryTextOfTheContract_IsMarked))]
    [Trait("Invariant", "PRV-02")]
    public void MarkedRequests_EveryTextOfTheContract_IsMarked()
    {
        // The test above proves something only for what it marks: every string the request types
        // can carry is set and marked in at least one origin, and every marked field has its column.
        var requests = PublicationRequests.OriginKinds.Select(origin => Marked(origin, Guid.NewGuid())).ToList();
        var stringProperties = typeof(PublicationRequest).Assembly.GetTypes()
            .Where(type => type.Name.StartsWith("Publication", StringComparison.Ordinal) && type != typeof(PublicationError))
            .SelectMany(type => type.GetProperties().Where(p => p.PropertyType == typeof(string) || p.PropertyType == typeof(IReadOnlyList<string>))
                .Select(p => $"{type.Name}.{p.Name}"))
            .ToList();

        var texts = requests.SelectMany(TextsOf).ToList();
        texts.ShouldAllBe(text => text.StartsWith(Marker, StringComparison.Ordinal));
        texts.Select(text => text.Split('-')[1]).Distinct().ShouldBe(TextColumns.Keys, ignoreOrder: true);
        stringProperties.Count.ShouldBe(TextColumns.Count, string.Join(", ", stringProperties));
    }

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    /// <summary>The valid request of <paramref name="origin"/> with every text replaced by a marked one.</summary>
    private static PublicationRequest Marked(OriginKind origin, Guid productId)
    {
        string Text(string field) => $"{Marker}{field}-{origin}-7f3a";
        var request = PublicationRequests.Of(origin, productId);
        return request with
        {
            // At most 32 characters: the marker and the field, not the origin.
            CatalogReleaseVersion = $"{Marker}RELEASE-{(int)origin}",
            AppTypeKeys = [Text("APPTYPE")],
            UseCaseTemplateKeys = origin == OriginKind.DirectContribution ? [] : [Text("USECASE")],
            Assessments = [.. request.Assessments.Select(a => a with { EvidenceNote = Text("NOTE") + a.CriterionRevisionId })],
            TestEvidences = origin == OriginKind.DirectContribution
                ? []
                :
                [
                    new PublicationTestEvidence(
                        TestKind.Procedure, Text("TESTTYPE"), null, Text("TESTER"), new DateOnly(2026, 2, 1),
                        Text("TESTEDVERSION"), "https://example.invalid/" + Text("EVIDENCEURL")),
                    new PublicationTestEvidence(TestKind.Other, null, Text("OTHERTEST")),
                ],
            ExperienceReport = request.ExperienceReport is null
                ? null
                : new PublicationExperienceReport(Text("NARRATIVE"), Text("ASSISTIVE"), Text("USEDVERSION"), $"{Marker}CONSENTTEXT-7f3a"),
            Consent = request.Consent is null
                ? null
                : new PublicationConsentRecord(Text("CONSENTBY"), Text("ONBEHALFOF"), request.Consent.ConsentedAt, Text("CONSENTHOW")),
        };
    }

    /// <summary>Every string in <paramref name="value"/> and in what it holds, the marker cut out of a longer text.</summary>
    private static IEnumerable<string> TextsOf(object? value) => value switch
    {
        null => [],
        string text => [text[text.IndexOf(Marker, StringComparison.Ordinal) is var at and >= 0 ? at.. : 0..]],
        IEnumerable items => items.Cast<object?>().SelectMany(TextsOf),
        _ when value.GetType().Assembly == typeof(PublicationRequest).Assembly && value.GetType().IsClass =>
            value.GetType().GetProperties().SelectMany(p => TextsOf(p.GetValue(value))),
        _ => [],
    };

    private static List<string> ColumnsHolding(IReadOnlyList<(string Column, string Value)> stored, string text) =>
        [.. stored.Where(v => v.Value.Contains(text, StringComparison.OrdinalIgnoreCase)).Select(v => v.Column).Distinct().Order(StringComparer.Ordinal)];

    /// <summary>Every value of every row of the <c>directory</c> schema as text, with its <c>table.column</c>.</summary>
    private async Task<IReadOnlyList<(string Column, string Value)>> DirectoryValuesAsync()
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        var tables = new List<string>();
        await using (var list = new NpgsqlCommand(
                         $"SELECT table_name FROM information_schema.tables WHERE table_schema = '{DirectoryDbContext.Schema}'", connection))
        await using (var reader = await list.ExecuteReaderAsync(Cancellation))
        {
            while (await reader.ReadAsync(Cancellation))
            {
                tables.Add(reader.GetString(0));
            }
        }

        var values = new List<(string, string)>();
        foreach (var table in tables.Where(t => t != DirectoryDbContext.HistoryTable))
        {
            await using var command = new NpgsqlCommand(
                $"SELECT pair.key, pair.value FROM {DirectoryDbContext.Schema}.\"{table}\" t, jsonb_each_text(to_jsonb(t)) AS pair WHERE pair.value IS NOT NULL",
                connection);
            await using var reader = await command.ExecuteReaderAsync(Cancellation);
            while (await reader.ReadAsync(Cancellation))
            {
                values.Add(($"{table}.{reader.GetString(0)}", reader.GetString(1)));
            }
        }

        return values;
    }

    private async Task<long> StoredLogRowsWithAsync(string text)
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(Cancellation);
        await using var command = new NpgsqlCommand(
            $"SELECT count(*) FROM \"{SeriLogEntryConfiguration.Schema}\".\"{SeriLogEntryConfiguration.Table}\" AS row WHERE row::text LIKE @pattern",
            connection);
        command.Parameters.AddWithValue("pattern", $"%{text}%");
        return (long)(await command.ExecuteScalarAsync(Cancellation))!;
    }
}
