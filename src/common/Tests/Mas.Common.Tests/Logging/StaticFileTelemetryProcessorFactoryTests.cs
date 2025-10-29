using Mas.Common.Logging.Processor;
using Microsoft.ApplicationInsights.Extensibility;
using Moq;

namespace Mas.Common.Tests.Logging
{
    public class StaticFileTelemetryProcessorFactoryTests
    {
        [Fact]
        public void Create_Returns_StaticFileTelemetryProcessor()
        {
            // Arrange
            var factory = new StaticFileTelemetryProcessorFactory();
            var nextProcessorMock = new Mock<ITelemetryProcessor>();

            // Act
            var processor = factory.Create(nextProcessorMock.Object);

            // Assert
            Assert.NotNull(processor);
            Assert.IsType<StaticFileTelemetryProcessor>(processor);
        }
    }
}
