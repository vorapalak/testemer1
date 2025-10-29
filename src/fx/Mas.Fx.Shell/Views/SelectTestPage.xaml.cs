using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.Views
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class SelectTestPage : Page
    {
        public SelectTestViewModel ViewModel => (SelectTestViewModel)DataContext;
        public SelectTestPage()
        {
            var azureApiService = ServiceLocator.Get<IAzureApiService>();
            var sscApiService = ServiceLocator.Get<ISscApiService>();
            var pluginManagerService = ServiceLocator.Get<IPluginManagerService>();
            var masConfig = ServiceLocator.Get<MasAzureWorkstationConfig>();

            this.DataContext = new SelectTestViewModel(azureApiService,
                sscApiService, pluginManagerService, masConfig);
            InitializeComponent();
            this.Loaded += SelectTestPage_Loaded;
            this.SizeChanged += PageRoot_SizeChanged;
        }

        private async void SelectTestPage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.LoadFunctions();
            ViewModel.IsFunctionSelected();
            WeakReferenceMessenger.Default.Send(new NextContentMessage("Next"));
        }

        private void PageRoot_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            var width = e.NewSize.Width;
            InfoTextBlock.Width = width < 1103 ? 648 : 1062;
        }

        private void ToggleFunctionSelection_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is FunctionTestModel function)
            {
                function.IsSelected = !function.IsSelected;
                function.Default = function.IsSelected;

                ViewModel.IsFunctionSelected();
            }
        }
    }
}
