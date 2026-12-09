using Application.Common.Results;
using Application.Interfaces;
using PortalPanel.Application.Requests.DTOs;
using MediatR;
namespace Application.Handlers.AuthHandlers;

public record RegisterCommand(RegisterRequestDto RequestDto) : IRequest<Result<AuthResponseDto>>;

public class RegisterHandler(IAuthService authService)
    : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
{
    public Task<Result<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken ct)
        => authService.RegisterAsync(request.RequestDto, ct);
}
