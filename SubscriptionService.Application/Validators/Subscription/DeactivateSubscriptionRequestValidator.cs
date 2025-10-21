using FluentValidation;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Application.Validators.Subscription
{
    public class DeactivateSubscriptionRequestValidator : AbstractValidator<DeactivateSubscriptionRequest>
    {
        public DeactivateSubscriptionRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");
        }
    }
}
