using Mas.Api.Core;
using Mas.Api.Core.Implementation;
using Mas.Api.Core.Models;
using Mas.Common.Core.Interface;
using Mas.Common.Database.Interface;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;
using System.Net;

namespace Mas.Api.Tests.Core
{
    public class WorkstationServiceTests
    {
        private readonly Mock<ILogger<WorkstationService>> _loggerMock;
        private readonly Mock<IKeyVaultSecrets> _keyVaultServiceMock;
        private readonly Mock<IMongoDbRepository<MasWorkstationConfig>> _configRepositoryMock;
        private readonly WorkstationService _service;

        public WorkstationServiceTests()
        {
            _loggerMock = new Mock<ILogger<WorkstationService>>();
            _keyVaultServiceMock = new Mock<IKeyVaultSecrets>();
            _configRepositoryMock = new Mock<IMongoDbRepository<MasWorkstationConfig>>();
            _service = new WorkstationService(
                _keyVaultServiceMock.Object,
                _configRepositoryMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task GetWorkstationConfig_ReturnsWorkstationConfigResponse_WithAppInsightsConnectionString()
        {
            // Arrange
            var machineName = "machine";
            
            var config = new MasWorkstationConfig
            {
                WorkstationName = machineName,
                ShellVersion = "1.0",
                PluginName = "plugin",
                PluginVersion = "2.0",
                SscLocationId = 123,
                SscResourceGroupId = 456
            };
            var appInsightsUrl = "appinsights-connection-string";

            _configRepositoryMock.Setup(r => r.ReadDocumentAsync(It.IsAny<Expression<Func<MasWorkstationConfig, bool>>>()))
                .ReturnsAsync(config);
            _keyVaultServiceMock.Setup(k => k.GetSecretValueAsync<string>(Constants.appInConn)).ReturnsAsync(appInsightsUrl);

            // Act
            var result = await _service.GetWorkstationConfig(machineName);

            // Assert
            Assert.True(result.Success);
            Assert.Equal((int)HttpStatusCode.OK, result.StatusCode);
            Assert.Equal(Constants.Success, result.Message);

            var configResponse = Assert.IsType<WorkstationConfigResponse>(result.Value);
            Assert.Equal(config.WorkstationName, configResponse.WorkstationName);
            Assert.Equal(config.ShellVersion, configResponse.ShellVersion);
            Assert.Equal(config.PluginName, configResponse.PluginName);
            Assert.Equal(config.PluginVersion, configResponse.PluginVersion);
            Assert.Equal(config.SscLocationId, configResponse.SscLocationId);
            Assert.Equal(config.SscResourceGroupId, configResponse.SscResourceGroupId);
            Assert.Equal(appInsightsUrl, configResponse.AppInsightsConnectionString);
        }

        [Fact]
        public async Task GetWorkstationConfig_ReturnsUnprocessableContent_WhenConfigIsInvalid()
        {
            // Arrange
            var machineName = "machine";
            // Invalid config: missing PluginName and SscLocationId = 0
            var config = new MasWorkstationConfig
            {
                WorkstationName = machineName,
                ShellVersion = "1.0",
                PluginName = "",
                PluginVersion = "2.0",
                SscLocationId = 0,
                SscResourceGroupId = 456
            };

            _configRepositoryMock.Setup(r => r.ReadDocumentAsync(It.IsAny<Expression<Func<MasWorkstationConfig, bool>>>()))
                .ReturnsAsync(config);

            // Act
            var result = await _service.GetWorkstationConfig(machineName);

            // Assert
            Assert.False(result.Success);
            Assert.Equal((int)HttpStatusCode.UnprocessableContent, result.StatusCode);
            Assert.Equal(Constants.UnprocessableContent, result.Message);
            Assert.Null(result.Value);
        }

        [Fact]
        public void MapConfigResponse_MapsAllFieldsCorrectly()
        {
            // Use reflection to call private method for direct coverage
            var config = new MasWorkstationConfig
            {
                WorkstationName = "machine",
                ShellVersion = "1.0",
                PluginName = "plugin",
                PluginVersion = "2.0",
                SscLocationId = 123,
                SscResourceGroupId = 456,
                ResourceFunctionsApiVersion = 1,
                WorkUnitResultsApiVersion = 1,
                WorkUnitItemsApiVersion = 1,
                WorkStationApiVersion = 1,
            };
            var method = typeof(WorkstationService).GetMethod("MapConfigResponse", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var result = method.Invoke(_service, new object[] { config }) as WorkstationConfigResponse;

            Assert.NotNull(result);
            Assert.Equal(config.WorkstationName, result.WorkstationName);
            Assert.Equal(config.ShellVersion, result.ShellVersion);
            Assert.Equal(config.PluginName, result.PluginName);
            Assert.Equal(config.PluginVersion, result.PluginVersion);
            Assert.Equal(config.SscLocationId, result.SscLocationId);
            Assert.Equal(config.SscResourceGroupId, result.SscResourceGroupId);
            Assert.Equal(config.ResourceFunctionsApiVersion, result.ResourceFunctionsApiVersion);
            Assert.Equal(config.WorkStationApiVersion, result.WorkStationApiVersion);
            Assert.Equal(config.WorkUnitItemsApiVersion, result.WorkUnitItemsApiVersion);
            Assert.Equal(config.WorkUnitResultsApiVersion, result.WorkUnitResultsApiVersion);
        }
    }
}
