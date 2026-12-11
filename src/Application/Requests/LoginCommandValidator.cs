using Application.Handlers.AuthHandlers;
using FluentValidation;

namespace PortalPanel.Application.Requests;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.RequestDto).NotNull();

        When(x => x.RequestDto is not null, () =>
        {
            RuleFor(x => x.RequestDto.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.RequestDto.Password).NotEmpty().MinimumLength(6);
        });
    }
}
