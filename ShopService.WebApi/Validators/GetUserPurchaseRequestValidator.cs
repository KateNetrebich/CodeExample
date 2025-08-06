using FluentValidation;
using ShopService.Domain.Services.Requests;

namespace ShopService.WebApi.Validators
{
    public class GetUserPurchaseRequestValidator : AbstractValidator<GetUserPurchaseRequest>
    {
        public GetUserPurchaseRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("UserId is required.");

            RuleFor(x => x.DaysNumber)
                .GreaterThan(0)
                .WithMessage("DaysNumber must be greater than 0.")
                .LessThanOrEqualTo(365)
                .WithMessage("DaysNumber must not exceed 365 days.");
        }
    }
}
