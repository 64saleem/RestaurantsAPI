using Azure;
using Domain.Exceptions;

namespace Restaurants_API.Middlewares
{
    public class ExceptionHandlingMiddleWare(ILogger<ExceptionHandlingMiddleWare> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                var stopWatch = System.Diagnostics.Stopwatch.StartNew();
                await next.Invoke(context);
                stopWatch.Stop();
                logger.LogInformation("Request {Method} {Path} executed in {ElapsedMilliseconds}ms", context.Request.Method, context.Request.Path, stopWatch.ElapsedMilliseconds);

            }
            catch (NotFoundException ex)
            {
                logger.LogWarning(ex.Message);
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsync(ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError; 
                await context.Response.WriteAsync(ex.Message);
            }
        }
    }
}
