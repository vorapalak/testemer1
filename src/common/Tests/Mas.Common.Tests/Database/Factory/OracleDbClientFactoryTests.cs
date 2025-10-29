using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Command;
using Mas.Common.Database.Factory;
using Moq;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Mas.Common.Tests.Database.Factory
{
    public class OracleDbClientFactoryTests
    {
        private readonly Mock<IDbConfiguration> _mockConfig;
        // mock connection string for database to simulate a connection for unit testing purposes

        public OracleDbClientFactoryTests()
        {
            _mockConfig = new Mock<IDbConfiguration>();
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("User Id=test;Password=test;Data Source=TestSource");
        }

        [Fact]
        public void Constructor_WithNullConfiguration_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() =>
                new OracleDbClientFactory(null!));
            Assert.Contains("Database configuration cannot be empty.", ex.Message);
        }

        [Fact]
        public void CreateConnection_WithValidConfiguration_ReturnsOracleConnection()
        {
            // Arrange
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("Data Source=Test;User Id=Test;Password=Test;");
            var factory = new OracleDbClientFactory(_mockConfig.Object);

            // Act
            using var connection = factory.CreateConnection();

            // Assert
            Assert.NotNull(connection);
            Assert.IsType<OracleConnection>(connection);
            Assert.Equal("Data Source=Test;User Id=Test;Password=Test;", connection.ConnectionString);
        }

        [Fact]
        public void CreateConnection_WithNullOrEmptyConnectionString_ThrowsArgumentException()
        {
            // Arrange
            _mockConfig.SetupGet(c => c.ConnectionString).Returns((string?)null);
            var factory = new OracleDbClientFactory(_mockConfig.Object);

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() => factory.CreateConnection());
            Assert.Contains("ConnectionString cannot be empty.", ex.Message);
        }

        [Fact]
        public void CreateClient_ThrowsNotImplementedException()
        {
            // Arrange
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("Data Source=Test;User Id=Test;Password=Test;");
            var factory = new OracleDbClientFactory(_mockConfig.Object);

            // Act & Assert
            var ex = Assert.Throws<NotImplementedException>(() => factory.CreateClient());
            Assert.Contains("OracleDbClientFactory does not implement IMongoClient", ex.Message);
        }

        [Fact]
        public void CreateCommand_ReturnsMySqlCommand()
        {
            // Arrange
            // mock connection string for database to simulate a connection for unit testing purposes
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("Data Source=Test;User Id=Test;Password=Test;");
            var factory = new OracleDbClientFactory(_mockConfig.Object);

            // Act
            using var connection = factory.CreateConnection();
            var command = factory.CreateCommand(string.Empty, connection);

            // Assert
            Assert.IsType<OracleDataCommand>(command);
            Assert.Equal(CommandType.Text, command.CommandType);
        }

        [Fact]
        public void GetDbConfiguration_ReturnsInjectedConfiguration()
        {
            // Arrange
            var factory = new OracleDbClientFactory(_mockConfig.Object);

            // Act
            var config = factory.GetDbConfiguration;

            // Assert
            Assert.Same(_mockConfig.Object, config);
        }
    }
}
