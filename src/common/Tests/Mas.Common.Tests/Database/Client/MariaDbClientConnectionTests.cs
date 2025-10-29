using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Client;
using Mas.Common.Database.Interface;
using Mas.Common.Tests.Database.MySql;
using Moq;
using MySqlConnector;
using System.Data;
using System.Threading.Tasks;

namespace Mas.Common.Tests.Database.Client
{
    public class MariaDbClientConnectionTests : IDisposable
    {
        private readonly Mock<IDbConfiguration> _mockConfig;
        private readonly Mock<IDbClientFactory> _mockDbClientFactory;
        private MariaDbClientConnection _client;
        private MySqlConnection? _connection;

        public MariaDbClientConnectionTests()
        {
            var connStr = new MySqlConnectionTests().ConnectionString;
            _mockConfig = new Mock<IDbConfiguration>();
            _mockDbClientFactory = new Mock<IDbClientFactory>();
            _mockConfig.SetupGet(c => c.ConnectionString).Returns(connStr);
            _mockDbClientFactory.Setup(c => c.CreateConnection()).Returns(() =>
            {
                return new MySqlConnection(connStr);
            });
        }

        [Fact]
        public void GetConnection_Returns_MySqlConnection()
        {
            // Arrange
            CreateClient();

            // Act
            var connection = _client.GetConnection;

            // Assert
            Assert.NotNull(connection);
            Assert.IsType<MySqlConnection>(connection);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        [Fact]
        public async Task OpenConnection_Throws_ArgumentException()
        {
            // Arrange
            _mockDbClientFactory.Setup(c => c.CreateConnection()).Returns((IDbConnection)null!);
            _client = new MariaDbClientConnection(_mockDbClientFactory.Object);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _client.OpenConnection());

            await Assert.ThrowsAsync<ArgumentException>(() => _client.OpenConnectionAsync());

            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.AtLeastOnce);
        }

        [Fact]
        public void OpenConnection_OpensConnection()
        {
            // Arrange
            CreateClient();
            _connection = _client.GetConnection as MySqlConnection;

            // Act
            _client.OpenConnection();

            // Assert
            Assert.Equal(ConnectionState.Open, _connection!.State);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        [Fact]
        public void CloseConnection_ClosesConnection()
        {
            // Arrange
            CreateClient();
            _connection = _client.GetConnection as MySqlConnection;
            _client.OpenConnection();

            // Act
            _client.CloseConnection();

            // Assert
            Assert.Equal(ConnectionState.Closed, _connection!.State);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        [Fact]
        public void Dispose_DisposesConnection()
        {
            // Arrange
            CreateClient();
            _connection = _client.GetConnection as MySqlConnection;

            // Act
            _client.Dispose();

            // Assert
            Assert.Throws<ObjectDisposedException>(() => _connection!.Open());
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        private void CreateClient()
        {
            _client = new MariaDbClientConnection(_mockDbClientFactory.Object);
        }

        [Fact]
        public async Task OpenConnectionAsync_OpensConnection_WhenNotOpen()
        {
            // Arrange
            CreateClient();
            _connection = _client.GetConnection as MySqlConnection;

            // Act
            await _client.OpenConnectionAsync();

            // Assert
            Assert.Equal(ConnectionState.Open, _connection!.State);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        [Fact]
        public async Task CloseConnectionAsync_ClosesConnection()
        {
            // Arrange
            CreateClient();
            _connection = _client.GetConnection as MySqlConnection;
            await _client.OpenConnectionAsync();

            // Act
            await _client.CloseConnectionAsync();

            // Assert
            Assert.Equal(ConnectionState.Closed, _connection!.State);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        [Fact]
        public async Task OpenConnectionAsync_ThrowsArgumentException_WhenConnectionIsNull()
        {
            // Arrange
            _mockDbClientFactory.Setup(f => f.CreateConnection()).Returns((IDbConnection)null!);

            // Use a derived class to expose the private _connection as null
            var client = new MariaDbClientConnection(_mockDbClientFactory.Object);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => client.OpenConnectionAsync());
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            _client?.Dispose();
            _connection?.Dispose();
        }
    }
}
