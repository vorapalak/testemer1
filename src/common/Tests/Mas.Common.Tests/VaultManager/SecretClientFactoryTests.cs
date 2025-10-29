using Azure.Security.KeyVault.Secrets;
using Mas.Common.Configuration.Impl;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.VaultManager;

namespace Mas.Common.Tests.VaultManager
{
    public class SecretClientFactoryTests
    {
        [Fact]
        public void CreateClient_ReturnsSecretClientInstance_WithValidParameters()
        {
            // Arrange
            var factory = new SecretClientFactory();
            var settings = new VaultSettings { VaultAddress = "https://test-vault.vault.azure.net/" };
            var options = new SecretClientOptions();

            // Act
            var client = factory.CreateClient(settings, options);

            // Assert
            Assert.NotNull(client);
            Assert.IsType<SecretClient>(client);
            Assert.Equal(new Uri(settings.VaultAddress), client.VaultUri);
        }

        [Fact]
        public void CreateClient_ReturnsSecretClientInstance_WithValidClietnIdParameters()
        {
            // Arrange
            var factory = new SecretClientFactory();
            var settings = new VaultSettings { VaultAddress = "https://test-vault.vault.azure.net/", ClientId="1234123412341241" };
            var options = new SecretClientOptions();

            // Act
            var client = factory.CreateClient(settings, options);

            // Assert
            Assert.NotNull(client);
            Assert.IsType<SecretClient>(client);
            Assert.Equal(new Uri(settings.VaultAddress), client.VaultUri);
        }

        [Fact]
        public void CreateClient_ThrowsArgumentNullException_WhenVaultAddressIsNull()
        {
            // Arrange
            var factory = new SecretClientFactory();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => factory.CreateClient(null!, new SecretClientOptions()));
        }

        [Fact]
        public void CreateClient_ThrowsUriFormatException_WhenVaultAddressIsInvalid()
        {
            // Arrange
            var factory = new SecretClientFactory();
            IVaultSettings invalidSettings = new VaultSettings
            {
                VaultAddress = "not-a-valid-uri"
            };

            // Act & Assert
            Assert.Throws<UriFormatException>(() => factory.CreateClient(invalidSettings, new SecretClientOptions()));
        }
    }
}
