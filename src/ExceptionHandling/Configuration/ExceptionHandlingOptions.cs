namespace ExceptionHandling.Configuration;

/// <summary>
/// Configuration options for the exception handling middleware.
/// </summary>
public class ExceptionHandlingOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether to include exception details in the response.
    /// Default is false. Should only be true in development environments.
    /// </summary>
    public bool IncludeExceptionDetails { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include stack traces in the response.
    /// Default is false. Should only be true in development environments.
    /// </summary>
    public bool IncludeStackTrace { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to log exceptions.
    /// Default is true.
    /// </summary>
    public bool LogExceptions { get; set; } = true;

    /// <summary>
    /// Gets or sets the default problem type URI for unhandled exceptions.
    /// </summary>
    public string DefaultProblemTypeUri { get; set; } = "https://tools.ietf.org/html/rfc7231#section-6.6.1";

    /// <summary>
    /// Gets or sets a value indicating whether to use Problem Details format (RFC 7807).
    /// Default is true.
    /// </summary>
    public bool UseProblemDetails { get; set; } = true;

    /// <summary>
    /// Gets or sets custom exception handlers for specific exception types.
    /// </summary>
    public Dictionary<Type, Func<Exception, ExceptionContext>> CustomHandlers { get; set; } = new();
}

/// <summary>
/// Context information about an exception for custom handlers.
/// </summary>
public class ExceptionContext
{
    /// <summary>
    /// Gets or sets the HTTP status code.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Gets or sets the error title.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the error detail message.
    /// </summary>
    public string? Detail { get; set; }

    /// <summary>
    /// Gets or sets the problem type URI.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Gets or sets additional extension data.
    /// </summary>
    public Dictionary<string, object>? Extensions { get; set; }
}
