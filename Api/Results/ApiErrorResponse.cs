using System.Text.Json.Serialization;
using Application.Common.Results;

namespace Api.Results;

/// <summary>
/// The one error body the API returns, for every failure:
/// <code>
/// { "status": 400, "error": "ValidationError", "message": "...", "errors": { "Email": ["..."] } }
/// </code>
/// <c>message</c> and every entry in <c>errors</c> are translated to the request culture.
/// </summary>
public sealed record ApiErrorResponse(
    int Status,
    string Error,
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyDictionary<string, string[]>? Errors = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Detail = null)
{
    public static ApiErrorResponse From(Error error) => new(
        error.Type.ToStatusCode(),
        error.Type.ToErrorCode(),
        error.Message,
        error.FieldErrors);
}

public static class ErrorTypeExtensions
{
    public static int ToStatusCode(this ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.BadRequest => StatusCodes.Status400BadRequest,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status500InternalServerError
    };

    /// <summary>Stable machine-readable code. Clients branch on this, never on the translated message.</summary>
    public static string ToErrorCode(this ErrorType type) => type switch
    {
        ErrorType.Validation => "ValidationError",
        ErrorType.BadRequest => "BadRequestError",
        ErrorType.Unauthorized => "UnauthorizedError",
        ErrorType.Forbidden => "ForbiddenError",
        ErrorType.NotFound => "NotFoundError",
        ErrorType.Conflict => "ConflictError",
        _ => "InternalServerError"
    };
}
