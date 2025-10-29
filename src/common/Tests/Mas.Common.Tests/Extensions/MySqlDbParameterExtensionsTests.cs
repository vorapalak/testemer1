using Mas.Common.Database.Extensions;
using Mas.Common.Database.Model;
using MySqlConnector;
using System.Collections.Generic;
using System.Data;
using Xunit;

namespace Mas.Common.Database.Tests.Extensions
{
    public class MySqlDbParameterExtensionsTests
    {
        [Fact]
        public void AddParam_AddsParameterWithNameAndType()
        {
            var parameters = new List<MySqlDbParameter>();
            parameters.AddParam("param1", MySqlDbType.VarChar);

            Assert.Single(parameters);
            Assert.Equal("param1", parameters[0].Name);
            Assert.Equal(MySqlDbType.VarChar, parameters[0].Type);
            Assert.Equal(0, parameters[0].Size);
            Assert.Equal(string.Empty, parameters[0].Value);
            Assert.Equal(ParameterDirection.Input, parameters[0].Direction);
        }

        [Fact]
        public void AddParam_AddsParameterWithSize()
        {
            var parameters = new List<MySqlDbParameter>();
            parameters.AddParam("param2", MySqlDbType.Int32, 10);

            Assert.Single(parameters);
            Assert.Equal("param2", parameters[0].Name);
            Assert.Equal(MySqlDbType.Int32, parameters[0].Type);
            Assert.Equal(10, parameters[0].Size);
        }

        [Fact]
        public void AddParam_AddsParameterWithDirection()
        {
            var parameters = new List<MySqlDbParameter>();
            parameters.AddParam("param3", MySqlDbType.DateTime, ParameterDirection.Output);

            Assert.Single(parameters);
            Assert.Equal("param3", parameters[0].Name);
            Assert.Equal(MySqlDbType.DateTime, parameters[0].Type);
            Assert.Equal(ParameterDirection.Output, parameters[0].Direction);
        }

        [Fact]
        public void AddParam_AddsParameterWithValueAndDirection()
        {
            var parameters = new List<MySqlDbParameter>();
            parameters.AddParam("param4", MySqlDbType.Double, 3.14, ParameterDirection.Input);

            Assert.Single(parameters);
            Assert.Equal("param4", parameters[0].Name);
            Assert.Equal(MySqlDbType.Double, parameters[0].Type);
            Assert.Equal(3.14, parameters[0].Value);
            Assert.Equal(ParameterDirection.Input, parameters[0].Direction);
        }

        [Fact]
        public void AddParam_AddsParameterWithSizeValueAndDirection()
        {
            var parameters = new List<MySqlDbParameter>();
            parameters.AddParam("param5", MySqlDbType.VarChar, 50, "test", ParameterDirection.Input);

            Assert.Single(parameters);
            Assert.Equal("param5", parameters[0].Name);
            Assert.Equal(MySqlDbType.VarChar, parameters[0].Type);
            Assert.Equal(50, parameters[0].Size);
            Assert.Equal("test", parameters[0].Value);
            Assert.Equal(ParameterDirection.Input, parameters[0].Direction);
        }
    }
}
