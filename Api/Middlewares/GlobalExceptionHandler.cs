using System.Globalization;
using Api.Results;
using Application.Common.Results;
using Application.Localization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;

namespace Api.Middlewares;

/// <summary>
/// Safety net for bugs and infrastructure failures only (database down, null reference, ...).
/// Expected failures (validation, not found, conflicts, auth) are returned as <c>Result</c> errors
/// and never reach here. Logs the exception and returns a translated 500 <see cref="ApiErrorResponse"/>;
/// in Development the body also carries the exception in <c>detail</c>.
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IStringLocalizer localizer,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // The client went away: nothing to answer.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            httpContext.Response.StatusCode = 499;
            return true;
        }

        logger.LogError(exception, "Unhandled exception on {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        // This handler sits outside the request-localization middleware, whose culture does
        // not flow back up the call stack, so restore the request culture for the message.
        if (httpContext.Features.Get<IRequestCultureFeature>()?.RequestCulture is { } requestCulture)
        {
            CultureInfo.CurrentCulture = requestCulture.Culture;
            CultureInfo.CurrentUICulture = requestCulture.UICulture;
        }

        var body = ApiErrorResponse.From(Error.Internal(localizer[MessageKeys.Common.ServerError])) with
        {
            Detail = environment.IsDevelopment() ? exception.ToString() : null
        };

        httpContext.Response.StatusCode = body.Status;
        await httpContext.Response.WriteAsJsonAsync(body, cancellationToken);
        return true;
    }
}
