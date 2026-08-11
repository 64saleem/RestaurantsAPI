using Application.Extensions;
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Diagnostics;
using Restaurants_API.Middlewares;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting up the application");
    var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers();

builder.Services.AddSwaggerGen();
builder.Services.AddSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(builder.Configuration);
});

  

builder.Services.AddScoped<ExceptionHandlingMiddleWare>();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleWare>();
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
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start");
}
finally
{
    Log.CloseAndFlush();
}

