using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class TenantProvisioner(ApplicationDbContext context) : IScopedService, ITenantProvisioner
{
    public async Task CreateTenantAsync(User owner, AccountType accountType, CancellationToken ct = default)
    {
        var roleName = OwnerRoles.For(accountType);

        // Shared roles pass every tenant's filter, so this works inside or outside a request.
        var ownerRole = await context.Set<Role>()
            .FirstOrDefaultAsync(r => r.IsShared && r.Name == roleName, ct)
            ?? throw new InvalidOperationException($"The shared owner role '{roleName}' is missing; DatabaseSeeder creates it on startup.");

        owner.IsOwner = true;
        owner.RoleId = ownerRole.Id;

        // One insert, so no transaction is needed (the old flow also created a role and its permissions).
        context.Set<User>().Add(owner);
        await context.SaveChangesAsync(ct);
    }
}
