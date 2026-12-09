using Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace Api.Results;

/// <summary>Turns handler results into HTTP responses. Failures become an <see cref="ApiErrorResponse"/> with the matching status.</summary>
public static class ResultHttpExtensions
{
    public static ActionResult ToActionResult(this Error error)
    {
        var body = ApiErrorResponse.From(error);
        return new ObjectResult(body) { StatusCode = body.Status };
    }

    /// <summary>200 with the value on success.</summary>
    public static ActionResult ToActionResult<T>(this Result<T> result)
        => result.ToActionResult(value => new OkObjectResult(value));

    /// <summary><paramref name="onSuccess"/> builds the success response (e.g. CreatedAtAction).</summary>
    public static ActionResult ToActionResult<T>(this Result<T> result, Func<T, ActionResult> onSuccess)
        => result.IsSuccess ? onSuccess(result.Value) : result.Error!.ToActionResult();

    public static ActionResult ToActionResult(this Result result, Func<ActionResult> onSuccess)
        => result.IsSuccess ? onSuccess() : result.Error!.ToActionResult();

    /// <summary>For middleware, which runs outside MVC.</summary>
    public static Task WriteErrorAsync(this HttpContext context, Error error)
    {
        var body = ApiErrorResponse.From(error);
        context.Response.StatusCode = body.Status;
        return context.Response.WriteAsJsonAsync(body, context.RequestAborted);
    }
}
