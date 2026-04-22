using FluentValidation;
using Products.Application.Auth.Dtos;
using Products.Application.Constants;

namespace Products.Application.Auth.Validators;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .MinimumLength(ValidationRules.UsernameMinLength)
            .MaximumLength(ValidationRules.UsernameMaxLength);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(ValidationRules.PasswordMinLength)
            .MaximumLength(ValidationRules.PasswordMaxLength);
    }
}
