using Mas.Common.Guard;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Mas.Common.Logging.Extensions
{
    /// <summary>
    /// Provides extension methods for configuring Serilog logging sinks (File, Application Insights, or both)
    /// on an <see cref="IServiceCollection"/> using an <see cref="IConfiguration"/>.
    /// This class offers APIs for integrating logging into .NET applications, as well as
    /// private helpers for internal configuration and enrichment logic.
    /// </summary>
    public static class MasLoggerExtensions
    {
        /// <summary>
        /// Configures the <see cref="IServiceCollection"/> to use Serilog logging with Application Insights telemetry integration.
        /// Initializes a <see cref="TelemetryConfiguration"/> using the provided <see cref="IConfiguration"/>,
        /// sets up a <see cref="TelemetryClient"/>, and registers both as singletons in the service collection.
        /// Also configures Serilog sinks based on the specified configuration.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to configure.</param>
        /// <param name="configuration">The logging configuration settings. If null, defaults are used.</param>
        /// <returns>The configured <see cref="IServiceCollection"/> instance for chaining.</returns>
        public static IServiceCollection UseLogger(this IServiceCollection services, IConfiguration? configuration)
        {
            Verify.If.Null(configuration);

            TelemetryConfiguration? telemetryConfiguration = null;
            TelemetryClient? telemetryClient = null;

            if (configuration.GetSection("ApplicationInsights").GetChildren().Any())
            {
                // check if the ApplicationInsights settings is available otherwise skip

                bool alreadyRegistered = services.Any(sd => sd.ServiceType == typeof(TelemetryConfiguration));
                if (!alreadyRegistered)
                {
                    telemetryConfiguration = TelemetryConfiguration.CreateDefault();
                    telemetryConfiguration.ConnectionString = configuration["ApplicationInsights:ConnectionString"];

                    telemetryClient = new TelemetryClient(telemetryConfiguration);
                    services.AddSingleton<TelemetryConfiguration>(telemetryConfiguration);
                    services.AddSingleton<TelemetryClient>(telemetryClient);
                }
                else
                {
                    services.PostConfigure<IServiceProvider>((options) =>
                    {
                        telemetryConfiguration = options.GetService<TelemetryConfiguration>();
                        telemetryClient = options.GetService<TelemetryClient>();
                    });
                }
                // set the adaptive sampling
                if (telemetryConfiguration != null)
                {
                    bool.TryParse(configuration["ApplicationInsights:EnableAdaptiveSampling"], out var isSampling);
                    if (isSampling)
                    {
                        telemetryConfiguration.ConfigureAdaptiveSampling(configuration);
                    }
                }
            }

            services.UseLogger(configuration, telemetryClient);

            // register logger service 
            RegisterFrameworkLogger(services);

            return services;
        }

        /// <summary>
        /// Configures Serilog sinks based on the logging configuration.
        /// Determines whether to use Application Insights, file sink, or both, and sets up the appropriate logging.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to configure.</param>
        /// <param name="configuration">The logging configuration settings. If null, defaults are used.</param>
        /// <param name="telemetryClient">The <see cref="TelemetryClient"/> instance for Application Insights integration. Optional.</param>
        /// <returns>The configured <see cref="IServiceCollection"/> instance for chaining.</returns>
        private static IServiceCollection UseLogger(this IServiceCollection services, IConfiguration? configuration = null, TelemetryClient? telemetryClient = null)
        {
            Verify.If.Null(configuration);

            // check if the Serilog settings is available otherwise skip
            if (!configuration.GetSection("Serilog").GetChildren().Any())
            {
                return services;
            }

            var writeToConfig = Verify.If.NullOrEmpty(configuration.GetSection("Serilog:WriteTo").GetChildren(),
                                           nameof(configuration), "Log source configuration cannot be empty");

            // we are going to use either application insights or file sink for Mas framework
            var hasAppInsights = writeToConfig.Any(x => x["Name"] == LogSource.ApplicationInsights.ToString());
            var hasFile = writeToConfig.Any(x => x["Name"] == LogSource.File.ToString());

            var logSource = (hasAppInsights, hasFile);

            switch (logSource)
            {
                case (true, false):
                    // ApplicationInsights only
                    return services.LogWithApplicationInsightsSink(configuration, telemetryClient);
                case (false, true):
                    // File only
                    return services.LogWithFileSink(configuration);
                case (true, true):
                    // Both ApplicationInsights and File
                    return services.LogSink(configuration, telemetryClient);
                default:
                    return services.AddSerilog((c) => c.ReadFrom.Configuration(configuration).MinimumLevel.Information());
            }
        }

        private static void RegisterFrameworkLogger(IServiceCollection services)
        {
            // register IMaslogger
            services.AddSingleton(typeof(IMasLogger), typeof(MasLogger));
            // register IMaslogger<>
            services.AddSingleton(typeof(IMasLogger<>), typeof(MasLogger<>));
        }
    }
}
