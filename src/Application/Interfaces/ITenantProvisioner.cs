using Domain.Entities;

namespace Application.Interfaces;

/// <summary>Creates a new tenant: its owner user and the tenant's own OWNER role (with every permission).</summary>
public interface ITenantProvisioner
{
    /// <summary>
    /// Saves <paramref name="owner"/> (whose TenantId is the new tenant), creates an OWNER role in that tenant,
    /// grants it every permission and assigns it to the owner, all in one transaction.
    /// </summary>
    Task CreateTenantAsync(User owner, CancellationToken ct = default);
}
