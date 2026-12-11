using Domain.Entities;

namespace Domain.Interfaces;

public interface IAuditableEntity
{
    Guid Id { get; set; }
    Guid CreatedById { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    Guid? UpdatedById { get; set; }
    DateTime? DeletedAt { get; set; }
    Guid? DeletedById { get; set; }
    // Nullable although every row has a creator: the generic endpoints bind the entity straight from the
    // request body, and a non-nullable navigation would make model binding demand a "CreatedBy" object
    // in every POST/PUT. CreatedById (non-nullable) is what keeps the relationship required in the database.
    User? CreatedBy { get; set; }
    User? UpdatedBy { get; set; }
    User? DeletedBy { get; set; }

}
