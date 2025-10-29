using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.IO;
using Windows.Storage;
using WinUI.Secure.App.Services.Services;
using WinUI.Secure.App.Views;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI.Secure.App
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private const string ConfigFileName = "app_config.json";
        public static IntPtr WindowHandle { get; private set; }
        public static IServiceProvider Services { get; private set; }
        public static IHost HostInstance { get; private set; }
        private Window _window;


        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();

            var configuration = ConfigureApp();
            var builder = Host.CreateDefaultBuilder()
                 .ConfigureServices((context, services) =>
                 {
                     services.AddSingleton<MainPage>();
                     services.AddTransient<FirstRunPage>();
                     services.AddSingleton<IApiService, ApiService>();
                     services.AddSingleton<IAuthService, AuthService>();
                     Services = services.BuildServiceProvider();
                 });

            HostInstance = builder.Build();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            HostInstance?.Start();

            // final Path can be changed in future
            var configPath = Path.Combine(ApplicationData.Current.LocalFolder.Path, ConfigFileName);
            var rootFrame = new Frame();
            _window = new MainWindow
            {
                Content = rootFrame
            };
            WindowHandle = WinRT.Interop.WindowNative.GetWindowHandle(_window);
            _window.Activate();

            if (File.Exists(configPath))
            {
                rootFrame.Navigate(typeof(Views.MainPage));
            }
            else
            {
                rootFrame.Navigate(typeof(Views.FirstRunPage));
            }
        }

        private static IConfiguration ConfigureApp()
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            return config.Build();
        }
    }
}
