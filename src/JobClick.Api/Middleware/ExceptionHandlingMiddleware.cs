using System.Text.Json;
using JobClick.Application.Common.Exceptions;

namespace JobClick.Api.Middleware;

/// <summary>
/// Translates unhandled exceptions into the frontend's <c>ApiError</c> shape
/// (<c>{ status, code, message, errors? }</c>, API Contract §2). Known
/// <see cref="AppException"/>s map to their status; anything else is a 500.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _next = next; _logger = logger; _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await WriteErrorAsync(context, ex);
        }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        int status;
        string code;
        string message;
        IDictionary<string, string[]>? errors = null;

        switch (ex)
        {
            case ValidationException v:
                status = v.StatusCode; code = v.Code; message = v.Message; errors = v.Errors;
                break;
            case AppException app:
                status = app.StatusCode; code = app.Code; message = app.Message;
                break;
            default:
                status = StatusCodes.Status500InternalServerError;
                code = "INTERNAL_ERROR";
                message = _env.IsDevelopment() ? ex.Message : "An unexpected error occurred.";
                _logger.LogError(ex, "Unhandled exception");
                break;
        }

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";

        var payload = new
        {
            status,
            code,
            message,
            errors,
        };

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        });
        await context.Response.WriteAsync(json);
    }
}
