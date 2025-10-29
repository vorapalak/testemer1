using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Mas.Fx.Shell.UserControls
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class ShellSettingsUserControl : UserControl
    {
        public ShellSettingsUserControl()
        {
            this.InitializeComponent();

            var dialogService = ServiceLocator.Get<IDialogService>();
            var winuiService = ServiceLocator.Get<IWinUIService>();
            var localizationService = ServiceLocator.Get<ILocalizationService>();
            var resourceLoader = ServiceLocator.Get<Interfaces.IResourceLoader>();
            this.DataContext = new ShellSettingsViewModel(dialogService, winuiService, localizationService, resourceLoader);
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string theme = (this.DataContext as ShellSettingsViewModel).SelectedTheme;

            ApplyTheme(theme);
        }


        private void ApplyTheme(string theme)
        {
            if (WindowHelper.ActiveWindows?.FirstOrDefault()?.Content is FrameworkElement rootElement)
            {
                this.DispatcherQueue.TryEnqueue(() =>
                {
                    rootElement.RequestedTheme = theme switch
                    {
                        "Light" => ElementTheme.Light,
                        "Dark" => ElementTheme.Dark,
                        _ => ElementTheme.Default
                    };
                });
            }
        }

        private async void SettingsSaveButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = this.DataContext as ShellSettingsViewModel;
            await vm.SaveCommand.ExecuteAsync(this);

        }
    }
}
