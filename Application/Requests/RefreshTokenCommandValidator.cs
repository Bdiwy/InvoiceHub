using Application.Handlers.AuthHandlers;
using FluentValidation;

namespace PortalPanel.Application.Requests;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RequestDto).NotNull();

        When(x => x.RequestDto is not null, () =>
        {
            RuleFor(x => x.RequestDto.RefreshToken).NotEmpty();
        });
    }
}
