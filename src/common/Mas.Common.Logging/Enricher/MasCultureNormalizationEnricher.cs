using Mas.Common.Guard;
using Serilog.Core;
using Serilog.Events;
using System.Globalization;

namespace Mas.Common.Logging.Enricher
{
    /// <summary>
    /// Enricher that normalizes scalar log event properties using a specified culture.
    /// </summary>
    public class MasCultureNormalizationEnricher : ILogEventEnricher
    {
        /// <summary>
        /// The format provider used for culture-specific formatting.
        /// </summary>
        private readonly IFormatProvider _formatProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasCultureNormalizationEnricher"/> class.
        /// </summary>
        /// <param name="formatProvider">The format provider to use for normalization. If null, <see cref="CultureInfo.InvariantCulture"/> is used.</param>
        public MasCultureNormalizationEnricher(IFormatProvider formatProvider)
        {
            _formatProvider = formatProvider ?? CultureInfo.InvariantCulture;
        }

        /// <summary>
        /// Enriches the log event by normalizing scalar properties using the specified culture.
        /// </summary>
        /// <param name="logEvent">The log event to enrich.</param>
        /// <param name="propertyFactory">The property factory used to create new properties.</param>
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            Verify.If.Null(propertyFactory);
            Verify.If.Null(logEvent);

            foreach (var prop in logEvent.Properties.Keys.ToList())
            {
                if (logEvent.Properties[prop] is ScalarValue scalar && scalar.Value is IFormattable formattable)
                {
                    // Force culture-specific formatting
                    var normalized = formattable.ToString(null, _formatProvider);
                    logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty(prop, normalized));
                }
            }
        }
    }
}
