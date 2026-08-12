using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using RestaurantsAPI;
using RestaurantsAPI.MiddleWares;
using RestaurantsAPI.Security;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.

    builder.Services.AddControllers();
    
    builder.Services.AddScoped<ExceptionHandler>();
    builder.Services.AddScoped<IWeatherForecastService, WeatherForecastService>();
    builder.Services.AddAuthentication("ApiKey")
        .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>("ApiKey", null);
    builder.Services.AddSwaggerGen(cfg =>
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

    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    var app = builder.Build();
    app.UseMiddleware<ExceptionHandler>();
    app.UseSwagger();
    app.UseSwaggerUI();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }
  
    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch(Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
