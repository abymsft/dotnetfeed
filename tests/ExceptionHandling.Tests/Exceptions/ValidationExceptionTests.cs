using ExceptionHandling.Exceptions;
using FluentAssertions;
using Xunit;

namespace ExceptionHandling.Tests.Exceptions;

public class ValidationExceptionTests
{
    [Fact]
    public void ValidationException_DefaultConstructor_SetsCorrectProperties()
    {
        // Act
        var exception = new ValidationException();

        // Assert
        exception.StatusCode.Should().Be(400);
        exception.ErrorCode.Should().Be("VALIDATION_ERROR");
        exception.Errors.Should().NotBeNull();
        exception.Errors.Should().BeEmpty();
    }

    [Fact]
    public void ValidationException_WithMessage_SetsCorrectProperties()
    {
        // Arrange
        var message = "Validation failed";

        // Act
        var exception = new ValidationException(message);

        // Assert
        exception.StatusCode.Should().Be(400);
        exception.ErrorCode.Should().Be("VALIDATION_ERROR");
        exception.Message.Should().Be(message);
    }

    [Fact]
    public void ValidationException_WithErrors_SetsCorrectProperties()
    {
        // Arrange
        var errors = new Dictionary<string, string[]>
        {
            { "Email", new[] { "Email is required", "Email is invalid" } },
            { "Password", new[] { "Password is too short" } }
        };

        // Act
        var exception = new ValidationException(errors);

        // Assert
        exception.StatusCode.Should().Be(400);
        exception.ErrorCode.Should().Be("VALIDATION_ERROR");
        exception.Errors.Should().BeEquivalentTo(errors);
    }

    [Fact]
    public void ValidationException_WithSingleError_SetsCorrectProperties()
    {
        // Arrange
        var propertyName = "Email";
        var errorMessage = "Email is required";

        // Act
        var exception = new ValidationException(propertyName, errorMessage);

        // Assert
        exception.StatusCode.Should().Be(400);
        exception.ErrorCode.Should().Be("VALIDATION_ERROR");
        exception.Errors.Should().ContainKey(propertyName);
        exception.Errors[propertyName].Should().Contain(errorMessage);
    }

    [Fact]
    public void AddError_AddsNewError_WhenPropertyDoesNotExist()
    {
        // Arrange
        var exception = new ValidationException();

        // Act
        exception.AddError("Email", "Email is required");

        // Assert
        exception.Errors.Should().ContainKey("Email");
        exception.Errors["Email"].Should().HaveCount(1);
        exception.Errors["Email"].Should().Contain("Email is required");
    }

    [Fact]
    public void AddError_AppendsError_WhenPropertyAlreadyExists()
    {
        // Arrange
        var exception = new ValidationException("Email", "Email is required");

        // Act
        exception.AddError("Email", "Email is invalid");

        // Assert
        exception.Errors["Email"].Should().HaveCount(2);
        exception.Errors["Email"].Should().Contain("Email is required");
        exception.Errors["Email"].Should().Contain("Email is invalid");
    }

    [Fact]
    public void AddError_ReturnsExceptionInstance_ForFluentChaining()
    {
        // Arrange
        var exception = new ValidationException();

        // Act
        var result = exception
            .AddError("Email", "Email is required")
            .AddError("Password", "Password is required");

        // Assert
        result.Should().BeSameAs(exception);
        exception.Errors.Should().HaveCount(2);
    }
}
