using System.Text.Json;
using BamnbooAirways.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BamnbooAirways.Middlewares;

public sealed class ExceptionMiddleware(
    RequestDelegate next,
    ILogger<ExceptionMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
                throw;

            logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                context.Request.Method, context.Request.Path);

            var (statusCode, title, detail) = exception switch
            {
                BookingRuleException => (StatusCodes.Status409Conflict, "Business rule conflict", exception.Message),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.",
                    environment.IsDevelopment() ? exception.Message : "An unexpected error occurred.")
            };

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(problem, JsonSerializerOptions.Web,
                contentType: "application/problem+json", cancellationToken: context.RequestAborted);
        }
    }
}
