using Mas.Common.Guard.Extensions;

namespace Mas.Common.Tests.Guard
{
    public class ThrowHelperTests
    {
        [Fact]
        public void ThrowArgumentNullException_WithParamName_ThrowsArgumentNullException()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => ThrowHelper.ThrowArgumentNullException("param"));
            Assert.Equal("param", ex.ParamName);
        }

        [Fact]
        public void ThrowArgumentNullException_WithParamNameAndMessage_ThrowsArgumentNullException()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => ThrowHelper.ThrowArgumentNullException("param", "message"));
            Assert.Equal("param", ex.ParamName);
            Assert.Contains("message", ex.Message);
        }

        [Fact]
        public void ThrowArgumentNullException_WithParamNameAndException_ThrowsArgumentNullException()
        {
            var inner = new Exception("inner");
            var ex = Assert.Throws<ArgumentNullException>(() => ThrowHelper.ThrowArgumentNullException("param", inner));
            Assert.Equal("param", ex.Message);
            Assert.Equal(inner, ex.InnerException);
        }

        [Fact]
        public void ThrowArgumentException_WithMessage_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => ThrowHelper.ThrowArgumentException("message"));
            Assert.Contains("message", ex.Message);
        }

        [Fact]
        public void ThrowArgumentException_WithMessageAndParamName_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => ThrowHelper.ThrowArgumentException("message", "param"));
            Assert.Equal("param", ex.ParamName);
            Assert.Contains("message", ex.Message);
        }

        [Fact]
        public void ThrowArgumentException_WithMessageAndException_ThrowsArgumentException()
        {
            var inner = new Exception("inner");
            var ex = Assert.Throws<ArgumentException>(() => ThrowHelper.ThrowArgumentException("message", inner));
            Assert.Equal(inner, ex.InnerException);
            Assert.Contains("message", ex.Message);
        }
    }
}
