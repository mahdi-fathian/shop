using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace MyApp.Api.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");

            var statusCode = 500;
            var message = "Internal server error";

            // Customize based on exception type
            if (ex is ArgumentException)
            {
                statusCode = 400;
                message = "Bad request";
            }
            else if (ex is UnauthorizedAccessException)
            {
                statusCode = 401;
                message = "Unauthorized";
            }
            else if (ex is InvalidOperationException)
            {
                statusCode = 400;
                message = "Invalid operation";
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new
            {
                error = message,
                message = ex.Message,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}