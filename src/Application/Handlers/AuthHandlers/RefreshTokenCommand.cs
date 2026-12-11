using Application.Common.Results;
using Application.Interfaces;
using PortalPanel.Application.Requests.DTOs;
using MediatR;

namespace Application.Handlers.AuthHandlers;

public record RefreshTokenCommand(RefreshTokenRequestDto RequestDto, string? ApiKey, string DeviceType) : IRequest<Result<AuthResponseDto>>;

public class RefreshTokenHandler(IAuthService authService)
    : IRequestHandler<RefreshTokenCommand, Result<AuthResponseDto>>
{
    public Task<Result<AuthResponseDto>> Handle(RefreshTokenCommand request, CancellationToken ct)
        => authService.RefreshTokenAsync(request.RequestDto, request.ApiKey, request.DeviceType, ct);
}
