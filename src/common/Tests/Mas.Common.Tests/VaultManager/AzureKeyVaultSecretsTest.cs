using Azure;
using Azure.Security.KeyVault.Secrets;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Interface;
using Mas.Common.Core.VaultManager;
using Moq;

namespace Mas.Common.Tests.VaultManager
{
    public class AzureKeyVaultSecretsTests
    {
        private readonly Mock<ISecretClientFactory> _secretClientFactoryMock;
        private readonly Mock<IVaultSettings> _vaultSettingsMock;
        private readonly Mock<ICache> _cacheMock;
        private readonly Mock<SecretClient> _secretClientMock;
        private readonly AzureKeyVaultSecrets _sut;

        public AzureKeyVaultSecretsTests()
        {
            _secretClientFactoryMock = new Mock<ISecretClientFactory>();
            _vaultSettingsMock = new Mock<IVaultSettings>();
            _cacheMock = new Mock<ICache>();
            _secretClientMock = new Mock<SecretClient>();

            _vaultSettingsMock.SetupGet(x => x.VaultAddress).Returns("https://test.vault.azure.net/");
            _vaultSettingsMock.SetupGet(x => x.Delimiter).Returns(":");
            _vaultSettingsMock.SetupGet(x => x.KeyVaultIdentifierPrefix).Returns("kv");

            _secretClientFactoryMock
                .Setup(f => f.CreateClient(It.IsAny<IVaultSettings>(), null))
                .Returns(_secretClientMock.Object);

            _sut = new AzureKeyVaultSecrets(_secretClientFactoryMock.Object, _vaultSettingsMock.Object, _cacheMock.Object);
        }

        [Fact]
        public async Task GetSecretValueAsync_ReturnsValueFromCache_WhenCacheHit()
        {
            _cacheMock.Setup(c => c.GetCache<string>("key")).Returns("\"cached\"");

            var result = await _sut.GetSecretValueAsync<string>("key");

            Assert.Equal("cached", result);
        }

        [Fact]
        public async Task GetSecretValueAsync_ReturnsValueFromVault_WhenCacheMiss()
        {
            _cacheMock.Setup(c => c.GetCache<string>("key")).Returns(string.Empty);

            var secret = SecretModel("vaultValue");
            var responseMock = Mock.Of<Response<KeyVaultSecret>>(r => r.Value == secret);

            _secretClientMock.Setup(c => c.GetSecretAsync("key", null, default))
                .ReturnsAsync(responseMock);

            var result = await _sut.GetSecretValueAsync<string>("key");

            Assert.Equal("vaultValue", result);
        }

        [Fact]
        public void GetSecretValue_ReturnsValueFromCache_WhenCacheHit()
        {
            _cacheMock.Setup(c => c.GetCache<string>("key")).Returns("\"cached\"");

            var result = _sut.GetSecretValue<string>("key");

            Assert.Equal("cached", result);
        }

        [Fact]
        public void GetSecretValue_ReturnsValueFromVault_WhenCacheMiss()
        {
            _cacheMock.Setup(c => c.GetCache<string>("key")).Returns(string.Empty);

            var secret = SecretModel("vaultValue");
            var responseMock = Mock.Of<Response<KeyVaultSecret>>(r => r.Value == secret);

            _secretClientMock.Setup(c => c.GetSecret("key", null, default))
                .Returns(responseMock);

            var result = _sut.GetSecretValue<string>("key");

            Assert.Equal("vaultValue", result);
        }

        [Fact]
        public async Task GetSecretValueTransformAsync_ReturnsDefault_WhenNotVaultKey()
        {
            var result = await _sut.GetSecretValueTransformAsync<string>("notvaultkey");

            Assert.Equal("notvaultkey", result);
        }

        [Fact]
        public async Task GetSecretValueTransformAsync_CallsGetSecretValueAsync_WhenVaultKey()
        {
            var key = "kv:mysecret";
            _vaultSettingsMock.SetupGet(x => x.Delimiter).Returns(":");
            _vaultSettingsMock.SetupGet(x => x.KeyVaultIdentifierPrefix).Returns("kv");
            _cacheMock.Setup(c => c.GetCache<string>(key)).Returns("\"cached\"");

            var result = await _sut.GetSecretValueTransformAsync<string>(key);

            Assert.Equal("cached", result);
        }

        [Fact]
        public void GetSecretValueTransform_ReturnsDefault_WhenNotVaultKey()
        {
            var result = _sut.GetSecretValueTransform<string>("notvaultkey");

            Assert.Equal("notvaultkey", result);
        }

        [Fact]
        public void GetSecretValueTransform_CallsGetSecretValue_WhenVaultKey()
        {
            var key = "kv:mysecret";
            _vaultSettingsMock.SetupGet(x => x.Delimiter).Returns(":");
            _vaultSettingsMock.SetupGet(x => x.KeyVaultIdentifierPrefix).Returns("kv");
            _cacheMock.Setup(c => c.GetCache<string>(key)).Returns("\"cached\"");

            var result = _sut.GetSecretValueTransform<string>(key);

            Assert.Equal("cached", result);
        }

        private static KeyVaultSecret SecretModel(string value)
        {
            return new KeyVaultSecret("key", value);
        }
    }
}
