using Mas.Common.Database.Model;

namespace Mas.Common.Tests.Database.Model
{
    public class MasMongoDbCollectionAttributeTests
    {
        [Fact]
        public void Constructor_SetsNameProperty()
        {
            // Arrange
            var expectedName = "TestCollection";

            // Act
            var attribute = new MasMongoDbCollectionAttribute(expectedName);

            // Assert
            Assert.Equal(expectedName, attribute.Name);
        }

        [Fact]
        public void AttributeUsage_IsClassOnly_AndNotAllowMultiple()
        {
            // Arrange
            var attributeType = typeof(MasMongoDbCollectionAttribute);
            var usage = (AttributeUsageAttribute?)Attribute.GetCustomAttribute(attributeType, typeof(AttributeUsageAttribute));

            // Assert
            Assert.NotNull(usage);
            Assert.Equal(AttributeTargets.Class, usage!.ValidOn);
            Assert.False(usage.AllowMultiple);
        }
    }
}
