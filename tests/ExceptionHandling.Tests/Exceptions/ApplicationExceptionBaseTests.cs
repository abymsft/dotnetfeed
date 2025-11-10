using ExceptionHandling.Exceptions;
using FluentAssertions;
using Xunit;

namespace ExceptionHandling.Tests.Exceptions;

public class ApplicationExceptionBaseTests
{
    private class TestException : ApplicationExceptionBase
    {
        public TestException(string message) : base(message)
        {
            StatusCode = 418; // I'm a teapot
            ErrorCode = "TEST_ERROR";
        }
    }

    [Fact]
    public void WithExtension_AddsExtension_ReturnsExceptionForChaining()
    {
        // Arrange
        var exception = new TestException("Test message");

        // Act
        var result = exception.WithExtension("CustomKey", "CustomValue");

        // Assert
        result.Should().BeSameAs(exception);
        exception.Extensions.Should().ContainKey("CustomKey");
        exception.Extensions["CustomKey"].Should().Be("CustomValue");
    }

    [Fact]
    public void WithExtension_CanAddMultipleExtensions()
    {
        // Arrange
        var exception = new TestException("Test message");

        // Act
        exception
            .WithExtension("Key1", "Value1")
            .WithExtension("Key2", 42)
            .WithExtension("Key3", true);

        // Assert
        exception.Extensions.Should().HaveCount(3);
        exception.Extensions["Key1"].Should().Be("Value1");
        exception.Extensions["Key2"].Should().Be(42);
        exception.Extensions["Key3"].Should().Be(true);
    }

    [Fact]
    public void WithErrorCode_SetsErrorCode_ReturnsExceptionForChaining()
    {
        // Arrange
        var exception = new TestException("Test message");
        var newErrorCode = "CUSTOM_ERROR_CODE";

        // Act
        var result = exception.WithErrorCode(newErrorCode);

        // Assert
        result.Should().BeSameAs(exception);
        exception.ErrorCode.Should().Be(newErrorCode);
    }

    [Fact]
    public void ApplicationExceptionBase_PreservesStandardExceptionProperties()
    {
        // Arrange
        var message = "Test error message";
        var innerException = new InvalidOperationException("Inner error");

        // Act
        var exception = new TestException(message);

        // Assert
        exception.Message.Should().Be(message);
        exception.StatusCode.Should().Be(418);
        exception.ErrorCode.Should().Be("TEST_ERROR");
    }
}
