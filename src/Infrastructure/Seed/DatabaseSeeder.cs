using Application.Configs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Domain.Interfaces;
namespace Infrastructure.Seed;

public class DatabaseSeeder(ApplicationDbContext context, ITenantProvisioner tenantProvisioner, IOptions<SystemUserSettings> systemUserOptions): IRegisterAsSelf
{
    public async Task SeedAsync()
    {
        await SeedSystemUserAndOwnerRoleAsync();
    }

    private async Task SeedSystemUserAndOwnerRoleAsync()
    {
        // Runs outside any request, so no tenant filter applies: this checks every tenant.
        bool systemUserExists = await context.Set<User>().AnyAsync(u => u.Username == systemUserOptions.Value.Username || u.Email == systemUserOptions.Value.Email);
        if (systemUserExists)
            return;

        var systemUser = new User(Guid.NewGuid(), null, systemUserOptions.Value.Username, systemUserOptions.Value.Email, true, "");
        systemUser.Password = systemUserOptions.Value.Password;
        await tenantProvisioner.CreateTenantAsync(systemUser);
    }
}