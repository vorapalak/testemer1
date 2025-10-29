using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using MongoDB.Driver;
using System.Data;

namespace Mas.Common.Database.Factory
{
    /// <summary>
    /// Provides a factory for creating MongoDb database connections and commands.
    /// </summary>
    public class MongoDbClientFactory : IDbClientFactory
    {
        /// <summary>
        /// The domain suffix used for MongoDB Cosmos DB endpoints.
        /// </summary>
        private const string _domain = ".mongo.cosmos.azure.com";
        /// <summary>
        /// The database configuration used to create MongoDB clients.
        /// </summary>
        private readonly IDbConfiguration _dbConfiguration;

        /// <summary>
        /// Gets the database configuration instance.
        /// </summary>
        public IDbConfiguration GetDbConfiguration => _dbConfiguration;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoDbClientFactory"/> class.
        /// </summary>
        /// <param name="dbConfiguration">The database configuration to use for client creation.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="dbConfiguration"/> is null.</exception>
        public MongoDbClientFactory(IDbConfiguration dbConfiguration)
        {
            _dbConfiguration = Verify.If.Null(dbConfiguration, nameof(dbConfiguration), "Database configuration cannot be empty.");
        }

        /// <inheritdoc/>
        public IDbConnection CreateConnection()
        {
            throw new NotImplementedException("MongoDbClientFactory does not implement IDbConnection");
        }

        /// <inheritdoc/>
        public IMongoClient CreateClient()
        {
            var connectionString = Verify.If.Null(_dbConfiguration.ConnectionString,
                                nameof(_dbConfiguration.ConnectionString), "ConnectionString cannot be null.");
            return GetMongoClient(connectionString);
        }

        private MongoClient GetMongoClient(string connectionString)
        {
            MongoClientSettings settings;

            if (connectionString != string.Empty)
            {
                settings = FromConnectionString(connectionString);
            }
            else
            {
                var user = Verify.If.NullOrEmpty(_dbConfiguration.UserName, nameof(_dbConfiguration.UserName), "UserName cannot be empty.");
                var secret = Verify.If.NullOrEmpty(_dbConfiguration.Secret, nameof(_dbConfiguration.Secret), "Secret cannot be empty.");
                var host = Verify.If.NullOrEmpty(_dbConfiguration.Host, nameof(_dbConfiguration.Host), "Host cannot be empty.");

                string mongoDbEndpoint = $"mongodb://{user}:{secret}@{host}{_domain}:10255/?ssl=true";
                settings = FromConnectionString(mongoDbEndpoint);
            }
            return new MongoClient(settings);
        }

        static MongoClientSettings FromConnectionString(string connectionString)
        {
            return MongoClientSettings.FromUrl(new MongoUrl(connectionString));
        }

        /// <inheritdoc/>
        public IDataCommand CreateCommand(string? commandText = null, IDbConnection? dbConnection = null)
        {
            throw new NotImplementedException("MongoDbClientFactory does not implement IDataCommand");
        }
    }
}
