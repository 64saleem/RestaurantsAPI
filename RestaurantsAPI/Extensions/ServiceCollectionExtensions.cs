using Microsoft.OpenApi;
using RestaurantsAPI.Authentication;
using Serilog;

namespace RestaurantsAPI.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddPresentationServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddAuthentication("ApiKey")
             .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>("ApiKey", null);
            services.AddSwaggerGen(cfg =>
            {
                cfg.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Name = "X-API-KEY",
                    Type = SecuritySchemeType.ApiKey,
                    In = ParameterLocation.Header,
                    Description = "Enter your API Key in the header."
                });
                cfg.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("ApiKey", doc),
                        new List<string>()
                    }
                });
            });
            services.AddSwaggerGen();
            services.AddSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(Configuration);
            });
        }
    }
}
