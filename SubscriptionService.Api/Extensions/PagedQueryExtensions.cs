using SubscriptionService.Api.DTOs;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Api.Extensions
{
    public static class PagedQueryExtensions
    {
        public static PagedQuery ToPagedQuery(this PagedQueryParameters parameters)
        {
            return new PagedQuery
            {
                PageNumber = parameters.P,
                PageSize = parameters.Limit,
                SortBy = parameters.SortBy,
                SortDescending = parameters.SortByDescending,
                Filter = parameters.Filter
            };
        }
    }
}
