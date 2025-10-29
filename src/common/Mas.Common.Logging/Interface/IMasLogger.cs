using Serilog;
using Serilog.Events;

namespace Mas.Common.Logging
{
    /// <summary>
    /// Defines a contract for logging informational, warning, and error messages with optional properties.
    /// Provides access to the underlying Serilog logger and a correlation identifier for tracing.
    /// </summary>
    public interface IMasLogger
    {
        /// <summary>
        /// Logs an informational message with optional property values.
        /// </summary>
        /// <param name="logLevel">The level of the event.</param>
        /// <param name="message">The message to log.</param>
        void Write(LogEventLevel logLevel, string message);

        /// <summary>
        /// Logs an informational message with optional property values.
        /// </summary>
        /// <param name="logLevel">The level of the event.</param>
        /// <param name="message">The message to log.</param>
        /// <param name="propertyValues">Optional property values to include with the log entry.</param>
        void Write(LogEventLevel logLevel, string message, params object?[]? propertyValues);

        /// <summary>
        /// Logs an error message with optional property values.
        /// </summary>
        /// <param name="logLevel">The level of the event.</param>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to log.</param>
        /// <param name="propertyValues">Optional property values to include with the log entry.</param>
        void Write(LogEventLevel logLevel, Exception? exception, string message, params object?[]? propertyValues);

        /// <summary>
        /// Logs a custom event with optional string properties and numeric metrics.
        /// </summary>
        /// <param name="logLevel">The level of the event.</param>
        /// <param name="eventName">The name of the event to log.</param>
        /// <param name="properties">Optional key-value pairs of string properties to include with the event.</param>
        /// <param name="metrics">Optional key-value pairs of numeric metrics to include with the event.</param>
        void Write(LogEventLevel logLevel, string eventName, Dictionary<string, string>? properties, Dictionary<string, double>? metrics = null);
    }

    /// <summary>
    /// A generic interface for logging where the context name is derived from the specified
    /// <typeparamref name="TContext"/> type name.
    /// Generally used to enable activation of a named <see cref="ILogger"/> from dependency injection.
    /// </summary>
    /// <typeparam name="TContext">The type whose name is used for the logger context name.</typeparam>
    public interface IMasLogger<TContext> : IMasLogger
    {
        /*...*/
    }
}
