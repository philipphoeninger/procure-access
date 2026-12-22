// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Platform.Contracts.Persistence;

namespace ProcureAccess.Modules.Moderation.Persistence;

/// <summary>Applies the migrations of <see cref="ModerationDbContext"/> at startup (ADR-014).</summary>
internal sealed class ModerationDatabaseMigrator(ModerationDbContext db) : IModuleDatabaseMigrator
{
    public string ModuleName => "Moderation";

    public Task MigrateAsync(CancellationToken cancellationToken) => db.Database.MigrateAsync(cancellationToken);
}
