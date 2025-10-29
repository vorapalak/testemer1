using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.Converters
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public class BooleanToDarkBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            SolidColorBrush themeBrush = Application.Current.Resources["CardBackground"] as SolidColorBrush;
            if (themeBrush != null && (value is bool isSelected && isSelected))
            {
                themeBrush = Application.Current.Resources["ButtonPrimarybg"] as SolidColorBrush;
            }
            return themeBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => (value is SolidColorBrush);
    }
}
