using Mas.Common.Guard;
using Mas.Common.Guard.Interface;

namespace Mas.Common.Tests.Extensions
{
    public class VerifyExtensionsTests
    {
        private class DummyVerify : IVerify { }

        private readonly DummyVerify _verify = new();

        [Fact]
        public void Null_ThrowsArgumentNullException_WhenArgumentIsNull()
        {
            string? arg = null;
            Assert.Throws<ArgumentNullException>(() => _verify.Null(arg, nameof(arg), null));
        }

        [Fact]
        public void Null_ReturnsArgument_WhenArgumentIsNotNull()
        {
            var arg = "test";
            var result = _verify.Null(arg, nameof(arg), null);
            Assert.Equal(arg, result);
        }

        [Fact]
        public void NullOrEmpty_ThrowsArgumentNullException_WhenArgumentIsNull()
        {
            string? arg = null;
            Assert.Throws<ArgumentNullException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmpty_ThrowsArgumentException_WhenArgumentIsEmpty()
        {
            string arg = "";
            Assert.Throws<ArgumentException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmpty_ReturnsArgument_WhenArgumentIsNotEmpty()
        {
            string arg = "abc";
            var result = _verify.NullOrEmpty(arg, nameof(arg), null);
            Assert.Equal(arg, result);
        }

        [Fact]
        public void NullOrEmptyEnumerable_ThrowsArgumentNullException_WhenArgumentIsNull()
        {
            IEnumerable<int>? arg = null;
            Assert.Throws<ArgumentNullException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmptyEnumerable_ThrowsArgumentException_WhenArgumentIsEmpty()
        {
            IEnumerable<int> arg = Array.Empty<int>();
            Assert.Throws<ArgumentException>(() => _verify.NullOrEmpty(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrEmptyEnumerable_ReturnsArgument_WhenArgumentIsNotEmpty()
        {
            IEnumerable<int> arg = new[] { 1, 2, 3 };
            var result = _verify.NullOrEmpty(arg, nameof(arg), null);
            Assert.Equal(arg, result);
        }

        [Fact]
        public void NullOrWhitespace_ThrowsArgumentException_WhenArgumentIsWhitespace()
        {
            string arg = "   ";
            Assert.Throws<ArgumentException>(() => _verify.NullOrWhitespace(arg, nameof(arg), null));
        }

        [Fact]
        public void NullOrWhitespace_ReturnsArgument_WhenArgumentIsNotWhitespace()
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
        public void ReferenceTypeIsNull_ThrowsArgumentNullException_WhenAllPropertiesAreNullOrEmpty()
        {
            var obj = new TestClass();
            Assert.Throws<ArgumentNullException>(() => VerifyExtensions.ReferenceTypeIsNull(obj, nameof(obj), null));
        }

        [Fact]
        public void ReferenceTypeIsNull_DoesNotThrow_WhenAnyPropertyIsNotNullOrNotEmpty()
        {
            var obj = new TestClass { Name = "abc" };
            VerifyExtensions.ReferenceTypeIsNull(obj, nameof(obj), null); // Should not throw
        }
    }
}
