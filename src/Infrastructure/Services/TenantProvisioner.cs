using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class TenantProvisioner(ApplicationDbContext context, ILogedInUserData currentUser) : IScopedService, ITenantProvisioner
{
    public async Task CreateTenantAsync(User owner, CancellationToken ct = default)
    {
        var strategy = context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync(ct);

            owner.RoleId = null;
            context.Set<User>().Add(owner);
            await context.SaveChangesAsync(ct);

            // The rows below are stamped (CreatedById, TenantId) from the current user: act as the new owner.
            currentUser.UseSystemUser(owner.Id, owner.TenantId);

            var ownerRole = new Role { Name = Role.COFOUNDERS.OWNER.ToString(), TenantId = owner.TenantId };
            context.Set<Role>().Add(ownerRole);
            await context.SaveChangesAsync(ct);

            var permissionIds = await context.Set<Permission>().Select(p => p.Id).ToListAsync(ct);
            context.Set<RolePermission>().AddRange(permissionIds.Select(permissionId => new RolePermission
            {
                RoleId = ownerRole.Id,
                PermissionId = permissionId,
                TenantId = owner.TenantId,
            }));

            owner.RoleId = ownerRole.Id;
            await context.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);
        });
    }
}
