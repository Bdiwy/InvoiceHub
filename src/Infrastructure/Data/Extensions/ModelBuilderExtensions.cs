using System.Linq.Expressions;
using System.Reflection;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Extensions;

/// <summary>Model setup for <see cref="ApplicationDbContext"/>, called once from OnModelCreating.</summary>
public static class ModelBuilderExtensions
{
    public const string TenantFilter = "Tenant";
    public const string SoftDeleteFilter = "SoftDelete";

    /// <summary>
    /// Registers every concrete <see cref="IAggregateRootEntity"/> in <paramref name="domainAssembly"/>,
    /// the same as declaring a <c>DbSet&lt;T&gt;</c> property for each one.
    /// </summary>
    public static ModelBuilder RegisterAggregateRoots(this ModelBuilder modelBuilder, Assembly domainAssembly)
    {
        var entityTypes = domainAssembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
                        && typeof(IAggregateRootEntity).IsAssignableFrom(t));

        foreach (var entityType in entityTypes)
            modelBuilder.Entity(entityType);

        return modelBuilder;
    }

    /// <summary>
    /// Tenant isolation for every <see cref="ITenantEntity"/> and soft delete for every <see cref="IAuditableEntity"/>.
    /// The filters are named: an unnamed HasQueryFilter call replaces the previous one, which would
    /// silently drop one of them. The tenant filter reads <see cref="ApplicationDbContext.CurrentTenantId"/>
    /// from the context running the query (EF re-binds the context per query, so it is not frozen at model build).
    /// </summary>
    public static ModelBuilder ApplyGlobalQueryFilters(this ModelBuilder modelBuilder, ApplicationDbContext context)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Select(e => e.ClrType).ToList())
        {
            if (typeof(ISharedTenantEntity).IsAssignableFrom(entityType))
                Invoke(nameof(SetSharedTenantFilter), entityType, modelBuilder, context);
            else if (typeof(ITenantEntity).IsAssignableFrom(entityType))
                Invoke(nameof(SetTenantFilter), entityType, modelBuilder, context);

            if (typeof(IAuditableEntity).IsAssignableFrom(entityType))
                Invoke(nameof(SetSoftDeleteFilter), entityType, modelBuilder, context);
        }

        return modelBuilder;
    }

    // CurrentTenantId is null outside an authenticated request (login, register, refresh, seeding):
    // those flows look users up across tenants. Every authenticated request sees only its own tenant.
    private static void SetTenantFilter<TEntity>(ModelBuilder modelBuilder, ApplicationDbContext context)
        where TEntity : class, ITenantEntity
        => modelBuilder.Entity<TEntity>().HasQueryFilter(TenantFilter,
            (Expression<Func<TEntity, bool>>)(entity => context.CurrentTenantId == null || entity.TenantId == context.CurrentTenantId));

    // Same as SetTenantFilter, plus the rows shared by every tenant (e.g. the platform owner roles).
    private static void SetSharedTenantFilter<TEntity>(ModelBuilder modelBuilder, ApplicationDbContext context)
        where TEntity : class, ISharedTenantEntity
        => modelBuilder.Entity<TEntity>().HasQueryFilter(TenantFilter,
            (Expression<Func<TEntity, bool>>)(entity => context.CurrentTenantId == null || entity.TenantId == context.CurrentTenantId || entity.IsShared));

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder, ApplicationDbContext context)
        where TEntity : class, IAuditableEntity
        => modelBuilder.Entity<TEntity>().HasQueryFilter(SoftDeleteFilter,
            (Expression<Func<TEntity, bool>>)(entity => entity.DeletedAt == null));

    private static void Invoke(string method, Type entityType, ModelBuilder modelBuilder, ApplicationDbContext context)
        => typeof(ModelBuilderExtensions)
            .GetMethod(method, BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(entityType)
            .Invoke(null, [modelBuilder, context]);
}
