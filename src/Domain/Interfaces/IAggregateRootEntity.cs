namespace Domain.Interfaces;

/// <summary>
/// Marks an entity that gets its own table. Every non-abstract class implementing it is registered in
/// <c>ApplicationDbContext</c> automatically (no DbSet property needed); use <c>context.Set&lt;T&gt;()</c>.
/// <see cref="Domain.Entites.BaseDomainEntity"/> implements it, so every entity built on it is included.
/// </summary>
public interface IAggregateRootEntity;
