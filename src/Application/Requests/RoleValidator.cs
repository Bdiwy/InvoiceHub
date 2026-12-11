using Application.Localization;
using Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace PortalPanel.Application.Requests;

/// <summary>Runs for both create and update of a <see cref="Role"/> (see <see cref="EntityRequestValidator{TRequest, TEntity}"/>).</summary>
public class RoleValidator : AbstractValidator<Role>
{
    public RoleValidator(IStringLocalizer localizer)
    {
        RuleFor(r => r.Name)
            .NotEmpty()
            .MaximumLength(300)
            // A tenant's own "COMPANY_OWNER" role would be confused with the shared owner role of that name.
            .Must(name => !OwnerRoles.IsOwnerRoleName(name?.Trim()))
            .WithMessage(_ => localizer[MessageKeys.Validation.ReservedRoleName]);
    }
}
