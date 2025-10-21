using Microsoft.EntityFrameworkCore;
using SubscriptionService.Domain.Entities;

namespace SubscriptionService.Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<User> Users { get; }
        DbSet<Plan> Plans { get; }
        DbSet<Subscription> Subscriptions { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
