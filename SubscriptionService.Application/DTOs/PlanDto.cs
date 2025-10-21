namespace SubscriptionService.Application.DTOs
{
    public record PlanDto(
       Guid Id,
       string Name,
       decimal Price,
       int DurationDays
   );
}
