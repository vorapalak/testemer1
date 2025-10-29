using Mas.Common.Core.Extensions;
using Mas.Common.Core.Interface;
using Moq;

namespace Mas.Common.Tests.Extensions
{
    public class TransformConfigurationExtensionsTests
    {
        private class TestOptions
        {
            public string Secret { get; set; }
            public string Ignored { get; set; }
            public int Number { get; set; }
            public NestedOptions Nested { get; set; }
        }

        private class NestedOptions
        {
            public string NestedSecret { get; set; }
        }

        [Fact]
        public void TransformConfiguration_TransformsStringPropertiesExceptIgnored()
        {
            // Arrange
            var options = new TestOptions
            {
                Secret = "my-secret",
                Ignored = "do-not-transform",
                Number = 42,
                Nested = new NestedOptions { NestedSecret = "nested-secret" }
            };
            var ignoreList = new[] { "do-not-transform" };

            var mockVault = new Mock<IKeyVaultSecrets>();
            mockVault.Setup(x => x.GetSecretValueTransform<string>("my-secret")).Returns("transformed-secret");
            mockVault.Setup(x => x.GetSecretValueTransform<string>("nested-secret")).Returns("transformed-nested");
            // Should not be called for ignored
            mockVault.Setup(x => x.GetSecretValueTransform<string>("do-not-transform")).Returns("should-not-be-used");

            // Act
            options.TransformConfiguration(mockVault.Object, ignoreList);

            // Assert
            Assert.Equal("transformed-secret", options.Secret);
            Assert.Equal("do-not-transform", options.Ignored);
            Assert.Equal(42, options.Number);
            Assert.NotNull(options.Nested);
            Assert.Equal("transformed-nested", options.Nested.NestedSecret);
        }

        [Fact]
        public void TransformConfiguration_DoesNothing_WhenOptionsIsNull()
        {
            // Arrange
            var mockVault = new Mock<IKeyVaultSecrets>();

            // Act & Assert
            // Should not throw
            ((object)null).TransformConfiguration(mockVault.Object, null);

            // Not null assert to avoid issue
            Assert.NotNull(mockVault.Object);
        }

        [Fact]
        public void TransformConfiguration_DoesNothing_WhenConfigProviderIsNull()
        {
            // Arrange
            var options = new TestOptions();

            // Act & Assert
            // Should not throw
            options.TransformConfiguration(null, null);

            // Not null assert to avoid issue
            Assert.NotNull(options);
        }

        [Fact]
        public void TransformConfiguration_HandlesArrayOfOptions()
        {
            // Arrange
            var optionsArray = new[]
            {
                new TestOptions { Secret = "secret1" },
                new TestOptions { Secret = "secret2" }
            };
            var mockVault = new Mock<IKeyVaultSecrets>();
            mockVault.Setup(x => x.GetSecretValueTransform<string>("secret1")).Returns("transformed1");
            mockVault.Setup(x => x.GetSecretValueTransform<string>("secret2")).Returns("transformed2");

            // Act
            optionsArray.TransformConfiguration(mockVault.Object, Array.Empty<string>());

            // Assert
            Assert.Equal("transformed1", optionsArray[0].Secret);
            Assert.Equal("transformed2", optionsArray[1].Secret);
        }

        [Fact]
        public void TransformConfiguration_IgnoresNonStringPrimitiveTypes()
        {
            // Arrange
            var options = new TestOptions { Number = 123 };
            var mockVault = new Mock<IKeyVaultSecrets>();

            // Act
            options.TransformConfiguration(mockVault.Object, Array.Empty<string>());

            // Assert
            Assert.Equal(123, options.Number);
        }
    }
}
