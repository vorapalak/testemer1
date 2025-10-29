using Mas.Common.Logging;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.ApplicationInsights.Extensibility;
using Moq;
using Serilog;
using Serilog.Events;

namespace Mas.Common.Tests.Logging
{
    public class MasLoggerTests
    {
        internal class StubTelemetryChannel : ITelemetryChannel
        {
            public List<ITelemetry> SentTelemetry { get; } = new();
            public void Send(ITelemetry item) => SentTelemetry.Add(item);
            public void Flush() { }
            public void Dispose() { }
            public bool? DeveloperMode { get; set; }
            public string EndpointAddress { get; set; }
        }


        private readonly StubTelemetryChannel stubChannel;
        private readonly TelemetryClient _telemetryClient;
        private readonly Mock<IMasLogger> _mockMasLogger;
        private readonly Mock<ILogger> _mockLogger;


        public MasLoggerTests()
        {
            stubChannel = new StubTelemetryChannel();
            var configuration = new TelemetryConfiguration
            {
                TelemetryChannel = stubChannel,
                ConnectionString = "InstrumentationKey=fake-key"
            };
            _mockMasLogger = new Mock<IMasLogger>();
            _mockLogger = new Mock<ILogger> { CallBase = true };
            _telemetryClient = new TelemetryClient(configuration);
        }

        [Fact]
        public void MasLogger_Calls_SerilogInformation()
        {
            // Arrange
            _mockLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<string>()));
            var sut = new MasLogger(_telemetryClient, _mockLogger.Object);
            string message = "Info message";

            // Act
            sut.Write(LogEventLevel.Information, message);

            // Assert
            _mockLogger.Verify(l => l.Write(LogEventLevel.Information, message), Times.Once);
        }

        [Fact]
        public void MasLogger_Calls_SerilogInformation_WithProperties()
        {
            // Arrange
            _mockLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<string>(), It.IsAny<object[]>()));
            var sut = new MasLogger(_telemetryClient, _mockLogger.Object);
            string message = "Info message";
            object[] props = { "key", 123 };

            // Act
            sut.Write(LogEventLevel.Information, message, props);

            // Assert
            _mockLogger.Verify(l => l.Write(LogEventLevel.Information, message, props), Times.Once);
        }

        [Fact]
        public void MasLogger_Calls_SerilogWriteError()
        {
            // Arrange
            _mockLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<Exception>(), It.IsAny<string>(), It.IsAny<object[]>()));

            var sut = new MasLogger(_telemetryClient, _mockLogger.Object);
            var ex = new Exception("Test");
            string message = "Error message";
            object[] props = { "key", 123 };

            // Act
            sut.Write(LogEventLevel.Error, ex, message, props);

            // Assert
            _mockLogger.Verify(l => l.Write(LogEventLevel.Error, ex, message, props), Times.Once);
        }

        [Fact]
        public void MasLogger_Calls_SerilogWarning()
        {
            // Arrange
            _mockLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<string>(), It.IsAny<object[]>()));
            var sut = new MasLogger(_telemetryClient, _mockLogger.Object);
            string message = "Warning message";
            object[] props = { "key", 123 };

            // Act
            sut.Write(LogEventLevel.Warning, message, props);

            // Assert
            _mockLogger.Verify(l => l.Write(LogEventLevel.Warning, message, props), Times.Once);
        }

        [Fact]
        public void MasLogger_Calls_TelemetryClientTrackEvent()
        {
            // Arrange
            var sut = new MasLogger(_telemetryClient);

            string eventName = "TestEvent";
            var properties = new Dictionary<string, string> { { "p1", "v1" } };
            var metrics = new Dictionary<string, double> { { "m1", 1.0 } };

            // Act
            sut.Write(LogEventLevel.Information, eventName, properties, metrics);

            // Assert
            Assert.Single(stubChannel.SentTelemetry);
            var evt = Assert.IsType<EventTelemetry>(stubChannel.SentTelemetry[0]);
            Assert.Equal("TestEvent", evt.Name);
        }

        [Fact]
        public void MasLogger_Type_Calls_SerilogInformation()
        {
            // Arrange
            _mockMasLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<string>()));
            var sut = new MasLogger<object>(_telemetryClient, _mockMasLogger.Object);
            string message = "Info message";

            // Act
            sut.Write(LogEventLevel.Information, message);

            // Assert
            _mockMasLogger.Verify(l => l.Write(LogEventLevel.Information, message), Times.Once);
        }

        [Fact]
        public void MasLogger_Type_Calls_SerilogInformation_WithProperties()
        {
            // Arrange
            _mockMasLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<string>(), It.IsAny<object[]>()));
            var sut = new MasLogger<object>(_telemetryClient, _mockMasLogger.Object);
            string message = "Info message";
            object[] props = { "key", 123 };

            // Act
            sut.Write(LogEventLevel.Information, message, props);

            // Assert
            _mockMasLogger.Verify(l => l.Write(LogEventLevel.Information, message, props), Times.Once);
        }

        [Fact]
        public void MasLogger_Type_Calls_SerilogWriteError()
        {
            // Arrange
            _mockMasLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<Exception>(), It.IsAny<string>(), It.IsAny<object[]>()));

            var sut = new MasLogger<object>(_telemetryClient, _mockMasLogger.Object);
            var ex = new Exception("Test");
            string message = "Error message";
            object[] props = { "key", 123 };

            // Act
            sut.Write(LogEventLevel.Error, ex, message, props);

            // Assert
            _mockMasLogger.Verify(l => l.Write(LogEventLevel.Error, ex, message, props), Times.Once);
        }

        [Fact]
        public void MasLogger_Type_Calls_SerilogWarning()
        {
            // Arrange
            _mockMasLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<string>(), It.IsAny<object[]>()));
            var sut = new MasLogger<object>(_telemetryClient, _mockMasLogger.Object);
            string message = "Warning message";
            object[] props = { "key", 123 };

            // Act
            sut.Write(LogEventLevel.Warning, message, props);

            // Assert
            _mockMasLogger.Verify(l => l.Write(LogEventLevel.Warning, message, props), Times.Once);
        }

        [Fact]
        public void MasLogger_Type_Calls_TelemetryClientTrackEvent()
        {
            // Arrange
            _mockMasLogger.Setup(x => x.Write(It.IsAny<LogEventLevel>(), It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<object[]>()));

            var sut = new MasLogger<object>(_telemetryClient, _mockMasLogger.Object);
            string eventName = "TestEvent";
            var properties = new Dictionary<string, string> { { "p1", "v1" } };
            var metrics = new Dictionary<string, double> { { "m1", 1.0 } };

            // Act
            sut.Write(LogEventLevel.Information, eventName, properties, metrics);

            _mockMasLogger.Verify(l => l.Write(LogEventLevel.Information, eventName, properties, metrics), Times.Once);
        }
    }
}
