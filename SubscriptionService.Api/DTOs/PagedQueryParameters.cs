namespace SubscriptionService.Api.DTOs
{
    public record PagedQueryParameters
    {
        public int P { get; init; } = 1;
        public int Limit { get; init; } = 10;
        public string? SortBy { get; init; }
        public bool SortByDescending { get; init; } = true;
        public string? Filter { get; init; }
    }
}
