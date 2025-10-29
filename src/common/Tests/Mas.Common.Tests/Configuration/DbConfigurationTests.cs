using Mas.Common.Configuration.Impl;

namespace Mas.Common.Tests.Configuration
{
    public class DbConfigurationTests
    {
        [Fact]
        public void Properties_SetAndGet_ReturnExpectedValues()
        {
            // mock connection string for database to simulate a connection for unit testing purposes

            // Arrange
            var config = new DbConfiguration
            {
                Host = "localhost",
                UserName = "mockUser",
                Secret = "test",
                DatabaseName = "TestDb",
                CollectionName = "TestCollection",
                CollectionNames = ["TestCollection"],
                ConnectionString = "Server=localhost;Database=TestDb;User Id=mockUser;Password=test;"
            };

            // Act & Assert
            Assert.Equal("localhost", config.Host);
            Assert.Equal("mockUser", config.UserName);
            Assert.Equal("test", config.Secret);
            Assert.Equal("TestDb", config.DatabaseName);
            Assert.Equal("TestCollection", config.CollectionName);
            Assert.Single(config.CollectionNames);
            Assert.Equal("Server=localhost;Database=TestDb;User Id=mockUser;Password=test;", config.ConnectionString);
        }

        [Fact]
        public void Properties_DefaultValues_AreNull()
        {
            // Arrange
            var config = new DbConfiguration();

            // Act & Assert
            Assert.Null(config.Host);
            Assert.Null(config.UserName);
            Assert.Null(config.Secret);
            Assert.Null(config.DatabaseName);
            Assert.Null(config.CollectionName);
            Assert.Null(config.CollectionNames);
            Assert.Null(config.ConnectionString);
        }
    }
}
