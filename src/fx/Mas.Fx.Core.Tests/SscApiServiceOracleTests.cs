using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Logging;
using Mas.Fx.Core.Models;
using Mas.Fx.Core.Services;
using Moq;
using Newtonsoft.Json;

namespace Mas.Fx.Core.Tests
{
    public class SscApiServiceOracleTests
    {
        private readonly Mock<IOracleDbRepository> _dbRepoMock;
        private readonly Mock<IMasLogger<SscApiServiceOracle>> _loggerMock;
        private readonly SscApiServiceOracle _service;

        public SscApiServiceOracleTests()
        {
            _dbRepoMock = new Mock<IOracleDbRepository>(MockBehavior.Strict);
            _loggerMock = new Mock<IMasLogger<SscApiServiceOracle>>(MockBehavior.Loose);

            // Default behavior for ExecuteWithPollyAsync: run the provided function and return its result
            _dbRepoMock
                .Setup(r => r.ExecuteWithPollyAsync(
                    It.IsAny<Func<Task<OracleNonQueryResult>>>(),
                    It.IsAny<Func<int, Exception, int>>()))
                .Returns((Func<Task<OracleNonQueryResult>> func, Func<int, Exception, int> retry) => func());

            _service = new SscApiServiceOracle(_dbRepoMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task InitResourceFunctions_ReturnsResponse_WhenSuccessCode()
        {
            // Arrange
            var expectedFunctions = new List<MasSscFunction> { new MasSscFunction() };
            var responseObj = new MasSscInitResourceFunctionsResponse { Functions = expectedFunctions };
            var json = JsonConvert.SerializeObject(responseObj);

            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "200" },
                    new OracleDbParameter { Name = "result", Value = json }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var request = new MasSscInitResourceFunctionsRequest
            {
                Request = new MasSscInitResourceFunctionsRequestBody()
            };

            // Act
            var responseModel = await _service.InitResourceFunctions(request);
            var response = (MasSscInitResourceFunctionsResponse)responseModel.Value;

            // Assert
            Assert.NotNull(response);
            Assert.NotNull(response.Functions);
            Assert.Single(response.Functions);
            _dbRepoMock.Verify(r => r.ExecuteWithPollyAsync(It.IsAny<Func<Task<OracleNonQueryResult>>>(), It.IsAny<Func<int, Exception, int>>()), Times.Once);
            _dbRepoMock.Verify(r => r.ExecuteFunctionNonQueryAsync(It.IsAny<string>(), It.IsAny<OracleDbParameter[]>()), Times.Once);
        }

        [Fact]
        public async Task InitResourceFunctions_ReturnsNull_WhenErrorCode()
        {
            // Arrange
            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "500" },
                    new OracleDbParameter { Name = "p_response_description", Value = "Error" },
                    new OracleDbParameter { Name = "result", Value = "" }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var request = new MasSscInitResourceFunctionsRequest
            {
                Request = new MasSscInitResourceFunctionsRequestBody()
            };

            // Act
            var responseModel = await _service.InitResourceFunctions(request);

            // Assert
            Assert.Null(responseModel.Value);
        }

        [Fact]
        public async Task InitResourceFunctions_ThrowsArgumentNullException_WhenRequestIsNull()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => _service.InitResourceFunctions(null));
        }

        [Fact]
        public async Task InitWorkstation_ReturnsResponse_WhenSuccessCode()
        {
            // Arrange
            var expectedWorkstation = new MasSscWorkstation
            {
                ResourceGroupName = "TestGroup",
                Resources = new List<MasSscResource>(),
                Processes = new List<MasSscProcess>(),
                ValidEmployees = new List<MasSscEmployee>()
            };
            var json = JsonConvert.SerializeObject(expectedWorkstation);

            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "200" },
                    new OracleDbParameter { Name = "result", Value = json }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            // Act
            var responseModel = await _service.InitWorkstation(1, 2);
            var response = (MasSscWorkstation)responseModel.Value;

            // Assert
            Assert.NotNull(response);
            Assert.Equal("TestGroup", response.ResourceGroupName);
        }

        [Fact]
        public async Task InitWorkstation_ReturnsNull_WhenErrorCode()
        {
            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "500" },
                    new OracleDbParameter { Name = "p_response_description", Value = "Error" },
                    new OracleDbParameter { Name = "result", Value = "" }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var response = await _service.InitWorkstation(1, 2);

            Assert.Null(response.Value);
        }

        [Fact]
        public async Task InitWorkUnitItems_ReturnsResponse_WhenSuccessCode()
        {
            // Arrange
            var expectedItems = new List<MasSscWorkUnitItemLookup> { new MasSscWorkUnitItemLookup() };
            var responseObj = new MasSscInitWorkUnitItemsResponse { WorkUnitItems = expectedItems };
            var json = JsonConvert.SerializeObject(responseObj);

            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "200" },
                    new OracleDbParameter { Name = "result", Value = json }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var response = await _service.InitWorkUnitItems(1, 123, 456);

            Assert.NotNull(response);
            Assert.NotNull((MasSscInitWorkUnitItemsResponse)response.Value);
            Assert.Single(((MasSscInitWorkUnitItemsResponse)response.Value).WorkUnitItems);
        }

        [Fact]
        public async Task InitWorkUnitItems_ReturnsNull_WhenErrorCode()
        {
            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "500" },
                    new OracleDbParameter { Name = "p_response_description", Value = "Error" },
                    new OracleDbParameter { Name = "result", Value = "" }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var response = await _service.InitWorkUnitItems(1, 123, 456);

            Assert.Null((response.Value));
        }

        [Fact]
        public async Task WriteResults_ReturnsRawJsonString_WhenSuccessCode()
        {
            // Arrange
            var json = JsonConvert.SerializeObject(new { status = 200 });

            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "200" },
                    new OracleDbParameter { Name = "p_response_description", Value = "Success" },
                    new OracleDbParameter { Name = "result", Value = json }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var request = new MasSscWriteResultsRequest
            {
                LocationId = 1,
                ResourceGroupId = 2,
                ResourceId = 3,
                ProcessId = 4,
                EmployeeId = "E123",
                WorkUnits = new List<MasSscWriteResultsWorkUnit>()
            };

            // Act
            var response = await _service.WriteResults(1, request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(200, response.StatusCode);
            Assert.Equal("Success", response.Message);
            Assert.Equal(json, response.Value as string);
        }

        [Fact]
        public async Task WriteResults_ReturnsResponseModelWithError_WhenErrorCode()
        {
            // Arrange
            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "500" },
                    new OracleDbParameter { Name = "p_response_description", Value = "Error" },
                    new OracleDbParameter { Name = "result", Value = "" }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var request = new MasSscWriteResultsRequest
            {
                LocationId = 1,
                ResourceGroupId = 2,
                ResourceId = 3,
                ProcessId = 4,
                EmployeeId = "E123",
                WorkUnits = new List<MasSscWriteResultsWorkUnit>()
            };

            // Act
            var response = await _service.WriteResults(1, request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(500, response.StatusCode);
            Assert.Equal("Error", response.Message);
            Assert.Null(response.Value);
        }

        [Fact]
        public async Task WriteResults_ThrowsArgumentNullException_WhenRequestIsNull()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => _service.WriteResults(1, null));
        }

        [Fact]
        public async Task ExecuteWithPollyAsync_InvokesRetryCallback()
        {
            // Arrange
            var retryInvocations = 0;
            var ex = new InvalidOperationException("boom");

            _dbRepoMock.Reset();

            _dbRepoMock
                .Setup(r => r.ExecuteWithPollyAsync(
                    It.IsAny<Func<Task<OracleNonQueryResult>>>(),
                    It.IsAny<Func<int, Exception, int>>()))
                .Returns(async (Func<Task<OracleNonQueryResult>> func, Func<int, Exception, int> retry) =>
                {
                    // simulate two retries before success
                    retryInvocations += retry(1, ex);
                    retryInvocations += retry(2, ex);
                    return await func();
                });

            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "200" },
                    new OracleDbParameter { Name = "result", Value = JsonConvert.SerializeObject(new MasSscInitResourceFunctionsResponse()) }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()
            )).ReturnsAsync(oracleResult);

            var request = new MasSscInitResourceFunctionsRequest { Request = new MasSscInitResourceFunctionsRequestBody() };

            // Act
            var res = await _service.InitResourceFunctions(request);

            // Assert
            Assert.NotNull(res);
            Assert.True(retryInvocations > 0);
        }

        [Fact]
        public async Task WriteResults_UsesCamelCaseSerialization_ForJsonRequestParameter()
        {
            // Arrange
            string? capturedJson = null;

            var oracleResult = new OracleNonQueryResult(
                new List<OracleDbParameter>
                {
                    new OracleDbParameter { Name = "p_response_code", Value = "200" },
                    new OracleDbParameter { Name = "result", Value = JsonConvert.SerializeObject(new { ok = true }) }
                },
                0
            );

            _dbRepoMock.Setup(r => r.ExecuteFunctionNonQueryAsync(
                It.IsAny<string>(),
                It.IsAny<OracleDbParameter[]>()))
                .Callback<string, OracleDbParameter[]>((fn, parms) =>
                {
                    // try to find a string parameter that looks like JSON and contains locationId in camelCase
                    foreach (var p in parms)
                    {
                        if (p?.Value is string s && s.Contains("locationId"))
                        {
                            capturedJson = s;
                            break;
                        }
                    }
                })
                .ReturnsAsync(oracleResult);

            var request = new MasSscWriteResultsRequest
            {
                LocationId = 11,
                ResourceGroupId = 22,
                ResourceId = 33,
                ProcessId = 44,
                EmployeeId = "E007",
                WorkUnits = new List<MasSscWriteResultsWorkUnit>()
            };

            // Act
            var _ = await _service.WriteResults(1, request);

            // Assert
            Assert.NotNull(capturedJson);
            Assert.Contains("\"locationId\":", capturedJson);
            Assert.Contains("\"resourceGroupId\":", capturedJson);
            Assert.Contains("\"resourceId\":", capturedJson);
            Assert.Contains("\"processId\":", capturedJson);
            Assert.Contains("\"employeeId\":", capturedJson);
        }
    }
}
