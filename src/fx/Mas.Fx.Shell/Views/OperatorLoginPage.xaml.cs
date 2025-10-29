using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;
using System.Diagnostics.CodeAnalysis;
using Windows.System;

namespace Mas.Fx.Shell.Views
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class OperatorLoginPage : Page
    {
        public OperatorLoginViewModel ViewModel => (OperatorLoginViewModel)DataContext;

        public OperatorLoginPage()
        {
            this.InitializeComponent();
            this.Loaded += OperatorLoginPage_Loaded;
        }

        private async void OperatorLoginPage_Loaded(object sender, RoutedEventArgs e)
        {
            OperatorIdTextBox.Focus(FocusState.Programmatic);
        }

        private async void TextBox_KeyUp(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter && DataContext is ViewModels.OperatorLoginViewModel vm)
            {
                if (vm.ProceedCommand.CanExecute(null))
                {
                    await vm.ProceedCommand.ExecuteAsync(null);
                }
            }
        }
    }
}
