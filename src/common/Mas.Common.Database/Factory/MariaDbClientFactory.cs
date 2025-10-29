using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Command;
using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using MongoDB.Driver;
using MySqlConnector;
using System.Data;

namespace Mas.Common.Database.Factory
{
    /// <summary>
    /// Provides a factory for creating MariaDB database connections and commands.
    /// </summary>
    [CLSCompliant(false)]
    public class MariaDbClientFactory : IDbClientFactory
    {
        private readonly IDbConfiguration _dbConfiguration;

        /// <inheritdoc/>
        public IDbConfiguration GetDbConfiguration => _dbConfiguration;

        /// <inheritdoc/>
        public MariaDbClientFactory(IDbConfiguration dbConfiguration)
        {
            _dbConfiguration = Verify.If.Null(dbConfiguration, nameof(dbConfiguration), "Database configuration cannot be empty.");
        }

        /// <inheritdoc/>
        public IDbConnection CreateConnection()
        {
            var connectionString = Verify.If.NullOrEmpty(_dbConfiguration.ConnectionString,
                                nameof(_dbConfiguration.ConnectionString), "ConnectionString cannot be empty.");
            return new MySqlConnection(connectionString);
        }

        /// <inheritdoc/>
        public IMongoClient CreateClient()
        {
            throw new NotImplementedException("MariaDbClientFactory does not implement IMongoClient");
        }

        /// <inheritdoc/>
        public IDataCommand CreateCommand(string? commandText = null, IDbConnection? dbConnection = null)
        {
            return new MySqlDataCommand(commandText, dbConnection);
        }
    }
}
