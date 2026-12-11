using Application.Common.Results;
using Microsoft.Extensions.Localization;

namespace Application.Localization;

public static class LocalizerExtensions
{
    /// <summary>The translated text for <paramref name="key"/>, or null when no culture has it.</summary>
    public static string? Find(this IStringLocalizer localizer, string key)
    {
        var text = localizer[key];
        return text.ResourceNotFound ? null : text.Value;
    }

    /// <summary>The translated display name of an entity type, falling back to its class name.</summary>
    public static string EntityName(this IStringLocalizer localizer, Type entityType)
        => localizer.Find(MessageKeys.Entity(entityType.Name)) ?? entityType.Name;

    /// <summary>A translated "{entity} was not found" error.</summary>
    public static Error NotFound<TEntity>(this IStringLocalizer localizer)
        => Error.NotFound(localizer[MessageKeys.Common.NotFound, localizer.EntityName(typeof(TEntity))]);

    /// <summary>A translated "this {entity} is shared by every account and cannot be changed" error.</summary>
    public static Error SharedReadOnly<TEntity>(this IStringLocalizer localizer)
        => Error.Forbidden(localizer[MessageKeys.Common.SharedReadOnly, localizer.EntityName(typeof(TEntity))]);

    /// <summary>A translated "{entity} with the same values already exists" error (unique index hit).</summary>
    public static Error AlreadyExists<TEntity>(this IStringLocalizer localizer)
        => Error.Conflict(localizer[MessageKeys.Common.AlreadyExists, localizer.EntityName(typeof(TEntity))]);
}
