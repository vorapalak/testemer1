using Mas.Fx.Shell.Converters;
using Microsoft.UI.Xaml;

namespace Mas.Fx.Shell.Tests.Converters
{
    public class ObjectNotNullToVisibilityConverterTests
    {
        private readonly ObjectNotNullToVisibilityConverter _converter = new();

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
        public void ConvertBack_ShouldReturnNull()
        {
            Assert.Throws<NotImplementedException>(() => _converter.ConvertBack(null, typeof(object), null, null));
        }
    }
}
