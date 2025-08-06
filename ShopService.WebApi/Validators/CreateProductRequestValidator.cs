using FluentValidation;
using ShopService.Domain.Services.Requests;

namespace ShopService.WebApi.Validators
{
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.")
                .MaximumLength(256)
                .WithMessage("Name cannot be longer than 256 characters.");

            RuleFor(x => x.Category)
                .IsInEnum()
                .WithMessage("Category must be a valid enum value.");

            RuleFor(x => x.Article)
                .NotEmpty()
                .WithMessage("Article is required.");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Price must be greater than zero.");
        }
    }
}
