namespace Domain.Interfaces;

/// <summary>
/// A tenant entity whose rows may instead belong to no tenant and be shared by all of them
/// (<see cref="IsShared"/> = true, TenantId = Guid.Empty), like the three platform owner roles.
/// Shared rows pass every tenant's query filter, are never stamped with a tenant on save,
/// and cannot be changed or deleted through the generic endpoints.
/// </summary>
public interface ISharedTenantEntity : ITenantEntity
{
    bool IsShared { get; }
}
