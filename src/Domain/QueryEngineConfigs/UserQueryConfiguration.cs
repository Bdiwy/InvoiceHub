using Domain.Entities;
using Domain.QueryEngineConfigs.core;

namespace Domain.QueryEngineConfigs;

/// <summary>
/// Search, filter and sort whitelist for listing a tenant's users (e.g. a team/users screen).
/// Password and token fields are never listed here, so they can never be searched or sorted on.
/// </summary>
public sealed class UserQueryConfiguration : QueryConfiguration<User>
{
    public override void Configure(QueryConfig<User> config)
    {
        config.Search(u => u.Username);
        config.Search(u => u.Email);
        config.Search(u => u.PhoneNumber);

        config.Filter(u => u.Username);
        config.Filter(u => u.Email);
        // Not RoleId: the filter converts values with Convert.ChangeType, which cannot produce a Guid.
        config.Filter(u => u.IsOwner);

        config.Sort(u => u.Username);
        config.Sort(u => u.Email);
        config.Sort(u => u.CreatedAt);
    }
}
