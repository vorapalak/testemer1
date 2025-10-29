using Mas.Common.Logging;
using Microsoft.ApplicationInsights.DataContracts;
using Moq;
using Serilog.Events;
using Serilog.Parsing;
using System.Globalization;

namespace Mas.Common.Tests.Logging
{
    public class MasTelemetryConvertorTests
    {
        private static LogEvent CreateLogEvent(
            LogEventLevel level = LogEventLevel.Information,
            Exception? exception = null,
            Dictionary<string, LogEventPropertyValue>? properties = null,
            string message = "Test message")
        {
            var props = properties ?? new Dictionary<string, LogEventPropertyValue>();
            var logEventProperties = props.Select(kvp => new LogEventProperty(kvp.Key, kvp.Value));
            return new LogEvent(
                DateTimeOffset.UtcNow,
                level,
                exception,
                new MessageTemplate(message, new List<MessageTemplateToken>()),
                logEventProperties);
        }

        //[Fact]
        //public void Convert_ThrowsArgumentNullException_WhenLogEventIsNull()
        //{
        //    var converter = new MasTelemetryConvertor();
        //    Assert.Throws<ArgumentNullException>(() => converter.Convert(null!, CultureInfo.InvariantCulture));
        //}

        [Fact]
        public void Convert_ReturnsExceptionTelemetry_WhenExceptionPresent()
        {
            var exception = new InvalidOperationException("fail");
            var logEvent = CreateLogEvent(LogEventLevel.Error, exception);
            var converter = new MasTelemetryConvertor();

            var telemetry = converter.Convert(logEvent, CultureInfo.InvariantCulture).ToList();

            var exceptionTelemetry = Assert.IsType<ExceptionTelemetry>(telemetry.Single());
            Assert.Equal(exception, exceptionTelemetry.Exception);
            Assert.Equal(logEvent.RenderMessage(CultureInfo.InvariantCulture), exceptionTelemetry.Message);
            Assert.Equal(SeverityLevel.Error, exceptionTelemetry.SeverityLevel);
        }

        [Fact]
        public void Convert_ReturnsEventTelemetry_WhenEventNamePresent()
        {
            var properties = new Dictionary<string, LogEventPropertyValue>
            {
                { "EventName", new ScalarValue("MyEvent") }
            };
            var logEvent = CreateLogEvent(LogEventLevel.Information, null, properties);
            var converter = new MasTelemetryConvertor();

            var telemetry = converter.Convert(logEvent, CultureInfo.InvariantCulture).ToList();

            var eventTelemetry = Assert.IsType<EventTelemetry>(telemetry.Single());
            Assert.Equal("MyEvent", eventTelemetry.Name);
        }

        [Fact]
        public void Convert_ReturnsTraceTelemetry_WhenNoExceptionOrEventName()
        {
            var logEvent = CreateLogEvent(LogEventLevel.Warning);
            var converter = new MasTelemetryConvertor();

            var telemetry = converter.Convert(logEvent, CultureInfo.InvariantCulture).ToList();

            var traceTelemetry = Assert.IsType<TraceTelemetry>(telemetry.Single());
            Assert.Equal(logEvent.RenderMessage(CultureInfo.InvariantCulture), traceTelemetry.Message);
            Assert.Equal(SeverityLevel.Warning, traceTelemetry.SeverityLevel);
        }

        [Fact]
        public void ForwardPropertiesToTelemetryProperties_ThrowsArgumentNullException_WhenLogEventIsNull()
        {
            var converter = new MasTelemetryConvertor();
            var mockProps = new Mock<ISupportProperties>();
            Assert.Throws<ArgumentNullException>(() => converter.ForwardPropertiesToTelemetryProperties(null!, mockProps.Object, CultureInfo.InvariantCulture));
        }

        [Fact]
        public void ForwardPropertiesToTelemetryProperties_ThrowsArgumentNullException_WhenTelemetryPropertiesIsNull()
        {
            var converter = new MasTelemetryConvertor();
            var logEvent = CreateLogEvent();
            Assert.Throws<ArgumentNullException>(() => converter.ForwardPropertiesToTelemetryProperties(logEvent, null!, CultureInfo.InvariantCulture));
        }

        [Fact]
        public void ForwardPropertiesToTelemetryProperties_ForwardsAllProperties()
        {
            var properties = new Dictionary<string, LogEventPropertyValue>
            {
                { "Key1", new ScalarValue("Value1") },
                { "Key2", new ScalarValue(123) }
            };
            var logEvent = CreateLogEvent(LogEventLevel.Information, null, properties);
            var mockProps = new Mock<ISupportProperties>();
            var dict = new Dictionary<string, string>();
            mockProps.SetupGet(m => m.Properties).Returns(dict);

            var converter = new MasTelemetryConvertor();
            converter.ForwardPropertiesToTelemetryProperties(logEvent, mockProps.Object, CultureInfo.InvariantCulture);

            Assert.Equal("\"Value1\"", dict["Key1"]);
            Assert.Equal("123", dict["Key2"]);
        }

        [CLSCompliant(false)]
        [Theory]
        [InlineData(LogEventLevel.Verbose, SeverityLevel.Verbose)]
        [InlineData(LogEventLevel.Debug, SeverityLevel.Verbose)]
        [InlineData(LogEventLevel.Information, SeverityLevel.Information)]
        [InlineData(LogEventLevel.Warning, SeverityLevel.Warning)]
        [InlineData(LogEventLevel.Error, SeverityLevel.Error)]
        [InlineData(LogEventLevel.Fatal, SeverityLevel.Critical)]
        public void MapToSeverityLevel_MapsCorrectly(LogEventLevel logLevel, SeverityLevel expected)
        {
            var method = typeof(MasTelemetryConvertor)
                .GetMethod("MapToSeverityLevel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var result = method!.Invoke(null, new object[] { logLevel });
            Assert.Equal(expected, result);
        }
    }
}
