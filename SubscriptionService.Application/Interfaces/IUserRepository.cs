using SubscriptionService.Domain.Entities;

namespace SubscriptionService.Application.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByNameAsync(string name);
        Task<User?> GetWithSubscriptionsAsync(Guid userId);
    }
}
