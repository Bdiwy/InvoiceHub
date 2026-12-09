using Domain.Entities;
using FluentValidation;

namespace PortalPanel.Application.Requests;

/// <summary>Runs for both create and update of a <see cref="Role"/> (see <see cref="EntityRequestValidator{TRequest, TEntity}"/>).</summary>
public class RoleValidator : AbstractValidator<Role>
{
    public RoleValidator()
    {
        RuleFor(r => r.Name)
            .NotEmpty()
            .MaximumLength(300);
    }
}
