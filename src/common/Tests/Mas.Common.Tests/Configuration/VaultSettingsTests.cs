using Mas.Common.Configuration.Impl;

namespace Mas.Common.Tests.Configuration
{
    public class VaultSettingsTests
    {
        [Fact]
        public void Properties_SetAndGet_ReturnExpectedValues()
        {
            // Arrange
            var settings = new VaultSettings();

            // Act
            settings.VaultAddress = "https://vault.example.com";
            settings.Delimiter = ":";
            settings.KeyVaultIdentifierPrefix = "prefix-";

            // Assert
            Assert.Equal("https://vault.example.com", settings.VaultAddress);
            Assert.Equal(":", settings.Delimiter);
            Assert.Equal("prefix-", settings.KeyVaultIdentifierPrefix);
        }

        [Fact]
        public void Properties_DefaultValues_AreNull()
        {
            // Arrange
            var settings = new VaultSettings();

            // Assert
            Assert.Null(settings.VaultAddress);
            Assert.Null(settings.Delimiter);
            Assert.Null(settings.KeyVaultIdentifierPrefix);
        }
    }
}
