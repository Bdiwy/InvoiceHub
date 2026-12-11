using System.ComponentModel.DataAnnotations;
using Domain.Entites;
using Domain.Interfaces;
namespace Domain.Entities
{

    public class Role : BaseDomainEntity, IAggregateRootEntity, ISharedTenantEntity
    {
        [IncludeInResponse]
        public required string Name { get; set; }

        /// <summary>
        /// True for the platform owner roles (<see cref="OwnerRoles"/>): they belong to no tenant (TenantId = Guid.Empty),
        /// every tenant can see them, and nobody can edit or delete them through the API.
        /// Private setter: a request body can never make a role shared; only <see cref="CreateShared"/> can.
        /// </summary>
        [IncludeInResponse]
        public bool IsShared { get; private set; }

        public virtual ICollection<User> Users { get; set; } = new HashSet<User>();
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();

        /// <summary>A role shared by every tenant. Used by the seeder for the owner roles.</summary>
        public static Role CreateShared(string name) => new() { Name = name, IsShared = true, TenantId = Guid.Empty };
    }
}
