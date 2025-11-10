namespace ExceptionHandling.Exceptions;

/// <summary>
/// Exception thrown when authentication is required but not provided or invalid.
/// Returns HTTP 401 status code.
/// </summary>
public class UnauthorizedException : ApplicationExceptionBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthorizedException"/> class.
    /// </summary>
    public UnauthorizedException() : base("Authentication is required to access this resource.")
    {
        StatusCode = 401;
        ErrorCode = "UNAUTHORIZED";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthorizedException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public UnauthorizedException(string message) : base(message)
    {
        StatusCode = 401;
        ErrorCode = "UNAUTHORIZED";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthorizedException"/> class with a specified error message
    /// and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public UnauthorizedException(string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = 401;
        ErrorCode = "UNAUTHORIZED";
    }
}
