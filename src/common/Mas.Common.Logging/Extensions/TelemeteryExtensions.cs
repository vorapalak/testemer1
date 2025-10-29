using Mas.Common.Guard;
using Mas.Common.Logging.Enricher;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.ApplicationInsights.WindowsServer.TelemetryChannel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Configuration;
using Serilog.Events;
using System.Globalization;

namespace Mas.Common.Logging.Extensions
{
    /// <summary>
    /// Provides extension methods for configuring telemetry and logging with Serilog and Application Insights.
    /// </summary>
    public static class TelemeteryExtensions
    {
        [CLSCompliant(false)]
        /// <summary>
        /// Configures adaptive sampling for Application Insights telemetry based on configuration settings.
        /// </summary>
        /// <param name="telemetryConfiguration">The telemetry configuration to configure adaptive sampling for.</param>
        /// <param name="configuration">The application configuration containing sampling settings.</param>
        public static void ConfigureAdaptiveSampling(this TelemetryConfiguration? telemetryConfiguration, IConfiguration? configuration)
        {
            var builder = telemetryConfiguration?.DefaultTelemetrySink.TelemetryProcessorChainBuilder;
            if (builder != null)
            {
                builder.Use((next) =>
                {
                    var processor = new AdaptiveSamplingTelemetryProcessor(next)
                    {
                        MaxTelemetryItemsPerSecond = Convert.ToDouble(configuration?["ApplicationInsights:SamplingSettings:MaxTelemetryItemsPerSecond"]),
                        SamplingPercentageDecreaseTimeout = TimeSpan.FromSeconds(5),
                        SamplingPercentageIncreaseTimeout = TimeSpan.FromSeconds(5),
                        MinSamplingPercentage = 50.0,
                        MaxSamplingPercentage = 100.0,
                        EvaluationInterval = TimeSpan.FromSeconds(15),
                        ExcludedTypes = configuration?["ApplicationInsights:SamplingSettings:ExcludedTypes"]
                    };

                    return processor;
                });
                builder.Build();
            }
        }

        /// <summary>
        /// Configures Serilog logging with file sink using the provided configuration.
        /// </summary>
        /// <param name="services">The service collection to add logging to.</param>
        /// <param name="configuration">The configuration containing logging settings.</param>
        /// <returns>The updated service collection.</returns>
        /// <exception cref="ArgumentNullException">Thrown when configuration is null.</exception>
        public static IServiceCollection LogWithFileSink(this IServiceCollection services, IConfiguration configuration)
        {
            Verify.If.Null(configuration);

            return services.AddSerilog((c) =>
            {
                c.ReadFrom.Configuration(configuration)
                    .Enrich.WithMasEnricher()
                    .MinimumLevel.Information()
                    .Filter.ByExcluding(ExcludeRequestPath());
            });
        }

        /// <summary>
        /// Configures Serilog logging with Application Insights sink using the provided configuration and telemetry client.
        /// </summary>
        /// <param name="services">The service collection to add logging to.</param>
        /// <param name="configuration">The configuration containing logging and Application Insights settings.</param>
        /// <param name="telemetryClient">Optional telemetry client to use for Application Insights logging.</param>
        /// <returns>The updated service collection.</returns>
        /// <exception cref="ArgumentNullException">Thrown when configuration is null.</exception>
        public static IServiceCollection LogWithApplicationInsightsSink(this IServiceCollection services, IConfiguration? configuration = null, TelemetryClient? telemetryClient = null)
        {
            Verify.If.Null(configuration);

            return services.AddSerilog((c) =>
            {
                c.ReadFrom.Configuration(configuration)
                    .Enrich.WithMasEnricher()
                    .Filter.ByExcluding(ExcludeSourceContext())
                    .Filter.ByExcluding(ExcludeRequestPath())
                    .WriteTo.ApplicationInsights(configuration, telemetryClient);
            });
        }

        /// <summary>
        /// Configures a generic Serilog logging sink with Application Insights integration.
        /// </summary>
        /// <param name="services">The service collection to add logging to.</param>
        /// <param name="configuration">The configuration containing logging and Application Insights settings.</param>
        /// <param name="telemetryClient">Optional telemetry client to use for Application Insights logging.</param>
        /// <returns>The updated service collection.</returns>
        /// <exception cref="ArgumentNullException">Thrown when configuration is null.</exception>
        public static IServiceCollection LogSink(this IServiceCollection services, IConfiguration? configuration = null, TelemetryClient? telemetryClient = null)
        {
            Verify.If.Null(configuration);

            return services.AddSerilog((c) =>
            {
                c.ReadFrom.Configuration(configuration)
                    .MinimumLevel.Information()
                    .Enrich.WithMasEnricher()
                    .Filter.ByExcluding(ExcludeSourceContext())
                    .Filter.ByExcluding(ExcludeRequestPath())
                    .WriteTo.ApplicationInsights(configuration, telemetryClient);
            });
        }

        /// <summary>
        /// Configures Application Insights sink for Serilog using either a telemetry client or connection string.
        /// </summary>
        /// <param name="loggerConfiguration">The logger sink configuration to add Application Insights to.</param>
        /// <param name="configuration">The configuration containing Application Insights connection string.</param>
        /// <param name="telemetryClient">Optional telemetry client to use instead of connection string.</param>
        /// <returns>The updated logger configuration.</returns>
        private static LoggerConfiguration ApplicationInsights(this LoggerSinkConfiguration loggerConfiguration, IConfiguration? configuration = null, TelemetryClient? telemetryClient = null)
        {
            if (telemetryClient?.TelemetryConfiguration != null)
            {
                return loggerConfiguration.ApplicationInsights(telemetryClient, new MasTelemetryConvertor(), restrictedToMinimumLevel: LogEventLevel.Information);
            }

            return loggerConfiguration.ApplicationInsights(configuration?["ApplicationInsights:ConnectionString"], new MasTelemetryConvertor(), restrictedToMinimumLevel: LogEventLevel.Information);
        }

        /// <summary>
        /// Enriches the logger configuration with activity, culture, and other information.
        /// </summary>
        /// <param name="enrich">The logger enrichment configuration.</param>
        /// <returns>The updated logger configuration.</returns>
        /// <exception cref="ArgumentNullException">Thrown when enrich is null.</exception>
        private static LoggerConfiguration WithMasEnricher(this LoggerEnrichmentConfiguration enrich)
        {
            if (enrich == null)
            {
                throw new ArgumentNullException(nameof(enrich));
            }

            return enrich.With(
                new MasActivityEnricher(), // activity enricher
                new MasCultureNormalizationEnricher(formatProvider: CultureInfo.InvariantCulture)); // culture normalize enricher
        }


        /// <summary>
        /// Creates a filter function that excludes log events based on their source context.
        /// Excludes logs from ASP.NET Core hosting, routing, static files, and Swagger components.
        /// </summary>
        /// <returns>A function that determines whether a log event should be excluded based on its source context.</returns>
        private static Func<LogEvent, bool> ExcludeSourceContext()
        {
            static bool IsExcluded(string src)
            {
                return src.Contains("Microsoft.AspNetCore.Hosting.Diagnostics", StringComparison.Ordinal)
                    || src.Contains("Microsoft.AspNetCore.Routing.EndpointMiddleware", StringComparison.Ordinal)
                    || src.Contains("Microsoft.AspNetCore.StaticFiles", StringComparison.Ordinal)
                    || src.Contains("Swashbuckle.AspNetCore", StringComparison.Ordinal);
            }

            return logEvent =>
            {
                if (logEvent.Properties.TryGetValue("SourceContext", out var ctxValue)
                    && ctxValue is ScalarValue scalar
                    && scalar.Value is string src)
                {
                    return IsExcluded(src);
                }
                return false;
            };
        }

        /// <summary>
        /// Creates a filter function that excludes log events based on their request path.
        /// Excludes logs for Swagger endpoints, browser link requests, and static file requests.
        /// </summary>
        /// <returns>A function that determines whether a log event should be excluded based on its request path.</returns>
        private static Func<LogEvent, bool> ExcludeRequestPath()
        {
            // Patterns to check for Contains and EndsWith
            static bool IsExcluded(string src)
            {
                // Use StringComparison.OrdinalIgnoreCase for all string checks
                if (src.Contains("/swagger", StringComparison.OrdinalIgnoreCase) ||
                    src.Contains("/browserLink", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                // Reduce conditional operators by using an array and Any
                string[] excludedExtensions = { ".html", ".css", ".js", ".ico", ".png", ".jpg" };
                foreach (var ext in excludedExtensions)
                {
                    if (src.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                return false;
            }

            return logEvent =>
            {
                if (logEvent.Properties.TryGetValue("RequestPath", out var ctxValue) &&
                    ctxValue is ScalarValue scalar && scalar.Value is string src)
                {
                    return IsExcluded(src);
                }
                return false;
            };
        }
    }
}
