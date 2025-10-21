namespace SubscriptionService.Application.DTOs
{
    public record PagedResultDto<T>(
         List<T> Items,
         int TotalCount,
         int PageNumber,
         int PageSize
     );

    public record PagedQuery
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SortBy { get; init; }  // name of property to sort
        public bool SortDescending { get; init; } = false;
        public string? Filter { get; init; } // optional filter text
    }
}
