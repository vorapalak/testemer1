namespace Mas.Common.Configuration.Interface
{
    /// <summary>
    /// Specifies the contract for a Telemetry settings.
    /// </summary>
    public interface ITelemetrySettings
    {
        /// <summary>
        /// Gets or Sets the list of Request types for filter.
        /// </summary>
        public string[] Request { get; set; }
        /// <summary>
        /// Gets or Sets the list of Trace types for filter.
        /// </summary>
        public string[] Trace { get; set; }
        /// <summary>
        /// Gets or Sets the list of Dependency types for filter.
        /// </summary>
        public string[] Dependency { get; set; }
    }
}
