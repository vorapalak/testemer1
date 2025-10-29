using Mas.Common.Guard;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Serilog.Events;
using Serilog.Sinks.ApplicationInsights.TelemetryConverters;

namespace Mas.Common.Logging
{
    /// <summary>
    /// Converts Serilog <see cref="LogEvent"/> instances into Application Insights telemetry items.
    /// </summary>
    [CLSCompliant(false)]
    public class MasTelemetryConvertor : TelemetryConverterBase
    {
        /// <summary>
        /// Converts a <see cref="LogEvent"/> to one or more Application Insights <see cref="ITelemetry"/> items.
        /// </summary>
        /// <param name="logEvent">The Serilog log event to convert.</param>
        /// <param name="formatProvider">The format provider to use for message formatting.</param>
        /// <returns>An enumerable of <see cref="ITelemetry"/> items representing the log event.</returns>
        public override IEnumerable<ITelemetry> Convert(LogEvent logEvent, IFormatProvider formatProvider)
        {
            var telemetryItems = ConvertLogEventToTelemetry(logEvent, formatProvider);
            return telemetryItems;
        }

        /// <summary>
        /// Forwards properties from a <see cref="LogEvent"/> to the telemetry's property bag.
        /// </summary>
        /// <param name="logEvent">The Serilog log event containing properties.</param>
        /// <param name="telemetryProperties">The telemetry item supporting properties.</param>
        /// <param name="formatProvider">The format provider to use for property formatting.</param>
        public override void ForwardPropertiesToTelemetryProperties(LogEvent logEvent, ISupportProperties telemetryProperties, IFormatProvider formatProvider)
        {
            Verify.If.Null(logEvent);
            Verify.If.Null(telemetryProperties);

            foreach (var property in logEvent.Properties)
            {
                telemetryProperties.Properties[property.Key] = property.Value.ToString("", formatProvider);
            }
        }

        /// <summary>
        /// Converts a <see cref="LogEvent"/> to a specific <see cref="ITelemetry"/> type based on its content.
        /// </summary>
        /// <param name="logEvent">The log event to convert.</param>
        /// <param name="formatProvider">The format provider for message formatting.</param>
        /// <returns>An enumerable containing a single <see cref="ITelemetry"/> item.</returns>
        private IEnumerable<ITelemetry> ConvertLogEventToTelemetry(LogEvent logEvent, IFormatProvider formatProvider)
        {
            ITelemetry telemetry;

            if (logEvent.Exception != null)
            {
                telemetry = CreateExceptionTelemetry(logEvent, formatProvider);
            }
            else if (logEvent.Level == LogEventLevel.Information && logEvent.Properties.ContainsKey("EventName"))
            {
                telemetry = CreateEventTelemetry(logEvent, "", formatProvider);
            }
            else
            {
                telemetry = CreateTraceTelemetry(logEvent, formatProvider);
            }

            if (telemetry is ISupportProperties telemetryWithProps)
            {
                ForwardPropertiesToTelemetryProperties(logEvent, telemetryWithProps, formatProvider);
            }

            yield return telemetry;
        }

        /// <summary>
        /// Creates an <see cref="ExceptionTelemetry"/> from a <see cref="LogEvent"/> containing an exception.
        /// </summary>
        /// <param name="logEvent">The log event with an exception.</param>
        /// <param name="formatProvider">The format provider for message formatting.</param>
        /// <returns>An <see cref="ExceptionTelemetry"/> instance.</returns>
        private ExceptionTelemetry CreateExceptionTelemetry(LogEvent logEvent, IFormatProvider formatProvider)
        {
            var exceptionTelemetry = new ExceptionTelemetry(logEvent.Exception)
            {
                Message = logEvent.RenderMessage(formatProvider),
                SeverityLevel = MapToSeverityLevel(logEvent.Level),
                Timestamp = logEvent.Timestamp.UtcDateTime
            };

            return exceptionTelemetry;
        }

        /// <summary>
        /// Creates an <see cref="EventTelemetry"/> from a <see cref="LogEvent"/> with an "EventName" property.
        /// </summary>
        /// <param name="logEvent">The log event containing the event name.</param>
        /// <param name="format">The format string for the event name.</param>
        /// <param name="formatProvider">The format provider for event name formatting.</param>
        /// <returns>An <see cref="EventTelemetry"/> instance.</returns>
        private EventTelemetry CreateEventTelemetry(LogEvent logEvent, string? format, IFormatProvider formatProvider)
        {
            var eventName = logEvent.Properties["EventName"].ToString(format, formatProvider).Trim('"'); // Remove surrounding quotes
            var eventTelemetry = new EventTelemetry(eventName)
            {
                Timestamp = logEvent.Timestamp.UtcDateTime
            };

            return eventTelemetry;
        }

        /// <summary>
        /// Creates a <see cref="TraceTelemetry"/> from a <see cref="LogEvent"/> that is not an exception, event, or request.
        /// </summary>
        /// <param name="logEvent">The log event to convert.</param>
        /// <param name="formatProvider">The format provider for message formatting.</param>
        /// <returns>A <see cref="TraceTelemetry"/> instance.</returns>
        private TraceTelemetry CreateTraceTelemetry(LogEvent logEvent, IFormatProvider formatProvider)
        {
            var traceTelemetry = new TraceTelemetry
            {
                Message = logEvent.RenderMessage(formatProvider),
                SeverityLevel = MapToSeverityLevel(logEvent.Level),
                Timestamp = logEvent.Timestamp.UtcDateTime
            };

            return traceTelemetry;
        }

        /// <summary>
        /// Maps a Serilog <see cref="LogEventLevel"/> to an Application Insights <see cref="SeverityLevel"/>.
        /// </summary>
        /// <param name="level">The Serilog log event level.</param>
        /// <returns>The corresponding Application Insights severity level, or null if not mapped.</returns>
        private static SeverityLevel? MapToSeverityLevel(LogEventLevel level) => level switch
        {
            LogEventLevel.Verbose => SeverityLevel.Verbose,
            LogEventLevel.Debug => SeverityLevel.Verbose,
            LogEventLevel.Information => SeverityLevel.Information,
            LogEventLevel.Warning => SeverityLevel.Warning,
            LogEventLevel.Error => SeverityLevel.Error,
            LogEventLevel.Fatal => SeverityLevel.Critical,
            _ => null
        };
    }
}
