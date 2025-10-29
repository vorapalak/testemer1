using Mas.Common.Logging.Processor;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.ApplicationInsights.Extensibility;
using Moq;

namespace Mas.Common.Tests.Logging
{
    public class StaticFileTelemetryProcessorTests
    {
        [Theory]
        [InlineData("/test.json")]
        [InlineData("/static/file.html")]
        [InlineData("/assets/styles.css")]
        [InlineData("/scripts/app.js")]
        [InlineData("/foo/bar/baz.JSON")]
        public void Process_ExcludedExtension_DoesNotCallNext(string path)
        {
            // Arrange
            var nextMock = new Mock<ITelemetryProcessor>();
            var processor = new StaticFileTelemetryProcessor(nextMock.Object);
            var request = new RequestTelemetry
            {
                Url = new Uri("http://localhost" + path)
            };

            // Act
            processor.Process(request);

            // Assert
            nextMock.Verify(n => n.Process(It.IsAny<ITelemetry>()), Times.Never);
        }

        [Theory]
        [InlineData("/api/data")]
        [InlineData("/index.php")]
        [InlineData("/image.png")]
        [InlineData("/file.JSONX")]
        [InlineData("/foo/bar")]
        public void Process_NonExcludedExtension_CallsNext(string path)
        {
            // Arrange
            var nextMock = new Mock<ITelemetryProcessor>();
            var processor = new StaticFileTelemetryProcessor(nextMock.Object);
            var request = new RequestTelemetry
            {
                Url = new Uri("http://localhost" + path)
            };

            // Act
            processor.Process(request);

            // Assert
            nextMock.Verify(n => n.Process(request), Times.Once);
        }

        [Fact]
        public void Process_NonRequestTelemetry_CallsNext()
        {
            // Arrange
            var nextMock = new Mock<ITelemetryProcessor>();
            var processor = new StaticFileTelemetryProcessor(nextMock.Object);
            var trace = new TraceTelemetry("Test trace");

            // Act
            processor.Process(trace);

            // Assert
            nextMock.Verify(n => n.Process(trace), Times.Once);
        }
    }
}
