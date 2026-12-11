namespace Application.Localization;

/// <summary>
/// Translation keys. Values live in Infrastructure/Resources/Localization/{culture}.json.
/// Always resolve a key through IStringLocalizer before it reaches a response: clients get text, never keys.
/// </summary>
public static class MessageKeys
{
    public static class Common
    {
        public const string ValidationFailed = "Common.ValidationFailed";
        public const string InvalidRequest = "Common.InvalidRequest";
        public const string InvalidValue = "Common.InvalidValue";
        public const string NotFound = "Common.NotFound";
        public const string AlreadyExists = "Common.AlreadyExists";
        public const string Unauthorized = "Common.Unauthorized";
        public const string Forbidden = "Common.Forbidden";
        public const string SharedReadOnly = "Common.SharedReadOnly";
        public const string ServerError = "Common.ServerError";
    }

    public static class Auth
    {
        public const string LoginSuccess = "Auth.LoginSuccess";
        public const string RegisterSuccess = "Auth.RegisterSuccess";
        public const string LogoutSuccess = "Auth.LogoutSuccess";
        public const string InvalidCredentials = "Auth.InvalidCredentials";
        public const string EmailInUse = "Auth.EmailInUse";
        public const string UsernameInUse = "Auth.UsernameInUse";
        public const string PhoneNumberInUse = "Auth.PhoneNumberInUse";
        public const string UnsupportedDeviceType = "Auth.UnsupportedDeviceType";
        public const string InvalidMobileApiKey = "Auth.InvalidMobileApiKey";
        public const string InvalidRefreshToken = "Auth.InvalidRefreshToken";
        public const string UserNotFound = "Auth.UserNotFound";
        public const string MissingBearerToken = "Auth.MissingBearerToken";
        public const string InvalidTokenSubject = "Auth.InvalidTokenSubject";
        public const string SessionExpired = "Auth.SessionExpired";
    }

    public static class Query
    {
        public const string SortNotAllowed = "Query.SortNotAllowed";
        public const string FilterEmpty = "Query.FilterEmpty";
        public const string FilterNotAllowed = "Query.FilterNotAllowed";
        public const string SearchNotAllowed = "Query.SearchNotAllowed";
    }

    public static class Validation
    {
        public const string PhoneNumberFormat = "Validation.PhoneNumberFormat";
        public const string ReservedRoleName = "Validation.ReservedRoleName";
    }

    /// <summary>Display name of a property in validation messages, e.g. Fields.Email.</summary>
    public static string Field(string propertyName) => $"Fields.{propertyName}";

    /// <summary>Display name of an entity, e.g. Entities.Role.</summary>
    public static string Entity(string entityName) => $"Entities.{entityName}";
}
