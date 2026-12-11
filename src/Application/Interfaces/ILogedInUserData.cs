namespace Application.Interfaces;

public interface ILogedInUserData
{
    Guid UserId { get; }
    Guid TenantId { get; }
    bool IsOwner();
    /// <summary>True for the system user, who is above every role and permission.</summary>
    bool IsSystemUser { get; }
    /// <summary>
    /// Whether the current user may do <paramref name="permission"/>. Always true for the system user;
    /// everyone else (owners included) needs it in their role's permissions.
    /// </summary>
    bool HasPermission(string permission);
    bool IsAuthenticated { get; }
    string? UserEmail { get; }
    string? UserName { get; }
    string? UserRole { get; }
    void UseSystemUser(Guid userId = default, Guid tenantId = default);
    Task UseSystemUser(Guid tenantId = default);
    Task UseSystemUser();
}