using Microsoft.EntityFrameworkCore;
using SubscriptionService.Application.Interfaces;
using SubscriptionService.Domain.Entities;

namespace SubscriptionService.Infrastructure.Repositories
{
    public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
    {

        public SubscriptionRepository(IAppDbContext context) : base(context)
        {
        }

        public async Task<Subscription?> GetCurrentByUserIdAsync(Guid userId)
        {
            return await _context.Subscriptions
                .Where(s => s.UserId == userId && s.IsActive)
                .FirstOrDefaultAsync();
        }

        public async Task DeactivateAsync(Guid userId)
        {
            var activeSubs = _context.Subscriptions.Where(s => s.UserId == userId && s.IsActive);
            foreach (var sub in activeSubs)
            {
                sub.EndDate = DateTime.UtcNow.AddSeconds(-1); // mark as inactive
            }
            await _context.SaveChangesAsync();
        }

        public async Task<List<Subscription>> GetAllByUserIdAsync(Guid userId)
        {
            return await _context.Subscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync();
        }
    }
}
