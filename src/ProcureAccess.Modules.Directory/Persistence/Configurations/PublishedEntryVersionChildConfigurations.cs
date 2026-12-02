// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Persistence.Configurations;

/// <summary>Table <c>directory."PublishedEntryAppTypes"</c> (C32): one row per version and app-type key — the key.</summary>
internal sealed class PublishedEntryAppTypeConfiguration : IEntityTypeConfiguration<PublishedEntryAppType>
{
    public const string Table = "PublishedEntryAppTypes";

    public void Configure(EntityTypeBuilder<PublishedEntryAppType> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => new { x.PublishedEntryVersionId, x.AppTypeKey });
        builder.Property(x => x.AppTypeKey).HasMaxLength(Text.ValueKeyMaxLength);
    }
}

/// <summary>Table <c>directory."PublishedEntryUseCases"</c> (C32): one row per version and use-case key — the key.</summary>
internal sealed class PublishedEntryUseCaseConfiguration : IEntityTypeConfiguration<PublishedEntryUseCase>
{
    public const string Table = "PublishedEntryUseCases";

    public void Configure(EntityTypeBuilder<PublishedEntryUseCase> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => new { x.PublishedEntryVersionId, x.UseCaseTemplateKey });
        builder.Property(x => x.UseCaseTemplateKey).HasMaxLength(Text.ValueKeyMaxLength);
    }
}

/// <summary>
/// Table <c>directory."PublishedAssessments"</c> (C43): one row per version and criterion revision
/// — the key. The value is stored by name; the revision is a catalog id without a foreign key
/// (ADR-014). No column holds a count or a ratio (SIG-01).
/// </summary>
internal sealed class PublishedAssessmentConfiguration : IEntityTypeConfiguration<PublishedAssessment>
{
    public const string Table = "PublishedAssessments";

    public void Configure(EntityTypeBuilder<PublishedAssessment> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => new { x.PublishedEntryVersionId, x.CriterionRevisionId });
        builder.Property(x => x.CriterionRevisionId).ValueGeneratedNever();
        builder.Property(x => x.Fulfillment).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.EvidenceNote).HasMaxLength(PublishedAssessment.EvidenceNoteMaxLength);
    }
}

/// <summary>
/// Table <c>directory."PublishedTestEvidences"</c> (C46, C67): at most one row per version and
/// catalog procedure — a unique index over the procedure rows, which is also the foreign key's index.
/// </summary>
internal sealed class PublishedTestEvidenceConfiguration : IEntityTypeConfiguration<PublishedTestEvidence>
{
    public const string Table = "PublishedTestEvidences";

    public void Configure(EntityTypeBuilder<PublishedTestEvidence> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TestKind).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.TestTypeKey).HasMaxLength(Text.ValueKeyMaxLength);
        builder.Property(x => x.OtherTestTypeName).HasMaxLength(PublishedTestEvidence.OtherTestTypeNameMaxLength);
        builder.Property(x => x.TestedByName).HasMaxLength(PublishedTestEvidence.FactMaxLength);
        builder.Property(x => x.TestedVersion).HasMaxLength(PublishedTestEvidence.FactMaxLength);
        builder.Property(x => x.EvidenceUrl).HasMaxLength(Text.UrlMaxLength);

        builder.HasIndex(x => new { x.PublishedEntryVersionId, x.TestTypeKey })
               .IsUnique()
               .HasFilter("\"TestTypeKey\" IS NOT NULL");
        builder.HasIndex(x => x.PublishedEntryVersionId);
    }
}

/// <summary>
/// Table <c>directory."ExperienceReports"</c> (C48, C56), keyed by its version. The three content
/// columns are nullable because the content purge empties them; the consent columns are not.
/// </summary>
internal sealed class ExperienceReportConfiguration : IEntityTypeConfiguration<ExperienceReport>
{
    public const string Table = "ExperienceReports";

    public void Configure(EntityTypeBuilder<ExperienceReport> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => x.PublishedEntryVersionId);
        builder.Property(x => x.NarrativeDe).HasMaxLength(ExperienceReport.NarrativeMaxLength);
        builder.Property(x => x.AssistiveTechnologyContext).HasMaxLength(ExperienceReport.ContextMaxLength);
        builder.Property(x => x.ProductVersionUsed).HasMaxLength(ExperienceReport.ContextMaxLength);
        builder.Property(x => x.ConsentTextVersion).HasMaxLength(ExperienceReport.ConsentTextVersionMaxLength);
    }
}

/// <summary>Table <c>directory."PublicationConsents"</c> (Flow E), keyed by its version; never read by a public query (PRV-08).</summary>
internal sealed class PublicationConsentConfiguration : IEntityTypeConfiguration<PublicationConsent>
{
    public const string Table = "PublicationConsents";

    public void Configure(EntityTypeBuilder<PublicationConsent> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => x.PublishedEntryVersionId);
        builder.Property(x => x.ConsentGivenBy).HasMaxLength(PublicationConsent.FieldMaxLength);
        builder.Property(x => x.OnBehalfOf).HasMaxLength(PublicationConsent.FieldMaxLength);
        builder.Property(x => x.EvidenceNote).HasMaxLength(PublicationConsent.FieldMaxLength);
    }
}
