using Domain.Entities;
using Domain.QueryEngineConfigs.core;

namespace Domain.QueryEngineConfigs;

public sealed class RoleQueryConfiguration : QueryConfiguration<Role>
{
    public override void Configure(QueryConfig<Role> config)
    {
        config.Search(r => r.Name);
        config.Filter(r => r.Name);
        config.Sort(r => r.Name);
        config.Sort(r => r.CreatedAt);
    }
}
