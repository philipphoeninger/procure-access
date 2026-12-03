// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Platform.Contracts.Persistence;

namespace ProcureAccess.Modules.Directory;

/// <summary>
/// Registration of the Directory module (ARCHITECTURE §4.3): software product identities, published
/// entries and versions, experience reports and consent records. Since S7-21 it owns its tables
/// (<see cref="DirectoryDbContext"/>, schema <c>directory</c>) and since S7-22 it has
/// <see cref="PublishedEntryFactory"/>, since S7-23 <see cref="ProductIdentityResolver"/> and the
/// projection across catalog releases; the write paths and the endpoints follow with the next
/// tasks of migration step 6.
/// </summary>
public static class DirectoryModule
{
    private const string ConnectionStringName = "ProcureAccess";

    /// <summary>Registers the services of the Directory module. Called once from <c>Program.cs</c>.</summary>
    public static IServiceCollection AddDirectoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        // Same database and connection string as the other contexts (ADR-014).
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured. " +
                $"Set the environment variable ConnectionStrings__{ConnectionStringName} (see .env.example).");
        }

        services.AddNpgsql<DirectoryDbContext>(connectionString, options => options.EnableRetryOnFailure().CommandTimeout(60));
        services.AddScoped<IModuleDatabaseMigrator, DirectoryDatabaseMigrator>();

        // The one way to create an entry or a version (PUB-01); the write paths of step 6 call it.
        services.AddScoped<PublishedEntryFactory>();

        // The one resolver of product identities for every path (PUB-07); its 🔧 settings stop the start when unusable.
        services.AddSingleton(ProductIdentitySettings.From(configuration));
        services.AddScoped<ProductIdentityResolver>();
        return services;
    }
}
