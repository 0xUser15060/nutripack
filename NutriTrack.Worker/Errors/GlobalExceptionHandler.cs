using Microsoft.AspNetCore.Diagnostics;
using NutriTrack.Shared.Dtos;
using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Errors;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        (int status, AppError error) = exception switch
        {
            // if (exception is AppException app)
            AppException app => (ToStatusCode(app.Code), new AppError(app.Code, app.Message)),

            // else if (exception is BadHttpRequestException bad)
            BadHttpRequestException bad => (bad.StatusCode, new AppError(AppErrorCode.Validation, "The request is invalid.")),

            // else
            _ => (StatusCodes.Status500InternalServerError, new AppError(AppErrorCode.Unexpected, "An unexpected error occurred."))
        };

        Log(context, exception, status, error.Code);

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(error, ct);

        return true;
    }

    private void Log(HttpContext context, Exception exception, int status, AppErrorCode code)
    {
        const string Template = "{Method} {Path} failed with {StatusCode} {ErrorCode}: {ErrorMessage}";

        (LogLevel level, Exception? details) = status switch
        {
            // if (status < 500)
            < 500 => (LogLevel.Information, null),

            // else if (status == StatusCodes.Status503ServiceUnavailable)
            StatusCodes.Status503ServiceUnavailable => (LogLevel.Warning, exception),

            // else
            _ => (LogLevel.Error, exception)
        };

        _logger.Log(level, details, Template, context.Request.Method, context.Request.Path.Value, status, code, exception.Message);
    }

    private static int ToStatusCode(AppErrorCode code) 
    {
        switch (code)
        {
            case AppErrorCode.Validation:
                return StatusCodes.Status400BadRequest;

            case AppErrorCode.NotFound:
                return StatusCodes.Status404NotFound;

            case AppErrorCode.Conflict:
                return StatusCodes.Status409Conflict;

            case AppErrorCode.Unavailable:
                return StatusCodes.Status503ServiceUnavailable;

            default:
                return StatusCodes.Status500InternalServerError;
        }
    }
}
