namespace ExceptionHandling.Exceptions;

/// <summary>
/// Exception thrown when a requested resource is not found.
/// Returns HTTP 404 status code.
/// </summary>
public class NotFoundException : ApplicationExceptionBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class.
    /// </summary>
    public NotFoundException() : base("The requested resource was not found.")
    {
        StatusCode = 404;
        ErrorCode = "NOT_FOUND";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public NotFoundException(string message) : base(message)
    {
        StatusCode = 404;
        ErrorCode = "NOT_FOUND";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class with a specified resource name and key.
    /// </summary>
    /// <param name="resourceName">The name of the resource that was not found.</param>
    /// <param name="key">The key or identifier of the resource.</param>
    public NotFoundException(string resourceName, object key) 
        : base($"{resourceName} with identifier '{key}' was not found.")
    {
        StatusCode = 404;
        ErrorCode = "NOT_FOUND";
        this.WithExtension("ResourceName", resourceName)
            .WithExtension("Key", key);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class with a specified error message
    /// and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public NotFoundException(string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = 404;
        ErrorCode = "NOT_FOUND";
    }
}
