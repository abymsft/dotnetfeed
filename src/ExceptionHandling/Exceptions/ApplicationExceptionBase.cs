namespace ExceptionHandling.Exceptions;

/// <summary>
/// Base exception class for all application exceptions.
/// Provides common properties and behavior for domain-specific exceptions.
/// </summary>
public abstract class ApplicationExceptionBase : Exception
{
    /// <summary>
    /// Gets the HTTP status code associated with this exception.
    /// </summary>
    public virtual int StatusCode { get; protected set; } = 500;

    /// <summary>
    /// Gets additional error details as key-value pairs.
    /// </summary>
    public IDictionary<string, object> Extensions { get; } = new Dictionary<string, object>();

    /// <summary>
    /// Gets the error code for categorizing the exception.
    /// </summary>
    public string? ErrorCode { get; protected set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationExceptionBase"/> class.
    /// </summary>
    protected ApplicationExceptionBase()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationExceptionBase"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    protected ApplicationExceptionBase(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationExceptionBase"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    protected ApplicationExceptionBase(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>
    /// Adds an extension property to the exception.
    /// </summary>
    /// <param name="key">The extension key.</param>
    /// <param name="value">The extension value.</param>
    /// <returns>The current exception instance for method chaining.</returns>
    public ApplicationExceptionBase WithExtension(string key, object value)
    {
        Extensions[key] = value;
        return this;
    }

    /// <summary>
    /// Sets the error code for this exception.
    /// </summary>
    /// <param name="errorCode">The error code.</param>
    /// <returns>The current exception instance for method chaining.</returns>
    public ApplicationExceptionBase WithErrorCode(string errorCode)
    {
        ErrorCode = errorCode;
        return this;
    }
}
