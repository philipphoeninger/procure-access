// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.IdentityAccess.Auth;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.IdentityAccess.Persistence;

namespace ProcureAccess.Modules.IdentityAccess.Accounts;

/// <inheritdoc cref="IAccountContact"/>
internal sealed class AccountContact(IdentityAccessDbContext db, IConfiguration configuration) : IAccountContact
{
    public async Task<string?> FindEmailAddressAsync(string userId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return await db.Users.AsNoTracking()
                       .Where(u => u.Id == userId)
                       .Select(u => u.Email)
                       .SingleOrDefaultAsync(cancellationToken);
    }

    public Uri ClientPage(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (path[0] != '/')
        {
            throw new ArgumentException("A page of the client starts with '/'.", nameof(path));
        }

        return ClientLinks.To(configuration, path);
    }
}
