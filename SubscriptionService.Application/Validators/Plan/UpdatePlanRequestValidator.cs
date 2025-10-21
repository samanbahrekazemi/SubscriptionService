using FluentValidation;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Application.Validators.Plan
{
    public class UpdatePlanRequestValidator : AbstractValidator<UpdatePlanRequest>
    {
        public UpdatePlanRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Plan name is required")
                .MaximumLength(100);

            RuleFor(x => x.Price)
                .GreaterThan(0);

            RuleFor(x => x.DurationDays)
                .GreaterThan(0);
        }
    }
}
