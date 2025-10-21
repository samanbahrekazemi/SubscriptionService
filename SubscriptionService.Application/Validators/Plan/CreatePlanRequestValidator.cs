using FluentValidation;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Application.Validators.Plan
{
    public class CreatePlanRequestValidator : AbstractValidator<CreatePlanRequest>
    {
        public CreatePlanRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Plan name is required")
                .MaximumLength(100).WithMessage("Plan name cannot exceed 100 characters");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero");

            RuleFor(x => x.DurationDays)
                .GreaterThan(0).WithMessage("Duration must be greater than zero");
        }
    }
}
