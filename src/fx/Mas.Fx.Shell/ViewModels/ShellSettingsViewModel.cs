using Microsoft.UI.Xaml;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class ShellSettingsViewModel : ObservableObject, IRecipient<NotificationMessage>
    {
        private readonly IDialogService _dialogService;
        private readonly IWinUIService _winUIService;
        private readonly IResourceLoader _resourceLoader;

        public ObservableCollection<LanguageOption> Languages { get; } = new()
        {
            new("Mandarin", "zh-CN"),
            new("Romanian", "ro-RO"),
            new("Dutch", "nl-NL"),
            new("Español (MX)", "es-MX"),
            new("English (US)", "en-US")
        };

        public ObservableCollection<String> Theme { get; } = new()
        {
            new("Light"),
            new("Dark")

        };

        [ObservableProperty]
        private LanguageOption selectedLanguage;

        [ObservableProperty]
        private string selectedTheme;

        [ObservableProperty]
        private string workStationName;

        [ObservableProperty]
        private string shellVersion;

        [ObservableProperty]
        private string loadedPlugin;

        [ObservableProperty]
        private Visibility _overlayHostVisibility = Visibility.Collapsed;

        public ShellSettingsViewModel(IDialogService dialogService,
            IWinUIService winuiService,
            ILocalizationService localizationService,
            IResourceLoader resourceLoader)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _winUIService = winuiService ?? throw new ArgumentNullException(nameof(winuiService));
            _resourceLoader = resourceLoader ?? throw new ArgumentNullException(nameof(resourceLoader));

            var currentLang = _winUIService.CurrentLanguage;
            SelectedLanguage = Languages.FirstOrDefault(l => l.Locale == currentLang)
                ?? Languages.First(l => l.Locale == "en-US");

            SelectedTheme = Theme.FirstOrDefault();

            SetAboutProperties();
            WeakReferenceMessenger.Default.Register<NotificationMessage>(this);
        }

        // Handle the NotificationMessage
        public void Receive(NotificationMessage message)
        {
            if (message?.Value.EventName == "Settings")
            {
                OverlayHostVisibility = Visibility.Visible;
            }
        }

        [RelayCommand]
        public async Task SaveAsync(object anchorElement)
        {
            var root = anchorElement as UIElement;


            if (SelectedLanguage?.Locale != _winUIService.CurrentLanguage)
            {
                string warningMessage = _resourceLoader.GetString("ChangeLanguageConfirmationMessage");
                string warningTitle = _resourceLoader.GetString("ChangeLanguageConfirmationTitle");
                var okButtonText = _resourceLoader.GetString("OkButtonText");
                var cancelButtonText = _resourceLoader.GetString("CancelButtonText");

                var confirm = await _dialogService.ShowOkCancelDialogAsync(
                    okButtonText,
                    cancelButtonText,
                    warningMessage,
                    warningTitle, root);

                if (!confirm)
                {
                    SelectedLanguage = Languages.FirstOrDefault(l => l.Locale == _winUIService.CurrentLanguage);
                    return;
                }
                _winUIService.CurrentLanguage = SelectedLanguage.Locale;
                _winUIService.ExitApplication();
            }
            OverlayHostVisibility = Visibility.Collapsed;
        }

        [RelayCommand]
        private async Task OnSettingCancelAsync()
        {
            OverlayHostVisibility = Visibility.Collapsed;
        }

        private void SetAboutProperties()
        {
            WorkStationName = Environment.MachineName;
            ShellVersion = _winUIService.PackageVersion;
            LoadedPlugin = string.IsNullOrWhiteSpace(loadedPlugin) ? "(none)" : loadedPlugin;
        }
    }

    public class LanguageOption
    {
        public string Name { get; }
        public string Locale { get; }

        public LanguageOption(string name, string locale)
        {
            Name = name;
            Locale = locale;
        }

        public override string ToString() => Name;
    }
}
