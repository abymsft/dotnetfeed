namespace ExceptionHandling.Exceptions;

/// <summary>
/// Exception thrown when an external service or dependency fails.
/// Returns HTTP 503 status code.
/// </summary>
public class ServiceUnavailableException : ApplicationExceptionBase
{
    /// <summary>
    /// Gets the name of the unavailable service.
    /// </summary>
    public string? ServiceName { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class.
    /// </summary>
    public ServiceUnavailableException() : base("A dependent service is currently unavailable.")
    {
        StatusCode = 503;
        ErrorCode = "SERVICE_UNAVAILABLE";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ServiceUnavailableException(string message) : base(message)
    {
        StatusCode = 503;
        ErrorCode = "SERVICE_UNAVAILABLE";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class with a service name.
    /// </summary>
    /// <param name="serviceName">The name of the unavailable service.</param>
    /// <param name="message">The message that describes the error.</param>
    public ServiceUnavailableException(string serviceName, string message) : base(message)
    {
        StatusCode = 503;
        ErrorCode = "SERVICE_UNAVAILABLE";
        ServiceName = serviceName;
        this.WithExtension("ServiceName", serviceName);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class with a specified error message
    /// and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public ServiceUnavailableException(string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = 503;
        ErrorCode = "SERVICE_UNAVAILABLE";
    }
}
