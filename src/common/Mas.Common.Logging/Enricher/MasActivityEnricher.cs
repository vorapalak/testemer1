using Mas.Common.Guard;
using Serilog.Core;
using Serilog.Events;
using System.Diagnostics;
using System.Globalization;

namespace Mas.Common.Logging.Enricher
{
    /// <summary>
    /// Enriches Serilog log events with details from the current <see cref="Activity"/>.
    /// Adds properties such as OperationId, TraceId, ParentId, Operation Name, Activity Name, Start Time, Duration, Status, and Source.
    /// </summary>
    public class MasActivityEnricher : ILogEventEnricher
    {
        /// <summary>
        /// Enriches the specified <paramref name="logEvent"/> with activity-related properties if an <see cref="Activity"/> is present.
        /// </summary>
        /// <param name="logEvent">The log event to enrich.</param>
        /// <param name="propertyFactory">The property factory used to create log event properties.</param>
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            Verify.If.Null(propertyFactory);
            Verify.If.Null(logEvent);

            var activity = Activity.Current;

            if (activity is null)
            {
                return;
            }
            var operationId = activity.Id ?? Guid.NewGuid().ToString();

            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("OperationId", operationId));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("TraceId", activity.TraceId.ToString()));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("ParentId", activity.ParentSpanId.ToString()));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("OperationName", activity.OperationName));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("ActivityName", activity.DisplayName));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("ActivityStartTime", activity.StartTimeUtc.ToString(CultureInfo.InvariantCulture)));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("ActivityDuration", activity.Duration.ToString()));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("ActivityStatus", activity.Status.ToString()));
            logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("ActivitySource", activity.Source.ToString()));
        }
    }
}
