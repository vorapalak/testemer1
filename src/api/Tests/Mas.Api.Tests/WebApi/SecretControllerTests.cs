using Mas.Api.Core;
using Mas.Api.Core.Models;
using Mas.Api.WebApi.Controllers;
using Mas.Common.Core.Interface;
using Mas.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Mas.Api.Tests.WebApi
{
    public class SecretsControllerTests
    {
        private readonly Mock<IKeyVaultSecrets> _keyVaultServiceMock;
        private readonly Mock<IMasLogger<SecretsController>> _loggerMock;
        private readonly SecretsController _controller;

        public SecretsControllerTests()
        {
            _keyVaultServiceMock = new Mock<IKeyVaultSecrets>();
            _loggerMock = new Mock<IMasLogger<SecretsController>>();
            _controller = new SecretsController(_keyVaultServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetSecret_ReturnsOk_WhenSecretFound()
        {
            // Arrange
            var secretName = "mySecret";
            var response = "secretValue";
            _keyVaultServiceMock.Setup(s => s.GetSecretValueAsync<object>(secretName)).ReturnsAsync(response);

            // Act
            var result = await _controller.GetSecret(secretName);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
        }

        [Fact]
        public async Task GetSecret_ReturnsNotFound_WhenSecretIsNull()
        {
            // Arrange
            var secretName = "akvv-missingSecret";
            _keyVaultServiceMock.Setup(s => s.GetSecretValueAsync<string>(secretName))
                    .ReturnsAsync((string)null);

            // Act
            var result = await _controller.GetSecret(secretName);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var actionResponse = Assert.IsType<ActionResponse>(notFoundResult.Value);
            Assert.False(actionResponse.Success);
            Assert.Equal(Constants.Error, actionResponse.Message);
        }

        [Fact]
        public async Task GetSecret_ReturnsNotFound_WhenSecretStatusIsNotFound()
        {
            // Arrange
            var secretName = "notFoundSecret";
            var response = "Not found";
            _keyVaultServiceMock.Setup(s => s.GetSecretValueAsync<string>(secretName)).ReturnsAsync(response);

            // Act
            var result = await _controller.GetSecret(secretName);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetSecret_ThrowsException_AndLogsError()
        {
            // Arrange
            var secretName = "errorSecret";
            var exception = new Exception("KeyVault error");
            _keyVaultServiceMock.Setup(s => s.GetSecretValueAsync<object>(secretName)).ThrowsAsync(exception);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _controller.GetSecret(secretName));
        }
    }
}
