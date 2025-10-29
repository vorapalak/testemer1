using Serilog.Events;

namespace Mas.Common.Logging.Extensions
{
    /// <summary>
    /// Provides extension methods for logging informational, warning, error messages, and custom events using <see cref="IMasLogger"/>.
    /// </summary>
    public static class LoggerExtensions
    {
        /// <summary>
        /// Logs an informational message.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The message to log.</param>
        public static void LogInformation(this IMasLogger logger, string message)
        {
            logger?.Write(LogEventLevel.Information, message);
        }

        /// <summary>
        /// Logs an informational message with optional property values.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The message to log.</param>
        /// <param name="propertyValues">Optional property values to include with the log entry.</param>
        public static void LogInformation(this IMasLogger logger, string message, params object?[]? propertyValues)
        {
            logger?.Write(LogEventLevel.Information, message, propertyValues);
        }

        /// <summary>
        /// Logs an error message.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The message to log.</param>
        public static void LogError(this IMasLogger logger, string message)
        {
            logger?.Write(LogEventLevel.Error, message);
        }

        /// <summary>
        /// Logs an error message with optional property values.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The message to log.</param>
        /// <param name="propertyValues">Optional property values to include with the log entry.</param>
        public static void LogError(this IMasLogger logger, string message, params object?[]? propertyValues)
        {
            logger?.Write(LogEventLevel.Error, message, propertyValues);
        }

        /// <summary>
        /// Logs an error message with an exception and optional property values.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to log.</param>
        /// <param name="propertyValues">Optional property values to include with the log entry.</param>
        public static void LogError(this IMasLogger logger, Exception? exception, string message, params object?[]? propertyValues)
        {
            logger?.Write(LogEventLevel.Error, exception, message, propertyValues);
        }

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The message to log.</param>
        public static void LogWarning(this IMasLogger logger, string message)
        {
            logger?.Write(LogEventLevel.Warning, message);
        }

        /// <summary>
        /// Logs a warning message with optional property values.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The message to log.</param>
        /// <param name="propertyValues">Optional property values to include with the log entry.</param>
        public static void LogWarning(this IMasLogger logger, string message, params object?[]? propertyValues)
        {
            logger?.Write(LogEventLevel.Warning, message, propertyValues);
        }

        /// <summary>
        /// Logs a custom event with optional string properties and numeric metrics.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="eventName">The name of the event to log.</param>
        /// <param name="properties">Optional key-value pairs of string properties to include with the event.</param>
        /// <param name="metrics">Optional key-value pairs of numeric metrics to include with the event.</param>
        public static void LogEvent(this IMasLogger logger, string eventName, Dictionary<string, string>? properties = default, Dictionary<string, double>? metrics = default)
        {
            logger?.Write(LogEventLevel.Information, eventName, properties, metrics);
        }
    }
}
