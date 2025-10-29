
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Mas.Fx.Shell
{
    [ExcludeFromCodeCoverage]
    public partial class App : Application
    {
        private Window? _window;

        public App()
        {
            InitializeComponent();
        }

        protected async override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            try
            {
                await OnLaunchedGaurded();
            }
            catch (Exception ex)
            {
                var messageWindow = new MessageWindow("Catastrophic failure during startup!\n\n" + ex.ToString());
                messageWindow.Activate();
            }
        }

        private async Task OnLaunchedGaurded()
        {
            // determine whether we have the info necessary to call the MAS Azure API. if not, we enter "short circuit mode"
            // which means we simply show the AzureApiSettingsWindow to enable the user to specify the missing info
            var winUIService = new WinUIService();
            var apiUrl = winUIService.GetLocalSetting("AzureApiUrl");
            var machinePassword = winUIService.RetrieveMachinePassword();
            var mustShortCircuit = ShouldWeShortCircuit(apiUrl, machinePassword);

            //if we are short circuiting, show the special window that enables the user to specify the missing info
            if (mustShortCircuit)
            {
                _window = new AzureApiSettingsWindow();
                _window.Activate();
                return;
            }

            // otherwise, execute full startup processing
            var serviceProvider = await ConfigureServices(apiUrl);
            ServiceLocator.SetProvider(serviceProvider);

            _window = new MainWindow();
            var windowAdapter = new WinUIWindowAdapter(_window);
            WindowHelper.TrackWindow(windowAdapter);
            _window.Activate();
        }

        private static bool ShouldWeShortCircuit(string apiUrl, string machinePassword)
        {
            // if either is blank, we must short cicuit
            if (string.IsNullOrWhiteSpace(machinePassword) || string.IsNullOrWhiteSpace(apiUrl))
                return true;

            // if the url is not validly formatted, we must short circuit
            if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out var uriResult))
                return true;

            // if the url is not validly formatted, we must short circuit
            if (uriResult.Scheme != Uri.UriSchemeHttps)
                return true;
            if (!uriResult.Host.ToLower().EndsWith("mas.msol.emrsn.org"))   // not sure is this will be true in PROD!
                return true;

            // TEMP FOR TESTING - can set machine password to "a" in full settings dialog to force a short circuit, which is useful for testing
            if (machinePassword == "a")
                return true;

            // if we are here, the params are good
            return false;
        }

        private async static Task<IServiceProvider> ConfigureServices(string apiUrl)
        {
            // start collecting our services...
            var services = new ServiceCollection();
            var localSettingsService = new LocalSettingsServiceJsonFile();

            // clear all default logging providers
            services.AddLogging(builder =>
            {
                builder.ClearProviders();
            });

            // Creating HttpClient for MAS Azure API
            services.AddHttpClient("MasAzureApiClient", client =>
            {
                client.BaseAddress = new Uri(apiUrl);
            })
            .ConfigurePrimaryHttpMessageHandler(sp =>
            {
                var allowInvalidCerts = localSettingsService.GetSettingAsBool("IgnoreMasAzureApiSslErrors", isRequired: false);
                var handler = new ApiClientSslErrorMessageHandler().SslErrorHandler(allowInvalidCerts);
                return handler;
            })
            .AddPolicyHandler(PollyRetryPolicy.GetRetryPolicy());
            services.AddSingleton<IWinUIService, WinUIService>();
            var bypassAzureApiCalls = localSettingsService.GetSettingAsBool("BypassAzureApiCalls", isRequired: false);

            if (bypassAzureApiCalls)
            {
                services.AddSingleton<IAzureApiService, AzureApiServiceLocalJsonFiles>();
            }
            else
            {
                services.AddSingleton<IAzureApiService, AzureApiService>();
            }

            var tempProvider = services.BuildServiceProvider();
            IAzureApiService azureApiService = tempProvider.GetRequiredService<IAzureApiService>();

            // get info we need from the MAS Azure API (maybe indirectly via the ISecretsService)
            var workstationConfig = await azureApiService.GetWorkstationConfigAsync();
            services.AddSingleton(workstationConfig);
            // do the easy services first (these need no info from the MAS Azure API)

            services.AddSingleton<IImageLoader, ImageLoader>();
            services.AddSingleton<ILocalSettingsService, LocalSettingsServiceJsonFile>();
            services.AddSingleton<IPluginManagerService, PluginManagerService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<ILocalizationService, LocalizationService>();
            services.AddSingleton<IStorageService, StorageServiceAzureBlobs>();
            services.AddSingleton<IUtilityService, UtilityService>();
            services.AddTransient<IOverlayService, OverlayService>();
            services.AddSingleton<ISelfUpdaterService, SelfUpdaterService>();
            services.AddSingleton<INIcWrapper, NIcWrapper>();
            services.AddSingleton<ISscServiceNIcDaq, SscServiceNIcDaq>();
            services.AddSingleton<IResourceLoader, ResourceLoaderAdapter>();
            services.AddApplicationInsightsTelemetryWorkerService();

            // the IMasLogger service needs the app insights connection string

            var configuration = localSettingsService.GetConfigurationFromJson("appsettings.json");
            configuration["ApplicationInsights:ConnectionString"] = workstationConfig.AppInsightsConnectionString;
            services.UseLogger(configuration);

            // the MariaDB service needs a connection string secret

            services.AddKeyedSingleton<IMySqlDbRepository>("XmtrTickerMariaDB", (sp, obj) =>
            {
                var azureApiService = sp.GetRequiredService<IAzureApiService>();
                var conString = azureApiService.GetSecret("akv-maria-db-connection-string");

                var mariaDbConfiguration = new DbConfiguration
                {
                    ConnectionString = conString,
                };

                var factory = new MariaDbClientFactory(mariaDbConfiguration);
                var repository = new MySqlDbRepository(factory);
                return repository;
            });

            services.AddKeyedSingleton<ISscServiceMariaDb>("XmtrTickerMariaDB", (sp, key) =>
            {
                var repo = sp.GetRequiredKeyedService<IMySqlDbRepository>(key);
                return new SscServiceMariaDb(repo);
            });

            // dev team logic to skip Oracle connectivity requirement
            var bypassSscApiCalls = localSettingsService.GetSettingAsBool("BypassSscApiCalls", isRequired: false);
            if (bypassSscApiCalls)
                services.AddSingleton<ISscApiService, SscApiServiceLocalJsonFiles>();
            else
            {
                // the Oracle SSC database service needs a connection string secret

                services.AddSingleton<IOracleDataService, OracleDataService>();
                services.AddSingleton<ISscApiService, SscApiServiceOracle>();
                services.AddKeyedSingleton<IOracleDbRepository>("Emerson_Oracle_Db", (sp, obj) =>
                {
                    var azureApiService = sp.GetRequiredService<IAzureApiService>();
                    var conString = azureApiService.GetSecret("akv-oracle-connection-string");
                    var dbConfig = new DbConfiguration
                    {
                        ConnectionString = conString,
                        RetryCount = 3,
                        HandleExceptionNumbers = [12170, 12541, 12545, 25408]
                    };

                    var factory = new OracleDbClientFactory(dbConfig);
                    var repository = new OracleDbRepository(factory);
                    return repository;
                });
            }

            // now that we have added all our services, build and return the provider that contains them
            var serviceProvider = services.BuildServiceProvider();
            return serviceProvider;
        }
    }
}
