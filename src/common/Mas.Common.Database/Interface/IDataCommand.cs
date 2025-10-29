using System.Data;
using System.Data.Common;

namespace Mas.Common.Database.Interface
{
    /// <summary>
    /// Represents a database command that can be executed asynchronously.
    /// </summary>
    public interface IDataCommand : IDisposable
    {
        /// <summary>
        /// Gets or sets the type of the command (e.g., Text, StoredProcedure).
        /// </summary>
        CommandType CommandType { get; set; }

        /// <summary>
        /// Gets the collection of parameters for the command.
        /// </summary>
        DbParameterCollection Parameters { get; }

        /// <summary>
        /// Executes the command asynchronously and returns a data reader.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="DbDataReader"/> result.</returns>
        Task<DbDataReader> ExecuteReaderAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Executes the command asynchronously and returns the number of rows affected.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, with an integer result.</returns>
        Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Executes the command asynchronously and returns the first column of the first row in the result set.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, with an object result.</returns>
        Task<object?> ExecuteScalarAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the value of the specified parameter and converts it to the specified type.
        /// </summary>
        /// <typeparam name="T">The type to convert the parameter value to.</typeparam>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <returns>The value of the parameter converted to type <typeparamref name="T"/>.</returns>
        T GetParameterValue<T>(string parameterName);

        /// <summary>
        /// Gets the value of the specified parameter.
        /// </summary>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <returns>The value of the parameter as an object.</returns>
        object GetParameterValue(string parameterName);
    }
}
