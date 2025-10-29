using Mas.Fx.Shell.Converters;

namespace Mas.Fx.Shell.Tests.Converters
{
    public class BooleanToInverseConverterTests
    {
        private readonly BooleanToInverseConverter _converter = new();

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public void Convert_BooleanValues_ReturnsInverse(bool input, bool expected)
        {
            var result = _converter.Convert(input, typeof(bool), null, null);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("string")]
        public void Convert_NonBooleanValues_ReturnsFalse(object input)
        {
            var result = _converter.Convert(input, typeof(bool), null, null);
            Assert.False(Convert.ToBoolean(result));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        [InlineData(null)]
        public void ConvertBack_AnyValue_ReturnsFalse(object input)
        {
            var result = _converter.ConvertBack(input, typeof(bool), null, null);
            Assert.False(Convert.ToBoolean(result));
        }
    }
}
