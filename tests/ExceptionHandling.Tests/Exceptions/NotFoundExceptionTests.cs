using ExceptionHandling.Exceptions;
using FluentAssertions;
using Xunit;

namespace ExceptionHandling.Tests.Exceptions;

public class NotFoundExceptionTests
{
    [Fact]
    public void NotFoundException_DefaultConstructor_SetsCorrectProperties()
    {
        // Act
        var exception = new NotFoundException();

        // Assert
        exception.StatusCode.Should().Be(404);
        exception.ErrorCode.Should().Be("NOT_FOUND");
        exception.Message.Should().Be("The requested resource was not found.");
    }

    [Fact]
    public void NotFoundException_WithMessage_SetsCorrectProperties()
    {
        // Arrange
        var message = "Custom not found message";

        // Act
        var exception = new NotFoundException(message);

        // Assert
        exception.StatusCode.Should().Be(404);
        exception.ErrorCode.Should().Be("NOT_FOUND");
        exception.Message.Should().Be(message);
    }

    [Fact]
    public void NotFoundException_WithResourceNameAndKey_SetsCorrectProperties()
    {
        // Arrange
        var resourceName = "User";
        var key = "123";

        // Act
        var exception = new NotFoundException(resourceName, key);

        // Assert
        exception.StatusCode.Should().Be(404);
        exception.ErrorCode.Should().Be("NOT_FOUND");
        exception.Message.Should().Contain(resourceName);
        exception.Message.Should().Contain(key);
        exception.Extensions.Should().ContainKey("ResourceName");
        exception.Extensions.Should().ContainKey("Key");
        exception.Extensions["ResourceName"].Should().Be(resourceName);
        exception.Extensions["Key"].Should().Be(key);
    }

    [Fact]
    public void NotFoundException_WithInnerException_PreservesInnerException()
    {
        // Arrange
        var message = "Not found";
        var innerException = new InvalidOperationException("Inner error");

        // Act
        var exception = new NotFoundException(message, innerException);

        // Assert
        exception.InnerException.Should().Be(innerException);
        exception.Message.Should().Be(message);
    }
}
