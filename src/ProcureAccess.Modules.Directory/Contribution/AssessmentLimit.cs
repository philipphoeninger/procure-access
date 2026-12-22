// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contribution;

/// <summary>
/// The limit on the assessments of one body in Flows D and E (SPEC §7.2; S9-06, TD-122, owner
/// decision O-S9-4): at most the number of criteria of the release the statement is pinned to, as
/// the criteria of an export request (EXP-07). A criterion is assessed once, so a longer list
/// cannot be in order.
/// </summary>
internal static class AssessmentLimit
{
    /// <summary>The text of the field error at <c>assessments</c>.</summary>
    public static string Message(string releaseVersion, int criterionCount, int sent) =>
        $"Release '{releaseVersion}' has {criterionCount} criteria; the request lists {sent} assessments.";
}
