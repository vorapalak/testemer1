using Mas.Common.Guard.Extensions;
using Mas.Common.Guard.Interface;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Mas.Common.Guard
{
    /// <summary>
    /// Provides extension methods for verifying arguments and throwing exceptions when validation fails.
    /// </summary>
    public static class VerifyExtensions
    {
        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> if the argument is null or its default value.
        /// </summary>
        /// <typeparam name="T">The type of the argument.</typeparam>
        /// <param name="verifyClause">The verification clause.</param>
        /// <param name="argument">The argument to check.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="message">The exception message.</param>
        /// <returns>The validated argument.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the argument is null or its default value.</exception>
        public static T Null<T>(this IVerify verifyClause, [NotNull] T? argument,
                    [CallerArgumentExpression(nameof(argument))] string? parameterName = null, string? message = null)
        {
            if (argument is null)
            {
                if (string.IsNullOrEmpty(message))
                {
                    ThrowHelper.ThrowArgumentNullException(parameterName);
                }
                ThrowHelper.ThrowArgumentNullException(parameterName, message);
            }

            if (EqualityComparer<T>.Default.Equals(argument, default))
            {
                if (string.IsNullOrEmpty(message))
                {
                    ThrowHelper.ThrowArgumentNullException(parameterName);
                }
                ThrowHelper.ThrowArgumentNullException(parameterName, message);
            }
            return argument!;
        }

        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> if the string argument is null, or an <see cref="ArgumentException"/> if it is empty.
        /// </summary>
        /// <param name="verifyClause">The verification clause.</param>
        /// <param name="argument">The string argument to check.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="message">The exception message.</param>
        /// <returns>The validated string argument.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the argument is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the argument is empty.</exception>
        public static string NullOrEmpty(this IVerify verifyClause, [NotNull] string? argument,
                    [CallerArgumentExpression(nameof(argument))] string? parameterName = null, string? message = null)
        {
            Verify.If.Null(argument, parameterName, message);

            if (argument == string.Empty)
            {
                ThrowHelper.ThrowArgumentException(message ?? $"Required input {nameof(parameterName)} was empty.", parameterName);
            }
            return argument;
        }

        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> if the enumerable argument is null, or an <see cref="ArgumentException"/> if it is empty.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the enumerable.</typeparam>
        /// <param name="verifyClause">The verification clause.</param>
        /// <param name="argument">The enumerable argument to check.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="message">The exception message.</param>
        /// <returns>The validated enumerable argument.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the argument is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the argument is empty.</exception>
        public static IEnumerable<T> NullOrEmpty<T>(this IVerify verifyClause,
                    [NotNull] IEnumerable<T>? argument, [CallerArgumentExpression(nameof(argument))] string? parameterName = null, string? message = null)
        {
            Verify.If.Null(argument, parameterName, message);
            if (argument is Array and { Length: 0 }
                        || argument.TryGetNonEnumeratedCount(out var count) && count == 0
                        || !argument.Any())
            {
                ThrowHelper.ThrowArgumentException(message ?? $"Required input {nameof(parameterName)} was empty.", parameterName);
            }
            return argument;
        }

        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> if the string argument is null or empty, or an <see cref="ArgumentException"/> if it is whitespace.
        /// </summary>
        /// <param name="verifyClause">The verification clause.</param>
        /// <param name="argument">The string argument to check.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="message">The exception message.</param>
        /// <returns>The validated string argument.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the argument is null or empty.</exception>
        /// <exception cref="ArgumentException">Thrown if the argument is whitespace.</exception>
        public static string NullOrWhitespace(this IVerify verifyClause,
                    [NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? parameterName = null, string? message = null)
        {
            Verify.If.NullOrEmpty(argument, parameterName, message);

            if (string.IsNullOrWhiteSpace(argument))
            {
                ThrowHelper.ThrowArgumentException(message ?? $"Required input {nameof(parameterName)} was empty.", parameterName);
            }
            return argument;
        }

        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> if all public instance properties of a reference type are null or empty.
        /// </summary>
        /// <typeparam name="T">The type of the argument.</typeparam>
        /// <param name="argument">The argument to check.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="message">The exception message.</param>
        /// <exception cref="ArgumentNullException">Thrown if all properties are null or empty.</exception>
        public static void ReferenceTypeIsNull<T>(T argument, string? parameterName = null, string? message = null)
        {
            // If the object is a reference type, inspect its properties
            if (!typeof(T).IsValueType)
            {
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                bool allNull = properties
                    .Where(p => p.GetIndexParameters().Length == 0 && p.CanRead)
                    .All(p =>
                    {
                        var value = p.GetValue(argument);
                        if (value == null || (value is string str && string.IsNullOrEmpty(str)))
                        {
                            return true;
                        }

                        if (value is System.Collections.IEnumerable enumerable && !(value is string))
                        {
                            return !enumerable.Cast<object>().Any();
                        }

                        return false;
                    });

                // If all properties are null or empty, throw an exception
                if (allNull && properties.Length > 0)
                {
                    ThrowHelper.ThrowArgumentNullException(parameterName, message ?? $"All properties of '{parameterName}' are null.");
                }
            }
        }
    }
}
