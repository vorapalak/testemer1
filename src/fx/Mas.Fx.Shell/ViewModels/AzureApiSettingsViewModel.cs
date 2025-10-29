using System.Threading.Tasks;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class AzureApiSettingsViewModel : ObservableObject
    {
        private readonly IWinUIService _winUIService;

        [ObservableProperty]
        private string azureApiUrl = "foo";

        public AzureApiSettingsViewModel(IWinUIService winUIService)
        {
            _winUIService = winUIService;
            azureApiUrl = winUIService.GetLocalSetting("AzureApiUrl");
        }

        [RelayCommand]
        private async Task SaveAsync(string machinePassword)
        {
            _winUIService.SetLocalSetting("AzureApiUrl", AzureApiUrl);
            _winUIService.StoreMachinePassword(machinePassword);
            _winUIService.ExitApplication();
        }

        [RelayCommand]
        private async Task CancelAsync()
        {
            _winUIService.ExitApplication();
        }
    }
}
