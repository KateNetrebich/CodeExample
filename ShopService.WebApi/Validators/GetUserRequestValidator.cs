using FluentValidation;
using ShopService.Domain.Services.Requests;

namespace ShopService.WebApi.Validators
{
    public class GetUserRequestValidator : AbstractValidator<GetUserRequest>
    {
        public GetUserRequestValidator()
        {
            RuleFor(x => x.BirthDayToday)
                .NotEmpty()
                .GreaterThan(DateOnly.FromDateTime(DateTime.Today).AddYears(-150))
                .WithMessage("Birthday must be a realistic date.");
        }
    }
}
