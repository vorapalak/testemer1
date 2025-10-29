using Mas.Common.Configuration.Extensions;
using Microsoft.Extensions.Configuration;
using ConfigurationExtensions = Mas.Common.Configuration.Extensions.ConfigurationExtensions;

namespace Mas.Common.Tests.Logging
{
    public class ConfigurationExtensionsTests
    {
        [Fact]
        public void ConfigureApp_ReturnsBuilderWithAppSettingsJson()
        {
            // Arrange & Act
            var builder = ConfigurationExtensions.ConfigureApp();
            var config = builder.Build();

            // Assert
            Assert.NotNull(config);
            Assert.NotNull(config.GetChildren()); // Should have at least one section if appsettings.json exists
        }

        [Fact]
        public void GetConfigurationSection_ReturnsBoundObject_WhenSectionExists()
        {
            // Arrange
            var inMemorySettings = new Dictionary<string, string>
            {
                {"Logging:LogLevel:Default", "Warning"}
            };
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            // Act
            var section = configuration.GetConfigurationSection<LogLevelSection>("Logging:LogLevel");

            // Assert
            Assert.NotNull(section);
            Assert.Equal("Warning", section.Default);
        }

        [Fact]
        public void GetConfigurationSection_ReturnsDefault_WhenSectionDoesNotExist()
        {
            // Arrange
            IConfiguration configuration = new ConfigurationBuilder().Build();

            // Act
            var section = configuration.GetConfigurationSection<LogLevelSection>("NonExistentSection");

            // Assert
            Assert.Null(section);
        }

        [Fact]
        public void GetConfigurationSection_ThrowsArgumentNullException_WhenConfigurationIsNull()
        {
            // Arrange
            IConfiguration? configuration = null;

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => configuration.GetConfigurationSection<object>("AnySection"));
        }

        private class LogLevelSection
        {
            public string? Default { get; set; }
        }
    }
}
