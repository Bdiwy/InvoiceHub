using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Application.Interfaces.Queries;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Queries
{
    public class CommonCommands<T>(ApplicationDbContext context) : ICommonCommands<T>
        where T : class
    {
        private readonly DbSet<T> _dbSet = context.Set<T>();

        // Only the entity itself is added, never objects reachable through its navigations:
        // a related object sent in a request body (e.g. Role.Users) must not be inserted with it.
        // Relationships are set through foreign-key properties (RoleId, UserId, ...).
        public async Task SaveMeAsync(T entity , CancellationToken ct)
        {
            context.Entry(entity).State = EntityState.Added;
            await context.SaveChangesAsync(ct);
        }

        public async Task SaveAllAsync(IEnumerable<T> entities)
        {
            await  _dbSet.AddRangeAsync(entities);
            await context.SaveChangesAsync();            
        }

        // Marks only this entity modified. _dbSet.Update would also insert or update
        // every related object in the graph, bypassing the tenant and audit stamping.
        public async Task UpdateAsync(T entity, Guid id, CancellationToken ct = default)
        {
            context.Entry(entity).State = EntityState.Modified;
            await context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            await context.SaveChangesAsync(ct);
        }

        public async Task DeleteAllAsync(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
            await context.SaveChangesAsync();
        }

        public async Task DeleteThisAsync(Expression<Func<T, bool>> predicate , CancellationToken ct)
        {
            await _dbSet.Where(predicate).ExecuteDeleteAsync(ct);
        }
    }
}