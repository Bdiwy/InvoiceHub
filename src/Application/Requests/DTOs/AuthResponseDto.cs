using Domain.Entities;

namespace PortalPanel.Application.Requests.DTOs;

/// <summary>
/// Successful auth response. Failures are returned as <c>Result</c> errors, not as this DTO.
/// <see cref="Message"/> is already translated to the request culture.
/// </summary>
public record AuthResponseDto(
    bool IsSuccess,
    string? Message = null,
    string? Token = null,
    string? RefreshToken = null,
    string? Username = null,
    string? Email = null,
    bool? IsOwner = null,
    Guid? TenantId = null)
{
    public static AuthResponseDto Success(string token, string refreshToken, User user, string? message = null) => new(
        IsSuccess: true,
        Message: message,
        Token: token,
        RefreshToken: refreshToken,
        Username: user.Username,
        Email: user.Email,
        IsOwner: user.IsOwner,
        TenantId: user.TenantId);

    public static AuthResponseDto MessageOnly(string message) => new(
        IsSuccess: true,
        Message: message);
}
