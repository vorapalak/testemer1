using Mas.Fx.Shell.Converters;
using Microsoft.UI.Xaml;
using Xunit;

namespace Mas.Fx.Shell.Tests.Converters
{
    public class BooleanToHiddenVisibilityConverterTests
    {
        private readonly BooleanToHiddenVisibilityConverter _converter = new();

        [Theory]
        [InlineData(true, Visibility.Visible)]
        [InlineData(false, Visibility.Collapsed)]
        [InlineData(null, Visibility.Collapsed)]
        public void Convert_ReturnsExpectedVisibility(object input, Visibility expected)
        {
            var result = _converter.Convert(input, typeof(Visibility), null, null);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(Visibility.Visible, true)]
        [InlineData(Visibility.Collapsed, false)]
        [InlineData(null, false)]
        public void ConvertBack_ReturnsExpectedBool(object input, bool expected)
        {
            var result = _converter.ConvertBack(input, typeof(bool), null, null);
            Assert.Equal(expected, result);
        }
    }
}
