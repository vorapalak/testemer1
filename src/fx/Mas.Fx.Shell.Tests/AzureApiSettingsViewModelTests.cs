using Mas.Fx.Core.Interfaces;
using Mas.Fx.Shell.ViewModels;
using Moq;

namespace Mas.Fx.Shell.Tests.ViewModels
{
    public class AzureApiSettingsViewModelTests
    {
        private readonly Mock<IWinUIService> _winUIServiceMock;

        public AzureApiSettingsViewModelTests()
        {
            _winUIServiceMock = new Mock<IWinUIService>();
        }

        [Fact]
        public void Constructor_SetsAzureApiUrl_FromService()
        {
            _winUIServiceMock.Setup(s => s.GetLocalSetting("AzureApiUrl"))
                             .Returns("https://api.local");

            var vm = new AzureApiSettingsViewModel(_winUIServiceMock.Object);

            Assert.Equal("https://api.local", vm.AzureApiUrl);
        }

        [Fact]
        public async Task SaveCommand_CallsServiceMethods_WithCorrectParameters()
        {
            var machinePassword = "Secret123";
            var vm = new AzureApiSettingsViewModel(_winUIServiceMock.Object)
            {
                AzureApiUrl = "https://new.api"
            };

            await vm.SaveCommand.ExecuteAsync(machinePassword);

            _winUIServiceMock.Verify(s => s.SetLocalSetting("AzureApiUrl", "https://new.api"), Times.Once);
            _winUIServiceMock.Verify(s => s.StoreMachinePassword(machinePassword), Times.Once);
            _winUIServiceMock.Verify(s => s.ExitApplication(), Times.Once);
        }

        [Fact]
        public async Task CancelCommand_CallsExitApplication()
        {
            var vm = new AzureApiSettingsViewModel(_winUIServiceMock.Object);

            await vm.CancelCommand.ExecuteAsync(null);

            _winUIServiceMock.Verify(s => s.ExitApplication(), Times.Once);
        }
    }
}
