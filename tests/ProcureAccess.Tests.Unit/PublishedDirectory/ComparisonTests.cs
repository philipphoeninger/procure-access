// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Projection;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The rules of a comparison with a criteria list (S7-27b; ARCHITECTURE §5.1, §7.3, C67): which
/// value each criterion of the list gets from a published version, and how the procedure criteria
/// are answered.
/// </summary>
public class ComparisonTests
{
    private static readonly CatalogCriterionTitle Same = Requirement(21, "9.1");
    private static readonly CatalogCriterionTitle Renamed = Requirement(22, "9.2-neu");
    private static readonly CatalogCriterionTitle Added = Requirement(23, "9.3");
    private static readonly CatalogCriterionTitle NoRow = Requirement(24, "9.4");
    private static readonly CatalogCriterionTitle SoftwareTest = Procedure(31, "softwareTest");
    private static readonly CatalogCriterionTitle BikWeb = Procedure(32, "bikWeb");

    private static readonly ComparisonList List = new(
        Guid.NewGuid(), "Meine Liste", "T.2", [Same, Renamed, Added, NoRow], [SoftwareTest, BikWeb]);

    /// <summary>The statement's release has the revisions 11, 12 and 14; criterion 23 was added later.</summary>
    private static readonly CatalogReleaseMatch Match = new(
    [
        new CatalogCriterionMatch("9.1", 21, "9.1", 11),
        new CatalogCriterionMatch("9.2-neu", 22, "9.2", 12),
        new CatalogCriterionMatch("9.3", 23, null, null),
        new CatalogCriterionMatch("9.4", 24, "9.4", 14),
        new CatalogCriterionMatch("PROC-softwareTest", 31, "PROC-softwareTest", 15),
        new CatalogCriterionMatch("PROC-bikWeb", 32, "PROC-bikWeb", 16),
    ]);

    [Fact(DisplayName = "INV:CAT-04 " + nameof(Rows_ListOfAnotherRelease_GiveEachCriterionItsOwnValueAndTheNoteOfItsMatch))]
    [Trait("Invariant", "CAT-04")]
    public void Rows_ListOfAnotherRelease_GiveEachCriterionItsOwnValueAndTheNoteOfItsMatch()
    {
        var version = AVendorPublication()
            .WithAssessment(11, Fulfillment.Blockade, "Dialog nicht bedienbar.")
            .WithAssessment(12, Fulfillment.Unknown)
            // Assessed, but not a criterion of the list: no row.
            .WithAssessment(19, Fulfillment.Fulfilled, "Gehört nicht zur Liste.")
            .Build().Version;

        var rows = Comparison.Rows(List, Match, version);

        rows.ShouldBe(
        [
            new ComparedCriterion(Same, ProjectedFulfillment.Blockade, "Dialog nicht bedienbar."),
            new ComparedCriterion(Renamed, ProjectedFulfillment.Unknown, null),
            new ComparedCriterion(Added, ProjectedFulfillment.NotCoveredByThisRelease, null),
            new ComparedCriterion(NoRow, ProjectedFulfillment.Unknown, null),
        ]);
        // Blockade, „Nicht eingeschätzt“ and „Damals nicht im Katalog“ stay three counts.
        FulfillmentCounts.Of(rows.Select(r => r.Value))
            .ShouldBe(new FulfillmentCounts(0, 0, 0, 0, Blockade: 1, 0, Unknown: 2, NotCovered: 1));
        EntryWireNames.Of(ProjectedFulfillment.NotCoveredByThisRelease).ShouldBe("notCovered");
        Enum.GetValues<ProjectedFulfillment>().Select(EntryWireNames.Of).ShouldBeUnique();
    }

    [Fact(DisplayName = "INV:CAT-17 " + nameof(Rows_ProcedureCriteriaOfTheList_AreNeverARowOrACount))]
    [Trait("Invariant", "CAT-17")]
    public void Rows_ProcedureCriteriaOfTheList_AreNeverARowOrACount()
    {
        // Even a stored value under the revision of a procedure criterion is not read.
        var version = AVendorPublication().WithAssessment(15, Fulfillment.Fulfilled).WithAssessment(11, Fulfillment.Barrier).Build().Version;

        var rows = Comparison.Rows(List, Match, version);

        rows.Select(r => r.Criterion.Kind).Distinct().ShouldBe([CriterionKind.Requirement]);
        rows.Count.ShouldBe(List.Requirements.Count);
        FulfillmentCounts.Of(rows.Select(r => r.Value)).Fulfilled.ShouldBe(0);
    }

    [Fact(DisplayName = "INV:CAT-17 " + nameof(ProcedureAnswers_ByEvidenceAndTestStatus_AreYesNoOrNotStated))]
    [Trait("Invariant", "CAT-17")]
    public void ProcedureAnswers_ByEvidenceAndTestStatus_AreYesNoOrNotStated()
    {
        var withEvidence = AVendorPublication().WithProcedureEvidence("softwareTest").Build().Version;
        var otherTestOnly = APublishedEntry().WithEvidenceOfKind(TestKind.Other).Build().Version;
        var notTested = APublishedEntry().NotTested().Build().Version;

        Answers(withEvidence).ShouldBe([("softwareTest", "yes"), ("bikWeb", "notStated")]);
        // Tested by something else: nothing is stated about either procedure — not „no“.
        Answers(otherTestOnly).ShouldBe([("softwareTest", "notStated"), ("bikWeb", "notStated")]);
        Answers(notTested).ShouldBe([("softwareTest", "no"), ("bikWeb", "no")]);
        Comparison.ProcedureAnswers(List, withEvidence)[0]
            .ShouldBe(new EntryProcedureAnswerResponse(31, "softwareTest", "Geprüft nach softwareTest", "yes"));
        Comparison.ProcedureAnswers(List with { Procedures = [] }, withEvidence).ShouldBeEmpty();

        static (string, string)[] Answers(PublishedEntryVersion version) =>
            [.. Comparison.ProcedureAnswers(List, version).Select(a => (a.TestTypeId, a.Answer))];
    }

    private static CatalogCriterionTitle Requirement(int revisionId, string key) =>
        new(revisionId, key, CriterionKind.Requirement, key, $"Kriterium {key}", null, null);

    private static CatalogCriterionTitle Procedure(int revisionId, string testType) =>
        new(revisionId, $"PROC-{testType}", CriterionKind.TestProcedure, null, $"Geprüft nach {testType}", null, testType);
}
