using Mas.Common.Configuration.Interface;
using MongoDB.Driver;
using System.Data;

namespace Mas.Common.Database.Interface
{
    /// <summary>
    /// Provides a factory interface for creating database clients, connections, and commands.
    /// </summary>
    public interface IDbClientFactory
    {
        /// <summary>
        /// Gets the database configuration.
        /// </summary>
        IDbConfiguration GetDbConfiguration { get; }

        /// <summary>
        /// Creates and returns a new database connection.
        /// </summary>
        /// <returns>An <see cref="IDbConnection"/> instance.</returns>
        IDbConnection CreateConnection();

        /// <summary>
        /// Creates and returns a new data command.
        /// </summary>
        /// <param name="commandText">The command text to execute (optional).</param>
        /// <param name="dbConnection">The database connection to associate with the command (optional).</param>
        /// <returns>An <see cref="IDataCommand"/> instance.</returns>
        IDataCommand CreateCommand(string? commandText = null, IDbConnection? dbConnection = null);

        /// <summary>
        /// Creates and returns a new MongoDB client.
        /// </summary>
        /// <returns>An <see cref="IMongoClient"/> instance.</returns>
        IMongoClient CreateClient();
    }
}
