using SubscriptionService.Application.DTOs;
using System.Linq.Expressions;

namespace SubscriptionService.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<PagedResultDto<T>> GetPagedAsync(
           PagedQuery query,
           Expression<Func<T, bool>>? filter = null
       );
    }
}
