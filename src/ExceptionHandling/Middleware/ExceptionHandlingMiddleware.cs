using ExceptionHandling.Configuration;
using ExceptionHandling.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;

namespace ExceptionHandling.Middleware;

/// <summary>
/// Middleware for global exception handling in ASP.NET Core applications.
/// Converts exceptions to Problem Details (RFC 7807) responses.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly ExceptionHandlingOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExceptionHandlingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="options">The exception handling options.</param>
    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IOptions<ExceptionHandlingOptions> options)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Invokes the middleware.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (_options.LogExceptions)
        {
            LogException(exception);
        }

        var problemDetails = CreateProblemDetails(context, exception);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, options));
    }

    private ProblemDetails CreateProblemDetails(HttpContext context, Exception exception)
    {
        // Check for custom handlers first
        var exceptionType = exception.GetType();
        if (_options.CustomHandlers.TryGetValue(exceptionType, out var handler))
        {
            var customContext = handler(exception);
            return MapToProblemDetails(context, customContext);
        }

        // Handle application-specific exceptions
        if (exception is ApplicationExceptionBase appException)
        {
            return CreateProblemDetailsFromApplicationException(context, appException);
        }

        // Handle standard exceptions
        return CreateProblemDetailsFromStandardException(context, exception);
    }

    private ProblemDetails CreateProblemDetailsFromApplicationException(
        HttpContext context, 
        ApplicationExceptionBase exception)
    {
        var problemDetails = new ProblemDetails
        {
            Status = exception.StatusCode,
            Title = GetTitleForStatusCode(exception.StatusCode),
            Detail = exception.Message,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{exception.StatusCode}"
        };

        // Add error code if available
        if (!string.IsNullOrEmpty(exception.ErrorCode))
        {
            problemDetails.Extensions["errorCode"] = exception.ErrorCode;
        }

        // Add custom extensions
        foreach (var ext in exception.Extensions)
        {
            problemDetails.Extensions[ext.Key] = ext.Value;
        }

        // Add validation errors for ValidationException
        if (exception is ValidationException validationException && validationException.Errors.Any())
        {
            problemDetails.Extensions["errors"] = validationException.Errors;
        }

        // Add exception details if configured
        if (_options.IncludeExceptionDetails)
        {
            problemDetails.Extensions["exceptionType"] = exception.GetType().Name;
        }

        if (_options.IncludeStackTrace && exception.StackTrace != null)
        {
            problemDetails.Extensions["stackTrace"] = exception.StackTrace;
        }

        return problemDetails;
    }

    private ProblemDetails CreateProblemDetailsFromStandardException(
        HttpContext context, 
        Exception exception)
    {
        var statusCode = (int)HttpStatusCode.InternalServerError;
        var title = "An error occurred while processing your request.";
        var detail = _options.IncludeExceptionDetails 
            ? exception.Message 
            : "An unexpected error occurred. Please try again later.";

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path,
            Type = _options.DefaultProblemTypeUri
        };

        if (_options.IncludeExceptionDetails)
        {
            problemDetails.Extensions["exceptionType"] = exception.GetType().Name;
        }

        if (_options.IncludeStackTrace && exception.StackTrace != null)
        {
            problemDetails.Extensions["stackTrace"] = exception.StackTrace;
        }

        return problemDetails;
    }

    private ProblemDetails MapToProblemDetails(HttpContext context, ExceptionContext exceptionContext)
    {
        var problemDetails = new ProblemDetails
        {
            Status = exceptionContext.StatusCode,
            Title = exceptionContext.Title ?? GetTitleForStatusCode(exceptionContext.StatusCode),
            Detail = exceptionContext.Detail,
            Instance = context.Request.Path,
            Type = exceptionContext.Type ?? $"https://httpstatuses.com/{exceptionContext.StatusCode}"
        };

        if (exceptionContext.Extensions != null)
        {
            foreach (var ext in exceptionContext.Extensions)
            {
                problemDetails.Extensions[ext.Key] = ext.Value;
            }
        }

        return problemDetails;
    }

    private static string GetTitleForStatusCode(int statusCode) => statusCode switch
    {
        400 => "Bad Request",
        401 => "Unauthorized",
        403 => "Forbidden",
        404 => "Not Found",
        409 => "Conflict",
        422 => "Unprocessable Entity",
        500 => "Internal Server Error",
        503 => "Service Unavailable",
        _ => "An error occurred"
    };

    private void LogException(Exception exception)
    {
        if (exception is ApplicationExceptionBase appException)
        {
            // Log application exceptions at warning level
            _logger.LogWarning(exception, 
                "Application exception occurred: {ExceptionType} - {Message}. ErrorCode: {ErrorCode}",
                exception.GetType().Name,
                exception.Message,
                appException.ErrorCode);
        }
        else
        {
            // Log unexpected exceptions at error level
            _logger.LogError(exception, 
                "Unhandled exception occurred: {ExceptionType} - {Message}",
                exception.GetType().Name,
                exception.Message);
        }
    }
}
