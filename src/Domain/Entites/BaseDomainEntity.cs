using Domain.Entities;
using Domain.Interfaces;

namespace Domain.Entites;

// Shared plumbing only (id, tenant, audit, soft delete), not a DDD concept: it is NOT an aggregate root.
// Each concrete entity says for itself whether it is one (Role : BaseDomainEntity, IAggregateRootEntity).
// Abstract: only concrete entities (Role, ...) are mapped and get the generic CRUD handlers.
public abstract class BaseDomainEntity : ITenantEntity, IAuditableEntity
{
    [IncludeInResponse]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }

    [IncludeInResponse]
    public Guid CreatedById { get; set; }
    // Returned because the frontend shows and sorts by it (roles table, dashboard "latest roles").
    [IncludeInResponse]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Guid? DeletedById { get; set; }
    public DateTime? DeletedAt { get; set; }

    public virtual User? UpdatedBy { get; set; }
    // Nullable on purpose: see IAuditableEntity.CreatedBy.
    public virtual User? CreatedBy { get; set; }
    public virtual User? DeletedBy { get; set; }
}
