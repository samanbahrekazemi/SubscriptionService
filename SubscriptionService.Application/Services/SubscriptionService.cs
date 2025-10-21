using SubscriptionService.Application.DTOs;
using SubscriptionService.Application.Interfaces;
using SubscriptionService.Domain.Entities;
using SubscriptionService.Domain.Exceptions;

namespace SubscriptionService.Application.Services
{
    public class SubscriptionService
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IUserRepository _userRepository;

        public SubscriptionService(
            ISubscriptionRepository subscriptionRepository,
            IPlanRepository planRepository,
            IUserRepository userRepository)
        {
            _subscriptionRepository = subscriptionRepository;
            _planRepository = planRepository;
            _userRepository = userRepository;
        }

        public async Task<List<PlanDto>> GetAllPlansAsync()
        {
            var plans = await _planRepository.GetAllAsync();
            return plans
                .Select(p => new PlanDto(p.Id, p.Name, p.Price, p.DurationDays))
                .ToList();
        }

        public async Task<SubscriptionDto> ActivateSubscriptionAsync(Guid userId, Guid planId)
        {
            await _subscriptionRepository.DeactivateAsync(userId);

            var now = DateTime.UtcNow;
            var plan = await _planRepository.GetByIdAsync(planId)
                     ?? throw new NotFoundException("Plan", planId);

            var subscription = new Subscription(userId, planId, now, now.AddDays(plan.DurationDays));
            await _subscriptionRepository.AddAsync(subscription);

            return new SubscriptionDto(
                subscription.UserId,
                subscription.PlanId,
                subscription.StartDate,
                subscription.EndDate,
                subscription.IsActive
            );
        }


        public async Task DeactivateSubscriptionAsync(Guid userId)
        {
            await _subscriptionRepository.DeactivateAsync(userId);
        }


        public async Task<SubscriptionDto?> GetCurrentSubscriptionAsync(Guid userId)
        {
            var subscription = await _subscriptionRepository.GetCurrentByUserIdAsync(userId);
            if (subscription == null) return null;

            return new SubscriptionDto(
                subscription.UserId,
                subscription.PlanId,
                subscription.StartDate,
                subscription.EndDate,
                subscription.IsActive
            );
        }


        public async Task<PlanDto> AddPlanAsync(CreatePlanRequest request)
        {
            var plan = new Plan(request.Name, request.Price, request.DurationDays);
            await _planRepository.AddAsync(plan);

            return new PlanDto(plan.Id, plan.Name, plan.Price, plan.DurationDays);
        }

        public async Task<PlanDto> UpdatePlanAsync(Guid planId, UpdatePlanRequest request)
        {
            // Get the plan
            var plan = await _planRepository.GetByIdAsync(planId)
                   ?? throw new NotFoundException("Plan", planId);

            // Update properties
            plan.Name = request.Name;
            plan.Price = request.Price;
            plan.DurationDays = request.DurationDays;

            // Save changes
            await _planRepository.UpdateAsync(plan);

            return new PlanDto(plan.Id, plan.Name, plan.Price, plan.DurationDays);
        }




        public async Task<SubscriptionDto> UpdateSubscriptionAsync(Guid subscriptionId, Guid? planId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId)
                ?? throw new NotFoundException("Subscription", subscriptionId);

            if (planId.HasValue)
            {
                var plan = await _planRepository.GetByIdAsync(planId.Value)
                    ?? throw new NotFoundException("Plan", planId.Value);

                subscription.PlanId = plan.Id;
                subscription.EndDate = subscription.StartDate.AddDays(plan.DurationDays);
            }

            if (startDate.HasValue)
                subscription.StartDate = startDate.Value;

            if (endDate.HasValue)
                subscription.EndDate = endDate.Value;

            await _subscriptionRepository.UpdateAsync(subscription);

            return new SubscriptionDto(
                subscription.UserId,
                subscription.PlanId,
                subscription.StartDate,
                subscription.EndDate,
                subscription.IsActive
            );
        }

        // Delete subscription
        public async Task DeleteSubscriptionAsync(Guid subscriptionId)
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId)
                ?? throw new Exception("Subscription not found");

            await _subscriptionRepository.DeleteAsync(subscription);
        }


        public async Task<PagedResultDto<UserListDto>> GetUsersPagedAsync(PagedQuery query)
        {
            var paged = await _userRepository.GetPagedAsync(query);

            var items = paged.Items.Select(u => new UserListDto(u.Id, u.Name)).ToList();

            return new PagedResultDto<UserListDto>(
                items,
                paged.TotalCount,
                paged.PageNumber,
                paged.PageSize
            );
        }

        public async Task<List<UserSubscriptionDto>> GetUserSubscriptionsAsync(Guid userId)
        {
            var subscriptions = await _subscriptionRepository.GetAllByUserIdAsync(userId);
            return subscriptions.Select(s => new UserSubscriptionDto(
                s.Plan?.Name,
                s.StartDate,
                s.EndDate,
                s.IsActive
            )).ToList();
        }

    }
}
