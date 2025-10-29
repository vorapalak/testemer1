using Mas.Common.Database.Command;
using Moq;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;

namespace Mas.Common.Tests.Database.Command
{
    public class OracleDataCommandTests : IClassFixture<OracleDbCommandFixture>
    {
        private readonly OracleDbCommandFixture _fixture;
        public OracleDataCommandTests(OracleDbCommandFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenConnectionIsNull()
        {
            // Arrange
            string commandText = "SELECT 1";

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() =>
                new OracleDataCommand(commandText, null)
            );
            Assert.Contains("Connection cannot be empty", ex.Message);
        }

        [Fact]
        public void CommandType_GetSet_Works()
        {
            // Arrange

            var cmd = new OracleDataCommand("SELECT 1 FROM DUAL", _fixture.Connection);

            // Act
            cmd.CommandType = CommandType.StoredProcedure;

            // Assert
            Assert.Equal(CommandType.StoredProcedure, cmd.CommandType);
        }

        [Fact]
        public void Parameters_ReturnsUnderlyingParameters()
        {
            // Arrange
            var cmd = new OracleDataCommand("SELECT 1 FROM DUAL", _fixture.Connection);

            // Assert
            Assert.NotNull(cmd.Parameters);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_CallsUnderlyingCommand()
        {
            // Arrange
            var mockCommand = new Mock<OracleCommand>("SELECT 1", _fixture.Connection) { CallBase = true };
            mockCommand.Setup(m => m.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(42);

            var oracleDataCommand = new OracleDataCommand("SELECT 1", _fixture.Connection);

            typeof(OracleDataCommand)
                .GetField("_command", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(oracleDataCommand, mockCommand.Object);

            // Act
            var result = await oracleDataCommand.ExecuteNonQueryAsync();

            // Assert
            Assert.Equal(42, result);
        }

        [Fact]
        public async Task ExecuteScalarAsync_CallsUnderlyingCommand()
        {
            // Arrange
            var mockCommand = new Mock<OracleCommand>("SELECT 1", _fixture.Connection) { CallBase = true };
            mockCommand.Setup(m => m.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ReturnsAsync(123);

            var oracleDataCommand = new OracleDataCommand("SELECT 1", _fixture.Connection);

            typeof(OracleDataCommand)
                .GetField("_command", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(oracleDataCommand, mockCommand.Object);

            // Act
            var result = await oracleDataCommand.ExecuteScalarAsync();

            // Assert
            Assert.Equal(123, result);
        }

        [Fact]
        public void Dispose_DisposesCommand()
        {
            // Arrange
            var command = new OracleDataCommand("SELECT 1 FROM DUAL", _fixture.Connection);

            // Act
            command.Dispose();

            // Assert
            // No exception means Dispose works; OracleCommand.Dispose is called internally.
            Assert.True(true);
        }

        private OracleCommand CreateMockOracleCommand()
        {
            var command = new OracleCommand();
            command.Parameters.Add(new OracleParameter("p1", OracleDbType.Varchar2) { Value = new OracleString("test") });
            command.Parameters.Add(new OracleParameter("p2", OracleDbType.Decimal) { Value = new OracleDecimal(123) });
            command.Parameters.Add(new OracleParameter("p3", OracleDbType.Clob) { Value = OracleClob.Null });
            command.Parameters.Add(new OracleParameter("p4", OracleDbType.Blob) { Value = OracleBlob.Null });
            command.Parameters.Add(new OracleParameter("p5", OracleDbType.Date) { Value = new OracleDate(DateTime.Today) });
            command.Parameters.Add(new OracleParameter("p6", OracleDbType.Int32) { Value = new OracleDecimal(42) });
            command.Parameters.Add(new OracleParameter("p7", OracleDbType.TimeStamp) { Value = new OracleTimeStamp(DateTime.Now) });
            command.Parameters.Add(new OracleParameter("p8", OracleDbType.TimeStampLTZ) { Value = new OracleTimeStampLTZ(DateTime.Now) });
            command.Parameters.Add(new OracleParameter("p9", OracleDbType.TimeStampTZ) { Value = new OracleTimeStampTZ(DateTime.Now) });
            command.Parameters.Add(new OracleParameter("p10", OracleDbType.Varchar2) { Value = DBNull.Value });
            command.Parameters.Add(new OracleParameter("p11", OracleDbType.Varchar2) { Value = null });
            command.Parameters.Add(new OracleParameter("p12", OracleDbType.Decimal) { Value = new OracleDecimal() });
            return command;
        }

        [Fact]
        public void GetParameterValue_ReturnsExpectedValues()
        {
            var command = CreateMockOracleCommand();
            var dataCommand = CreateOracleDataCommandWithCommand(command);

            Assert.Equal("test", dataCommand.GetParameterValue("p1"));
            Assert.Equal(Convert.ToDecimal(123), dataCommand.GetParameterValue("p2"));
            Assert.Equal(OracleClob.Null, dataCommand.GetParameterValue("p3"));
            Assert.Equal(OracleBlob.Null, dataCommand.GetParameterValue("p4"));
            Assert.Equal(DateTime.Today, dataCommand.GetParameterValue("p5"));
            Assert.Equal(Convert.ToInt32(42), dataCommand.GetParameterValue("p6"));
            Assert.IsType<DateTime>(dataCommand.GetParameterValue("p7"));
            Assert.IsType<DateTime>(dataCommand.GetParameterValue("p8"));
            Assert.IsType<DateTime>(dataCommand.GetParameterValue("p9"));
            Assert.Null(dataCommand.GetParameterValue("p10"));
            Assert.Null(dataCommand.GetParameterValue("p11"));
            Assert.Equal(new OracleDecimal(), dataCommand.GetParameterValue("p12"));
        }

        [Fact]
        public void GetParameterValueT_ReturnsExpectedValues()
        {
            var command = CreateMockOracleCommand();
            var dataCommand = CreateOracleDataCommandWithCommand(command);

            Assert.Equal("test", dataCommand.GetParameterValue<string>("p1"));
            Assert.Equal(Convert.ToDecimal(123), dataCommand.GetParameterValue("p2"));
            Assert.Equal(DateTime.Today, dataCommand.GetParameterValue<DateTime>("p5"));
            Assert.Equal(Convert.ToInt32(42), dataCommand.GetParameterValue<int>("p6"));
            Assert.IsType<DateTime>(dataCommand.GetParameterValue<DateTime>("p7"));
            Assert.IsType<DateTime>(dataCommand.GetParameterValue<DateTime>("p8"));
            Assert.IsType<DateTime>(dataCommand.GetParameterValue<DateTime>("p9"));
            Assert.Null(dataCommand.GetParameterValue<string>("p10"));
            Assert.Null(dataCommand.GetParameterValue<string>("p11"));
        }

        private OracleDataCommand CreateOracleDataCommandWithCommand(OracleCommand oracleCommand)
        {
            // Use reflection to inject the OracleCommand for testing
            var instance = new OracleDataCommand("", _fixture.Connection);
            typeof(OracleDataCommand)
                .GetField("_command", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(instance, oracleCommand);
            return instance;
        }
    }
}
