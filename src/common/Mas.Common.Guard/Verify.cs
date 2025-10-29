using Mas.Common.Guard.Interface;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Common.Guard
{
    /// <summary>
    /// Provides a singleton instance for performing verification operations.
    /// </summary>
    public class Verify : IVerify
    {
        /// <summary>
        /// Gets the singleton instance of the <see cref="Verify"/> class.
        /// Use this property to access verification methods via the <see cref="IVerify"/> interface.
        /// </summary>
        public static IVerify If { get; } = new Verify();

        /// <summary>
        /// Prevents external instantiation of the <see cref="Verify"/> class.
        /// </summary>
        private Verify() { }
    }


    /// <summary>
    /// Attribute that allows capturing the expression passed to a method parameter.
    /// Used for diagnostics and error reporting to provide the original argument expression.
    /// </summary>
    [ExcludeFromCodeCoverage(Justification = "Attributes are metadata, not services")]
    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
    internal sealed class CallerArgumentExpressionAttribute : Attribute
    {
        public CallerArgumentExpressionAttribute(string parameterName)
        {
            ParameterName = parameterName;
        }

        public string ParameterName { get; }
    }
}
