using Mas.Fx.Shell.Converters;
using Microsoft.UI.Xaml;

namespace Mas.Fx.Shell.Tests.Converters
{
    public class BooleanToInverseVisibilityConverterTests
    {
        private readonly BooleanToInverseVisibilityConverter _converter = new();

        [Fact]
        public void Convert_ShouldReturnInverseVisibility()
        {
            // Act
            object input = Visibility.Visible;
            Visibility expected = Visibility.Collapsed;
            var result = _converter.Convert(input, typeof(Visibility), null, null);

            // Assert
            Assert.Equal(expected, result);
        }
        [Fact]
        public void Convert_ShouldReturnVisibility()
        {
            // Act
            object input = Visibility.Collapsed;
            Visibility expected = Visibility.Visible;
            var result = _converter.Convert(input, typeof(Visibility), null, null);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ConvertBack_ShouldReturnBoolean()
        {
            object input = Visibility.Visible;
            bool expected = true;
            // Act
            var result = _converter.ConvertBack(input, typeof(bool), null, null);

            // Assert
            Assert.Equal(expected, result);
        }
        [Fact]
        public void ConvertBack_ShouldReturnFalse()
        {
            object input = Visibility.Collapsed;
            bool expected = false;
            // Act
            var result = _converter.ConvertBack(input, typeof(bool), null, null);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
