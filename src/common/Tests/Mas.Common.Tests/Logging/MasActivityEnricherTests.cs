using Mas.Common.Logging.Enricher;
using Moq;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;
using System.Diagnostics;

namespace Mas.Common.Tests.Logging
{
    public class MasActivityEnricherTests
    {
        [Fact]
        public void Enrich_AddsActivityProperties_WhenActivityIsPresent()
        {
            // Arrange
            using var activity = new Activity("TestOperation");
            activity?.SetIdFormat(ActivityIdFormat.W3C);
            activity?.SetStatus(ActivityStatusCode.Ok);
            activity?.Start();

            var logEvent = new LogEvent(DateTimeOffset.UtcNow, LogEventLevel.Information, null, new MessageTemplate("", new MessageTemplateToken[0]), new LogEventProperty[0]);
            var propertyFactory = new Mock<ILogEventPropertyFactory>();

            propertyFactory.Setup(f => f.CreateProperty(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<bool>()))
                .Returns<string, object, bool>((name, value, flag) => new LogEventProperty(name, new ScalarValue(value)));

            var enricher = new MasActivityEnricher();

            // Act
            enricher.Enrich(logEvent, propertyFactory.Object);

            // Assert
            Assert.Contains(logEvent.Properties, p => p.Key == "OperationId");
            Assert.Contains(logEvent.Properties, p => p.Key == "TraceId");
            Assert.Contains(logEvent.Properties, p => p.Key == "ParentId");
            Assert.Contains(logEvent.Properties, p => p.Key == "OperationName");
            Assert.Contains(logEvent.Properties, p => p.Key == "ActivityName");
            Assert.Contains(logEvent.Properties, p => p.Key == "ActivityStartTime");
            Assert.Contains(logEvent.Properties, p => p.Key == "ActivityDuration");
            Assert.Contains(logEvent.Properties, p => p.Key == "ActivityStatus");
            Assert.Contains(logEvent.Properties, p => p.Key == "ActivitySource");
        }

        [Fact]
        public void Enrich_DoesNothing_WhenActivityIsNull()
        {
            // Arrange
            var logEvent = new LogEvent(DateTimeOffset.UtcNow, LogEventLevel.Information, null, new MessageTemplate("", new MessageTemplateToken[0]), new LogEventProperty[0]);
            var propertyFactory = new Mock<ILogEventPropertyFactory>();
            var enricher = new MasActivityEnricher();

            // Act
            enricher.Enrich(logEvent, propertyFactory.Object);

            // Assert
            Assert.Empty(logEvent.Properties);
        }

        [Fact]
        public void Enrich_ThrowsArgumentNullException_WhenLogEventIsNull()
        {
            // Arrange
            var propertyFactory = new Mock<ILogEventPropertyFactory>();
            var enricher = new MasActivityEnricher();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => enricher.Enrich(null, propertyFactory.Object));
        }
    }
}
