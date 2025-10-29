using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Moq;
using Serilog.Events;

namespace Mas.Common.Tests.Logging
{
    public class LoggerExtensionsTests
    {
        private readonly Mock<IMasLogger> _mockLogger;

        public LoggerExtensionsTests()
        {
            _mockLogger = new Mock<IMasLogger>();
        }

        [Fact]
        public void LogInformation_Message_CallsWriteWithInformationLevel()
        {
            var message = "Info message";
            _mockLogger.Setup(l => l.Write(LogEventLevel.Information, message));

            _mockLogger.Object.LogInformation(message);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Information, message), Times.Once);
        }

        [Fact]
        public void LogInformation_MessageWithProperties_CallsWriteWithInformationLevelAndProperties()
        {
            var message = "Info message";
            object[] props = { "prop1", 42 };
            _mockLogger.Setup(l => l.Write(LogEventLevel.Information, message, props));

            _mockLogger.Object.LogInformation(message, props);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Information, message, props), Times.Once);
        }

        [Fact]
        public void LogError_Message_CallsWriteWithErrorLevel()
        {
            var message = "Error message";
            _mockLogger.Setup(l => l.Write(LogEventLevel.Error, message));

            _mockLogger.Object.LogError(message);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Error, message), Times.Once);
        }

        [Fact]
        public void LogError_MessageWithProperties_CallsWriteWithErrorLevelAndProperties()
        {
            var message = "Error message";
            object[] props = { "prop1", 42 };
            _mockLogger.Setup(l => l.Write(LogEventLevel.Error, message, props));

            _mockLogger.Object.LogError(message, props);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Error, message, props), Times.Once);
        }

        [Fact]
        public void LogError_ExceptionMessageProperties_CallsWriteWithErrorLevelExceptionAndProperties()
        {
            var exception = new InvalidOperationException("Test exception");
            var message = "Error message";
            object[] props = { "prop1", 42 };
            _mockLogger.Setup(l => l.Write(LogEventLevel.Error, exception, message, props));

            _mockLogger.Object.LogError(exception, message, props);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Error, exception, message, props), Times.Once);
        }

        [Fact]
        public void LogWarning_Message_CallsWriteWithWarningLevel()
        {
            var message = "Warning message";
            _mockLogger.Setup(l => l.Write(LogEventLevel.Warning, message));

            _mockLogger.Object.LogWarning(message);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Warning, message), Times.Once);
        }

        [Fact]
        public void LogWarning_MessageWithProperties_CallsWriteWithWarningLevelAndProperties()
        {
            var message = "Warning message";
            object[] props = { "prop1", 42 };
            _mockLogger.Setup(l => l.Write(LogEventLevel.Warning, message, props));

            _mockLogger.Object.LogWarning(message, props);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Warning, message, props), Times.Once);
        }

        [Fact]
        public void LogEvent_EventNamePropertiesMetrics_CallsWriteWithInformationLevel()
        {
            var eventName = "CustomEvent";
            var properties = new Dictionary<string, string> { { "Key", "Value" } };
            var metrics = new Dictionary<string, double> { { "Metric", 1.23 } };
            _mockLogger.Setup(l => l.Write(LogEventLevel.Information, eventName, properties, metrics));

            _mockLogger.Object.LogEvent(eventName, properties, metrics);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Information, eventName, properties, metrics), Times.Once);
        }

        [Fact]
        public void LogEvent_EventNamePropertiesNullMetricsNull_CallsWriteWithInformationLevel()
        {
            var eventName = "CustomEvent";
            _mockLogger.Setup(l => l.Write(LogEventLevel.Information, eventName, null, null));

            _mockLogger.Object.LogEvent(eventName);

            _mockLogger.Verify(l => l.Write(LogEventLevel.Information, eventName, null, null), Times.Once);
        }
    }
}
