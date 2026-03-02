using Application.Exceptions;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Presentation.Middlewares;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unhandled exception has occurred.");
            await HandleExceptionAsync(context, exception);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            message = exception.Message,
            type = exception.GetType().Name
        };

        switch (exception)
        {
            case ValidationException:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                break;
            case NotFoundException:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                break;
            case BusinessException:
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                break;
            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}
