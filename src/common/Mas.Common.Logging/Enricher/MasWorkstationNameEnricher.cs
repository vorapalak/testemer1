using Mas.Common.Guard;
using Serilog.Core;
using Serilog.Events;

namespace Mas.Common.Logging.Enricher
{
    /// <summary>
    /// Enricher for Serilog that adds the workstation (machine) name to log events.
    /// </summary>
    public class MasWorkstationNameEnricher : ILogEventEnricher
    {
        private readonly string _machineName;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasWorkstationNameEnricher"/> class.
        /// </summary>
        public MasWorkstationNameEnricher()
        {
            _machineName = Environment.MachineName;
        }

        /// <summary>
        /// Enriches the log event with the workstation machine name property.
        /// </summary>
        /// <param name="logEvent">The log event to enrich.</param>
        /// <param name="propertyFactory">The property factory to use for creating log event properties.</param>
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            Verify.If.Null(propertyFactory);
            Verify.If.Null(logEvent);

            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Workstation Machine", _machineName));
        }
    }
}
