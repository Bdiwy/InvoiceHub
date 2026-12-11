using Application.Handlers.AuthHandlers;
using Application.Localization;
using Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace PortalPanel.Application.Requests;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator(IStringLocalizer localizer)
    {
        RuleFor(x => x.RequestDto).NotNull();

        When(x => x.RequestDto is not null, () =>
        {
            RuleFor(x => x.RequestDto.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.RequestDto.Username)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(100);

            RuleFor(x => x.RequestDto.Password)
                .NotEmpty()
                .MinimumLength(6);

            RuleFor(x => x.RequestDto.PhoneNumber)
                .NotEmpty()
                .MaximumLength(20)
                .Matches(@"^\+?[0-9\s\-\(\)]+$")
                .WithMessage(_ => localizer[MessageKeys.Validation.PhoneNumberFormat]);

            RuleFor(x => x.RequestDto.AccountType)
                .NotEmpty()
                .IsEnumName(typeof(AccountType), caseSensitive: false);
        });
    }
}
