using Mas.Common.Logging.Enricher;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;

namespace Mas.Common.Tests.Logging
{
    public class MasWorkstationNameEnricherTests
    {
        [Fact]
        public void Enrich_AddsWorkstationMachineNameProperty()
        {
            // Arrange
            var enricher = new MasWorkstationNameEnricher();
            var logEvent = new LogEvent(
                DateTimeOffset.UtcNow,
                LogEventLevel.Information,
                exception: null,
                messageTemplate: new MessageTemplate("Test", new List<MessageTemplateToken>()),
                properties: new List<LogEventProperty>()
            );
            var propertyFactory = new LogEventPropertyFactory();

            // Act
            enricher.Enrich(logEvent, propertyFactory);

            // Assert
            Assert.True(logEvent.Properties.ContainsKey("Workstation Machine"));
            Assert.Equal(Environment.MachineName, logEvent.Properties["Workstation Machine"].ToString().Trim('"'));
        }

        private class LogEventPropertyFactory : ILogEventPropertyFactory
        {
            public LogEventProperty CreateProperty(string name, object value, bool destructureObjects = false)
            {
                return new LogEventProperty(name, new ScalarValue(value));
            }
        }
    }
}
