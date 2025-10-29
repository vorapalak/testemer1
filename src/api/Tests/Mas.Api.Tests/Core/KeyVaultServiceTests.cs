using Azure.Security.KeyVault.Secrets;
using Mas.Common.Configuration.Impl;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Interface;
using Mas.Common.Core.VaultManager;
using Moq;

namespace Mas.Api.Tests.Core
{
    public class KeyVaultServiceTests
    {
        private readonly Mock<ISecretClientFactory> _secretClientMock;
        private IKeyVaultSecrets _service;
        private readonly IVaultSettings _settings;
        private readonly Mock<ICache> _mockCache;


        public KeyVaultServiceTests()
        {
            _settings = new VaultSettings();
            _mockCache = new Mock<ICache>();
            _secretClientMock = new Mock<ISecretClientFactory>();
            _settings.VaultAddress = "https://mock-keyvault.vault.azure.net/";
            _settings.Delimiter = "-";
            _settings.KeyVaultIdentifierPrefix = "akvv";
        }

        [Fact]
        public async Task GetSecret_ReturnsSuccess_WhenSecretFound()
        {
            // Arrange
            var secretName = "akvv-mock_Secret";
            var secretValue = "mock_secretValue";

            SetupFakeSecretClient((secretName, secretValue));

            _service = new AzureKeyVaultSecrets(_secretClientMock.Object, _settings, _mockCache.Object);
            _secretClientMock
                .Setup(s => s.CreateClient(_settings, It.IsAny<SecretClientOptions>())).Returns(new Fakes.SecretClientFake());

            // Act
            var result = await _service.GetSecretValueAsync<string>(secretName);

            // Assert
            Assert.Equal(secretValue, result);
        }

        [Fact]
        public async Task GetSecret_ReturnsError_WhenSecretIsNull()
        {
            // Arrange
            var secretName = "akvv-mock_missingSecret";
            SetupFakeSecretClient();

            _service = new AzureKeyVaultSecrets(_secretClientMock.Object, _settings, _mockCache.Object);
            var result = await _service.GetSecretValueAsync<string>(secretName);
            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetSecret_ReturnsError_WhenRequestFailedExceptionThrown()
        {
            // Arrange
            var secretName = "mock_errorSecret";

            SetupFakeSecretClientThowException();

            _service = new AzureKeyVaultSecrets(_secretClientMock.Object, _settings, _mockCache.Object);

            // Act
            await Assert.ThrowsAsync<Azure.RequestFailedException>(async () => await _service.GetSecretValueAsync<string>(secretName));
        }

        private void SetupFakeSecretClient(params (string name, string value)[] secrets)
        {
            var fakeClient = new Fakes.SecretClientFake();
            foreach (var (name, value) in secrets)
            {
                fakeClient.AddSecret(name, value);
            }
            _secretClientMock.Setup(s => s.CreateClient(_settings, It.IsAny<SecretClientOptions>())).Returns(fakeClient);
        }

        private void SetupFakeSecretClientThowException()
        {
            var fakeClient = new Fakes.SecretClientFake();
            fakeClient.ThrowOnGet(new Azure.RequestFailedException(404, "NotFound", "SecretNotFound", null));
            _secretClientMock.Setup(s => s.CreateClient(_settings, It.IsAny<SecretClientOptions>())).Returns(fakeClient);
        }
    }
}
