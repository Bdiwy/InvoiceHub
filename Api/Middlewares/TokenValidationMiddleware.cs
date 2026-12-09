using Api.Middlewares;
using Api.Results;
using Application.Common.Results;
using Application.Localization;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
namespace PortalPanel.Api.Middlewares;

public class TokenValidationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext, ClientInfo clientInfo, IStringLocalizer localizer)
    {
        if (!ShouldValidateToken(context))
        {
            await next(context);
            return;
        }

        var error = await ValidateAsync(context, dbContext, clientInfo, localizer);
        if (error is not null)
        {
            // Short-circuit: the rest of the pipeline (and the controller) does not run.
            await context.WriteErrorAsync(error);
            return;
        }

        await next(context);
    }

    /// <summary>Returns the reason the request's token is rejected, or null when it is valid and not revoked.</summary>
    private static async Task<Error?> ValidateAsync(
        HttpContext context, ApplicationDbContext dbContext, ClientInfo clientInfo, IStringLocalizer localizer)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return Error.Unauthorized(localizer[MessageKeys.Common.Unauthorized]);

        var token = ExtractBearerToken(context);
        if (string.IsNullOrWhiteSpace(token))
            return Error.Unauthorized(localizer[MessageKeys.Auth.MissingBearerToken]);

        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Error.Unauthorized(localizer[MessageKeys.Auth.InvalidTokenSubject]);

        var deviceType = ResolveDeviceType(clientInfo.DeviceType);
        if (deviceType is null)
            return Error.Unauthorized(localizer[MessageKeys.Auth.UnsupportedDeviceType]);

        var storedToken = await dbContext.Set<AccessAndRefreshToken>()
            .AsNoTracking()
            .FirstOrDefaultAsync(t =>
                t.Token == token &&
                t.UserId == userId &&
                t.DeviceType == deviceType.Value,
                context.RequestAborted);

        if (
            storedToken is null ||
            storedToken.IsRevoked ||
            storedToken.TokenExpiresAt <= DateTime.UtcNow)
            return Error.Unauthorized(localizer[MessageKeys.Auth.SessionExpired]);

        return null;
    }

    private static bool ShouldValidateToken(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var routeEndpoint = endpoint as RouteEndpoint;

        if (routeEndpoint is null || endpoint is null)
            return false;

        var route = routeEndpoint.RoutePattern.RawText;
        if (string.Equals(route, "api/auth/login", StringComparison.OrdinalIgnoreCase)||
            string.Equals(route, "api/auth/register", StringComparison.OrdinalIgnoreCase))
            return false;

        var allowsAnonymous = endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null;
        if (allowsAnonymous)
            return false;

        return true;
    }

    private static string? ExtractBearerToken(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.ToString();
        const string bearerPrefix = "Bearer ";
        if (!authHeader.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
            return null;

        return authHeader[bearerPrefix.Length..].Trim();
    }

    private static DeviceType? ResolveDeviceType(string headerValue)
    {
        var value = string.IsNullOrWhiteSpace(headerValue)
            ? nameof(DeviceType.WEB)
            : headerValue;

        return Enum.TryParse<DeviceType>(value, true, out var parsed) ? parsed : null;
    }
}

public static class TokenValidationHandlerMiddleware
{
    public static IApplicationBuilder TokenValidationMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TokenValidationMiddleware>();
    }
}
