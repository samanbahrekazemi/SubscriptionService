using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionService.Application.Interfaces;
using SubscriptionService.Application.Validators.Subscription;

namespace SubscriptionService.Application
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<ActivateSubscriptionRequestValidator>();

           services.AddScoped<SubscriptionService.Application.Services.SubscriptionService>();

            return services;
        }
    }
}
