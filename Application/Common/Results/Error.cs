namespace Application.Common.Results;

/// <summary>The kind of failure. The API layer maps each one to an HTTP status code.</summary>
public enum ErrorType
{
    Validation,
    BadRequest,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
    Internal
}

/// <summary>
/// A failure returned instead of thrown. <see cref="Message"/> is already translated
/// to the request culture; <see cref="FieldErrors"/> holds per-field messages, keyed by property name.
/// </summary>
public sealed record Error(
    ErrorType Type,
    string Message,
    IReadOnlyDictionary<string, string[]>? FieldErrors = null)
{
    public static Error Validation(string message, IReadOnlyDictionary<string, string[]>? fieldErrors = null)
        => new(ErrorType.Validation, message, fieldErrors);

    public static Error BadRequest(string message) => new(ErrorType.BadRequest, message);

    public static Error Unauthorized(string message) => new(ErrorType.Unauthorized, message);

    public static Error Forbidden(string message) => new(ErrorType.Forbidden, message);

    public static Error NotFound(string message) => new(ErrorType.NotFound, message);

    /// <summary>A conflict, such as a unique value already taken. Pass <paramref name="field"/> to also report it on that field.</summary>
    public static Error Conflict(string message, string? field = null)
        => new(ErrorType.Conflict, message, field is null ? null : new Dictionary<string, string[]> { [field] = [message] });

    public static Error Internal(string message) => new(ErrorType.Internal, message);
}
