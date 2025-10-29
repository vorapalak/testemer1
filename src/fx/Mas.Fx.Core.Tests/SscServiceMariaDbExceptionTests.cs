using Mas.Fx.Core.Exceptions;

namespace Mas.Fx.Core.Tests
{
    public class SscServiceMariaDbExceptionTests
    {
        [Fact]
        public void DefaultConstructor_SetsDefaultMessage()
        {
            var ex = new SscServiceMariaDbException();
            Assert.Equal("An error occurred in the SSC Service MariaDB.", ex.ExceptionMessage);
            Assert.Equal("An error occurred in the SSC Service MariaDB.", ex.ToString());
        }

        [Fact]
        public void Constructor_WithMessage_SetsMessage()
        {
            var message = "Custom error message";
            var ex = new SscServiceMariaDbException(message);
            Assert.Equal(message, ex.ExceptionMessage);
            Assert.Equal(message, ex.Message);
            Assert.Equal(message, ex.ToString());
        }

        [Fact]
        public void Constructor_WithMessageAndInnerException_SetsProperties()
        {
            var message = "Another error";
            var inner = new InvalidOperationException("Inner");
            var ex = new SscServiceMariaDbException(message, inner);

            Assert.Equal(message, ex.ExceptionMessage);
            Assert.Equal(message, ex.Message);
            Assert.Equal(inner, ex.InnerException);
            Assert.Equal(message, ex.ToString());
        }
    }
}
