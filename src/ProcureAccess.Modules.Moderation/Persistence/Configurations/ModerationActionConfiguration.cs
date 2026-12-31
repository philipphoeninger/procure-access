// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Moderation.Domain;

namespace ProcureAccess.Modules.Moderation.Persistence.Configurations;

/// <summary>
/// Table <c>moderation."ModerationActions"</c> (ARCHITECTURE §5.6; MOD-03; S9-13a): the
/// append-only moderation log. No foreign key: the entry and its version live in the Directory's
/// context, the moderator in IdentityAccess (ADR-014). The migration adds the trigger
/// <see cref="AppendOnlyTrigger"/>, which refuses every <c>UPDATE</c> and <c>DELETE</c>.
/// </summary>
internal sealed class ModerationActionConfiguration : IEntityTypeConfiguration<ModerationAction>
{
    public const string Table = "ModerationActions";

    public const string ReasonCheck = "CK_ModerationActions_ReasonUnlessBeginReview";

    public const string AppendOnlyTrigger = "TR_ModerationActions_AppendOnly";

    public const string AppendOnlyFunction = "refuse_moderation_action_change";

    public void Configure(EntityTypeBuilder<ModerationAction> builder)
    {
        builder.ToTable(Table, table =>
        {
            // Every action but the beginning of a review has its reason (SPEC R-MOD-09).
            table.HasCheckConstraint(
                ReasonCheck, $"""("Action" = '{nameof(ModerationActionKind.BeginReview)}') = ("ReasonDe" IS NULL)""");
            // Declared so the model knows the table has one; the migration creates it.
            table.HasTrigger(AppendOnlyTrigger);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.ModeratorUserId).HasMaxLength(450);
        builder.Property(x => x.Action).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.ReasonDe).HasMaxLength(ModerationAction.ReasonMaxLength);

        // The log of an entry, the oldest first (S83), and the day of its restriction (S82).
        builder.HasIndex(x => new { x.PublishedEntryId, x.CreatedAt });
    }
}
