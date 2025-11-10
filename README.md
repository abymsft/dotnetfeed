# Exception Handling Library

A comprehensive, production-ready exception handling library for .NET 10 applications. This library provides a consistent approach to exception handling across your organization with support for ASP.NET Core middleware, custom exception types, and RFC 7807 Problem Details.

## Features

- 🎯 **Custom Exception Types** - Pre-built exception classes for common scenarios
- 🔧 **Global Exception Middleware** - Automatic exception handling for ASP.NET Core applications
- 📋 **Problem Details Support** - RFC 7807 compliant error responses
- 🔍 **Structured Logging** - Integration with Microsoft.Extensions.Logging
- ⚙️ **Highly Configurable** - Flexible configuration options for different environments
- 🧪 **Unit Tested** - Comprehensive test coverage
- 📦 **NuGet Ready** - Packaged for easy distribution

## Installation

### From NuGet (once published)
```bash
dotnet add package SimCorpTraining.ExceptionHandling
```

### From Local Source
```bash
dotnet add reference path/to/ExceptionHandling.csproj
```

## Quick Start

### 1. Register Services

In your `Program.cs`:

```csharp
using ExceptionHandling.Extensions;

var builder = WebApplication.CreateBuilder(args);

// For Development - includes exception details
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddExceptionHandlingForDevelopment();
}
// For Production - hides sensitive details
else
{
    builder.Services.AddExceptionHandlingForProduction();
}

// Or use custom configuration
builder.Services.AddExceptionHandling(options =>
{
    options.IncludeExceptionDetails = false;
    options.IncludeStackTrace = false;
    options.LogExceptions = true;
    options.UseProblemDetails = true;
});

var app = builder.Build();

// Add the middleware (should be early in the pipeline)
app.UseExceptionHandling();

app.MapControllers();
app.Run();
```

### 2. Use Custom Exceptions

```csharp
using ExceptionHandling.Exceptions;

// Not Found Exception
throw new NotFoundException("User", userId);

// Validation Exception
var validationEx = new ValidationException();
validationEx.AddError("Email", "Email is required");
validationEx.AddError("Email", "Email must be valid");
throw validationEx;

// Business Rule Exception
throw new BusinessRuleException("InsufficientBalance", "Account balance is insufficient for this transaction");

// Forbidden Exception
throw new ForbiddenException("You do not have permission to access this resource");

// Conflict Exception
throw new ConflictException("User", userEmail);

// Service Unavailable Exception
throw new ServiceUnavailableException("PaymentGateway", "Payment service is temporarily unavailable");
```

### 3. Extend Base Exception

Create your own domain-specific exceptions:

```csharp
using ExceptionHandling.Exceptions;

public class PaymentFailedException : ApplicationExceptionBase
{
    public PaymentFailedException(string transactionId, string reason) 
        : base($"Payment failed for transaction {transactionId}: {reason}")
    {
        StatusCode = 402; // Payment Required
        ErrorCode = "PAYMENT_FAILED";
        this.WithExtension("TransactionId", transactionId)
            .WithExtension("Reason", reason);
    }
}
```

## Exception Types

### Built-in Exceptions

| Exception | Status Code | Use Case |
|-----------|-------------|----------|
| `NotFoundException` | 404 | Resource not found |
| `ValidationException` | 400 | Input validation failures |
| `BusinessRuleException` | 422 | Business logic violations |
| `UnauthorizedException` | 401 | Authentication required |
| `ForbiddenException` | 403 | Insufficient permissions |
| `ConflictException` | 409 | Resource conflicts (e.g., duplicates) |
| `ServiceUnavailableException` | 503 | External service failures |

### Base Exception Class

All exceptions inherit from `ApplicationExceptionBase` which provides:

- **StatusCode** - HTTP status code
- **ErrorCode** - Machine-readable error identifier
- **Extensions** - Dictionary for additional metadata
- **Fluent API** - Method chaining for setting properties

## Problem Details Response

All exceptions are automatically converted to RFC 7807 Problem Details format:

```json
{
  "type": "https://httpstatuses.com/404",
  "title": "Not Found",
  "status": 404,
  "detail": "User with identifier '12345' was not found.",
  "instance": "/api/users/12345",
  "errorCode": "NOT_FOUND",
  "resourceName": "User",
  "key": "12345"
}
```

### Validation Error Response

```json
{
  "type": "https://httpstatuses.com/400",
  "title": "Bad Request",
  "status": 400,
  "detail": "One or more validation errors occurred.",
  "instance": "/api/users",
  "errorCode": "VALIDATION_ERROR",
  "errors": {
    "Email": [
      "Email is required",
      "Email must be valid"
    ],
    "Password": [
      "Password must be at least 8 characters"
    ]
  }
}
```

## Advanced Configuration

### Custom Exception Handlers

Register custom handlers for specific exception types:

```csharp
builder.Services.AddExceptionHandling(options =>
{
    options.CustomHandlers[typeof(DbUpdateException)] = (ex) => 
    {
        var dbEx = (DbUpdateException)ex;
        return new ExceptionContext
        {
            StatusCode = 409,
            Title = "Database Conflict",
            Detail = "A database constraint was violated",
            Type = "https://yourapi.com/errors/database-conflict",
            Extensions = new Dictionary<string, object>
            {
                ["constraint"] = "unique_email"
            }
        };
    };
});
```

### Environment-Specific Configuration

```csharp
builder.Services.AddExceptionHandling(options =>
{
    var isDevelopment = builder.Environment.IsDevelopment();
    
    options.IncludeExceptionDetails = isDevelopment;
    options.IncludeStackTrace = isDevelopment;
    options.LogExceptions = true;
    options.UseProblemDetails = true;
    options.DefaultProblemTypeUri = "https://yourapi.com/errors/internal-server-error";
});
```

## Best Practices

### 1. Use Specific Exceptions

❌ **Bad:**
```csharp
throw new Exception("User not found");
```

✅ **Good:**
```csharp
throw new NotFoundException("User", userId);
```

### 2. Add Context with Extensions

```csharp
throw new NotFoundException("Order", orderId)
    .WithExtension("CustomerId", customerId)
    .WithExtension("AttemptedAction", "CancelOrder");
```

### 3. Validate Early

```csharp
public async Task<User> GetUserAsync(string userId)
{
    if (string.IsNullOrWhiteSpace(userId))
    {
        throw new ValidationException("UserId", "User ID cannot be empty");
    }
    
    var user = await _repository.GetByIdAsync(userId);
    if (user == null)
    {
        throw new NotFoundException("User", userId);
    }
    
    return user;
}
```

### 4. Don't Catch and Rethrow Without Adding Value

❌ **Bad:**
```csharp
try
{
    return await GetUserAsync(id);
}
catch (Exception ex)
{
    throw; // Pointless
}
```

✅ **Good:**
```csharp
try
{
    return await _externalService.GetUserAsync(id);
}
catch (HttpRequestException ex)
{
    throw new ServiceUnavailableException("UserService", 
        "Failed to retrieve user from external service", ex);
}
```

### 5. Use Validation Exceptions for Multiple Errors

```csharp
public void ValidateUser(UserDto dto)
{
    var validationEx = new ValidationException();
    
    if (string.IsNullOrWhiteSpace(dto.Email))
        validationEx.AddError("Email", "Email is required");
    
    if (!IsValidEmail(dto.Email))
        validationEx.AddError("Email", "Email format is invalid");
    
    if (string.IsNullOrWhiteSpace(dto.Password))
        validationEx.AddError("Password", "Password is required");
    
    if (validationEx.Errors.Any())
        throw validationEx;
}
```

## Integration with Existing Applications

### Minimal API

```csharp
var app = builder.Build();

app.UseExceptionHandling();

app.MapGet("/users/{id}", async (string id, IUserService userService) =>
{
    var user = await userService.GetUserAsync(id);
    return Results.Ok(user);
});
```

### Controller-based API

```csharp
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(string id)
    {
        // Exceptions are automatically handled by middleware
        var user = await _userService.GetUserAsync(id);
        return Ok(user);
    }
}
```

## Testing

The library includes comprehensive unit tests. Run tests using:

```bash
dotnet test
```

### Example Test

```csharp
[Fact]
public void NotFoundException_ShouldSetCorrectStatusCode()
{
    // Arrange & Act
    var exception = new NotFoundException("User", "123");

    // Assert
    exception.StatusCode.Should().Be(404);
    exception.ErrorCode.Should().Be("NOT_FOUND");
    exception.Message.Should().Contain("User");
    exception.Message.Should().Contain("123");
}
```

## Sample Application

A complete sample API is available in the `samples/ExceptionHandling.Sample` directory demonstrating:

- Service registration
- Custom exception usage
- Validation scenarios
- Error responses
- Integration with Swagger/OpenAPI

Run the sample:

```bash
cd samples/ExceptionHandling.Sample
dotnet run
```

Then navigate to `https://localhost:5001/swagger` to explore the API.

## Contributing

Contributions are welcome! Please follow these guidelines:

1. Use the existing code style and conventions
2. Add XML documentation for public APIs
3. Include unit tests for new features
4. Update this README for significant changes

## License

MIT License - see LICENSE file for details

## Publishing to Azure Artifacts

This package is published to Azure DevOps Artifacts feed. See [PUBLISHING.md](PUBLISHING.md) for detailed instructions.

**Quick publish with PAT:**
```powershell
.\setup-and-publish.ps1 -PatToken "YOUR_PAT_TOKEN"
```

**Quick publish with Service Principal:**
```powershell
.\setup-and-publish.ps1 -ServicePrincipalId "sp-id" -ServicePrincipalKey "sp-secret" -TenantId "tenant-id"
```

See [SERVICE-PRINCIPAL-SETUP.md](SERVICE-PRINCIPAL-SETUP.md) for Service Principal configuration.

**Feed Information:**
- Organization: kmanzoor
- Project: hello-world
- Feed: orgexceptionhandling (public, project-scoped)
- Feed URL: https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json

## Support

For issues, questions, or contributions, please contact your organization's development team or create an issue in the repository.

---

**Version:** 1.0.0  
**Target Framework:** .NET 9.0  
**Maintained by:** Your Organization
