using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Data.Extensions;

/// <summary>Stamping done on every SaveChanges of <see cref="ApplicationDbContext"/>.</summary>
public static class ChangeTrackerExtensions
{
    /// <summary>
    /// Audit fields (created/updated/deleted by + at), soft delete (a Remove becomes an update of DeletedAt),
    /// and the tenant of new rows, all from <paramref name="currentUser"/>.
    /// Users and tokens are skipped: they are written during login/register, before anyone is signed in.
    /// </summary>
    public static void ApplyAuditAndTenantStamps(this ChangeTracker changeTracker, ILogedInUserData currentUser)
    {
        foreach (var entry in changeTracker.Entries())
        {
            if (entry.Entity is not User && entry.Entity is IAuditableEntity auditable)
                StampAudit(entry, auditable, currentUser);

            if (entry.Entity is ITenantEntity tenant
                && entry.State == EntityState.Added
                && entry.Entity is not User and not AccessAndRefreshToken
                && tenant.TenantId == Guid.Empty
                && currentUser.TenantId != Guid.Empty)
            {
                tenant.TenantId = currentUser.TenantId;
            }
        }
    }

    private static void StampAudit(EntityEntry entry, IAuditableEntity auditable, ILogedInUserData currentUser)
    {
        switch (entry.State)
        {
            case EntityState.Added:
                auditable.CreatedAt = DateTime.UtcNow;
                auditable.CreatedById = currentUser.UserId;
                break;

            case EntityState.Modified:
                auditable.UpdatedAt = DateTime.UtcNow;
                auditable.UpdatedById = currentUser.UserId;
                break;

            case EntityState.Deleted:
                auditable.DeletedAt = DateTime.UtcNow;
                auditable.DeletedById = currentUser.UserId;
                entry.State = EntityState.Modified;
                break;
        }
    }
}
