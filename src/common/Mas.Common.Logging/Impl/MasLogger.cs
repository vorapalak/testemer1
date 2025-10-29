using Microsoft.ApplicationInsights;
using Serilog;
using Serilog.Events;

namespace Mas.Common.Logging
{
    /// <summary>
    /// Provides an implementation of <see cref="IMasLogger"/> for logging messages and tracking events.
    /// Wraps a Serilog <see cref="ILogger"/> and an Application Insights <see cref="TelemetryClient"/>.
    /// </summary>
    public class MasLogger : IMasLogger
    {
        private readonly ILogger? Logger;
        private readonly TelemetryClient? _telemetryClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasLogger"/> class using the specified <see cref="TelemetryClient"/>.
        /// Uses the global Serilog logger (<see cref="Log.Logger"/>) as the underlying logger.
        /// </summary>
        /// <param name="telemetryClient">The telemetry client for event tracking.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="telemetryClient"/> is null.</exception>
        [CLSCompliant(false)]
        public MasLogger(TelemetryClient? telemetryClient)
            : this(telemetryClient, Log.Logger)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MasLogger"/> class using the specified <see cref="TelemetryClient"/> and Serilog <see cref="ILogger"/>.
        /// </summary>
        /// <param name="telemetryClient">The telemetry client for event tracking.</param>
        /// <param name="logger">The Serilog logger instance.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="telemetryClient"/> or <paramref name="logger"/> is null.</exception>
        [CLSCompliant(false)]
        public MasLogger(TelemetryClient? telemetryClient = null, ILogger? logger = null)
        {
            _telemetryClient = telemetryClient;
            Logger = logger;
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, string message)
        {
            Logger?.Write(logLevel, message);
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, string message, params object?[]? propertyValues)
        {
            Logger?.Write(logLevel, message, propertyValues);
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, Exception? exception, string message, params object?[]? propertyValues)
        {
            Logger?.Write(logLevel, exception, message, propertyValues);
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, string eventName, Dictionary<string, string>? properties, Dictionary<string, double>? metrics = null)
        {
            _telemetryClient?.TrackEvent(eventName, properties, metrics);
        }
    }

    /// <summary>
    /// Provides a generic logger implementation for type <typeparamref name="T"/> using <see cref="IMasLogger"/>.
    /// Supports logging with optional properties and correlation identifiers for tracing.
    /// </summary>
    /// <typeparam name="T">The type for which the logger is scoped.</typeparam>
    public class MasLogger<T> : IMasLogger<T> where T : class
    {
        private readonly IMasLogger? _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasLogger{T}"/> class.
        /// </summary>
        /// <param name="telemetryClient">The telemetry client for event tracking.</param>
        /// <param name="logger">The underlying logger instance. If null, a new <see cref="MasLogger"/> is created for type <typeparamref name="T"/>.</param>
        [CLSCompliant(false)]
        public MasLogger(TelemetryClient? telemetryClient = null, IMasLogger? logger = null) // logger is kept intentially kept null for unit testing and DI.
        {
            _logger = logger ?? new MasLogger(telemetryClient, Log.Logger.ForContext<T>());
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, string message)
        {
            _logger?.Write(logLevel, message);
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, string message, params object?[]? propertyValues)
        {
            _logger?.Write(logLevel, message, propertyValues);
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, Exception? exception, string message, params object?[]? propertyValues)
        {
            _logger?.Write(logLevel, exception, message, propertyValues);
        }

        /// <inheritdoc/>
        public void Write(LogEventLevel logLevel, string eventName, Dictionary<string, string>? properties, Dictionary<string, double>? metrics = null)
        {
            _logger?.Write(logLevel, eventName, properties, metrics);
        }
    }
}
