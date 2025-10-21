using FluentValidation;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Application.Validators.Subscription
{
    public class UpdateSubscriptionRequestValidator : AbstractValidator<UpdateSubscriptionRequest>
    {
        public UpdateSubscriptionRequestValidator()
        {
            RuleFor(x => x.PlanId)
                .NotEmpty().WithMessage("PlanId is required");

            RuleFor(x => x.StartDate)
                .LessThan(x => x.EndDate)
                .WithMessage("StartDate must be before EndDate");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("EndDate must be after StartDate");
        }
    }
}
