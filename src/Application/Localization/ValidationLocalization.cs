using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Application.Localization;

/// <summary>
/// Global FluentValidation settings. FluentValidation already ships translated default
/// messages (Arabic included) and picks them by CultureInfo.CurrentUICulture; this adds
/// translated property names so "'Email' must not be empty" becomes fully localized.
/// </summary>
public static class ValidationLocalization
{
    public static void Configure(IStringLocalizer localizer)
    {
        // Validators target MediatR requests (e.g. x => x.RequestDto.Email). Report the error
        // under the property's own name ("Email"), not the path through the request.
        ValidatorOptions.Global.PropertyNameResolver = (_, member, _) => member?.Name;

        // Resolved when a message is built, so it follows the current request's culture.
        ValidatorOptions.Global.DisplayNameResolver = (_, member, _) =>
            member is null ? null : localizer.Find(MessageKeys.Field(member.Name));
    }
}
