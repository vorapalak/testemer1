using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Database.Repository;
using MongoDB.Bson;
using MongoDB.Driver;
using Moq;

namespace Mas.Common.Tests.Database.Repository
{
    public class MongoDbRepositoryTests : IDisposable
    {
        private readonly Mock<IMongoCollection<TestEntity>> _mockCollection;
        private readonly Mock<IMongoDatabase> _mockDatabase;
        private readonly Mock<IMongoClient> _mockMongoClient;
        private readonly Mock<IDbClientFactory> _mockDbClientFactory;
        private readonly Mock<IDbConfiguration> _mockDbConfiguration;
        private readonly Mock<IAsyncCursor<TestEntity>> _mockCursor;
        private MongoDbRepository<TestEntity> _repository;
        private bool _disposedValue;

        public MongoDbRepositoryTests()
        {
            _mockCollection = new Mock<IMongoCollection<TestEntity>>();
            _mockDatabase = new Mock<IMongoDatabase>();
            _mockMongoClient = new Mock<IMongoClient>();
            _mockDbClientFactory = new Mock<IDbClientFactory>();
            _mockDbConfiguration = new Mock<IDbConfiguration>();
            _mockCursor = new Mock<IAsyncCursor<TestEntity>>();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEntities()
        {
            // Arrange
            var expectedEntities = new List<TestEntity> {
                new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Test1" },
                new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Test2" } };

            SetupRepository("", new[] { "TestEntities" });

            SetupCursor(expectedEntities);

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            _mockCollection.Setup(x => x.FindAsync(It.IsAny<FilterDefinition<TestEntity>>(), It.IsAny<FindOptions<TestEntity, TestEntity>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(_mockCursor.Object);

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test1", ((List<TestEntity>)result)[0].Name);
        }

        [Fact]
        public async Task ReadDocumentAsync_ReturnsEntity()
        {
            var expectedEntity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "Test" };

            SetupRepository("", new[] { "TestEntities" });

            SetupCursor(new List<TestEntity> { expectedEntity });

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            _mockCollection.Setup(x => x.FindAsync(It.IsAny<FilterDefinition<TestEntity>>(), It.IsAny<FindOptions<TestEntity, TestEntity>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(_mockCursor.Object);

            var result = await _repository.ReadDocumentAsync(x => x.Id == expectedEntity.Id);

            Assert.NotNull(result);
            Assert.Equal(expectedEntity.Id, result.Id);
        }

        [Fact]
        public async Task ReadDocumentsAsync_ReturnsEntities()
        {
            var expectedEntities = new List<TestEntity> {
                new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Test1" },
                new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Test2" } };

            SetupRepository("", new[] { "TestEntities" });

            SetupCursor(expectedEntities.Where(x => x.Id == expectedEntities[1].Id));

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            _mockCollection.Setup(x => x.FindAsync(It.IsAny<FilterDefinition<TestEntity>>(), It.IsAny<FindOptions<TestEntity, TestEntity>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(_mockCursor.Object);

            var result = await _repository.ReadDocumentsAsync(x => x.Id == expectedEntities[1].Id);

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public void InsertRecord_InsertsEntity()
        {
            // Arrange
            var entity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "InsertTest" };

            SetupRepository("TestEntities", null);

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            // Act
            var result = _repository.InsertRecordAsync(entity);

            // Assert
            _mockCollection.Verify(x => x.InsertOneAsync(entity, null, default), Times.Once);
            Assert.Equal(entity, result);
        }

        [Fact]
        public void Delete_DeletesEntity()
        {
            // Arrange
            var entity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "DeleteTest" };

            SetupRepository("TestEntities", null);

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            // Act
            _repository.DeleteAsync(entity);

            // Assert
            _mockCollection.Verify(x => x.DeleteOneAsync(It.IsAny<FilterDefinition<TestEntity>>(), default), Times.Once);
        }

        [Fact]
        public void DeleteRecordWithShardKey_DeletesEntity()
        {
            // Arrange
            var entity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "DeleteTest" };

            SetupRepository("TestEntities", null);

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            // Act
            _repository.DeleteRecordWithShardKeyAsync(entity, string.Empty, string.Empty);

            // Assert
            _mockCollection.Verify(x => x.FindOneAndDeleteAsync(
                        It.IsAny<FilterDefinition<TestEntity>>(),
                        It.IsAny<FindOneAndDeleteOptions<TestEntity, TestEntity>>(),
                        It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateRecord_Inserts_WhenNotExists()
        {
            // Arrange
            var entity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "Test" };

            SetupRepository("", new[] { "TestEntities" });

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            _mockCollection.Setup(x => x.FindAsync(It.IsAny<FilterDefinition<TestEntity>>(), It.IsAny<FindOptions<TestEntity, TestEntity>>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(_mockCursor.Object);
            _mockCollection.Setup(c => c.InsertOneAsync(entity, null, default)).Returns(Task.CompletedTask);

            // Act
            await _repository.UpdateRecordAsync(entity);

            // Assert
            _mockCollection.Verify(c => c.InsertOneAsync(entity, null, default), Times.Once);
        }

        [Fact]
        public async Task UpdateRecordWithShardKey_Inserts_WhenNotExists()
        {
            // Arrange
            var entity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "Test" };
            SetupRepository("", new[] { "TestEntities" });

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            _mockCollection.Setup(x => x.FindAsync(It.IsAny<FilterDefinition<TestEntity>>(), It.IsAny<FindOptions<TestEntity, TestEntity>>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(_mockCursor.Object);
            _mockCollection.Setup(c => c.InsertOneAsync(entity, null, default)).Returns(Task.CompletedTask);

            // Act
            await _repository.UpdateRecordWithShardKeyAsync(entity, string.Empty, string.Empty);

            // Assert
            _mockCollection.Verify(c => c.InsertOneAsync(entity, null, default), Times.Once);
        }

        [Fact]
        public async Task UpdateRecord_Replaces_WhenExists()
        {
            // Arrange
            var expectedEntity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "Test" };

            SetupRepository("", new[] { "TestEntities" });
            SetupCursor(new List<TestEntity> { expectedEntity });

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            _mockCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<TestEntity>>(), It.IsAny<FindOptions<TestEntity, TestEntity>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(_mockCursor.Object);
            _mockCollection.Setup(c => c.FindOneAndReplaceAsync(It.IsAny<FilterDefinition<TestEntity>>(),
                        It.IsAny<TestEntity>(),
                        It.IsAny<FindOneAndReplaceOptions<TestEntity, TestEntity>>(),
                        It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedEntity);

            // Act
            await _repository.UpdateRecordAsync(expectedEntity);

            // Assert
            _mockCollection.Verify(c => c.FindOneAndReplaceAsync(It.IsAny<FilterDefinition<TestEntity>>(),
                        It.IsAny<TestEntity>(),
                        It.IsAny<FindOneAndReplaceOptions<TestEntity, TestEntity>>(),
                        It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateRecordWithShardKey_Replaces_WhenExists()
        {
            // Arrange
            var expectedEntity = new TestEntity { Id = ObjectId.GenerateNewId().ToString(), Name = "Test" };

            SetupRepository("", new[] { "TestEntities" });
            SetupCursor(new List<TestEntity> { expectedEntity });

            _repository = new MongoDbRepository<TestEntity>(_mockDbClientFactory.Object);

            _mockCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<TestEntity>>(), It.IsAny<FindOptions<TestEntity, TestEntity>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(_mockCursor.Object);
            _mockCollection.Setup(c => c.FindOneAndReplaceAsync(It.IsAny<FilterDefinition<TestEntity>>(),
                        It.IsAny<TestEntity>(),
                        It.IsAny<FindOneAndReplaceOptions<TestEntity, TestEntity>>(),
                        It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedEntity);

            // Act
            await _repository.UpdateRecordWithShardKeyAsync(expectedEntity, string.Empty, string.Empty);

            // Assert
            _mockCollection.Verify(c => c.FindOneAndReplaceAsync(It.IsAny<FilterDefinition<TestEntity>>(),
                        It.IsAny<TestEntity>(),
                        It.IsAny<FindOneAndReplaceOptions<TestEntity, TestEntity>>(),
                        It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public void GetMongoCollection_Throws_WhenAttributeCollectionNameNotInList()
        {
            // Arrange
            _mockDbConfiguration.SetupGet(x => x.DatabaseName).Returns("TestDb");
            _mockDbConfiguration.SetupGet(x => x.CollectionName).Returns(string.Empty);
            _mockDbConfiguration.SetupGet(x => x.CollectionNames).Returns(new[] { "OtherCollection" });

            _mockDbClientFactory.SetupGet(x => x.GetDbConfiguration).Returns(_mockDbConfiguration.Object);
            _mockDbClientFactory.Setup(x => x.CreateClient()).Returns(_mockMongoClient.Object);

            var ex = Assert.Throws<InvalidOperationException>(() => new MongoDbRepository<AttributeEntity>(_mockDbClientFactory.Object));
            // Use reflection to invoke private method
            // Assert
            Assert.IsType<InvalidOperationException>(ex);
            Assert.Contains("missing in the CollectionNames list", ex.Message);
        }


        private void SetupRepository(string? collectionName = "", string[]? collectionNames = null)
        {
            _mockDbConfiguration.SetupGet(x => x.DatabaseName).Returns("TestDb");
            _mockDbConfiguration.SetupGet(x => x.CollectionName).Returns(collectionName);
            _mockDbConfiguration.SetupGet(x => x.CollectionNames).Returns(collectionNames);
            _mockDbClientFactory.Setup(x => x.GetDbConfiguration).Returns(_mockDbConfiguration.Object);
            _mockDbClientFactory.Setup(x => x.CreateClient()).Returns(_mockMongoClient.Object);
            _mockMongoClient.Setup(x => x.GetDatabase(It.IsAny<string>(), null)).Returns(_mockDatabase.Object);
            _mockDatabase.Setup(x => x.GetCollection<TestEntity>(It.IsAny<string>(), null)).Returns(_mockCollection.Object);
        }

        private void SetupCursor(IEnumerable<TestEntity> entities)
        {
            _mockCursor.Setup(_ => _.Current).Returns(entities);
            _mockCursor.SetupSequence(_ => _.MoveNext(It.IsAny<CancellationToken>()))
                .Returns(true)
                .Returns(false);
            _mockCursor.SetupSequence(_ => _.MoveNextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true)
                .ReturnsAsync(false);
        }

        [MasMongoDbCollection("TestEntities")]
        public class TestEntity : Entity
        {
            public string Name { get; set; } = string.Empty;
        }

        private class AttributeEntity : Entity { }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    if (_mockCursor != null && _mockCursor.Object != null)
                    {
                        _mockCursor.Object.Dispose();
                    }

                    if (_mockMongoClient != null && _mockMongoClient.Object != null)
                    {
                        _mockMongoClient.Object.Dispose();
                    }
                }
                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
