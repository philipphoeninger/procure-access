// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Projection;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// The names the directory answers use for stored values (ARCHITECTURE §7.3). Written out, so
/// renaming an enum value never changes the API, and a new value fails here instead of leaving
/// under a name nobody agreed on.
/// </summary>
internal static class EntryWireNames
{
    public static string Of(Channel channel) => channel switch
    {
        Channel.VendorOrAuditor => "vendorOrAuditor",
        Channel.Independent => "independent",
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unknown channel."),
    };

    public static string Of(OriginKind originKind) => originKind switch
    {
        OriginKind.WorkspacePublication => "workspacePublication",
        OriginKind.DirectContribution => "directContribution",
        OriginKind.VendorPublication => "vendorPublication",
        _ => throw new ArgumentOutOfRangeException(nameof(originKind), originKind, "Unknown origin kind."),
    };

    public static string Of(ContextSource source) => source switch
    {
        ContextSource.ProjectSelection => "projectSelection",
        ContextSource.VendorDeclared => "vendorDeclared",
        ContextSource.ContributorDeclared => "contributorDeclared",
        _ => throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown context source."),
    };

    public static string Of(TestKind kind) => kind switch
    {
        TestKind.Procedure => "procedure",
        TestKind.Other => "other",
        TestKind.Own => "own",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown test kind."),
    };

    public static string Of(PublicContributorKind kind) => kind switch
    {
        PublicContributorKind.Individual => "individual",
        PublicContributorKind.Institution => "institution",
        PublicContributorKind.Vendor => "vendor",
        PublicContributorKind.Auditor => "auditor",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown contributor kind."),
    };

    /// <summary>The level names of the workspace's assessments (SPEC §8, <c>assessment.value.*</c>).</summary>
    public static string Of(Fulfillment level) => level switch
    {
        Fulfillment.Unknown => "unknown",
        Fulfillment.Fulfilled => "fulfilled",
        Fulfillment.SlightRestriction => "slightRestriction",
        Fulfillment.Restriction => "restriction",
        Fulfillment.Barrier => "barrier",
        Fulfillment.Blockade => "blockade",
        Fulfillment.NotApplicable => "notApplicable",
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown fulfilment level."),
    };

    /// <summary>A projected value: a level, or <c>notCovered</c> („Damals nicht im Katalog“), which is no level (CAT-04).</summary>
    public static string Of(ProjectedFulfillment value) => value switch
    {
        ProjectedFulfillment.Unknown => "unknown",
        ProjectedFulfillment.Fulfilled => "fulfilled",
        ProjectedFulfillment.SlightRestriction => "slightRestriction",
        ProjectedFulfillment.Restriction => "restriction",
        ProjectedFulfillment.Barrier => "barrier",
        ProjectedFulfillment.Blockade => "blockade",
        ProjectedFulfillment.NotApplicable => "notApplicable",
        ProjectedFulfillment.NotCoveredByThisRelease => "notCovered",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown projected value."),
    };

    /// <summary>The derived answers of a procedure criterion (C67), as the workspace names them.</summary>
    public const string AnswerYes = "yes";

    public const string AnswerNo = "no";

    public const string AnswerNotStated = "notStated";
}
