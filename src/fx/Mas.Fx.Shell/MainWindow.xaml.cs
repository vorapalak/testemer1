using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Mas.Fx.Shell
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class MainWindow : Window, IRecipient<NotificationMessage>
    {
        private const int MultiItemWidthAdjustment = 262;
        private const int SingleItemWidthAdjustment = 2;
        private const int ExpandedAdjustedWidth = -40;
        private const int CollapsedAdjustedWidth = 38;

        private const string OperatorLoginEvent = "Operator Login";
        private const string ResourceLoadedEvent = "Resource Loaded";

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        public MainWindow()
        {
            this.InitializeComponent();
            SetWindowMaximized();

            WeakReferenceMessenger.Default.Register<NotificationMessage>(this);

            var imageloader = ServiceLocator.Get<IImageLoader>();
            var dialogService = ServiceLocator.Get<IDialogService>();
            var winUIService = ServiceLocator.Get<IWinUIService>();
            winUIService.DispatcherQueue = DispatcherQueue;
            var azureApiService = ServiceLocator.Get<IAzureApiService>();
            var sscApiService = ServiceLocator.Get<ISscApiService>();
            var pluginManagerService = ServiceLocator.Get<IPluginManagerService>();
            var selfUpdaterService = ServiceLocator.Get<ISelfUpdaterService>();
            var masLogger = ServiceLocator.Get<IMasLogger<MainViewModel>>();
            var masConfig = ServiceLocator.Get<MasAzureWorkstationConfig>();
            var resourceLoader = ServiceLocator.Get<IResourceLoader>();

            // set up the MainViewModel
            RootGrid.DataContext = new MainViewModel(dialogService, winUIService, sscApiService, pluginManagerService,
                                selfUpdaterService, masConfig, masLogger, resourceLoader, imageloader);
        }

        private void SetWindowMaximized()
        {
            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
            var appWindow = AppWindow.GetFromWindowId(windowId);

            // Remove all window chrome
            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.Maximize();
            }
        }

        public void Receive(NotificationMessage message)
        {
            if (message == null || IsInvalidMessage(message))
            {
                return;
            }

            var eventData = message.Value!;
            var eventName = eventData.EventName;
            var isPrevClick = eventData.IsPrevClick ?? false;

            if (eventName == OperatorLoginEvent)
            {
                SetBackgroundHeightWidth(
                    isPrevClick ? CollapsedAdjustedWidth : ExpandedAdjustedWidth,
                    isFromNotification: true
                );
            }
            else if (eventName == ResourceLoadedEvent && !isPrevClick)
            {
                SetBackgroundHeightWidth(CollapsedAdjustedWidth);
            }
            else
            {
                //set no background
            }

        }

        private static bool IsInvalidMessage(NotificationMessage message)
        {
            return message?.Value == null || message.Value.IsPrevClick == null;
        }

        private void SetBackgroundHeightWidth(double height, bool isFromNotification = false)
        {
            if (!isFromNotification)
            {
                var adjustment = ResourceExpandedListBox.Items.Count > 1
                    ? MultiItemWidthAdjustment
                    : SingleItemWidthAdjustment;
            }
            BgImage.Stretch = Stretch.UniformToFill;
        }

        private async void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = RootGrid.DataContext as MainViewModel;
            await vm.ExitCommand.ExecuteAsync(RootGrid);
        }

        private async void MainGrid_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var vm = RootGrid.DataContext as MainViewModel;
                await vm.MainGrid_Loaded(RootGrid);
            }
            catch (Exception ex)
            {
                var messageWindow = new MessageWindow("Catastrophic failure during main window load!\n\n" + ex.ToString());
                messageWindow.Activate();
            }
        }
    }
}
