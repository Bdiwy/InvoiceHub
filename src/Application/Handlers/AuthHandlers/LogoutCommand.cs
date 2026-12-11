using Application.Common.Results;
using Application.Interfaces;
using PortalPanel.Application.Requests.DTOs;
using MediatR;

namespace PortalPanel.Application.Handlers;

public record LogoutCommand(Guid UserId, string? ApiKey, string DeviceType) : IRequest<Result<AuthResponseDto>>;

public class LogoutHandler(IAuthService authService)
    : IRequestHandler<LogoutCommand, Result<AuthResponseDto>>
{
    public Task<Result<AuthResponseDto>> Handle(LogoutCommand request, CancellationToken ct)
        => authService.LogoutAsync(request.UserId, request.ApiKey, request.DeviceType, ct);
}
