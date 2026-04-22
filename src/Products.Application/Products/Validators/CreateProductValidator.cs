using FluentValidation;
using Products.Application.Constants;
using Products.Application.Products.Dtos;

namespace Products.Application.Products.Validators;

public sealed class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(ValidationRules.ProductNameMinLength)
            .MaximumLength(ValidationRules.ProductNameMaxLength);

        RuleFor(x => x.Colour)
            .NotEmpty()
            .MinimumLength(ValidationRules.ProductColourMinLength)
            .MaximumLength(ValidationRules.ProductColourMaxLength);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(ValidationRules.ProductPriceMin)
            .LessThanOrEqualTo(ValidationRules.ProductPriceMax);
    }
}
