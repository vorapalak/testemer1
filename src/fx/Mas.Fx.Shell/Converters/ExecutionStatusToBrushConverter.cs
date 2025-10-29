using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.Converters
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public class ExecutionStatusToBrushConverter : IValueConverter
    {
        SolidColorBrush SucessColor = (SolidColorBrush)Application.Current.Resources["StatusSucessColor"];
        SolidColorBrush IdleColor = (SolidColorBrush)Application.Current.Resources["StatusIdleColor"];
        SolidColorBrush RunningColor = (SolidColorBrush)Application.Current.Resources["StatusRunningColor"];
        SolidColorBrush FinshedErrorColor = (SolidColorBrush)Application.Current.Resources["StatusFinishedErrorColor"];
        SolidColorBrush PromptColor = (SolidColorBrush)Application.Current.Resources["StatusPromptColor"];

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ExecutionStatus status)
            {
                switch (status)
                {
                    case ExecutionStatus.Running:
                        return RunningColor;
                    case ExecutionStatus.FinishedOK:
                        return SucessColor;
                    case ExecutionStatus.Prompt:
                        return PromptColor;
                    case ExecutionStatus.FinishedError:
                        return FinshedErrorColor;
                    default:
                        return IdleColor;
                }
            }
            return new SolidColorBrush(Colors.Transparent);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }

    }
}
