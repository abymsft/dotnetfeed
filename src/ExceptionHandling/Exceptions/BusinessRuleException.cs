namespace ExceptionHandling.Exceptions;

/// <summary>
/// Exception thrown when a business rule violation occurs.
/// Returns HTTP 422 status code.
/// </summary>
public class BusinessRuleException : ApplicationExceptionBase
{
    /// <summary>
    /// Gets the name of the business rule that was violated.
    /// </summary>
    public string? RuleName { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BusinessRuleException"/> class.
    /// </summary>
    public BusinessRuleException() : base("A business rule violation occurred.")
    {
        StatusCode = 422;
        ErrorCode = "BUSINESS_RULE_VIOLATION";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BusinessRuleException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public BusinessRuleException(string message) : base(message)
    {
        StatusCode = 422;
        ErrorCode = "BUSINESS_RULE_VIOLATION";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BusinessRuleException"/> class with a rule name and message.
    /// </summary>
    /// <param name="ruleName">The name of the business rule that was violated.</param>
    /// <param name="message">The message that describes the error.</param>
    public BusinessRuleException(string ruleName, string message) : base(message)
    {
        StatusCode = 422;
        ErrorCode = "BUSINESS_RULE_VIOLATION";
        RuleName = ruleName;
        this.WithExtension("RuleName", ruleName);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BusinessRuleException"/> class with a specified error message
    /// and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public BusinessRuleException(string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = 422;
        ErrorCode = "BUSINESS_RULE_VIOLATION";
    }
}
