using Mas.Common.Database.Model;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Mas.Common.Tests.Database.Model
{
    public class OracleDbParameterTests
    {
        [Fact]
        public void Constructor_InitializesWithDefaultValues()
        {
            var param = new OracleDbParameter();

            Assert.Equal(string.Empty, param.Name);
            Assert.Equal(OracleDbType.Varchar2, param.Type);
            Assert.Equal(string.Empty, param.Value);
            Assert.Equal(ParameterDirection.Input, param.Direction);
            Assert.Equal(0, param.Size);
        }

        [Fact]
        public void Properties_CanBeSetAndRetrieved()
        {
            var param = new OracleDbParameter
            {
                Name = "testParam",
                Type = OracleDbType.Int32,
                Value = 123,
                Size = 10,
                Direction = ParameterDirection.Output
            };

            Assert.Equal("testParam", param.Name);
            Assert.Equal(OracleDbType.Int32, param.Type);
            Assert.Equal(123, param.Value);
            Assert.Equal(10, param.Size);
            Assert.Equal(ParameterDirection.Output, param.Direction);
        }
    }
}
