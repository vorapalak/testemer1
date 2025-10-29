using Mas.Common.Configuration.Enums;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Extensions;
using Mas.Common.Core.Interface;
using Mas.Common.Core.VaultManager;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace Mas.Common.Tests.Extensions
{
    public class KeyVaultBootstrapExtensionsTests
    {
        private readonly Mock<ICache> _mockCache;
        private readonly Mock<IVaultSettings> _mockVaultSettings;
        private readonly Mock<ISecretClientFactory> _mockSecretClientFactory;
        private readonly Mock<IKeyVaultSecrets> _mockSecretSecrets;

        public KeyVaultBootstrapExtensionsTests()
        {
            _mockCache = new Mock<ICache>();
            _mockVaultSettings = new Mock<IVaultSettings>();
            _mockSecretClientFactory = new Mock<ISecretClientFactory>();
            _mockSecretSecrets = new Mock<IKeyVaultSecrets>();

            _mockVaultSettings.SetupGet(c => c.VaultAddress).Returns("https://vault.example.com");
            _mockVaultSettings.SetupGet(c => c.KeyVaultIdentifierPrefix).Returns("akv");
            _mockVaultSettings.SetupGet(c => c.Delimiter).Returns("-");
        }

        [Fact]
        public void AddKeyVault_WithAzureVaultType_RegistersAzureKeyVaultSecrets()
        {
            // Arrange
            var services = new ServiceCollection();
            // Act
            services.AddMemoryCache();
            services.TryAdd(ServiceDescriptor.Singleton<ICache>(_mockCache.Object));
            services.TryAdd(ServiceDescriptor.Singleton<IVaultSettings>(_mockVaultSettings.Object));
            services.TryAdd(ServiceDescriptor.Singleton<ISecretClientFactory>(_mockSecretClientFactory.Object));
            services.TryAdd(ServiceDescriptor.Singleton<IKeyVaultSecrets>(_mockSecretSecrets.Object));
            services.AddKeyVault(VaultType.Azure);

            // Assert
            var provider = services.BuildServiceProvider();
            var service = provider.GetService<IKeyVaultSecrets>();
            Assert.NotNull(service);
            Assert.IsType<AzureKeyVaultSecrets>(service);

            // Verify mocks
            _mockVaultSettings.VerifyGet(c => c.VaultAddress, Times.AtLeastOnce());
        }

        [Fact]
        public void AddKeyVault_WithUnsupportedVaultType_ThrowsArgumentException()
        {
            // Arrange
            var services = new ServiceCollection();

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => services.AddKeyVault(null));
            Assert.Contains("Unsupported vault type", ex.Message.Split(Environment.NewLine)[0]);
        }

        [Theory]
        [InlineData("123", 123)]
        [InlineData("true", true)]
        [InlineData("\"TestString\"", "TestString")]
        public void GetSecretFromCache_PrimitiveTypes_ReturnsConvertedValue<T>(string response, T expected)
        {
            // Act
            var result = response.GetSecretFromCache<T>();

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetSecretFromCache_ComplexType_DeserializesValue()
        {
            // Arrange
            var obj = new KeyVaultMockClass { Id = 1, Name = "Test" };
            var json = System.Text.Json.JsonSerializer.Serialize(obj);

            // Act
            var result = json.GetSecretFromCache<KeyVaultMockClass>();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(obj.Id, result.Id);
            Assert.Equal(obj.Name, result.Name);
        }

        [Fact]
        public void GetSecretFromCache_EmptyString_ReturnsDefault()
        {
            // Act
            var result = "".GetSecretFromCache<int>();

            // Assert
            Assert.Equal(default(int), result);
        }

        private class KeyVaultMockClass
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}
