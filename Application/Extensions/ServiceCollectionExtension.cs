using Application.Services;
using Microsoft.Extensions.DependencyInjection;


namespace Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IRestaurantService, RestaurantService>();    
            services.AddScoped<IDishService,DishService>();
            services.AddAutoMapper(cfg => { }, typeof(ServiceCollectionExtensions).Assembly);
        }
    }
}
