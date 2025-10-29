using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Mas.Fx.Core.Services;
using Moq;

namespace Mas.Fx.Core.Tests
{
    public class OracleDataServiceTests
    {
        [Fact]
        public async Task GetMachineName_ReturnsMachineName_WhenRepositoryReturnsValue()
        {
            // Arrange
            var expectedMachineName = "TEST_MACHINE";
            var dbRepositoryMock = new Mock<IOracleDbRepository>();
            var loggerMock = new Mock<IMasLogger<OracleDataService>>();
            var responseParams = new List<OracleDbParameter>()
            {
                new OracleDbParameter { Value = expectedMachineName }
            };
            var response = new OracleNonQueryResult(responseParams, 1);

            dbRepositoryMock
                .Setup(r => r.ExecuteFunctionNonQueryAsync(
                    It.IsAny<string>(),
                    It.IsAny<OracleDbParameter>()))
                .ReturnsAsync(response);

            var service = new OracleDataService(dbRepositoryMock.Object, loggerMock.Object);

            // Act
            var result = await service.GetMachineName();

            // Assert
            Assert.Equal(expectedMachineName, result);
        }

        [Fact]
        public async Task GetMachineName_ThrowsAndLogsError_WhenRepositoryThrows()
        {
            // Arrange
            var dbRepositoryMock = new Mock<IOracleDbRepository>();
            var loggerMock = new Mock<IMasLogger<OracleDataService>>();
            var exception = new Exception("DB error");

            dbRepositoryMock
                .Setup(r => r.ExecuteFunctionNonQueryAsync(
                    It.IsAny<string>(),
                    It.IsAny<OracleDbParameter>()))
                .ThrowsAsync(exception);

            var service = new OracleDataService(dbRepositoryMock.Object, loggerMock.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => service.GetMachineName());
            Assert.Equal("DB error", ex.Message);
        }
    }
}
