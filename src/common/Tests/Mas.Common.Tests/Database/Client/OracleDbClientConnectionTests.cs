using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Client;
using Mas.Common.Database.Interface;
using Moq;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Threading.Tasks;

namespace Mas.Common.Tests.Database.Client
{
    public class OracleDbClientConnectionTests
    {
        private readonly Mock<IDbConfiguration> _mockConfig;
        private readonly Mock<OracleConnection> _mockConnection;
        private readonly Mock<IDbClientFactory> _mockDbClientFactory;

        private OracleDbClientConnection _client;

        public OracleDbClientConnectionTests()
        {
            _mockConfig = new Mock<IDbConfiguration>();
            // mock connection string for MongoDB to simulate a connection for unit testing purposes
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("User Id=test;Password=test;Data Source=TestSource");
            _mockDbClientFactory = new Mock<IDbClientFactory>();

            _mockConnection = new Mock<OracleConnection>("User Id=test;Password=test;Data Source=TestSource");
        }

        [Fact]
        public void GetConnection_ReturnsConnection()
        {
            _mockDbClientFactory.Setup(x => x.CreateConnection()).Returns(_mockConnection.Object);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);

            var connection = _client.GetConnection;
            Assert.NotNull(connection);
            Assert.IsAssignableFrom<OracleConnection>(connection);
        }

        [Fact]
        public async Task OpenConnection_Throws_ArgumentException()
        {
            // Arrange
            _mockDbClientFactory.Setup(c => c.CreateConnection()).Returns(() => null!);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _client.OpenConnection());

            await Assert.ThrowsAsync<ArgumentException>(() => _client.OpenConnectionAsync());

            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.AtLeastOnce);
        }

        [Fact]
        public void OpenConnection_OpensConnection_WhenClosed()
        {
            _mockConnection.Setup(c => c.State).Returns(ConnectionState.Closed);
            _mockConnection.Setup(c => c.Open());
            _mockDbClientFactory.Setup(x => x.CreateConnection()).Returns(_mockConnection.Object);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);

            _client.OpenConnection();

            _mockConnection.Verify(c => c.Open(), Times.Once);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);

        }

        [Fact]
        public async Task OpenConnectionAsync_OpensConnection_WhenNotOpen()
        {
            _mockConnection.Setup(c => c.State).Returns(ConnectionState.Closed);
            _mockConnection.Setup(c => c.OpenAsync(It.IsAny<CancellationToken>()));
            _mockDbClientFactory.Setup(x => x.CreateConnection()).Returns(_mockConnection.Object);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);

            await _client.OpenConnectionAsync();

            _mockConnection.Verify(c => c.OpenAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        [Fact]
        public void CloseConnection_ClosesConnection_WhenOpen()
        {
            _mockConnection.Setup(c => c.State).Returns(ConnectionState.Open);
            _mockConnection.Setup(c => c.Close());
            _mockDbClientFactory.Setup(x => x.CreateConnection()).Returns(_mockConnection.Object);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);

            _client.CloseConnection();

            _mockConnection.Verify(c => c.Close(), Times.Once);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }


        [Fact]
        public async Task CloseConnectionAsync_ClosesConnection_WhenOpen()
        {
            _mockConnection.Setup(c => c.State).Returns(ConnectionState.Open);
            _mockConnection.Setup(c => c.CloseAsync());
            _mockDbClientFactory.Setup(x => x.CreateConnection()).Returns(_mockConnection.Object);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);

            await _client.CloseConnectionAsync();

            _mockConnection.Verify(c => c.CloseAsync(), Times.Once);
            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        [Fact]
        public void CloseConnection_DoesNotClose_WhenAlreadyClosed()
        {
            _mockConnection.Setup(c => c.State).Returns(ConnectionState.Closed);
            _mockDbClientFactory.Setup(x => x.CreateConnection()).Returns(_mockConnection.Object);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);

            _client.CloseConnection();

            _mockConnection.Verify(c => c.Close(), Times.Never);
        }

        [Fact]
        public void Dispose_DisposesConnection()
        {
            _mockConnection.Setup(c => c.State).Returns(ConnectionState.Open);
            _mockDbClientFactory.Setup(x => x.CreateConnection()).Returns(_mockConnection.Object);
            _client = new OracleDbClientConnection(_mockDbClientFactory.Object);
            _client.Dispose();

            _mockDbClientFactory.Verify(f => f.CreateConnection(), Times.Once);
        }

        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}
