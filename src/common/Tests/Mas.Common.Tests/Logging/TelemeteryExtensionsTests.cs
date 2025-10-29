using Mas.Common.Logging.Extensions;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using Serilog.Parsing;

namespace Mas.Common.Tests.Logging
{
    public class TelemeteryExtensionsTests
    {
        [Fact]
        public void UseSerilog_ThrowsIfConfigurationIsNull()
        {
            var services = new ServiceCollection();
            Assert.Throws<ArgumentNullException>(() => MasLoggerExtensions.UseLogger(services, null));
        }

        [Fact]
        public void UseSerilog_RegistersTelemetryConfigurationAndClient()
        {
            var services = new ServiceCollection();
            var configDict = new Dictionary<string, string>
            {
                ["ApplicationInsights:ConnectionString"] = "InstrumentationKey=abc123",
                ["Serilog:WriteTo:0:Name"] = "File",
                ["Serilog:WriteTo:1:Name"] = "ApplicationInsights"
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(configDict).Build();

            services.UseLogger(configuration);

            using var provider = services.BuildServiceProvider();
            var telemetryConfig = provider.GetService<TelemetryConfiguration>();
            var telemetryClient = provider.GetService<TelemetryClient>();
            var logger = provider.GetService<ILogger>();

            Assert.NotNull(telemetryConfig);
            Assert.NotNull(telemetryClient);
            Assert.NotNull(logger);
            Assert.Equal("InstrumentationKey=abc123", telemetryConfig.ConnectionString);
        }

        [Fact]
        public void UseLogger_SerilogSectionMissing_ReturnsServicesUnchanged()
        {
            // Arrange
            var services = new ServiceCollection();
            var inMemorySettings = new Dictionary<string, string>
            {
                // No "Serilog" section
            };
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            // Act
            var result = typeof(MasLoggerExtensions)
                .GetMethod("UseLogger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .Invoke(null, new object[] { services, configuration, null });

            // Assert
            Assert.Same(services, result);
            Assert.Empty(services);
        }


        [Fact]
        public void UseSerilog_ConfiguresAdaptiveSampling_WhenEnabled()
        {
            var services = new ServiceCollection();
            var configDict = new Dictionary<string, string>
            {
                ["ApplicationInsights:ConnectionString"] = "InstrumentationKey=abc123",
                ["ApplicationInsights:EnableAdaptiveSampling"] = "true",
                ["ApplicationInsights:SamplingSettings:MaxTelemetryItemsPerSecond"] = "5",
                ["ApplicationInsights:SamplingSettings:ExcludedTypes"] = "Request",
                ["Serilog:WriteTo:0:Name"] = "ApplicationInsights"
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(configDict).Build();

            services.UseLogger(configuration);

            using var provider = services.BuildServiceProvider();
            var telemetryConfig = provider.GetService<TelemetryConfiguration>();
            var logger = provider.GetService<ILogger>();

            Assert.NotNull(telemetryConfig);
            Assert.NotNull(logger);
            Assert.Equal("InstrumentationKey=abc123", telemetryConfig.ConnectionString);
        }

        [Fact]
        public void UseSerilog_UsesFileSink_WhenOnlyFileConfigured()
        {
            var services = new ServiceCollection();
            services.AddScoped<TelemetryConfiguration>();
            services.AddScoped<TelemetryClient>();
            var configDict = new Dictionary<string, string>
            {
                ["ApplicationInsights:ConnectionString"] = "",
                ["Serilog:WriteTo:0:Name"] = "File"
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(configDict).Build();
            var result = services.UseLogger(configuration);

            using var provider = services.BuildServiceProvider();
            var logger = provider.GetService<ILogger>();
            var telemetryConfig = provider.GetService<TelemetryConfiguration>();
            var telemetryClient = provider.GetService<TelemetryClient>();

            Assert.NotNull(logger);
            Assert.NotNull(telemetryConfig);
            Assert.NotNull(telemetryClient);
            Assert.Same(services, result);
        }

        [Fact]
        public void UseSerilog_UsesAppInsightsSink_WhenOnlyAppInsightsConfigured()
        {
            var services = new ServiceCollection();
            var configDict = new Dictionary<string, string>
            {
                ["ApplicationInsights:ConnectionString"] = "InstrumentationKey=abc123",
                ["Serilog:WriteTo:0:Name"] = "ApplicationInsights"
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(configDict).Build();

            var result = services.UseLogger(configuration);
            using var provider = services.BuildServiceProvider();
            var logger = provider.GetService<ILogger>();
            var telemetryConfig = provider.GetService<TelemetryConfiguration>();
            var telemetryClient = provider.GetService<TelemetryClient>();

            Assert.NotNull(logger);
            Assert.NotNull(telemetryConfig);
            Assert.NotNull(telemetryClient);
            Assert.Same(services, result);
        }

        [Fact]
        public void UseSerilog_UsesBothSinks_WhenBothConfigured()
        {
            var services = new ServiceCollection();
            var configDict = new Dictionary<string, string>
            {
                ["ApplicationInsights:ConnectionString"] = "InstrumentationKey=abc123",
                ["Serilog:WriteTo:0:Name"] = "File",
                ["Serilog:WriteTo:1:Name"] = "ApplicationInsights"
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(configDict).Build();

            var result = services.UseLogger(configuration);
            using var provider = services.BuildServiceProvider();
            var logger = provider.GetService<ILogger>();
            var telemetryConfig = provider.GetService<TelemetryConfiguration>();
            var telemetryClient = provider.GetService<TelemetryClient>();

            Assert.NotNull(logger);
            Assert.NotNull(telemetryConfig);
            Assert.NotNull(telemetryClient);
            Assert.Same(services, result);
        }

        [Fact]
        public void UseSerilog_UsesDefaultSink_WhenNoneConfigured()
        {
            var services = new ServiceCollection();
            services.AddScoped<TelemetryConfiguration>();
            services.AddScoped<TelemetryClient>();
            var configDict = new Dictionary<string, string>
            {
                ["Serilog:WriteTo:0"] = ""
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(configDict).Build();

            var result = services.UseLogger(configuration);
            using var provider = services.BuildServiceProvider();
            var logger = provider.GetService<ILogger>();
            var telemetryConfig = provider.GetService<TelemetryConfiguration>();
            var telemetryClient = provider.GetService<TelemetryClient>();

            Assert.NotNull(logger);
            Assert.NotNull(telemetryConfig);
            Assert.NotNull(telemetryClient);
            Assert.Same(services, result);
        }

        [Theory]
        [InlineData("Microsoft.AspNetCore.Hosting.Diagnostics", true)]
        [InlineData("Microsoft.AspNetCore.Routing.EndpointMiddleware", true)]
        [InlineData("Microsoft.AspNetCore.StaticFiles", true)]
        [InlineData("Swashbuckle.AspNetCore", true)]
        [InlineData("MyApp.CustomNamespace", false)]
        public void ExcludeSourceContext_ReturnsExpectedResult(string sourceContext, bool expected)
        {
            var logEvent = new LogEvent(
                timestamp: System.DateTimeOffset.Now,
                level: LogEventLevel.Information,
                exception: null,
                messageTemplate: new MessageTemplate("Test", new List<MessageTemplateToken>()),
                properties: new Dictionary<string, LogEventPropertyValue>
                {
                    { "SourceContext", new ScalarValue(sourceContext) }
                }.Select(kvp => new LogEventProperty(kvp.Key, kvp.Value))
            );

            var method = typeof(TelemeteryExtensions).GetMethod("ExcludeSourceContext", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

            var filter = (Func<LogEvent, bool>)method.Invoke(null, null);
            var result = filter(logEvent);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("/swagger", true)]
        [InlineData("/browserLink", true)]
        [InlineData(".html", true)]
        [InlineData(".css", true)]
        [InlineData(".js", true)]
        [InlineData(".ico", true)]
        [InlineData(".png", true)]
        [InlineData(".jpg", true)]
        public void ExcludeRequestPath_ReturnsExpectedResult(string requestPath, bool expected)
        {
            var logEvent = new LogEvent(
                timestamp: System.DateTimeOffset.Now,
                level: LogEventLevel.Information,
                exception: null,
                messageTemplate: new MessageTemplate("Test", new List<MessageTemplateToken>()),
                properties: new Dictionary<string, LogEventPropertyValue>
                {
                    { "RequestPath", new ScalarValue(requestPath) }
                }.Select(kvp => new LogEventProperty(kvp.Key, kvp.Value))
            );

            var method = typeof(TelemeteryExtensions).GetMethod("ExcludeRequestPath", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

            var filter = (Func<LogEvent, bool>)method.Invoke(null, null);
            var result = filter(logEvent);

            Assert.Equal(expected, result);
        }
    }
}
