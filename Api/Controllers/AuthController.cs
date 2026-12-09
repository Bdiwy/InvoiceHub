using Api.Middlewares;
using Api.Results;
using Application.Common.Results;
using Application.Handlers.AuthHandlers;
using Application.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PortalPanel.Application.Handlers;
using PortalPanel.Application.Requests.DTOs;
using System.Security.Claims;

namespace PortalPanel.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator, ClientInfo clientInfo, IStringLocalizer localizer) : ControllerBase
{
    [HttpPost("login"), AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request, CancellationToken ct)
    {
        var result = await mediator.Send(new LoginCommand(request, clientInfo.ApiKey, clientInfo.DeviceType), ct);
        return result.ToActionResult();
    }

    [HttpPost("register"), AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto request, CancellationToken ct)
    {
        var result = await mediator.Send(new RegisterCommand(request), ct);
        return result.ToActionResult();
    }

    [HttpPost("refresh-token"), AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> RefreshToken([FromBody] RefreshTokenRequestDto request, CancellationToken ct)
    {
        var result = await mediator.Send(new RefreshTokenCommand(request, clientInfo.ApiKey, clientInfo.DeviceType), ct);
        return result.ToActionResult();
    }

    [HttpPost("logout")]
    public async Task<ActionResult<AuthResponseDto>> LogOut(CancellationToken ct)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Error.Unauthorized(localizer[MessageKeys.Auth.InvalidTokenSubject]).ToActionResult();

        var result = await mediator.Send(new LogoutCommand(userId, clientInfo.ApiKey, clientInfo.DeviceType), ct);
        return result.ToActionResult();
    }
}
