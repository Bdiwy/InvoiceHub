namespace Domain.Interfaces;

/// <summary>
/// Marks an aggregate root: an entity the rest of the code loads and saves directly (Role, User, Permission, ...).
/// Each concrete entity opts in itself; <see cref="Domain.Entites.BaseDomainEntity"/> does not implement it,
/// because inheriting audit/tenant plumbing does not make something an aggregate root.
/// Parts of an aggregate (value objects such as <see cref="Domain.Entities.RolePermission"/>) do not implement it.
/// <para>
/// Every non-abstract class implementing it is registered in <c>ApplicationDbContext</c> automatically
/// (no DbSet property needed; use <c>context.Set&lt;T&gt;()</c>). Entities that are not roots are still mapped
/// through their own EF configuration (<c>ApplyConfigurationsFromAssembly</c>).
/// </para>
/// </summary>
public interface IAggregateRootEntity;
