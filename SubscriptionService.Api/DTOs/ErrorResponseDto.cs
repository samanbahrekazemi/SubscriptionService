namespace SubscriptionService.Api.DTOs
{
    public record ErrorResponseDto(
        int StatusCode,
        string Message,
        object? Errors = null,
        string TraceId = "");
}
