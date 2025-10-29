using Microsoft.ApplicationInsights.AspNetCore;
using Microsoft.ApplicationInsights.Extensibility;

namespace Mas.Common.Logging.Processor
{
    [CLSCompliant(false)]
    public class StaticFileTelemetryProcessorFactory : ITelemetryProcessorFactory
    {
        public ITelemetryProcessor Create(ITelemetryProcessor nextProcessor)
        {
            return new StaticFileTelemetryProcessor(nextProcessor);
        }
    }
}
