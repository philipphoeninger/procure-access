// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Platform.Contracts.Persistence;

namespace ProcureAccess.Modules.Directory.Persistence;

/// <summary>Applies the migrations of <see cref="DirectoryDbContext"/> at startup (ADR-014).</summary>
internal sealed class DirectoryDatabaseMigrator(DirectoryDbContext db) : IModuleDatabaseMigrator
{
    public string ModuleName => "Directory";

    public Task MigrateAsync(CancellationToken cancellationToken) => db.Database.MigrateAsync(cancellationToken);
}
