namespace ExceptionHandling.Exceptions;

/// <summary>
/// Exception thrown when a conflict occurs (e.g., duplicate resource).
/// Returns HTTP 409 status code.
/// </summary>
public class ConflictException : ApplicationExceptionBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class.
    /// </summary>
    public ConflictException() : base("A conflict occurred with the current state of the resource.")
    {
        StatusCode = 409;
        ErrorCode = "CONFLICT";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ConflictException(string message) : base(message)
    {
        StatusCode = 409;
        ErrorCode = "CONFLICT";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with resource details.
    /// </summary>
    /// <param name="resourceName">The name of the resource.</param>
    /// <param name="key">The key or identifier of the conflicting resource.</param>
    public ConflictException(string resourceName, object key) 
        : base($"{resourceName} with identifier '{key}' already exists.")
    {
        StatusCode = 409;
        ErrorCode = "CONFLICT";
        this.WithExtension("ResourceName", resourceName)
            .WithExtension("Key", key);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a specified error message
    /// and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public ConflictException(string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = 409;
        ErrorCode = "CONFLICT";
    }
}
