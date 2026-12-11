using Application.Configs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Domain.Interfaces;
namespace Infrastructure.Seed;

/// <summary>Runs on every startup; each step only adds what is missing.</summary>
public class DatabaseSeeder(ApplicationDbContext context, ILogedInUserData currentUser, IOptions<SystemUserSettings> systemUserOptions): IRegisterAsSelf
{
    public async Task SeedAsync()
    {
        var systemUser = await SeedSystemUserAsync();

        // Seeding runs outside any request. Rows saved below are stamped CreatedById from the current user,
        // so act as the system user, with no tenant: the owner roles belong to no tenant.
        currentUser.UseSystemUser(systemUser.Id, Guid.Empty);

        await SeedOwnerRolesAsync();
    }

    /// <summary>The system user: no role, needs no permission (it is above all of them), not a tenant owner.</summary>
    private async Task<User> SeedSystemUserAsync()
    {
        var settings = systemUserOptions.Value;

        // Runs outside any request, so no tenant filter applies: this checks every tenant.
        var systemUser = await context.Set<User>().FirstOrDefaultAsync(u => u.Username == settings.Username || u.Email == settings.Email);
        if (systemUser is not null)
        {
            // Databases seeded before IsSystemUser existed made this user a tenant OWNER: lift it to system level.
            if (!systemUser.IsSystemUser || systemUser.IsOwner || systemUser.RoleId is not null)
            {
                systemUser.IsSystemUser = true;
                systemUser.IsOwner = false;
                systemUser.RoleId = null;
                await context.SaveChangesAsync();
            }
            return systemUser;
        }

        systemUser = new User(Guid.NewGuid(), null, settings.Username, settings.Email, isOwner: false, settings.PhoneNumber)
        {
            IsSystemUser = true,
        };
        systemUser.Password = settings.Password;

        context.Set<User>().Add(systemUser);
        await context.SaveChangesAsync();
        return systemUser;
    }

    /// <summary>
    /// The three shared owner roles, each linked to every permission. New permissions are linked on the next start.
    /// When plans become feature-based, this is where each role gets only its plan's permissions.
    /// </summary>
    private async Task SeedOwnerRolesAsync()
    {
        var existing = await context.Set<Role>()
            .Where(r => r.IsShared && OwnerRoles.All.Contains(r.Name))
            .ToListAsync();

        var roles = OwnerRoles.All
            .Select(name => existing.FirstOrDefault(r => r.Name == name) ?? context.Set<Role>().Add(Role.CreateShared(name)).Entity)
            .ToList();
        await context.SaveChangesAsync();

        var permissionIds = await context.Set<Permission>().Select(p => p.Id).ToListAsync();
        var roleIds = roles.Select(r => r.Id).ToList();
        var linked = await context.Set<RolePermission>()
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Select(rp => new { rp.RoleId, rp.PermissionId })
            .ToListAsync();

        var missing = from roleId in roleIds
                      from permissionId in permissionIds
                      where !linked.Any(l => l.RoleId == roleId && l.PermissionId == permissionId)
                      select new RolePermission(roleId, permissionId);

        context.Set<RolePermission>().AddRange(missing);
        await context.SaveChangesAsync();
    }
}
