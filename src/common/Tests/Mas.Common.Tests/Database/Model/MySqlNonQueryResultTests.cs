using Mas.Common.Database.Model;

namespace Mas.Common.Tests.Database.Model
{
    public class MySqlNonQueryResultTests
    {
        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            // Arrange
            var parameters = new List<MySqlDbParameter>
            {
                new MySqlDbParameter { Name = "param1", Value = 123 },
                new MySqlDbParameter { Name = "param2", Value = "test" }
            };
            int output = 42;

            // Act
            var result = new MySqlNonQueryResult(parameters, output);

            // Assert
            Assert.Equal(parameters, result.ResponseParameters);
            Assert.Equal(output, result.Output);
        }
    }
}
