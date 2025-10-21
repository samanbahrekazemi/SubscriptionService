using SubscriptionService.Api.DTOs;
using SubscriptionService.Api.Helpers;
using SubscriptionService.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace SubscriptionService.Api.Middlewares
{

    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var lang = context.Request.Headers["Accept-Language"].FirstOrDefault();

            context.Response.ContentType = "application/json";

            int statusCode = exception switch
            {
                NotFoundException => (int)HttpStatusCode.NotFound,
                ValidationException => (int)HttpStatusCode.BadRequest,
                _ => (int)HttpStatusCode.InternalServerError
            };

            string message = exception switch
            {
                FluentValidation.ValidationException => ErrorMessageHelper.GetValidationErrorMessage(lang),
                NotFoundException => ErrorMessageHelper.GetNotFoundMessage(lang),
                _ => ErrorMessageHelper.GetServerErrorMessage(lang)
            };

            object response = exception switch
            {
                FluentValidation.ValidationException validation => new
                {
                    StatusCode = statusCode,
                    Message = message,
                    Errors = validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }),
                    TraceId = context.TraceIdentifier
                },
                _ => new
                {
                    StatusCode = statusCode,
                    Message = message,
                    TraceId = context.TraceIdentifier
                }
            };

            context.Response.StatusCode = statusCode;
            var result = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(result);
        }
    }
}
