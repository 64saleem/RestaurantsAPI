using Application.ApiKeys.Services;
using Application.Behaviours;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;


namespace Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            var applicationAssembly = typeof(ServiceCollectionExtensions).Assembly;
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(applicationAssembly);
                cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            });
            services.AddValidatorsFromAssembly(applicationAssembly);
            services.AddScoped<IApiKeyService, ApiKeyService>();
        }
    }
}
