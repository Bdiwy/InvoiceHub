using Application.Common.Results;
using Application.Localization;
using Domain.QueryEngineConfigs.core;
using Microsoft.Extensions.Localization;
namespace Infrastructure.Queries.QueryBuilderEngine;

public static class QueryEngineValidationExtensions
{
    /// <summary>
    /// Checks that the search, filter, and sort options are allowed by the entity's query configuration.
    /// Returns a validation error listing every problem (keyed "search", "filter", "sort"), or null when all are allowed.
    /// </summary>
    public static Error? ValidateFor<TEntity>(this QueryOptions options, IStringLocalizer localizer)
    {
        var config = QueryConfigurationRegistry.Get<TEntity>();
        var problems = new Dictionary<string, string[]>();

        AddProblems(problems, "search", CheckSearch(options, config, localizer));
        AddProblems(problems, "filter", CheckFilter(options, config, localizer));
        AddProblems(problems, "sort", CheckSort(options, config, localizer));

        return problems.Count == 0
            ? null
            : Error.Validation(localizer[MessageKeys.Common.ValidationFailed], problems);
    }

    private static void AddProblems(Dictionary<string, string[]> problems, string key, List<string> messages)
    {
        if (messages.Count > 0)
            problems[key] = messages.ToArray();
    }

    private static List<string> CheckSort<TEntity>(QueryOptions options, QueryConfig<TEntity> config, IStringLocalizer localizer)
    {
        var sort = options.Sort?.Sort;
        if (string.IsNullOrWhiteSpace(sort) || config.SortFields.Contains(sort))
            return [];

        return [localizer[MessageKeys.Query.SortNotAllowed, sort]];
    }

    private static List<string> CheckFilter<TEntity>(QueryOptions options, QueryConfig<TEntity> config, IStringLocalizer localizer)
    {
        if (options.Filters is not { Count: > 0 })
            return [];

        if (options.Filters.Any(kv => string.IsNullOrWhiteSpace(kv.Key) || string.IsNullOrWhiteSpace(kv.Value)))
            return [localizer[MessageKeys.Query.FilterEmpty]];

        return options.Filters.Keys
            .Where(key => !config.FilterFields.Contains(key))
            .Select(key => (string)localizer[MessageKeys.Query.FilterNotAllowed, key])
            .ToList();
    }

    private static List<string> CheckSearch<TEntity>(QueryOptions options, QueryConfig<TEntity> config, IStringLocalizer localizer)
    {
        if (string.IsNullOrWhiteSpace(options.Search) || config.SearchFields.Any())
            return [];

        return [localizer[MessageKeys.Query.SearchNotAllowed, localizer.EntityName(typeof(TEntity))]];
    }
}
