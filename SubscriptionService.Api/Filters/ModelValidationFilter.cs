using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace SubscriptionService.Api.Filters
{
    public class ModelValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .Select(e => new
                    {
                        Field = e.Key,
                        Errors = e.Value!.Errors.Select(er => er.ErrorMessage)
                    });

                context.HttpContext.Items["ModelStateErrors"] = errors;
                context.Result = new BadRequestResult();
                return; 
            }

            await next(); 
        }
        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
