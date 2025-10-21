namespace SubscriptionService.Application.DTOs
{
    public record DeactivateSubscriptionRequest(Guid UserId);

    public record CreatePlanRequest(string Name, decimal Price, int DurationDays);

    public record UpdatePlanRequest(string Name,decimal Price,int DurationDays);

    public record UpdateSubscriptionRequest(Guid? PlanId, DateTime? StartDate, DateTime? EndDate);

}
