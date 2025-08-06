using FluentValidation;
using ShopService.Domain.Services.Requests;

namespace ShopService.WebApi.Validators
{
    public class PurchaseItemRequestValidator : AbstractValidator<PurchaseItemRequest>
    {
        public PurchaseItemRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("ProductId is required.");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Amount must be greater than zero.");
        }
    }
}
