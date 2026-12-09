using Domain.Entites;

namespace PortalPanel.Application.Handlers.CommonHandlers;

/// <summary>
/// The generic CRUD endpoints bind the entity straight from the request body, so a client
/// could send identity, tenant, audit or soft-delete values. These methods overwrite them
/// before the entity reaches EF.
/// </summary>
internal static class EntityWriteGuard
{
    /// <summary>
    /// For a new entity: a fresh Id, and tenant/audit/soft-delete fields cleared.
    /// <c>ApplicationDbContext.SaveChangesAsync</c> then sets TenantId, CreatedById and CreatedAt
    /// from the current user.
    /// </summary>
    public static void PrepareForCreate(BaseDomainEntity entity)
    {
        entity.Id = Guid.NewGuid();
        entity.TenantId = Guid.Empty;
        entity.CreatedById = Guid.Empty;
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedById = null;
        entity.UpdatedAt = null;
        entity.DeletedById = null;
        entity.DeletedAt = null;
        ClearAuditNavigations(entity);
    }

    /// <summary>
    /// For an update: identity, tenant, creation and soft-delete fields are taken from the stored
    /// entity. UpdatedById/UpdatedAt are set by <c>SaveChangesAsync</c>.
    /// </summary>
    public static void PrepareForUpdate(BaseDomainEntity entity, BaseDomainEntity existing)
    {
        entity.Id = existing.Id;
        entity.TenantId = existing.TenantId;
        entity.CreatedById = existing.CreatedById;
        entity.CreatedAt = existing.CreatedAt;
        entity.UpdatedById = existing.UpdatedById;
        entity.UpdatedAt = existing.UpdatedAt;
        entity.DeletedById = existing.DeletedById;
        entity.DeletedAt = existing.DeletedAt;
        ClearAuditNavigations(entity);
    }

    // A User object sent in the body would otherwise be inserted or updated by EF along with the entity.
    private static void ClearAuditNavigations(BaseDomainEntity entity)
    {
        entity.CreatedBy = null!;
        entity.UpdatedBy = null;
        entity.DeletedBy = null;
    }
}
