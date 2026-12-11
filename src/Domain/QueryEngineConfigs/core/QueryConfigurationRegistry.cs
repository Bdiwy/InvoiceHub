using Domain.Entities;
using Domain.QueryEngineConfigs;

namespace Domain.QueryEngineConfigs.core;

public static class QueryConfigurationRegistry
{
    private static readonly Dictionary<Type, object> _configs = new();

    /// <summary>
    /// Initializes the QueryConfigurationRegistry with configurations for different entities.
    /// this is a static constructor that registers configurations for various entities in the application. (like Di)
    /// </summary>
    static QueryConfigurationRegistry()
    {
        _configs[typeof(Role)] = new RoleQueryConfiguration();
        _configs[typeof(User)] = new UserQueryConfiguration();
        // register more entities here
    }

    /// <summary>
    /// Returns the query configuration for <typeparamref name="TEntity"/> after applying its registered configuration.
    /// </summary>
    public static QueryConfig<TEntity> Get<TEntity>()
    {
        var configuration = (QueryConfiguration<TEntity>)_configs[typeof(TEntity)];
        var config = new QueryConfig<TEntity>();
        configuration.Configure(config);
        return config;
    }
}
