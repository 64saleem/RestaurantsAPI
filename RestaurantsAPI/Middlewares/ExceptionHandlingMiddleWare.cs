using Azure;
using Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;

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
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await HandleExceptionAsync(context, ex);
                //await context.Response.WriteAsJsonAsync(ex.Message);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var (statusCode, title) = exception switch
            {
                BaseApplicationException customEx => ((int)customEx.StatusCode, customEx.GetType().Name),
                ValidationException valEx => (StatusCodes.Status400BadRequest, valEx.GetType().Name),
                _ => ((int)HttpStatusCode.InternalServerError, "Internal Server Error")
            };

            context.Response.StatusCode = statusCode;
            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Instance = context.Request.Path
            };
            if (exception is ValidationException validationException)
            {
                problemDetails.Extensions["errors"] = validationException.Errors.Select(error => error.ErrorMessage).ToList();
            }
            else
            {
                problemDetails.Detail = exception.Message;
            }

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
