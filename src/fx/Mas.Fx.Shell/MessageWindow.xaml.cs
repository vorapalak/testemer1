using Microsoft.UI.Xaml;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class MessageWindow : Window
    {
        public MessageWindow(string message)
        {
            InitializeComponent();
            MessageTextBlock.Text = message;
        }
    }
}
