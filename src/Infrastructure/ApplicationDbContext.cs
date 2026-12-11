using Application.Interfaces;
using Domain.Interfaces;
using Infrastructure.Data.Extensions;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Entities are not declared here: every <see cref="IAggregateRootEntity"/> is registered automatically,
/// and the other entities (value objects such as RolePermission) by their EF configuration (use <c>Set&lt;T&gt;()</c>). Model setup lives in <see cref="ModelBuilderExtensions"/>,
/// save-time stamping in <see cref="ChangeTrackerExtensions"/>.
/// </summary>
public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ITenantService tenantService,
    ILogedInUserData currentUser) : DbContext(options)
{
    /// <summary>Tenant of the signed-in user; null outside an authenticated request. Read by the tenant query filter.</summary>
    public Guid? CurrentTenantId { get; } = tenantService.GetTenantId();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .RegisterAggregateRoots(typeof(IAggregateRootEntity).Assembly)
            .ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly)
            .ApplyGlobalQueryFilters(this);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ChangeTracker.ApplyAuditAndTenantStamps(currentUser);
        return base.SaveChangesAsync(cancellationToken);
    }
}
