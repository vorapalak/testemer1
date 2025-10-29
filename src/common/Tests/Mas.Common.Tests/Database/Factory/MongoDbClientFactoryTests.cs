using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Factory;
using MongoDB.Driver;
using Moq;

namespace Mas.Common.Tests.Database.Factory
{
    public class MongoDbClientFactoryTests
    {
        private readonly Mock<IDbConfiguration> _mockConfig;
        public MongoDbClientFactoryTests()
        {
            _mockConfig = new Mock<IDbConfiguration>();
        }

        [Fact]
        public void Constructor_WithNullConfiguration_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() => new MongoDbClientFactory(null!));
            Assert.Contains("Database configuration cannot be empty", ex.Message);
        }

        [Fact]
        public void CreateClient_WithValidConnectionString_ReturnsMongoClient()
        {
            // Arrange
            // mock connection string for database to simulate a connection for unit testing purposes

            _mockConfig.SetupGet(c => c.ConnectionString).Returns("mongodb://user:pass@host:10255/?ssl=true");
            var factory = new MongoDbClientFactory(_mockConfig.Object);

            // Act
            var client = factory.CreateClient();

            // Assert
            Assert.NotNull(client);
            Assert.IsType<MongoClient>(client);
        }

        [Fact]
        public void CreateClient_WithEmptyConnectionString_UsesOtherConfigProperties()
        {
            // Arrange
            _mockConfig.SetupGet(c => c.ConnectionString).Returns(string.Empty);
            _mockConfig.SetupGet(c => c.UserName).Returns("user");
            _mockConfig.SetupGet(c => c.Secret).Returns("pass");
            _mockConfig.SetupGet(c => c.Host).Returns("host");
            var factory = new MongoDbClientFactory(_mockConfig.Object);

            // Act
            var client = factory.CreateClient();

            // Assert
            Assert.NotNull(client);
            Assert.IsType<MongoClient>(client);
        }

        [Fact]
        public void CreateConnection_ThrowsNotImplementedException()
        {
            // Arrange
            // mock connection string for database to simulate a connection for unit testing purposes
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("mongodb://user:pass@host:10255/?ssl=true");
            var factory = new MongoDbClientFactory(_mockConfig.Object);

            // Act & Assert
            var ex = Assert.Throws<NotImplementedException>(() => factory.CreateConnection());
            Assert.Contains("MongoDbClientFactory does not implement IDbConnection", ex.Message);
        }

        [Fact]
        public void CreateCommand_ThrowsNotImplementedException()
        {
            // Arrange
            // mock connection string for database to simulate a connection for unit testing purposes
            _mockConfig.SetupGet(c => c.ConnectionString).Returns("mongodb://user:pass@host:10255/?ssl=true");
            var factory = new MongoDbClientFactory(_mockConfig.Object);

            // Arrange, Act & Assert
            var ex = Assert.Throws<NotImplementedException>(() => factory.CreateCommand(null, null));
            Assert.Contains("MongoDbClientFactory does not implement IDataCommand", ex.Message);
        }


        [Fact]
        public void GetDbConfiguration_ReturnsInjectedConfiguration()
        {
            // Arrange
            var factory = new MongoDbClientFactory(_mockConfig.Object);

            // Act
            var config = factory.GetDbConfiguration;

            // Assert
            Assert.Same(_mockConfig.Object, config);
        }
    }
}
