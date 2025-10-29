using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.ApplicationInsights.Extensibility;

namespace Mas.Common.Logging.Processor
{
    [CLSCompliant(false)]
    public class StaticFileTelemetryProcessor : ITelemetryProcessor
    {
        // file extensions to exclude
        private static readonly string[] _excludedExtensions = new[] { ".json", ".html", ".css", ".js" };
        private readonly ITelemetryProcessor _next;

        /// <summary>
        /// Initializes a new instance of <see cref="DiracTelemetryProcessor"/>
        /// </summary>
        /// <param name="nextProcessor">telemetry object</param>
        public StaticFileTelemetryProcessor(ITelemetryProcessor next)
        {
            _next = next;
        }

        /// <summary>
        /// Process incoming trace telemetry
        /// </summary>
        /// <param name="item">telemetry item</param>
        public void Process(ITelemetry item)
        {
            if (item is RequestTelemetry request && _excludedExtensions.Any(ext => request.Url.AbsolutePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            _next.Process(item);
        }
    }
}
