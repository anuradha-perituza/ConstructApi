using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace ConstructAPI.Middleware;

public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger, IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteErrorAsync(context, ex);
        }
    }

    private Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        var (status, message) = ex switch
        {
            SqlException sqlEx when sqlEx.Number == 2627 || sqlEx.Number == 2601
                => (HttpStatusCode.Conflict, "A record with that value already exists."),
            SqlException sqlEx when sqlEx.Number == 547
                => (HttpStatusCode.BadRequest, "Operation violates a database constraint."),
            SqlException
                => (HttpStatusCode.ServiceUnavailable, "Database error. Please try again."),
            KeyNotFoundException
                => (HttpStatusCode.NotFound, ex.Message),
            ArgumentException
                => (HttpStatusCode.BadRequest, ex.Message),
            _   => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        // In development, surface the real exception so issues are easy to diagnose
        if (env.IsDevelopment())
            message = $"{ex.GetType().Name}: {ex.Message}";

        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";

        var body = JsonSerializer.Serialize(new { error = message });
        return context.Response.WriteAsync(body);
    }
}
