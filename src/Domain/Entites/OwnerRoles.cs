namespace Domain.Entities;

/// <summary>The kind of account chosen at registration. It decides which owner role the new owner gets.</summary>
public enum AccountType
{
    Company = 1,
    Individual = 2,
    Office = 3,
}

/// <summary>
/// The three platform owner roles. They exist once for the whole system (shared by every tenant, see
/// <see cref="Role.IsShared"/>), are created by the seeder, and every owner points at one of them:
/// owners do not get a role of their own per tenant.
/// For now each one has every permission; later they will differ by subscription level (feature-based).
/// </summary>
public static class OwnerRoles
{
    public const string CompanyOwner = "COMPANY_OWNER";
    public const string IndividualOwner = "INDIVIDUAL_OWNER";
    public const string OfficeOwner = "OFFICE_OWNER";

    public static IReadOnlyList<string> All { get; } = [CompanyOwner, IndividualOwner, OfficeOwner];

    public static string For(AccountType accountType) => accountType switch
    {
        AccountType.Company => CompanyOwner,
        AccountType.Individual => IndividualOwner,
        AccountType.Office => OfficeOwner,
        _ => throw new ArgumentOutOfRangeException(nameof(accountType), accountType, null),
    };

    public static bool IsOwnerRoleName(string? name)
        => name is not null && All.Contains(name, StringComparer.OrdinalIgnoreCase);
}
