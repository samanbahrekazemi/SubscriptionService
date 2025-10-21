using Microsoft.AspNetCore.Mvc;
using SubscriptionService.Api.DTOs;
using SubscriptionService.Api.Extensions;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Api.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly Application.Services.SubscriptionService _subscriptionService;

        public UsersController(Application.Services.SubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers([FromQuery] PagedQueryParameters query)
        {
            var users = await _subscriptionService.GetUsersPagedAsync(query.ToPagedQuery());
            return Ok(users);
        }

        [HttpGet("{userId}/subscriptions")]
        public async Task<ActionResult<List<UserSubscriptionDto>>> GetUserSubscriptions(Guid userId)
        {
            var subscriptions = await _subscriptionService.GetUserSubscriptionsAsync(userId);
            if (subscriptions == null || !subscriptions.Any())
                return NotFound();

            return Ok(subscriptions);
        }
    }
}
