namespace SubscriptionService.Application.DTOs
{
    public record SubscriptionDto(Guid UserId,
        Guid PlanId, 
        DateTime StartDate, 
        DateTime EndDate, 
        bool IsActive);
}
