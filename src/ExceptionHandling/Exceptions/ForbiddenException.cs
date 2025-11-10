namespace ExceptionHandling.Exceptions;

/// <summary>
/// Exception thrown when an operation is forbidden for the current user.
/// Returns HTTP 403 status code.
/// </summary>
public class ForbiddenException : ApplicationExceptionBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenException"/> class.
    /// </summary>
    public ForbiddenException() : base("Access to this resource is forbidden.")
    {
        StatusCode = 403;
        ErrorCode = "FORBIDDEN";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ForbiddenException(string message) : base(message)
    {
        StatusCode = 403;
        ErrorCode = "FORBIDDEN";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenException"/> class with a specified error message
    /// and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public ForbiddenException(string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = 403;
        ErrorCode = "FORBIDDEN";
    }
}
