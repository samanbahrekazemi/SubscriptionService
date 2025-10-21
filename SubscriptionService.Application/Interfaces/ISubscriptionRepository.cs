using SubscriptionService.Domain.Entities;

namespace SubscriptionService.Application.Interfaces
{
    public interface ISubscriptionRepository : IRepository<Subscription>
    {
        Task<Subscription?> GetCurrentByUserIdAsync(Guid userId);
        Task DeactivateAsync(Guid userId);
        Task<List<Subscription>> GetAllByUserIdAsync(Guid userId);
    }
}
