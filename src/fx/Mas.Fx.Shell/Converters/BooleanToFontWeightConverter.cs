using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Data;
using System;
using System.Diagnostics.CodeAnalysis;
using Windows.UI.Text;

namespace Mas.Fx.Shell.Converters
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public class BooleanToFontWeightConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is bool b && b ? FontWeights.Bold : FontWeights.Normal;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            return value is FontWeight weight && weight.Weight == FontWeights.Bold.Weight;
        }
    }
}
