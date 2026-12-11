using Domain.Entities;
using Infrastructure.Data.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        // Not an aggregate root (a value object of Role), so this configuration is what maps it.
        builder.ToTable("RolePermissions");

        builder.HasKey(rp => new { rp.RoleId, rp.PermissionId });

        builder.HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId);

        builder.HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId);

        // Role is soft-deleted through a global query filter (see ApplicationDbContext.ApplyQueryFilters).
        // Mirror it here so a RolePermission never points to a hidden Role (EF warning 10622).
        // There is no tenant filter of its own: a RolePermission has no tenant and is always reached through its Role,
        // which is tenant-filtered.
        builder.HasQueryFilter(ModelBuilderExtensions.SoftDeleteFilter, rp => rp.Role.DeletedAt == null);
    }
}