using Mas.Common.Database.Model;

namespace Mas.Common.Tests.Database.Model
{
    public class OracleNonQueryResultTests
    {
        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            // Arrange
            var parameters = new List<OracleDbParameter>
            {
                new OracleDbParameter { Name = "param1", Value = 123 },
                new OracleDbParameter { Name = "param2", Value = "abc" }
            };
            int output = 42;

            // Act
            var result = new OracleNonQueryResult(parameters, output);

            // Assert
            Assert.Equal(parameters, result.ResponseParameters);
            Assert.Equal(output, result.Output);
        }

        [Fact]
        public void Constructor_NullResponseParameters_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<System.ArgumentNullException>(() =>
                new OracleNonQueryResult(null!, 0));
        }
    }
}
