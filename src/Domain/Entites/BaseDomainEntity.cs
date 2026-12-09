using Domain.Entities;
using Domain.Interfaces;

namespace Domain.Entites;

// Abstract: only concrete entities (Role, ...) are mapped and get the generic CRUD handlers.
public abstract class BaseDomainEntity : ITenantEntity, IAuditableEntity, IAggregateRootEntity
{
    [IncludeInResponse]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }

    [IncludeInResponse]
    public Guid CreatedById { get; set; }
    [IncludeInResponse]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Guid? DeletedById { get; set; }
    public DateTime? DeletedAt { get; set; }

    public virtual User? UpdatedBy { get; set; }
    // Nullable so model binding does not demand it in request bodies; CreatedById (non-nullable) keeps the relationship required.
    public virtual User? CreatedBy { get; set; }
    public virtual User? DeletedBy { get; set; }
}
