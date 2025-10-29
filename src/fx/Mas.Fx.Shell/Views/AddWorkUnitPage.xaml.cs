using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Windows.System;

namespace Mas.Fx.Shell.Views
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class AddWorkUnitPage : Page
    {
        IMasLogger<MainViewModel> masLogger;

        public AddWorkUnitPage()
        {
            var azureApiService = ServiceLocator.Get<IAzureApiService>();
            var sscApiService = ServiceLocator.Get<ISscApiService>();
            var selfUpdaterService = ServiceLocator.Get<ISelfUpdaterService>();
            var masConfig = ServiceLocator.Get<MasAzureWorkstationConfig>();

            var pluginManagerService = ServiceLocator.Get<IPluginManagerService>();
            masLogger = ServiceLocator.Get<IMasLogger<MainViewModel>>();
            InitializeComponent();
            this.Loaded += AddWorkUnitPage_Loaded;
            this.DataContext = new AddWorkUnitViewModel(azureApiService, sscApiService, pluginManagerService, selfUpdaterService, masConfig, masLogger);
        }
        private void AddWorkUnitPage_Loaded(object sender, RoutedEventArgs e)
        {
            txtSerialNumber.Focus(FocusState.Programmatic);
            if ((this.DataContext as AddWorkUnitViewModel).Model.Units.Count == 0)
            {
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(false));
            }
            else
            {
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(true));
            }
        }

        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditingElement is TextBox textBox)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    e.Cancel = true;
                }
                else
                {
                    if (textBox.DataContext != null)
                    {
                        (textBox.DataContext as ManufacturingItem).TextBoxVisualState = "NoError";
                        (this.DataContext as AddWorkUnitViewModel).ErrorMessage = string.Empty;
                        WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(true));
                    }
                }
            }
        }

        private void TxtNumber_LosingFocus(UIElement sender, LosingFocusEventArgs args)
        {
            if (string.IsNullOrEmpty((sender as TextBox).Text))
            {
                string err = String.Format(CultureInfo.CurrentCulture, "Please enter {0}.", (sender as TextBox).Tag);
                (this.DataContext as AddWorkUnitViewModel).ErrorMessage = err;
                ((sender as TextBox).DataContext as ManufacturingItem).TextBoxVisualState = "Error";
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(false));
                args.Handled = true;
            }
        }

        private void TextBox_KeyUp(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter && DataContext is ViewModels.AddWorkUnitViewModel vm)
            {
                vm.EnterCommand.Execute(null);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            (this.DataContext as AddWorkUnitViewModel).DeleteCommand.Execute((sender as Button).DataContext);
        }
    }
}
