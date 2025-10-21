using Microsoft.AspNetCore.Mvc;
using SubscriptionService.Application.DTOs;

namespace SubscriptionService.Api.Controllers
{
    [ApiController]
    [Route("subscription")]
    public class SubscriptionController : ControllerBase
    {
        private readonly Application.Services.SubscriptionService _subscriptionService;

        public SubscriptionController(Application.Services.SubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpGet("plans")]
        public async Task<ActionResult<List<PlanDto>>> GetAllPlans()
        {
            var plans = await _subscriptionService.GetAllPlansAsync();
            return Ok(plans);
        }

        [HttpPost("activate")]
        public async Task<ActionResult<SubscriptionDto>> Activate([FromBody] ActivateSubscriptionRequest request)
        {
            var subscription = await _subscriptionService.ActivateSubscriptionAsync(request.UserId, request.PlanId);
            return Ok(subscription);
        }

        [HttpPost("deactivate")]
        public async Task<IActionResult> Deactivate([FromBody] DeactivateSubscriptionRequest request)
        {
            await _subscriptionService.DeactivateSubscriptionAsync(request.UserId);
            return NoContent();
        }

        [HttpGet("current/{userId}")]
        public async Task<ActionResult<SubscriptionDto?>> GetCurrent(Guid userId)
        {
            var subscription = await _subscriptionService.GetCurrentSubscriptionAsync(userId);
            if (subscription == null) return NotFound();
            return Ok(subscription);
        }

        [HttpPost("plan")]
        public async Task<ActionResult<PlanDto>> AddPlan([FromBody] CreatePlanRequest request)
        {
            var plan = await _subscriptionService.AddPlanAsync(request);
            return CreatedAtAction(nameof(GetAllPlans), new { id = plan.Id }, plan);
        }
        [HttpPost("plan/{planId}")]
        public async Task<ActionResult<PlanDto>> UpdatePlan(Guid planId,[FromBody] UpdatePlanRequest request)
        {
            var plan = await _subscriptionService.UpdatePlanAsync(planId, request);
            return CreatedAtAction(nameof(GetAllPlans), new { id = plan.Id }, plan);
        }

        // Edit subscription
        [HttpPut("{subscriptionId}")]
        public async Task<ActionResult<SubscriptionDto>> Update(Guid subscriptionId,[FromBody] UpdateSubscriptionRequest request)
        {
            var updated = await _subscriptionService.UpdateSubscriptionAsync(
                subscriptionId,
                request.PlanId,
                request.StartDate,
                request.EndDate
            );

            return Ok(updated);
        }

        // Delete subscription
        [HttpDelete("{subscriptionId}")]
        public async Task<IActionResult> Delete(Guid subscriptionId)
        {
            await _subscriptionService.DeleteSubscriptionAsync(subscriptionId);
            return NoContent();
        }


    }
}
