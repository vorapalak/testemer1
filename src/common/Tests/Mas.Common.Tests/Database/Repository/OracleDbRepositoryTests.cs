using Mas.Common.Configuration.Impl;
using Mas.Common.Database.Client;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Database.Repository;
using Mas.Common.Tests.Database.Shared;
using Moq;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Data.Common;
using System.Net.Sockets;

namespace Mas.Common.Tests.Database.Repository
{
    public class OracleDbRepositoryTests : IDisposable
    {
        private readonly Mock<OracleConnection> _mockConnection;
        private readonly Mock<IDbClientFactory> _mockDbClientFactory;
        private readonly Mock<OracleDbClientConnection> _mockDbClientConnection;
        private readonly Mock<IDataCommand> _mockDbCommand;
        private readonly Mock<FakeDbParameterCollection> _mockDbParameterCollection;
        private OracleDbRepository _repository;
        private bool _disposedValue;

        public OracleDbRepositoryTests()
        {
            _mockConnection = new Mock<OracleConnection>();
            _mockDbClientFactory = new Mock<IDbClientFactory>();
            _mockDbClientConnection = new Mock<OracleDbClientConnection>(_mockDbClientFactory.Object) { CallBase = true };
            _mockDbCommand = new Mock<IDataCommand>();
            _mockDbCommand.SetupAllProperties();
            _mockDbParameterCollection = new Mock<FakeDbParameterCollection>();

            _mockDbClientConnection.Setup(c => c.GetConnection).Returns(_mockConnection.Object);
            _mockDbClientConnection.Setup(c => c.OpenConnectionAsync()).Returns(Task.CompletedTask);
            _mockDbClientConnection.Setup(c => c.CloseConnectionAsync()).Returns(Task.CompletedTask);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_WithSqlOnly_ReturnsResult()
        {
            // Arrange
            var sql = "UPDATE TEST SET COL = @val";

            _mockDbParameterCollection.Setup(x => x.GetEnumerator()).Returns(Array.Empty<OracleParameter>().GetEnumerator());
            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);

            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteNonQueryAsync(sql);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Output);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Once);
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_WithSqlParamaters_ReturnsResult()
        {
            // Arrange
            var sql = "UPDATE TEST SET COL = @val";

            var oracleParameters = new List<OracleParameter>
                {
                    new ("p2", OracleDbType.Int32) { Direction = ParameterDirection.Output, Value = 123 }
                };

            _mockDbParameterCollection.Setup(x => x.GetEnumerator()).Returns(oracleParameters.GetEnumerator());
            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(x => x.GetParameterValue(It.IsAny<string>())).Returns(123);
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);

            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteNonQueryAsync(sql, default, GetOracleParameters.ToArray());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Output);
            Assert.Contains(result.ResponseParameters, p => p.Name == "p2" && (int)p.Value == 123);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Once);
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Once);

            _mockDbParameterCollection.Setup(x => x.GetEnumerator()).Returns(oracleParameters.GetEnumerator());

            var result2 = await _repository.ExecuteStoredProcedureAsync(sql, default, GetOracleParameters.ToArray());

            // Assert
            Assert.NotNull(result2);
            Assert.Equal(1, result2.Output);
            Assert.Contains(result2.ResponseParameters, p => p.Name == "p2" && (int)p.Value == 123);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Exactly(2));
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
            _mockDbCommand.Verify(x => x.Dispose(), Times.Exactly(2));
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Exactly(2));
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Exactly(2));
        }

        [Fact]
        public async Task ExecuteScalarAsync_WithSqlOnly_ReturnsResult()
        {
            // Arrange
            var sql = "SELECT COUNT(*) FROM table";

            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ReturnsAsync("Dummy Value");
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteScalarAsync<string>(sql);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Dummy Value", result);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Once);
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteScalarAsync_WithSqlParamaters_ReturnsResult()
        {
            // Arrange
            var sql = "SELECT COUNT(*) FROM table";

            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ReturnsAsync("Dummy Value");
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteScalarAsync<string>(sql, default, Array.Empty<OracleDbParameter>());

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Dummy Value", result);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Once);
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Once);
        }


        [Fact]
        public async Task ExecuteFunctionNonQueryAsync_WithSqlParamaters_ReturnsResult()
        {
            // Arrange
            var sql = "UPDATE TEST SET COL = @val";

            var oracleParameters = new List<OracleParameter>
                {
                    new ("p2", OracleDbType.Int32)
                    {
                        Direction = ParameterDirection.Output,
                        Value = 123
                    }
                };


            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            _mockDbParameterCollection.Setup(x => x.GetEnumerator()).Returns(oracleParameters.GetEnumerator());
            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(x => x.GetParameterValue(It.IsAny<string>())).Returns(123);
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(_mockDbParameterCollection.Object);
            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteFunctionNonQueryAsync(sql, GetOracleParameters.ToArray());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Output);
            Assert.Contains(result.ResponseParameters, p => p.Name == "p2" && (int)p.Value == 123);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Once);
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteSqlQueryAsync_WithSql_ReturnsEnumerable()
        {
            // Arrange
            var sql = "SELECT * FROM TEST";

            var expectedList = new List<DummyEntity> { new() { Id = 1, Name = "Test" } };

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            var mockReader = FakeDbDataReader.CreateMockReader(expectedList);
            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>())).ReturnsAsync(mockReader.Object);

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteSqlQueryAsync<DummyEntity>(sql);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Test", result.First().Name);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);


            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(FakeDbDataReader.CreateMockReader(expectedList).Object);

            var result2 = await _repository.ExecuteSingleSqlQueryAsync<DummyEntity>(sql);

            // Assert
            Assert.NotNull(result2);
            Assert.Equal(1, result2.Id);
            Assert.Equal("Test", result2.Name);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Exactly(2));
            _mockDbCommand.Verify(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
            _mockDbCommand.Verify(x => x.Dispose(), Times.Exactly(2));
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Exactly(2));
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Exactly(2));
        }

        [Fact]
        public async Task ExecuteSqlQueryAsync_WithSqlParameters_ReturnsEnumerable()
        {
            // Arrange
            var sql = "SELECT * FROM TEST";

            var expectedList = new List<DummyEntity> { new() { Id = 1, Name = "Test" } };

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            var mockReader = FakeDbDataReader.CreateMockReader(expectedList);
            mockReader.Setup(x => x.DisposeAsync()).Returns(ValueTask.CompletedTask);

            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>())).ReturnsAsync(mockReader.Object);

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteSqlQueryAsync<DummyEntity>(sql, default, Array.Empty<OracleDbParameter>());

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Test", result.First().Name);

            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(FakeDbDataReader.CreateMockReader(expectedList).Object);

            var result2 = await _repository.ExecuteStoredProcedureAsync<DummyEntity>(sql, default, Array.Empty<OracleDbParameter>());

            // Assert
            Assert.NotNull(result2);
            Assert.Single(result2);
            Assert.Equal("Test", result2.First().Name);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Exactly(2));
            _mockDbCommand.Verify(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
            _mockDbCommand.Verify(x => x.Dispose(), Times.Exactly(2));
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Exactly(2));
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Exactly(2));
        }

        [Fact]
        public async Task ExecuteFunctionAsync_With_Paramaters_ReturnsResult()
        {
            // Arrange
            var sql = "DummyFunction";

            var parameter = new List<OracleDbParameter>
                {
                    new()
                    {
                        Name = "RETURN_VALUE",
                        Type = OracleDbType.Int32,
                        Value = 2345,
                        Direction = ParameterDirection.ReturnValue
                    }
                };

            _mockDbCommand.Setup(x => x.Dispose());
            _mockDbCommand.Setup(x => x.GetParameterValue<int>(It.IsAny<string>())).Returns(2345);
            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            _mockDbCommand.SetupGet(c => c.Parameters).Returns(new FakeDbParameterCollection());

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var result = await _repository.ExecuteFunctionAsync<int>(sql, default, parameter.ToArray());

            // Assert
            Assert.True(result > 0);
            Assert.Equal(2345, result);
            _mockDbClientFactory.Verify(f => f.CreateCommand(sql, _mockConnection.Object), Times.Once);
            _mockDbCommand.Verify(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mockDbCommand.Verify(x => x.Dispose(), Times.Once);
            _mockDbClientConnection.Verify(c => c.OpenConnectionAsync(), Times.Once);
            _mockDbClientConnection.Verify(c => c.CloseConnectionAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_WithSqlParamaters_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "UPDATE TEST SET COL = 1";

            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));
            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteNonQueryAsync(sql, default, GetOracleParameters.ToArray()));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);
        }

        [Fact]
        public async Task ExecuteSqlQueryAsync_WithSql_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "SELECT * FROM TEST";

            _mockDbClientFactory.Setup(f => f.CreateCommand(It.IsAny<string>(), It.IsAny<DbConnection>()))
                    .Returns(_mockDbCommand.Object);

            _mockDbCommand.Setup(c => c.ExecuteReaderAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteSqlQueryAsync<DummyEntity>(sql, default, Array.Empty<OracleDbParameter>()));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);
        }


        [Fact]
        public async Task ExecuteFunctionAsync_With_Paramaters_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "DummyFunction";

            var parameter = new List<OracleDbParameter>
                {
                    new()
                    {
                        Name = "RETURN_VALUE",
                        Type = OracleDbType.Varchar2,
                        Value = "Test",
                        Direction = ParameterDirection.ReturnValue
                    }
                }.ToArray();

            _mockDbCommand.Setup(c => c.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));
            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteFunctionAsync<string>(sql, default, parameter));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);
        }

        [Fact]
        public async Task ExecuteScalarAsync_WithSql_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "SELECT COUNT(*) FROM table";

            _mockDbCommand.Setup(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));
            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteScalarAsync<DummyEntity>(sql, default, Array.Empty<OracleDbParameter>()));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);
        }

        [Fact]
        public async Task ExecuteScalarAsync_WithSqlParamaters_ReturnsInvalidOperationException()
        {
            // Arrange
            var sql = "SELECT COUNT(*) FROM table";

            _mockDbCommand.Setup(c => c.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException($"Error executing '{sql}'"));
            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteScalarAsync<DummyEntity>(sql, default, GetOracleParameters.ToArray()));

            // Assert
            Assert.Equal($"Error executing '{sql}'", exception.Message);
        }

        [Fact]
        public async Task ExecuteWithPollyAsync_Succeeds_NoRetry()
        {
            // Arrange
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration)
                .Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            var retryCalls = new List<int>();

            // Act
            var result = await _repository.ExecuteWithPollyAsync(async () =>
            {
                await Task.Yield();
                return 42;
            }, (retryCount, exception) =>
            {
                retryCalls.Add(retryCount);
                return retryCount;
            });

            // Assert
            Assert.Equal(42, result);
            Assert.Empty(retryCalls);
        }

        [Fact]
        public async Task ExecuteWithPollyAsync_Retries_OnTimeoutException_ThenSucceeds()
        {
            // Arrange
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration)
                .Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            int attempts = 0;
            var retryCalls = new List<int>();

            // Act
            var result = await _repository.ExecuteWithPollyAsync(async () =>
            {
                attempts++;
                if (attempts < 3)
                {
                    throw new TimeoutException("transient");
                }
                await Task.Yield();
                return "ok";
            }, (retryCount, exception) =>
            {
                retryCalls.Add(retryCount);
                return retryCount;
            });

            // Assert
            Assert.Equal("ok", result);
            Assert.Equal(new[] { 1, 2 }, retryCalls);
            Assert.Equal(3, attempts);
        }

        [Fact]
        public async Task ExecuteWithPollyAsync_Retries_OnSocketException_ThenThrowsAfterMax()
        {
            // Arrange
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration)
                .Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            var retryCalls = new List<int>();

            // Act
            var ex = await Assert.ThrowsAsync<SocketException>(() => _repository.ExecuteWithPollyAsync<string>(async () =>
            {
                await Task.Yield();
                throw new SocketException((int)SocketError.TimedOut);
            }, (retryCount, exception) =>
            {
                retryCalls.Add(retryCount);
                return retryCount;
            }));

            // Assert
            Assert.Equal(SocketError.TimedOut, (SocketError)ex.ErrorCode);
            Assert.Equal(3, retryCalls.Count);
            Assert.Equal(new[] { 1, 2, 3 }, retryCalls);
        }

        [Fact]
        public async Task ExecuteWithPollyAsync_DoesNotRetry_OnInvalidOperationException()
        {
            // Arrange
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration)
                .Returns(new DbConfiguration { RetryCount = 3 });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            var retryCalls = new List<int>();

            // Act
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.ExecuteWithPollyAsync<string>(async () =>
            {
                await Task.Yield();
                throw new InvalidOperationException("non-transient");
            }, (retryCount, exception) =>
            {
                retryCalls.Add(retryCount);
                return retryCount;
            }));

            // Assert
            Assert.Equal("non-transient", ex.Message);
            Assert.Empty(retryCalls);
        }

        [Fact]
        public async Task ExecuteWithPollyAsync_DefaultRetryCount_WhenNull()
        {
            // Arrange
            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration)
                .Returns(new DbConfiguration { RetryCount = null });

            _repository = new OracleDbRepository(_mockDbClientFactory.Object, _mockDbClientConnection.Object);

            var retryCalls = new List<int>();

            // Act
            var ex = await Assert.ThrowsAsync<TimeoutException>(() => _repository.ExecuteWithPollyAsync<string>(async () =>
            {
                await Task.Yield();
                throw new TimeoutException("always");
            }, (retryCount, exception) =>
            {
                retryCalls.Add(retryCount);
                return retryCount;
            }));

            // Assert
            Assert.Equal("always", ex.Message);
            Assert.Equal(3, retryCalls.Count);
            Assert.Equal(new[] { 1, 2, 3 }, retryCalls);
        }
        private static List<OracleDbParameter> GetOracleParameters => new()
            {
                new OracleDbParameter
                {
                    Name = "p2",
                    Type = OracleDbType.Int32,
                    Value = 123,
                    Direction = ParameterDirection.Output
                }
            };

        private class DummyEntity
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    if (_mockDbCommand != null && _mockDbCommand.Object != null)
                    {
                        _mockDbCommand.Object.Dispose();
                    }

                    if (_mockConnection != null && _mockConnection.Object != null)
                    {
                        _mockConnection.Object.DisposeAsync();
                    }

                    if (_mockDbClientConnection != null && _mockDbClientConnection.Object != null)
                    {
                        _mockDbClientConnection.Object.Dispose();
                    }
                }
                _disposedValue = true;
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
