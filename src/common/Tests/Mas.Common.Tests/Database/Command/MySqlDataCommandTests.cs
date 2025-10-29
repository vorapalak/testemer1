using Mas.Common.Database.Command;
using Mas.Common.Tests.Database.MySql;
using MySqlConnector;
using System.Data;

namespace Mas.Common.Tests.Database.Command
{
    [CLSCompliant(false)]
    public class MySqlDataCommandTests : IDisposable
    {
        private MySqlConnection? _connection { get; }

        public MySqlDataCommandTests()
        {
            var connStr = new MySqlConnectionTests().ConnectionString;
            _connection = new MySqlConnection(connStr);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenConnectionIsNull()
        {
            // Arrange
            string commandText = "SELECT 1";

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() => new MySqlDataCommand(commandText, null));
            Assert.Contains("Connection cannot be empty", ex.Message);
        }

        [Fact]
        public void CommandType_GetSet_Works()
        {
            // Arrange
            using var cmd = new MySqlDataCommand("SELECT 1 FROM DUAL", _connection);

            // Act
            cmd.CommandType = CommandType.StoredProcedure;

            // Assert
            Assert.Equal(CommandType.StoredProcedure, cmd.CommandType);
        }

        [Fact]
        public void Parameters_ReturnsUnderlyingParameters()
        {
            // Arrange
            using var cmd = new MySqlDataCommand("SELECT 1 FROM DUAL", _connection);

            // Assert
            Assert.NotNull(cmd.Parameters);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_CallsUnderlyingCommand()
        {
            await _connection.OpenAsync();
            // Arrange
            using var command = new MySqlDataCommand("SELECT 1", _connection);
            // Act
            var result = await command.ExecuteNonQueryAsync();
            // Assert
            Assert.IsType<int>(result);
        }

        [Fact]
        public async Task ExecuteScalarAsync_CallsUnderlyingCommand()
        {
            await _connection.OpenAsync();
            // Arrange
            using var command = new MySqlDataCommand("SELECT 1", _connection);
            var result = await command.ExecuteScalarAsync();

            // Assert
            Assert.IsType<int>(result);
        }

        [Fact]
        public void Dispose_DisposesCommand()
        {
            // Arrange
            using var command = new MySqlDataCommand("SELECT 1 FROM DUAL", _connection);

            // Act
            command.Dispose();

            // Assert
            // No exception means Dispose works; MySqlCommand.Dispose is called internally.
            Assert.True(true);
        }

        private MySqlCommand CreateMockMySqlCommand()
        {
            var command = new MySqlCommand();
            command.Parameters.Add(new MySqlParameter("@p1", MySqlDbType.Int32) { Value = 42 });
            command.Parameters.Add(new MySqlParameter("@p2", MySqlDbType.VarChar) { Value = "hello" });
            command.Parameters.Add(new MySqlParameter("@p3", MySqlDbType.Decimal) { Value = 123.45m });
            command.Parameters.Add(new MySqlParameter("@p4", MySqlDbType.Blob) { Value = new byte[] { 1, 2, 3 } });
            command.Parameters.Add(new MySqlParameter("@p5", MySqlDbType.DateTime) { Value = new DateTime(2024, 6, 1) });
            command.Parameters.Add(new MySqlParameter("@p6", MySqlDbType.Double) { Value = 42 });
            command.Parameters.Add(new MySqlParameter("@p7", MySqlDbType.VarChar) { Value = DBNull.Value });
            command.Parameters.Add(new MySqlParameter("@p8", MySqlDbType.VarChar) { Value = null });
            return command;
        }

        [Fact]
        public void GetParameterValue_ReturnsExpectedValues()
        {
            using var command = CreateMockMySqlCommand();
            var dataCommand = CreateMySqlDataCommandWithCommand(command);

            Assert.Equal(42, dataCommand.GetParameterValue("@p1"));
            Assert.Equal("hello", dataCommand.GetParameterValue("@p2"));
            Assert.Equal(123.45m, dataCommand.GetParameterValue("@p3"));
            Assert.Equal(new byte[] { 1, 2, 3 }, dataCommand.GetParameterValue("@p4"));
            Assert.Equal(new DateTime(2024, 6, 1), dataCommand.GetParameterValue("@p5"));
            Assert.Equal(Convert.ToDouble(42), dataCommand.GetParameterValue("@p6"));
            Assert.Null(dataCommand.GetParameterValue("@p7"));
            Assert.Null(dataCommand.GetParameterValue("@p8"));
        }

        [Fact]
        public void GetParameterValueT_ReturnsExpectedValues()
        {
            using var command = CreateMockMySqlCommand();
            var dataCommand = CreateMySqlDataCommandWithCommand(command);

            Assert.Equal(42, dataCommand.GetParameterValue<int>("@p1"));
            Assert.Equal("hello", dataCommand.GetParameterValue<string>("@p2"));
            Assert.Equal(123.45m, dataCommand.GetParameterValue<decimal>("@p3"));
            Assert.Equal(new byte[] { 1, 2, 3 }, dataCommand.GetParameterValue<byte[]>("@p4"));
            Assert.Equal(new DateTime(2024, 6, 1), dataCommand.GetParameterValue<DateTime>("@p5"));
            Assert.Equal(42, dataCommand.GetParameterValue<double>("@p6"));
            Assert.Null(dataCommand.GetParameterValue<string>("@p7"));
            Assert.Null(dataCommand.GetParameterValue<string>("@p8"));
        }

        private MySqlDataCommand CreateMySqlDataCommandWithCommand(MySqlCommand mySqlCommand)
        {
            // Use reflection to inject the MySqlCommand for testing
            var instance = new MySqlDataCommand("", _connection);
            typeof(MySqlDataCommand)
                .GetField("_command", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(instance, mySqlCommand);
            return instance;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            _connection?.Dispose();
        }
    }
}
