using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using MongoDB.Driver;
using System.Data;

namespace Mas.Common.Database.Client
{
    /// <summary>
    /// Represents a MongoDB client connection, implementing <see cref="IDbClientConnection"/>.
    /// </summary>
    public class MongoDbClientConnection : IDbClientConnection
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MongoDbClientConnection"/> class using the specified client factory.
        /// </summary>
        /// <param name="clientFactory">The database client factory used to create the MongoDB client.</param>
        public MongoDbClientConnection(IDbClientFactory clientFactory)
        {
            Verify.If.Null(clientFactory, nameof(clientFactory), "Client factory cannot be empty.");
            Client = clientFactory.CreateClient();
        }

        /// <summary>
        /// Gets or sets the underlying <see cref="IMongoClient"/> instance.
        /// </summary>
        public IMongoClient Client { get; set; }

        /// <inheritdoc />
        public IDbConnection GetConnection => throw new NotImplementedException();

        /// <inheritdoc />
        public void CloseConnection()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public Task CloseConnectionAsync()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public void OpenConnection()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public Task OpenConnectionAsync()
        {
            throw new NotImplementedException();
        }
    }
}
