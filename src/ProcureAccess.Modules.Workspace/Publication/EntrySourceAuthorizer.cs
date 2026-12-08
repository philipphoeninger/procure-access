// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Organizations;
using ProcureAccess.Modules.Workspace.Persistence;

namespace ProcureAccess.Modules.Workspace.Publication;

/// <inheritdoc cref="IEntrySourceAuthorizer"/>
/// <remarks>
/// The same check as every workspace endpoint (<see cref="WorkspaceAccess"/>, TEN-01, TEN-05): the
/// candidate is read through the organisation filter of the request, so another organisation's
/// candidate does not exist here, and the role is asked for the organisation of the stored row.
/// An archived project does not matter: a withdrawal changes nothing of the workspace (PUB-05).
/// </remarks>
internal sealed class EntrySourceAuthorizer(WorkspaceDbContext db, IAuthorizationService authorization) : IEntrySourceAuthorizer
{
    public async Task<EntrySourceAccess> AccessOfAsync(
        ClaimsPrincipal caller, Guid candidateProductId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(caller);
        var organizationId = await db.CandidateProducts.AsNoTracking()
            .Where(c => c.Id == candidateProductId)
            .Select(c => (Guid?)c.OrganizationId)
            .SingleOrDefaultAsync(cancellationToken);
        if (organizationId is not { } id)
        {
            return EntrySourceAccess.None;
        }

        var result = await authorization.AuthorizeAsync(caller, new OrganizationReference(id), OrganizationRoleRequirement.Editor);
        return OrganizationAccess.StatusOf(result) switch
        {
            null => EntrySourceAccess.MayWithdraw,
            StatusCodes.Status403Forbidden => EntrySourceAccess.Member,
            _ => EntrySourceAccess.None,
        };
    }
}
