using Application.Common.Results;
using PortalPanel.Application.Requests.DTOs;
namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request, string? apiKey, string deviceType, CancellationToken ct);
        Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken ct);
        Task<Result<AuthResponseDto>> LogoutAsync(Guid userId, string? apiKey, string deviceType, CancellationToken ct);
        Task<Result<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, string? apiKey, string deviceType, CancellationToken ct);
    }
}
