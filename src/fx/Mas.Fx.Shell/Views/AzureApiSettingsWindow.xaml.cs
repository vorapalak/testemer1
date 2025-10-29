using Microsoft.UI.Xaml;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.Views
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class AzureApiSettingsWindow : Window
    {
        public AzureApiSettingsWindow()
        {
            this.InitializeComponent();

            if (this.Content is FrameworkElement rootElement)
            {
                var winUIService = new WinUIService();
                rootElement.DataContext = new AzureApiSettingsViewModel(winUIService);
            }

            // force window size to grid size on open
            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            appWindow.Resize(new Windows.Graphics.SizeInt32((int)MainGrid.Width + 400, (int)MainGrid.Height + 300));
        }
    }
}
