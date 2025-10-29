using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Command;
using Mas.Common.Database.Factory;
using Moq;
using MySqlConnector;
using System.Data;

namespace Mas.Common.Tests.Database.Factory
{
    public class MariaDbClientFactoryTests
    {
        private readonly Mock<IDbConfiguration> _mockConfig;
        // mock connection string for database to simulate a connection for unit testing purposes

        public MariaDbClientFactoryTests()
        {
            _mockConfig = new Mock<IDbConfiguration>();
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("User Id=test;Password=test;Data Source=TestSource");
        }

        [Fact]
        public void Constructor_WithNullDbConfiguration_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() => new MariaDbClientFactory(null!));
            Assert.Contains("Database configuration cannot be empty", ex.Message);
        }

        [Fact]
        public void CreateConnection_WithValidConfiguration_ReturnsMySqlConnection()
        {
            // Arrange
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("Server=localhost;Database=test;User=user;Password=test;");
            var factory = new MariaDbClientFactory(_mockConfig.Object);

            // Act
            using var connection = factory.CreateConnection();

            // Assert
            Assert.IsType<MySqlConnection>(connection);
            Assert.Equal("Server=localhost;Database=test;User=user;Password=test;", connection.ConnectionString);
        }

        [Fact]
        public void CreateConnection_WithNullConnectionString_ThrowsArgumentNullException()
        {
            // Arrange
            _mockConfig.SetupGet(c => c.ConnectionString).Returns((string?)null);
            var factory = new MariaDbClientFactory(_mockConfig.Object);

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() => factory.CreateConnection());
            Assert.Contains("ConnectionString cannot be empty", ex.Message);
        }

        [Fact]
        public void CreateConnection_WithEmptyConnectionString_ThrowsArgumentNullException()
        {
            // Arrange
            _mockConfig.SetupGet(c => c.ConnectionString).Returns(string.Empty);
            var factory = new MariaDbClientFactory(_mockConfig.Object);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => factory.CreateConnection());
            Assert.Contains("ConnectionString cannot be empty", ex.Message);
        }

        [Fact]
        public void CreateClient_Always_ThrowsNotImplementedException()
        {
            // Arrange
            var factory = new MariaDbClientFactory(_mockConfig.Object);

            // Act & Assert
            var ex = Assert.Throws<NotImplementedException>(() => factory.CreateClient());
            Assert.Contains("MariaDbClientFactory does not implement IMongoClient", ex.Message);
        }


        [Fact]
        public void CreateCommand_ReturnsMySqlCommand()
        {
            // Arrange
            // mock connection string for database to simulate a connection for unit testing purposes
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("Server=localhost;Database=test;User=user;Password=test;");
            var factory = new MariaDbClientFactory(_mockConfig.Object);

            // Act
            using var connection = factory.CreateConnection();
            var command = factory.CreateCommand(string.Empty, connection);

            // Assert
            Assert.IsType<MySqlDataCommand>(command);
            Assert.Equal(CommandType.Text, command.CommandType);
        }

        [Fact]
        public void GetDbConfiguration_ReturnsInjectedConfiguration()
        {
            // Arrange
            var factory = new MariaDbClientFactory(_mockConfig.Object);

            // Act
            var config = factory.GetDbConfiguration;

            // Assert
            Assert.Same(_mockConfig.Object, config);
        }
    }
}
