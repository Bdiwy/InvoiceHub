using Domain.Entities;
using Infrastructure.Data.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        // Table names are explicit: entities are registered by IAggregateRootEntity, not by DbSet properties.
        builder.ToTable("RolePermissions");

        builder.HasKey(rp => new { rp.RoleId, rp.PermissionId });

        builder.HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId);

        builder.HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId);

        builder.HasIndex(i => new { i.TenantId, i.RoleId , i.PermissionId })
            .HasDatabaseName("IX_RolePermissions_Tenant_RoleId_PermissionId");

        // Role is soft-deleted through a global query filter (see ApplicationDbContext.ApplyQueryFilters).
        // Mirror it here so a RolePermission never points to a hidden Role (EF warning 10622).
        builder.HasQueryFilter(ModelBuilderExtensions.SoftDeleteFilter, rp => rp.Role.DeletedAt == null);
    }
}