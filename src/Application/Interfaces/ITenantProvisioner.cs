using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// Creates a new tenant (one company, individual or office account) by saving its first user, the owner.
/// A tenant has no table of its own: it is the TenantId that the owner and everything they create carry.
/// </summary>
public interface ITenantProvisioner
{
    /// <summary>
    /// Saves <paramref name="owner"/> (whose TenantId must be a new Guid: the new tenant) and assigns the shared
    /// owner role for <paramref name="accountType"/> (<see cref="OwnerRoles"/>). The owner roles are not created
    /// here: the seeder creates them once for the whole system.
    /// </summary>
    Task CreateTenantAsync(User owner, AccountType accountType, CancellationToken ct = default);
}
