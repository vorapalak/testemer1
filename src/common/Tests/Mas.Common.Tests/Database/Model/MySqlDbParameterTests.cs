using Mas.Common.Database.Model;
using MySqlConnector;
using System.Data;

namespace Mas.Common.Tests.Database.Model
{
    public class MySqlDbParameterTests
    {
        [Fact]
        public void Constructor_InitializesWithDefaultValues()
        {
            var param = new MySqlDbParameter();

            Assert.Equal(string.Empty, param.Name);
            Assert.Equal(MySqlDbType.VarChar, param.Type);
            Assert.Equal(string.Empty, param.Value);
            Assert.Equal(ParameterDirection.Input, param.Direction);
            Assert.Equal(0, param.Size);
        }

        [Fact]
        public void Properties_CanBeSetAndRetrieved()
        {
            var param = new MySqlDbParameter
            {
                Name = "testParam",
                Type = MySqlDbType.Int32,
                Value = 123,
                Size = 10,
                Direction = ParameterDirection.Output
            };

            Assert.Equal("testParam", param.Name);
            Assert.Equal(MySqlDbType.Int32, param.Type);
            Assert.Equal(123, param.Value);
            Assert.Equal(10, param.Size);
            Assert.Equal(ParameterDirection.Output, param.Direction);
        }
    }
}
