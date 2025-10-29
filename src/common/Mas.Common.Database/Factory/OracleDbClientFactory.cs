using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Command;
using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using MongoDB.Driver;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Mas.Common.Database.Factory
{
    /// <summary>
    /// Provides a factory for creating Oracle database connections and commands.
    /// </summary>
    public class OracleDbClientFactory : IDbClientFactory
    {
        /// <summary>
        /// The database configuration used to create MongoDB clients.
        /// </summary>
        private readonly IDbConfiguration _dbConfiguration;

        /// <summary>
        /// Gets the database configuration instance.
        /// </summary>
        public IDbConfiguration GetDbConfiguration => _dbConfiguration;

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleDbClientFactory"/> class.
        /// </summary>
        /// <param name="dbConfiguration">The database configuration to use for client creation.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="dbConfiguration"/> is null.</exception>
        public OracleDbClientFactory(IDbConfiguration dbConfiguration)
        {
            _dbConfiguration = Verify.If.Null(dbConfiguration, nameof(dbConfiguration), "Database configuration cannot be empty.");
        }

        /// <inheritdoc/>
        public IDbConnection CreateConnection()
        {
            var connectionString = Verify.If.NullOrEmpty(_dbConfiguration.ConnectionString,
                                nameof(_dbConfiguration.ConnectionString), "ConnectionString cannot be empty.");
            return new OracleConnection(connectionString);
        }

        /// <inheritdoc/>
        public IMongoClient CreateClient()
        {
            throw new NotImplementedException("OracleDbClientFactory does not implement IMongoClient");
        }

        /// <inheritdoc/>
        public IDataCommand CreateCommand(string? commandText = null, IDbConnection? dbConnection = null)
        {
            return new OracleDataCommand(commandText, dbConnection);
        }
    }
}
