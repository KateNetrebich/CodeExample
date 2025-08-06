using FluentValidation;
using ShopService.Domain.Services.Requests;

namespace ShopService.WebApi.Validators
{
    public class CreatePurchaseRequestValidator : AbstractValidator<CreatePurchaseRequest>
    {
        public CreatePurchaseRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("UserId is required.");

            RuleFor(x => x.PurchaseItems)
                .NotEmpty()
                .WithMessage("At least one purchase item is required.");
        }
    }
}
