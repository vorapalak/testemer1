using System.Diagnostics.CodeAnalysis;

namespace Mas.Common.Guard.Extensions
{
    /// <summary>
    /// Provides static helper methods for throwing common argument-related exceptions.
    /// These methods are intended to simplify and standardize exception throwing patterns,
    /// and to improve code readability and maintainability.
    /// </summary>
    public static class ThrowHelper
    {
        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> with the specified parameter name.
        /// </summary>
        /// <param name="paramName">The name of the parameter that caused the exception.</param>
        [DoesNotReturn]
        public static void ThrowArgumentNullException(string? paramName) => throw new ArgumentNullException(paramName);

        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> with the specified parameter name and message.
        /// </summary>
        /// <param name="paramName">The name of the parameter that caused the exception.</param>
        /// <param name="message">The message that describes the error.</param>
        [DoesNotReturn]
        public static void ThrowArgumentNullException(string? paramName, string? message) => throw new ArgumentNullException(paramName, message);

        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> with the specified parameter name and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="paramName">The name of the parameter that caused the exception.</param>
        /// <param name="exception">The exception that is the cause of the current exception.</param>
        [DoesNotReturn]
        public static void ThrowArgumentNullException(string? paramName, Exception? exception) => throw new ArgumentNullException(paramName, exception);

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> with the specified message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        [DoesNotReturn]
        public static void ThrowArgumentException(string? message) => throw new ArgumentException(message);

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> with the specified message and parameter name.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="paramName">The name of the parameter that caused the exception.</param>
        [DoesNotReturn]
        public static void ThrowArgumentException(string? message, string? paramName) => throw new ArgumentException(message, paramName);

        /// <summary>
        /// Throws an <see cref="ArgumentException"/> with the specified message and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="exception">The exception that is the cause of the current exception.</param>
        [DoesNotReturn]
        public static void ThrowArgumentException(string? message, Exception? exception) => throw new ArgumentException(message, exception);
    }
}
