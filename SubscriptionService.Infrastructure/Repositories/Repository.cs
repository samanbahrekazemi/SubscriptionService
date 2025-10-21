using Microsoft.EntityFrameworkCore;
using SubscriptionService.Application.DTOs;
using SubscriptionService.Application.Interfaces;
using System.Linq.Expressions;
using System.Linq;

namespace SubscriptionService.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly IAppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(IAppDbContext context)
        {
            _context = context;
            _dbSet = (_context as DbContext)!.Set<T>();
        }

        public virtual async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await (_context as DbContext)!.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await (_context as DbContext)!.SaveChangesAsync();
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await (_context as DbContext)!.SaveChangesAsync();
        }

        public virtual async Task<PagedResultDto<T>> GetPagedAsync(
            PagedQuery query,
            Expression<Func<T, bool>>? filter = null)
        {
            IQueryable<T> q = _dbSet;

            if (filter != null)
                q = q.Where(filter);

            // Sorting
            if (!string.IsNullOrEmpty(query.SortBy))
            {
                var property = typeof(T)
                    .GetProperties()
                    .FirstOrDefault(p => string.Equals(p.Name, query.SortBy, StringComparison.OrdinalIgnoreCase));

                if (property != null)
                {
                    q = query.SortDescending
                        ? q.OrderByDescending(x => EF.Property<object>(x, property.Name))
                        : q.OrderBy(x => EF.Property<object>(x, property.Name));
                }
            }


            var totalCount = await q.CountAsync();
            var items = await q
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResultDto<T>(items, totalCount, query.PageNumber, query.PageSize);
        }


    }
}
