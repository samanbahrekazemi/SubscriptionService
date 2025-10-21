namespace SubscriptionService.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entity, Guid id)
            : base($"{entity} with id {id} was not found.") { }
    }

    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }
}
