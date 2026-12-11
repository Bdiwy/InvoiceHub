namespace PortalPanel.Application.Requests.DTOs;

public record RegisterRequestDto(
        string Email,
        string Username,
        string Password,
        string PhoneNumber,
        // "Company", "Individual" or "Office" (Domain.Entities.AccountType); decides the new owner's role.
        // A string, like the device type, so a wrong value is a translated validation error instead of a JSON binding failure.
        string AccountType
        );
