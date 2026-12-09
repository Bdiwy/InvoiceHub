using Domain.Entities;

namespace Api.Middlewares;

/// <summary>Per-request client headers, filled by <see cref="ClientInfoMiddleware"/>. Inject it where needed.</summary>
public class ClientInfo
{
    public string? ApiKey { get; set; }

    /// <summary>Raw X-Device-Type header value, WEB when the header is missing.</summary>
    public string DeviceType { get; set; } = nameof(Domain.Entities.DeviceType.WEB);
}

// Reads X-Api-Key and X-Device-Type once per request.
public class ClientInfoMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ClientInfo clientInfo)
    {
        var headers = context.Request.Headers;

        clientInfo.ApiKey = headers["X-Api-Key"].ToString();

        var deviceType = headers["X-Device-Type"].ToString();
        if (!string.IsNullOrEmpty(deviceType))
            clientInfo.DeviceType = deviceType;

        await next(context);
    }
}

public static class ClientInfoMiddlewareExtensions
{
    public static IApplicationBuilder UseClientInfo(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ClientInfoMiddleware>();
    }
}
