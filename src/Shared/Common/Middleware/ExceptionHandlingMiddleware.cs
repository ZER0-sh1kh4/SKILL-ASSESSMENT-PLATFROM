using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Common.Exceptions;

namespace Common.Middleware;

// Middleware sits in the middle of every HTTP request/response.
// Think of it like a security guard: every request passes through it.
// If the code inside throws an exception, this class catches it here
// instead of crashing the whole app, and sends back a proper JSON error response.
public class ExceptionHandlingMiddleware
{
    // _next is the "next step" in the request pipeline.
    // After this middleware runs, it calls _next to pass the request forward.
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    // ASP.NET Core automatically injects _next and _logger when this class is created
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // This method is called automatically by ASP.NET for every incoming HTTP request
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Try to process the request normally by passing it to the next middleware
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            // Something wasn't found (e.g. user or question not in DB) → 404
            await WriteErrorResponseAsync(context, 404, ex.Message);
        }
        catch (BadRequestException ex)
        {
            // The request data was invalid → 400
            await WriteErrorResponseAsync(context, 400, ex.Message);
        }
        catch (UnauthorizedException ex)
        {
            // User is not logged in or token is wrong → 401
            await WriteErrorResponseAsync(context, 401, ex.Message);
        }
        catch (ForbiddenException ex)
        {
            // User is logged in but doesn't have permission → 403
            await WriteErrorResponseAsync(context, 403, ex.Message);
        }
        catch (Exception ex)
        {
            // Something completely unexpected happened → 500
            // Log the full error details (for debugging), but only show a generic message to the user
            _logger.LogError(ex, "Unhandled exception while processing {RequestPath}", context.Request.Path);
            await WriteErrorResponseAsync(context, 500, "An unexpected error occurred.");
        }
    }

    // Helper method: sets the HTTP status code and writes the error as JSON
    private static async Task WriteErrorResponseAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        var response = ApiResponse.FailureResponse(message, statusCode: statusCode);
        await context.Response.WriteAsJsonAsync(response);
    }
}

// Extension method so we can call app.UseCustomExceptionHandler() in Program.cs
// instead of the longer app.UseMiddleware<ExceptionHandlingMiddleware>()
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
