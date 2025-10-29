using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Management;
using WinUI.Secure.App.Services.Services;

namespace WinUI.Secure.App.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class FirstRunPage : Page
    {
        private readonly IAuthService _authService;
        private readonly IApiService _apiService;

        public FirstRunPage()
        {
            this.InitializeComponent();
            _authService = App.Services.GetService<IAuthService>();
            _apiService = App.Services.GetService<IApiService>();
        }

        /// Get Machine ID / UUID / BIOS Serial (via WMI)
        ///string GetMachineUUID()
        ///{
        ///    using var searcher = new ManagementObjectSearcher("SELECT UUID FROM Win32_ComputerSystemProduct");
        ///    foreach (ManagementObject obj in searcher.Get())
        ///    {
        ///        return obj["UUID"]?.ToString();
        ///    }
        ///    return null;
        ///}

        public async void ConfigureButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // get client token to access backend api
                var authToken = await _authService.AuthenticateAsync();
                // get a secret value from key vault 
                var secret = await _apiService.GetSecretFromApiAsync(authToken);

                /// Add logic to add new entry of the current machine being configured in Cosmos DB
                ///  string machineName = Environment.MachineName;
                /// var machineDetails = GetMachineUUID();

                var secrets = new Models.AppSecrets
                {
                    ApiKey = secret
                };

                SecretStorageService.SaveSecrets(secrets); // save the secrets
                Frame.Navigate(typeof(MainPage));
            }
            catch (Exception ex)
            {
                await new ContentDialog
                {
                    Title = "Error",
                    Content = ex.Message,
                    CloseButtonText = "OK"
                }.ShowAsync();
            }
        }
    }
}
