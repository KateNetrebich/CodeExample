using FluentValidation;
using ShopService.Domain.Services.Requests;

namespace KaterynaNetrebychTestTaskShopService.WebApi.Validators
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator() 
        {
            RuleFor(x => x.UserName)
            .NotEmpty()
                .WithMessage("UserName must not be empty.")
            .MinimumLength(3)
                .WithMessage("UserName must be at least 3 characters long.")
            .MaximumLength(50)
                .WithMessage("UserName must not exceed 50 characters.");

            RuleFor(x => x.Birthday)
                .LessThan(DateOnly.FromDateTime(DateTime.Today))
                    .WithMessage("Birthday must be a date in the past.")
                .GreaterThan(DateOnly.FromDateTime(DateTime.Today).AddYears(-150))
                    .WithMessage("Birthday must be a realistic date.");
        }
    }
}
