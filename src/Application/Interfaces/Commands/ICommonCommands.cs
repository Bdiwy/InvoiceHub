using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Application.Common.Results;

namespace Application.Interfaces.Queries
{
    public interface ICommonCommands<T> where T : class
    {
        /// <summary>Inserts only <paramref name="entity"/>. Fails with a Conflict when a unique index is hit.</summary>
        Task<Result> SaveMeAsync(T entity , CancellationToken cancellationToken = default);
        Task SaveAllAsync(IEnumerable<T> entity);
        /// <summary>Saves only <paramref name="entity"/>; related objects on its navigations are ignored. Fails with a Conflict when a unique index is hit.</summary>
        Task<Result> UpdateAsync(T entity, Guid id, CancellationToken ct = default);
        Task DeleteAllAsync(IEnumerable<T> entities);
        Task DeleteThisAsync(Expression<Func<T, bool>> predicate , CancellationToken ct);
        Task DeleteAsync(T entity, CancellationToken ct = default);
    }
}