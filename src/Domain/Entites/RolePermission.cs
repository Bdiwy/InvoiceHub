namespace Domain.Entities
{
    /// <summary>
    /// Value object inside the <see cref="Role"/> aggregate: "this role has this permission".
    /// It has no identity of its own (its key is RoleId + PermissionId), no tenant of its own (it belongs to its role,
    /// which has one) and never changes after it is created: to change a role's permissions, add or remove links.
    /// That is why it implements neither IAggregateRootEntity nor ITenantEntity, and why its setters are private.
    /// </summary>
    public class RolePermission
    {
        // For EF Core only: it materialises rows through this constructor and sets the private setters.
        private RolePermission() { }

        public RolePermission(Guid roleId, Guid permissionId)
        {
            if (roleId == Guid.Empty) throw new ArgumentException("A role is required.", nameof(roleId));
            if (permissionId == Guid.Empty) throw new ArgumentException("A permission is required.", nameof(permissionId));

            RoleId = roleId;
            PermissionId = permissionId;
        }

        public Guid RoleId { get; private set; }
        public virtual Role Role { get; private set; } = null!;

        public Guid PermissionId { get; private set; }
        public virtual Permission Permission { get; private set; } = null!;
    }
}
