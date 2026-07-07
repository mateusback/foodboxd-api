using System.Text.Json;
using FluentValidation;
using Foodboxd.Application.Common.Exceptions;

namespace Foodboxd.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, title, detail, extensions) = exception switch
        {
            ValidationException validation => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                "One or more validation errors occurred.",
                new Dictionary<string, object?>
                {
                    ["errors"] = validation.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                }),
            AppException app => (
                app.StatusCode,
                app.ErrorCode,
                app.Message,
                app is ConflictException conflict ? conflict.Extensions as Dictionary<string, object?> : null),
            _ => (
                StatusCodes.Status500InternalServerError,
                "internal_error",
                "An unexpected error occurred.",
                null)
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = status;

        var problem = new Dictionary<string, object?>
        {
            ["type"] = $"https://foodboxd.local/errors/{title}",
            ["title"] = title,
            ["status"] = status,
            ["detail"] = detail
        };

        if (extensions is not null)
        {
            foreach (var (key, value) in extensions)
                problem[key] = value;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
