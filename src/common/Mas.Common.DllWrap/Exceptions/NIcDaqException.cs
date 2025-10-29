namespace Mas.Common.DllWrap.Exceptions
{
    /// <summary>
    /// Exception class for National Instruments (NI) related errors.
    /// </summary>
    public class NIcDaqException : Exception
    {
        /// <summary>
        /// Gets or sets the custom exception message.
        /// </summary>
        public string ExceptionMessage { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="NIcDaqException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public NIcDaqException(string message) : base(message)
        {
            ExceptionMessage = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NIcDaqException"/> class with a specified error message and a reference to the inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public NIcDaqException(string message, Exception innerException) : base(message, innerException)
        {
            ExceptionMessage = message;
        }

        /// <summary>
        /// Returns a string representation of the current exception.
        /// </summary>
        /// <returns>A string that represents the current exception.</returns>
        public override string ToString()
        {
            return ExceptionMessage;
        }
    }
}
