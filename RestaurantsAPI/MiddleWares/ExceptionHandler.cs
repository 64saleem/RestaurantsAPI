namespace RestaurantsAPI.MiddleWares
{
    public class ExceptionHandler(ILogger<ExceptionHandler> logger) : IMiddleware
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
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(ex.Message);
            }
        }
    }
}
