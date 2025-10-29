using Mas.Common.Database.Client;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Database.Repository;
using Mas.Common.Tests.Database.Shared;
using MongoDB.Driver;
using Moq;
using MySqlConnector;
using System.Data;
using System.Data.Common;

namespace Mas.Common.Tests.Database.Repository
{
    public class MySqlDbRepositoryTests : IDisposable
    {
        private readonly Mock<IDbClientFactory> _mockDbClientFactory;
        private readonly Mock<MariaDbClientConnection> _mockDbClientConnection;
        private readonly Mock<IDataCommand> _mockDbCommand;
        private readonly Mock<FakeDbParameterCollection> _mockDbParameterCollection;
        private MySqlDbRepository _repository;
        private bool _disposed;

        public MySqlDbRepositoryTests()
        {
            _mockDbClientFactory = new Mock<IDbClientFactory>();
            _mockDbClientConnection = new Mock<MariaDbClientConnection>(_mockDbClientFactory.Object);
            _mockDbCommand = new Mock<IDataCommand>();
            _mockDbCommand.SetupAllProperties();
            _mockDbParameterCollection = new Mock<FakeDbParameterCollection>();

            _mockDbClientConnection.SetupGet(m => m.GetConnection).Returns(new MySqlConnection());
            _mockDbClientConnection.Setup(m => m.OpenConnectionAsync()).Returns(Task.CompletedTask);
            _mockDbClientConnection.Setup(m => m.CloseConnectionAsync()).Returns(Task.CompletedTask);
        }

        [Fact]
        public async Task ExecuteSqlQueryAsync_WithSql_ReturnsEnumerable()
        {
            // Arrange
            var sql = "SELECT * FROM TEST";

            var expectedList = new List<DummyEntity> { new() { Id = 1, Name = "Test" } };

            var mockReader = FakeDbDataReader.CreateMockReader(expectedList);
            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>())).ReturnsAsync(mockReader.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(sql, It.IsAny<DbConnection>())).Returns(_mockDbCommand.Object);

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteSqlQueryAsync<DummyEntity>(sql);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Test", result.First().Name);

            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, It.IsAny<DbConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_WithSqlOnly_ReturnsResult()
        {
            // Arrange
            var sql = "UPDATE table SET col = @val";

            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(sql, It.IsAny<DbConnection>())).Returns(_mockDbCommand.Object);

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteNonQueryAsync(sql);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Output);

            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, It.IsAny<DbConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_WithParameters_ReturnsResult()
        {
            // Arrange
            var sql = "UPDATE table SET col = @val";
            var parameters = new List<MySqlDbParameter>
                {
                    new MySqlDbParameter { Name = "@val", Type = MySqlDbType.VarChar, Value = "test" }
                };
            var mySqlParameters = new List<MySqlParameter>
                {
                    new MySqlParameter("@out", MySqlDbType.Int32) { Direction = ParameterDirection.Output, Value = 1 }
                };

            _mockDbParameterCollection.Setup(x => x.GetEnumerator()).Returns(mySqlParameters.GetEnumerator());

            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(sql, It.IsAny<DbConnection>())).Returns(_mockDbCommand.Object);

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteNonQueryAsync(sql, default, parameters.ToArray());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Output);
            Assert.Single(result.ResponseParameters);

            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, It.IsAny<DbConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
            _mockDbParameterCollection.Verify(x => x.GetEnumerator(), Times.AtLeastOnce);
        }

        [Fact]
        public async Task ExecuteSqlQueryAsync_WithSql_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "SELECT * FROM table";

            _mockDbClientFactory.Setup(f => f.CreateCommand(sql, It.IsAny<MySqlConnection>())).Returns(_mockDbCommand.Object);
            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteSqlQueryAsync<string>(sql, default, Array.Empty<MySqlDbParameter>()));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);

            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, It.IsAny<MySqlConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteSqlSingleAsync_WithParameters_ReturnsSingle()
        {
            // Arrange
            var sql = "SELECT * FROM table WHERE id = 1";
            var expectedList = new List<DummyEntity> { new() { Id = 1, Name = "Test" } };

            var mockReader = FakeDbDataReader.CreateMockReader(expectedList);
            mockReader.Setup(x => x.DisposeAsync()).Returns(ValueTask.CompletedTask);

            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>())).ReturnsAsync(mockReader.Object);
            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(sql, It.IsAny<DbConnection>())).Returns(_mockDbCommand.Object);

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteSqlSingleAsync<DummyEntity>(sql);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test", result.Name);

            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, It.IsAny<DbConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);

            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()))
                  .ReturnsAsync(FakeDbDataReader.CreateMockReader(expectedList).Object);

            var result2 = await _repository.ExecuteStoredProcedureAsync<DummyEntity>(sql, default, Array.Empty<MySqlDbParameter>());
            Assert.NotNull(result2);
            Assert.Single(result2);
            Assert.Equal("Test", result2.First().Name);

            _mockDbCommand.Verify(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        [Fact]
        public async Task ExecuteStoredProcedureAsync_ReturnsNonQueryResult()
        {
            // Arrange
            var proc = "sp_test";
            var parameters = new List<MySqlDbParameter>();
            var mySqlParameters = new List<MySqlParameter>
                {
                    new MySqlParameter("@out", MySqlDbType.Int32) { Direction = ParameterDirection.Output, Value = 1 }
                };

            _mockDbParameterCollection.Setup(x => x.GetEnumerator()).Returns(mySqlParameters.GetEnumerator());
            _mockDbClientFactory.Setup(f => f.CreateCommand(proc, It.IsAny<MySqlConnection>())).Returns(_mockDbCommand.Object);
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);
            // Act
            var result = await _repository.ExecuteStoredProcedureAsync(proc, default, parameters.ToArray());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Output);

            _mockDbClientFactory.Verify(f => f.CreateCommand(proc, It.IsAny<MySqlConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteScalerAsync_ReturnsValue()
        {
            // Arrange
            var sql = "SELECT COUNT(*) FROM table";
            var parameters = new MySqlDbParameter[0];

            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);
            _mockDbCommand.Setup(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ReturnsAsync(5);

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<MySqlConnection>())).Returns(_mockDbCommand.Object);

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteScalarAsync<int>(sql, default, parameters.ToArray());

            // Assert
            Assert.Equal(5, result);

            _mockDbClientFactory.Verify(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<MySqlConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
        }

        [Fact]
        public async Task ExecuteScalarAsync_WithSqlParamaters_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "SELECT * FROM table";

            _mockDbCommand.Setup(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteScalarAsync<int>(sql, default, Array.Empty<MySqlDbParameter>()));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_WithSql_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "SELECT * FROM table";

            _mockDbClientFactory.Setup(f => f.CreateCommand(sql, It.IsAny<MySqlConnection>())).Returns(_mockDbCommand.Object);
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));

            _repository = new MySqlDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteNonQueryAsync(sql, default, Array.Empty<MySqlDbParameter>()));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);

            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, It.IsAny<MySqlConnection>()), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        private class DummyEntity
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    if (_mockDbCommand != null && _mockDbCommand.Object != null)
                    {
                        _mockDbCommand.Object.Dispose();
                    }

                    if (_mockDbClientConnection != null && _mockDbClientConnection.Object != null)
                    {
                        _mockDbClientConnection.Object.Dispose();
                    }
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
