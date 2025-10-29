using Mas.Common.Database.Model;
using MongoDB.Bson;

namespace Mas.Common.Tests.Database.Model
{
    public class EntityTests
    {
        private class MockEntity : Entity { }

        [Fact]
        public void Id_GetSet_WorksCorrectly()
        {
            // Arrange
            var entity = new MockEntity();
            var objectId = ObjectId.GenerateNewId().ToString();

            // Act
            entity.Id = objectId;

            // Assert
            Assert.Equal(objectId, entity.Id);
        }
    }

    public class AggregateRootTests
    {
        private class MockAggregateRoot : AggregateRoot { }

        [Fact]
        public void AggregateRoot_InheritsEntity()
        {
            // Arrange
            var aggregateRoot = new MockAggregateRoot();
            var objectId = ObjectId.GenerateNewId().ToString();

            // Act
            aggregateRoot.Id = objectId;

            // Assert
            Assert.Equal(objectId, aggregateRoot.Id);
        }
    }
}
