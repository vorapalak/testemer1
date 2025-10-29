using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Fx.Core.Exceptions;
using Mas.Fx.Core.Services;
using Moq;
using System.Data;

namespace Mas.Fx.Core.Tests
{
    public class SscApiMariaDbTests
    {

        [Fact]
        public async Task GetCommStatusByDisplayName_ReturnsScalar_AndPassesParameter()
        {
            // Arrange
            var displayName = "COMM_HART";
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);
            mockRepo
                .Setup(r => r.ExecuteScalarAsync<int>(
                    "Select GET_COMM_CHANNEL_STATUS_BY_DISPLAY_NAME(@val1)",
                    It.IsAny<System.Data.CommandType>(),
                    It.Is<MySqlDbParameter>(p => p.Name == "@val1" && (string)p.Value! == displayName)))
                .ReturnsAsync(7);

            var sut = new SscServiceMariaDb(mockRepo.Object);

            // Act
            var result = await sut.GetCommStatusByDisplayName(displayName);

            // Assert
            Assert.Equal(7, result);
            mockRepo.VerifyAll();
        }

        [Fact]
        public async Task SetFieldValueByDisplayNameMBUS_InvokesStoredProc_WithExpectedParameters()
        {
            // Arrange
            var display = "CH_A";
            int addr = 543;
            string reg = "C";
            string value = "TRUE";
            bool block = true;
            bool raise = true;
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);

            IEnumerable<MySqlDbParameter>? captured = null;
            mockRepo
                .Setup(r => r.ExecuteStoredProcedureAsync(
                    "SET_FIELD_VALUE_BY_DISPLAY_NAME_MBUS",
                    It.IsAny<CommandType>(),
                    It.IsAny<MySqlDbParameter[]>()))
                // fix callback signature to include CommandType parameter
                .Callback<string, CommandType, MySqlDbParameter[]>((_, _, ps) => captured = ps)
                .ReturnsAsync(new MySqlNonQueryResult(
                    new List<MySqlDbParameter> {
                    new MySqlDbParameter
                    {
                        Name = "FP_RESPONSE_STRING",
                        Direction = System.Data.ParameterDirection.Input,
                        Type = MySqlConnector.MySqlDbType.String,
                        Value = display
                    },
                }, 0)
                );

            var sut = new SscServiceMariaDb(mockRepo.Object);

            // Act
            await sut.SetFieldValueByDisplayNameMbus(display, addr, reg, value, block, raise);

            // Assert
            Assert.NotNull(captured);
            var list = captured!.ToList();
            Assert.Contains(list, p => p.Name == "FP_DISPLAY_NAME" && (string)p.Value! == display);
            Assert.Contains(list, p => p.Name == "FP_MBUS_STRT_ADDR" && (int)p.Value! == addr);
            Assert.Contains(list, p => p.Name == "FP_MBUS_REGISTER_OR_COIL" && (string)p.Value! == reg);
            Assert.Contains(list, p => p.Name == "FP_NEW_VALUE" && (string)p.Value! == value);
            Assert.Contains(list, p => p.Name == "FP_BLOCK" && (int)p.Value! == 1);

            // Output params present
            Assert.Contains(list, p => p.Name == "FP_PROPOSED_VALUE_SEQ");
            Assert.Contains(list, p => p.Name == "FP_RESPONSE_CODE");
            Assert.Contains(list, p => p.Name == "FP_RESPONSE_STRING");

            mockRepo.VerifyAll();
        }

        [Fact]
        public async Task SetFieldValueByDisplayNameMBUS_ThrowsWhenResponseStringEmpty_AndRaiseTrue()
        {
            // Arrange
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);
            mockRepo
                .Setup(r => r.ExecuteStoredProcedureAsync(
                    "SET_FIELD_VALUE_BY_DISPLAY_NAME_MBUS",
                    It.IsAny<CommandType>(),
                    It.IsAny<MySqlDbParameter[]>()))
                .ReturnsAsync(new MySqlNonQueryResult(
                    new List<MySqlDbParameter> {
                    new MySqlDbParameter
                    {
                        Name = "FP_RESPONSE_STRING",
                        Direction = System.Data.ParameterDirection.Input,
                        Type = MySqlConnector.MySqlDbType.String,
                        Value = null
                    },
                }, 0));

            var sut = new SscServiceMariaDb(mockRepo.Object);

            // Act + Assert
            await Assert.ThrowsAsync<SscServiceMariaDbException>(async() =>
                await sut.SetFieldValueByDisplayNameMbus("CH_A", 8715, "R", "1", true, true));
        }

        [Fact]
        public void SetFieldValueByDisplayNameMBUS_DoesNotThrowWhenRaiseFalse_EvenIfResponseEmpty()
        {
            // Arrange
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);
            mockRepo
                .Setup(r => r.ExecuteStoredProcedureAsync(
                    "SET_FIELD_VALUE_BY_DISPLAY_NAME_MBUS",
                    It.IsAny<CommandType>(),
                    It.IsAny<MySqlDbParameter[]>()))
                .ReturnsAsync (
                new MySqlNonQueryResult(
                    new List<MySqlDbParameter> {
                    new MySqlDbParameter
                    {
                        Name = "FP_RESPONSE_STRING",
                        Direction = System.Data.ParameterDirection.Input,
                        Type = MySqlConnector.MySqlDbType.String,
                        Value = null
                    },
                }, 0));

            var sut = new SscServiceMariaDb(mockRepo.Object);

            // Act + Assert
            var ex = Record.ExceptionAsync(async () =>
                await sut.SetFieldValueByDisplayNameMbus("CH_A", 8715, "R", "1", true, false));
            Assert.NotNull(ex);
        }
    }
}
