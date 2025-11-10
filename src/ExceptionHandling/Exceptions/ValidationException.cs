namespace ExceptionHandling.Exceptions;

/// <summary>
/// Exception thrown when validation fails.
/// Returns HTTP 400 status code.
/// </summary>
public class ValidationException : ApplicationExceptionBase
{
    /// <summary>
    /// Gets the validation errors grouped by property name.
    /// </summary>
    public IDictionary<string, string[]> Errors { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    /// </summary>
    public ValidationException() : base("One or more validation errors occurred.")
    {
        StatusCode = 400;
        ErrorCode = "VALIDATION_ERROR";
        Errors = new Dictionary<string, string[]>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ValidationException(string message) : base(message)
    {
        StatusCode = 400;
        ErrorCode = "VALIDATION_ERROR";
        Errors = new Dictionary<string, string[]>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with validation errors.
    /// </summary>
    /// <param name="errors">The validation errors grouped by property name.</param>
    public ValidationException(IDictionary<string, string[]> errors) 
        : base("One or more validation errors occurred.")
    {
        StatusCode = 400;
        ErrorCode = "VALIDATION_ERROR";
        Errors = errors;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationException"/> class with a single validation error.
    /// </summary>
    /// <param name="propertyName">The name of the property that failed validation.</param>
    /// <param name="errorMessage">The validation error message.</param>
    public ValidationException(string propertyName, string errorMessage) 
        : base($"Validation failed for '{propertyName}': {errorMessage}")
    {
        StatusCode = 400;
        ErrorCode = "VALIDATION_ERROR";
        Errors = new Dictionary<string, string[]>
        {
            { propertyName, new[] { errorMessage } }
        };
    }

    /// <summary>
    /// Adds a validation error for a specific property.
    /// </summary>
    /// <param name="propertyName">The name of the property.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <returns>The current exception instance for method chaining.</returns>
    public ValidationException AddError(string propertyName, string errorMessage)
    {
        if (Errors.ContainsKey(propertyName))
        {
            var existingErrors = Errors[propertyName].ToList();
            existingErrors.Add(errorMessage);
            Errors[propertyName] = existingErrors.ToArray();
        }
        else
        {
            Errors[propertyName] = new[] { errorMessage };
        }
        return this;
    }
}
