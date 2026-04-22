using FluentValidation;
using Products.Application.Constants;
using Products.Application.Products.Dtos;

namespace Products.Application.Products.Validators;

public sealed class ProductQueryValidator : AbstractValidator<ProductQuery>
{
    public ProductQueryValidator()
    {
        When(x => x.Colour is not null, () =>
        {
            RuleFor(x => x.Colour!)
                .NotEmpty()
                .MinimumLength(ValidationRules.ProductColourMinLength)
                .MaximumLength(ValidationRules.ProductColourMaxLength);
        });
    }
}
