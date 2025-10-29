using Mas.Fx.Core.Services;

namespace Mas.Fx.Core.Tests
{
    public class AzureApiServiceLocalJsonFilesTests
    {
        [Fact]
        public async Task GetWorkstationConfig_SimpleTest()
        {
            var service = new AzureApiServiceLocalJsonFiles();
            var foo = await service.GetWorkstationConfigAsync();
            Assert.Equal("JOESLAPTOP", foo.WorkstationName);
        }

        [Fact]
        public async Task GetSecretAsync_ReturnsValue_WhenEnvironmentVariableExists()
        {
            // Arrange
            const string secretName = "TEST_SECRET";
            string envVarName = "MAS_" + secretName;
            var previous = Environment.GetEnvironmentVariable(envVarName);
            Environment.SetEnvironmentVariable(envVarName, "expected-secret");

            var service = new AzureApiServiceLocalJsonFiles();

            // Act
            var result = await service.GetSecretAsync(secretName);

            // Assert
            Assert.Equal("expected-secret", result);

            // Cleanup
            if (previous is null)
                Environment.SetEnvironmentVariable(envVarName, null);
            else
                Environment.SetEnvironmentVariable(envVarName, previous);
        }

        [Fact]
        public void GetSecret_ReturnsValue_WhenEnvironmentVariableExists()
        {
            // Arrange
            var secretName = "TEST_SECRET";
            var envVarName = "MAS_" + secretName;
            var expectedValue = "mySecretValue";
            Environment.SetEnvironmentVariable(envVarName, expectedValue);

            var service = new AzureApiServiceLocalJsonFiles();

            // Act
            var result = service.GetSecret(secretName);

            // Assert
            Assert.Equal(expectedValue, result);

            // Cleanup
            Environment.SetEnvironmentVariable(envVarName, null);
        }

        [Fact]
        public void GetSecret_ThrowsArgumentNullException_WhenEnvironmentVariableMissing()
        {
            // Arrange
            var secretName = "MISSING_SECRET";
            var envVarName = "MAS_" + secretName;
            Environment.SetEnvironmentVariable(envVarName, null);

            var service = new AzureApiServiceLocalJsonFiles();

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() => service.GetSecret(secretName));
            Assert.Contains(envVarName, ex.Message);
        }
    }
}
