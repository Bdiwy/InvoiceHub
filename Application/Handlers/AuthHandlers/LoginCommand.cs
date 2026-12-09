using Application.Common.Results;
using Application.Interfaces;
using PortalPanel.Application.Requests.DTOs;
using MediatR;
namespace Application.Handlers.AuthHandlers;

public record LoginCommand(LoginRequestDto RequestDto, string? ApiKey, string DeviceType) : IRequest<Result<AuthResponseDto>>;

public class LoginRequestHandler(IAuthService authService)
    : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    public Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken ct)
        => authService.LoginAsync(request.RequestDto, request.ApiKey, request.DeviceType, ct);
}
