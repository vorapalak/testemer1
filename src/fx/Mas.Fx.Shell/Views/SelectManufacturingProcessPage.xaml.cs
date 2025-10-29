using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System.Diagnostics.CodeAnalysis;
using Windows.System;

namespace Mas.Fx.Shell.Views
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class SelectManufacturingProcessPage : Page
    {
        public SelectManufacturingProcessViewModel ViewModel { get; } = new();

        public SelectManufacturingProcessPage()
        {
            this.InitializeComponent();
            this.DataContext = ViewModel;

            this.SizeChanged += PageRoot_SizeChanged;
        }

        private void UpdateLayoutBasedOnSize(double width)
        {
            var panel = CustomListView.ItemsPanelRoot as ItemsWrapGrid;
            if (panel != null)
            {
                panel.MaximumRowsOrColumns = width < 1065 ? 1 : 2;
                MainGrid.Tag = width < 1065 ? 736 : 488;
            }
        }

        private void PageRoot_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateLayoutBasedOnSize(e.NewSize.Width);
        }


        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            TxtSelectProcess.Focus(FocusState.Programmatic);
            ViewModel.PageLoadedCommand.Execute(null);
        }

        private void TextBox_KeyUp(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter && DataContext is ViewModels.SelectManufacturingProcessViewModel vm)
            {
                vm.SubmitProcessIdCommand.Execute(null);
            }
        }
    }
}
