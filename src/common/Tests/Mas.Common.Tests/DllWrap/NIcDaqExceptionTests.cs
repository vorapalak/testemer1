using Mas.Common.DllWrap.Exceptions;
using System;
using Xunit;

namespace Mas.Common.Tests.DllWrap
{
    public class NIcDaqExceptionTests
    {
        [Fact]
        public void Constructor_WithMessage_SetsExceptionMessageAndBaseMessage()
        {
            // Arrange
            var message = "Test error message";

            // Act
            var ex = new NIcDaqException(message);

            // Assert
            Assert.Equal(message, ex.ExceptionMessage);
            Assert.Equal(message, ex.Message);
        }

        [Fact]
        public void Constructor_WithMessageAndInnerException_SetsProperties()
        {
            // Arrange
            var message = "Test error message";
            var inner = new InvalidOperationException("Inner");

            // Act
            var ex = new NIcDaqException(message, inner);

            // Assert
            Assert.Equal(message, ex.ExceptionMessage);
            Assert.Equal(message, ex.Message);
            Assert.Equal(inner, ex.InnerException);
        }

        [Fact]
        public void ExceptionMessage_CanBeSet()
        {
            // Arrange
            var ex = new NIcDaqException("Initial message");

            // Act
            ex.ExceptionMessage = "Changed message";

            // Assert
            Assert.Equal("Changed message", ex.ExceptionMessage);
        }

        [Fact]
        public void ToString_ReturnsExceptionMessage()
        {
            // Arrange
            var message = "Test error message";
            var ex = new NIcDaqException(message);

            // Act
            var result = ex.ToString();

            // Assert
            Assert.Equal(message, result);
        }
    }
}
