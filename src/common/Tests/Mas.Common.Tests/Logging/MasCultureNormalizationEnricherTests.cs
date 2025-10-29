using Mas.Common.Logging.Enricher;
using Moq;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;
using System.Globalization;

namespace Mas.Common.Tests.Logging
{
    public class MasCultureNormalizationEnricherTests
    {
        [Fact]
        public void Enrich_NormalizesDecimalWithInvariantCulture()
        {
            // Arrange
            var propertyFactory = new Mock<ILogEventPropertyFactory>();
            var logEvent = new LogEvent(
                DateTimeOffset.Now,
                LogEventLevel.Information,
                null,
                new MessageTemplate("Test", new List<MessageTemplateToken>()),
                new List<LogEventProperty>
                {
                    new LogEventProperty("Amount", new ScalarValue(1234.56m))
                }
            );

            propertyFactory.Setup(f => f.CreateProperty(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<bool>()))
                .Returns<string, object, bool>((name, value, flag) => new LogEventProperty(name, new ScalarValue(value)));

            var enricher = new MasCultureNormalizationEnricher(null);

            // Act
            enricher.Enrich(logEvent, propertyFactory.Object);

            // Assert
            Assert.Equal("1234.56", logEvent.Properties["Amount"].ToString().Trim('"'));
        }

        [Fact]
        public void Enrich_NormalizesDecimalWithGermanCulture()
        {
            // Arrange
            var propertyFactory = new Mock<ILogEventPropertyFactory>();
            var logEvent = new LogEvent(
                DateTimeOffset.Now,
                LogEventLevel.Information,
                null,
                new MessageTemplate("Test", new List<MessageTemplateToken>()),
                new List<LogEventProperty>
                {
                    new LogEventProperty("Amount", new ScalarValue(1234.56m))
                }
            );

            propertyFactory.Setup(f => f.CreateProperty(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<bool>()))
                .Returns<string, object, bool>((name, value, flag) => new LogEventProperty(name, new ScalarValue(value)));

            var germanCulture = new CultureInfo("de-DE");
            var enricher = new MasCultureNormalizationEnricher(germanCulture);

            // Act
            enricher.Enrich(logEvent, propertyFactory.Object);

            // Assert
            Assert.Equal("1234,56", logEvent.Properties["Amount"].ToString().Trim('"'));
        }

        [Fact]
        public void Enrich_DoesNotChangeNonFormattableScalar()
        {
            // Arrange
            var propertyFactory = new Mock<ILogEventPropertyFactory>();
            var logEvent = new LogEvent(
                DateTimeOffset.Now,
                LogEventLevel.Information,
                null,
                new MessageTemplate("Test", new List<MessageTemplateToken>()),
                new List<LogEventProperty>
                {
                    new LogEventProperty("Name", new ScalarValue("TestName"))
                }
            );
            var enricher = new MasCultureNormalizationEnricher(CultureInfo.InvariantCulture);

            // Act
            enricher.Enrich(logEvent, propertyFactory.Object);

            // Assert
            Assert.Equal("TestName", logEvent.Properties["Name"].ToString().Trim('"'));
        }

        [Fact]
        public void Enrich_ThrowsOnNullLogEvent()
        {
            // Arrange
            var propertyFactory = new Mock<ILogEventPropertyFactory>();
            var enricher = new MasCultureNormalizationEnricher(CultureInfo.InvariantCulture);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => enricher.Enrich(null, propertyFactory.Object));
        }

        [Fact]
        public void Enrich_ThrowsOnNullPropertyFactory()
        {
            // Arrange
            var logEvent = new LogEvent(
                DateTimeOffset.Now,
                LogEventLevel.Information,
                null,
                new MessageTemplate("Test", new List<MessageTemplateToken>()),
                new List<LogEventProperty>()
            );
            var enricher = new MasCultureNormalizationEnricher(CultureInfo.InvariantCulture);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => enricher.Enrich(logEvent, null));
        }
    }
}
