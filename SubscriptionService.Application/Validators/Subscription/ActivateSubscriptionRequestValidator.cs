using FluentValidation;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Application.Validators.Subscription
{
    public class ActivateSubscriptionRequestValidator : AbstractValidator<ActivateSubscriptionRequest>
    {
        public ActivateSubscriptionRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");

            RuleFor(x => x.PlanId)
                .NotEmpty().WithMessage("PlanId is required");
        }
    }
}
