using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Application.Common.Results;
using Application.Interfaces.Queries;
using Application.Localization;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using MySqlConnector;

namespace Infrastructure.Queries
{
    public class CommonCommands<T>(ApplicationDbContext context, IStringLocalizer localizer) : ICommonCommands<T>
        where T : class
    {
        private readonly DbSet<T> _dbSet = context.Set<T>();

        // Only the entity itself is added, never objects reachable through its navigations:
        // a related object sent in a request body (e.g. Role.Users) must not be inserted with it.
        // Relationships are set through foreign-key properties (RoleId, UserId, ...).
        public Task<Result> SaveMeAsync(T entity , CancellationToken ct)
        {
            context.Entry(entity).State = EntityState.Added;
            return SaveAsync(entity, ct);
        }

        public async Task SaveAllAsync(IEnumerable<T> entities)
        {
            await  _dbSet.AddRangeAsync(entities);
            await context.SaveChangesAsync();            
        }

        // Marks only this entity modified. _dbSet.Update would also insert or update
        // every related object in the graph, bypassing the tenant and audit stamping.
        public Task<Result> UpdateAsync(T entity, Guid id, CancellationToken ct = default)
        {
            context.Entry(entity).State = EntityState.Modified;
            return SaveAsync(entity, ct);
        }

        // A unique-index violation is an expected failure (e.g. a duplicate role name), so it is
        // returned as a Conflict instead of surfacing as a 500.
        private async Task<Result> SaveAsync(T entity, CancellationToken ct)
        {
            try
            {
                await context.SaveChangesAsync(ct);
                return Result.Success();
            }
            catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry })
            {
                context.Entry(entity).State = EntityState.Detached;
                return localizer.AlreadyExists<T>();
            }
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