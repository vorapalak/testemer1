using Mas.Common.Configuration.Impl;
using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Factory;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Repository;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Mas.Logging.Poc.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Mas.Logging.Poc
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window _window;
        public static IHost HostInstance { get; private set; }
        public static IServiceProvider Services { get; private set; }

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
            var configuration = Extensions.ConfigureExtensions.ConfigureApp().Build();
            var logConfiguration = configuration.Configure();
            var oracleEmersonDbConfig = configuration.GetSection("OracleEmersonDbConfiguration").Get<DbConfiguration>();
            var oracleLocalDbConfig = configuration.GetSection("OracleLocalDbConfiguration").Get<DbConfiguration>();
            var mariaLocalDbConfig = configuration.GetSection("MariaLocalDbConfiguration").Get<DbConfiguration>();
            var mariaEmersonDbConfig = configuration.GetSection("MariaEmersonDbConfiguration").Get<DbConfiguration>();

            var builder = Host.CreateDefaultBuilder()
                    .ConfigureLogging(logging =>
                    {
                        // Serilog takes over Microsoft ILogger
                        logging.ClearProviders();
                    })
                    .ConfigureServices((context, services) =>
                    {
                        services.AddSingleton<IDbConfiguration, DbConfiguration>();
                        services.AddSingleton(typeof(IMasLogger), typeof(MasLogger));

                        services.AddKeyedSingleton<IDbClientFactory, OracleDbClientFactory>("OracleEmersonDb", (s, p)
                            => new OracleDbClientFactory(oracleEmersonDbConfig));
                        services.AddKeyedSingleton<IOracleDbRepository, OracleDbRepository>("OracleEmersonDb", (s, p)
                            => new OracleDbRepository(s.GetRequiredKeyedService<IDbClientFactory>("OracleEmersonDb")));

                        services.AddKeyedSingleton<IDbClientFactory, OracleDbClientFactory>("OracleLocalDb", (s, p)
                            => new OracleDbClientFactory(oracleLocalDbConfig));
                        services.AddKeyedSingleton<IOracleDbRepository, OracleDbRepository>("OracleLocalDb", (s, p)
                            => new OracleDbRepository(s.GetRequiredKeyedService<IDbClientFactory>("OracleLocalDb")));

                        services.AddKeyedSingleton<IDbClientFactory, MariaDbClientFactory>("MariaLocalDb", (s, p)
                            => new MariaDbClientFactory(mariaLocalDbConfig));

                        services.AddKeyedSingleton<IMySqlDbRepository, MySqlDbRepository>("MariaLocalDb", (s, p)
                            => new MySqlDbRepository(s.GetRequiredKeyedService<IDbClientFactory>("MariaLocalDb")));

                        services.AddKeyedSingleton<IDbClientFactory, MariaDbClientFactory>("MariaEmersonDb", (s, p)
                            => new MariaDbClientFactory(mariaEmersonDbConfig));
                        services.AddKeyedSingleton<IMySqlDbRepository, MySqlDbRepository>("MariaEmersonDb", (s, p)
                            => new MySqlDbRepository(s.GetRequiredKeyedService<IDbClientFactory>("MariaEmersonDb")));

                        ConfigureAppServices(services);
                    });

            builder
                .UseMasLogger(logConfiguration)
                .ConfigureServices((ctx, sc) =>
                {
                    Services = sc.BuildServiceProvider();
                });

            HostInstance = builder.Build();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            var window = Services?.GetService<MainWindow>();
            _window = window!;
            _window.Activate();
        }

        private static void ConfigureAppServices(IServiceCollection services)
        {
            services.AddSingleton<MainWindow>();
        }
    }
}
