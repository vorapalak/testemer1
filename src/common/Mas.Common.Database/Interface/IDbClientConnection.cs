using System.Data;

namespace Mas.Common.Database.Interface
{
    /// <summary>
    /// Represents a database client connection abstraction, providing methods to open and close connections synchronously and asynchronously.
    /// </summary>
    public interface IDbClientConnection
    {
        /// <summary>
        /// Gets the underlying <see cref="IDbConnection"/> instance.
        /// </summary>
        IDbConnection GetConnection { get; }

        /// <summary>
        /// Opens the database connection.
        /// </summary>
        void OpenConnection();

        /// <summary>
        /// Closes the database connection.
        /// </summary>
        void CloseConnection();

        /// <summary>
        /// Asynchronously opens the database connection.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task OpenConnectionAsync();

        /// <summary>
        /// Asynchronously closes the database connection.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task CloseConnectionAsync();
    }
}
