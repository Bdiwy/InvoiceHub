using Application.Common.Results;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Infrastructure.Queries.QueryBuilderEngine;


public class QueryEngineCore<TEntity> : IRegisterAsSelf
    where TEntity : class
{
    private readonly ApplicationDbContext _context;
    private readonly QueryOptions _options;
    private readonly IStringLocalizer _localizer;

    /// <summary>
    /// Creates a query engine for <typeparamref name="TEntity"/> using the given context and options.
    /// </summary>
    public QueryEngineCore(ApplicationDbContext context, QueryOptions options, IStringLocalizer localizer)
    {
        _context = context;
        _options = options;
        _localizer = localizer;
    }

    /// <summary>
    /// Validates the query options, then filters, searches, sorts, and paginates the entity set and returns the page.
    /// Returns a validation error, without querying, when the options are not allowed by the entity's query config.
    /// </summary>
    public async Task<Result<List<TEntity>>> Handle(CancellationToken ct = default)
    {
        if (_options.ValidateFor<TEntity>(_localizer) is { } error)
            return error;

        var query = _context.Set<TEntity>()
            .ApplyFiltering(_options)
            .ApplySearch(_options)
            .ApplySorting(_options);

        var totalCount = await query.CountAsync(ct);

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)_options.Pagination.PageSize
            );

        _options.Pagination.TotalCount = totalCount;
        _options.Pagination.TotalNumberOfPages = totalPages;

        var finalQuery = query.ApplyPagination(_options);

        return await finalQuery.ToListAsync(ct);
    }
}
