namespace SubscriptionService.Application.DTOs
{
    public record UserDto(
        Guid Id,
        string Name,
        string? Email,
        string? Mobile,
        List<SubscriptionDto> Subscriptions
    );

    public record UserListDto(Guid Id, string Name);
    public record UserSubscriptionDto(string? PlanName, DateTime StartDate, DateTime EndDate, bool IsActive);


}
