// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Tests.Shared.Builders.PublishedDirectory;

/// <summary>
/// Entry point for the builders of the directory (TESTING §6.1; S7-21). Import it with
/// <c>using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;</c>. Internal,
/// because the types they build are.
/// </summary>
/// <remarks>
/// The builders call the entities directly. They are test code, so the rule that only
/// <c>PublishedEntryFactory</c> constructs entries (PUB-01, ARC-07) does not reach them; tests
/// that must prove a factory rule go through the factory (S7-22).
/// </remarks>
internal static class DirectoryData
{
    /// <summary><c>PublishedAt</c> of everything a builder publishes, unless a test sets another.</summary>
    public static readonly DateTimeOffset DefaultPublishedAt = TestData.DefaultCreatedAt;

    /// <summary>A product identity.</summary>
    public static SoftwareProductBuilder ASoftwareProduct() => new();

    /// <summary>
    /// A test-result entry of Flow B: Kanal 2, tested, with one procedure evidence, the context of
    /// the project's selection and two assessments.
    /// </summary>
    public static PublishedEntryBuilder APublishedEntry() => new(OriginKind.WorkspacePublication);

    /// <summary>A test-result entry of Flow E: Kanal 1, tested, with a consent record and a declared context.</summary>
    public static PublishedEntryBuilder AVendorPublication() => new(OriginKind.VendorPublication);

    /// <summary>
    /// An experience report of Flow D: Kanal 2, no test status and no evidence, with the report,
    /// its consent and one assessed criterion with a note.
    /// </summary>
    public static PublishedEntryBuilder AnExperienceReport() => new(OriginKind.DirectContribution);
}
