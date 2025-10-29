using Mas.Common.Database.Client;
using Mas.Common.Database.Interface;
using MongoDB.Driver;
using Moq;

namespace Mas.Common.Tests.Database.Client
{
    public class MongoDbClientConnectionTests
    {
        private readonly Mock<IDbClientFactory> _mockDbClientFactory;
        // mock connection string for MongoDB to simulate a connection for unit testing purposes
        private const string connStr = $"mongodb://testUser:testPassword@.mongo.cosmos.azure.com:10255/?ssl=true";

        public MongoDbClientConnectionTests()
        {
            _mockDbClientFactory = new Mock<IDbClientFactory>();
        }

        [Fact]
        public void Constructor_SetsClient()
        {
            // Arrange
            _mockDbClientFactory.Setup(c => c.CreateClient()).Returns(() =>
            {
                return new MongoClient(connStr);
            });
            // Act
            var connection = new MongoDbClientConnection(_mockDbClientFactory.Object);

            // Assert
            Assert.NotNull(connection.Client);
            Assert.IsType<MongoClient>(connection.Client);
        }

        [Fact]
        public void GetConnection_ThrowsNotImplementedException()
        {
            _mockDbClientFactory.Setup(f => f.CreateClient()).Returns(() =>
            {
                return null!;
            });
            var connection = new MongoDbClientConnection(_mockDbClientFactory.Object);

            Assert.Throws<NotImplementedException>(() => { var _ = connection.GetConnection; });
        }

        [Fact]
        public void OpenConnection_ThrowsNotImplementedException()
        {
            _mockDbClientFactory.Setup(f => f.CreateClient()).Returns(() => null!);
            var connection = new MongoDbClientConnection(_mockDbClientFactory.Object);

            Assert.Throws<NotImplementedException>(() => connection.OpenConnection());
        }

        [Fact]
        public void CloseConnection_ThrowsNotImplementedException()
        {
            _mockDbClientFactory.Setup(f => f.CreateClient()).Returns(() => null!);
            var connection = new MongoDbClientConnection(_mockDbClientFactory.Object);

            Assert.Throws<NotImplementedException>(() => connection.CloseConnection());
        }

        [Fact]
        public async Task OpenConnectionAsync_ThrowsNotImplementedException()
        {
            _mockDbClientFactory.Setup(f => f.CreateClient()).Returns(() => null!);
            var connection = new MongoDbClientConnection(_mockDbClientFactory.Object);

            await Assert.ThrowsAsync<NotImplementedException>(() => connection.OpenConnectionAsync());
        }

        [Fact]
        public async Task CloseConnectionAsync_ThrowsNotImplementedException()
        {
            _mockDbClientFactory.Setup(f => f.CreateClient()).Returns(() => null!);
            var connection = new MongoDbClientConnection(_mockDbClientFactory.Object);

            await Assert.ThrowsAsync<NotImplementedException>(() => connection.CloseConnectionAsync());
        }
    }
}
