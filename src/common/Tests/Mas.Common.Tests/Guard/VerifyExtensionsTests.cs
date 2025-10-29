using Mas.Common.Guard;
using Mas.Common.Guard.Interface;

namespace Mas.Common.Tests.Guard
{
    public class VerifyExtensionsTests
    {
        private class DummyVerify : IVerify { }
        private readonly IVerify _verify = new DummyVerify();

        [Fact]
        public void Null_WithNullArgument_ThrowsArgumentNullException()
        {
            string? arg = null;
            Assert.Throws<ArgumentNullException>(() => _verify.Null(arg, nameof(arg), null));
        }

        [Fact]
        public void Null_WithDefaultValueType_ThrowsArgumentNullException()
        {
            int arg = default;
            Assert.Throws<ArgumentNullException>(() => _verify.Null(arg, nameof(arg), null));
        }

        [Fact]
        public void Null_WithNonNullArgument_ReturnsArgument()
        {
            var arg = "test";
            var result = _verify.Null(arg, nameof(arg), null);
            Assert.Equal(arg, result);
        }

        [Fact]
        public void NullOrEmpty_WithNullString_ThrowsArgumentNullException()
        {
            string? arg = null;
            Assert.Throws<ArgumentNullException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmpty_WithEmptyString_ThrowsArgumentException()
        {
            string arg = string.Empty;
            Assert.Throws<ArgumentException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmpty_WithNonEmptyString_ReturnsArgument()
        {
            string arg = "abc";
            var result = _verify.NullOrEmpty(arg, nameof(arg), null);
            Assert.Equal(arg, result);
        }

        [Fact]
        public void NullOrEmpty_WithNullEnumerable_ThrowsArgumentNullException()
        {
            List<int>? arg = null;
            Assert.Throws<ArgumentNullException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmpty_WithEmptyEnumerable_ThrowsArgumentException()
        {
            var arg = new List<int>();
            Assert.Throws<ArgumentException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmpty_WithNonEmptyEnumerable_ReturnsArgument()
        {
            var arg = new List<int> { 1 };
            var result = _verify.NullOrEmpty(arg, nameof(arg), null);
            Assert.Equal(arg, result);
        }

        [Fact]
        public void NullOrWhitespace_WithNullString_ThrowsArgumentNullException()
        {
            string? arg = null;
            Assert.Throws<ArgumentNullException>(() => _verify.NullOrWhitespace(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrWhitespace_WithWhitespaceString_ThrowsArgumentException()
        {
            string arg = "   ";
            Assert.Throws<ArgumentException>(() => _verify.NullOrWhitespace(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrWhitespace_WithNonWhitespaceString_ReturnsArgument()
        {
            string arg = "abc";
            var result = _verify.NullOrWhitespace(arg, nameof(arg), null);
            Assert.Equal(arg, result);
        }

        private class TestClass
        {
            public string? Name { get; set; }
            public List<int>? Numbers { get; set; }
        }

        [Fact]
        public void ReferenceTypeIsNull_AllPropertiesNull_ThrowsArgumentNullException()
        {
            var obj = new TestClass();
            Assert.Throws<ArgumentNullException>(() => VerifyExtensions.ReferenceTypeIsNull(obj, nameof(obj), null));
        }

        [Fact]
        public void ReferenceTypeIsNull_OnePropertyNotNull_DoesNotThrow()
        {
            var obj = new TestClass { Name = "abc" };
            VerifyExtensions.ReferenceTypeIsNull(obj, nameof(obj), null);
        }

        [Fact]
        public void ReferenceTypeIsNull_EnumerablePropertyEmpty_ThrowsArgumentNullException()
        {
            var obj = new TestClass { Numbers = new List<int>() };
            Assert.Throws<ArgumentNullException>(() => VerifyExtensions.ReferenceTypeIsNull(obj, nameof(obj), null));
        }

        [Fact]
        public void ReferenceTypeIsNull_EnumerablePropertyNotEmpty_DoesNotThrow()
        {
            var obj = new TestClass { Numbers = new List<int> { 1 } };
            VerifyExtensions.ReferenceTypeIsNull(obj, nameof(obj), null);
        }
    }
}
