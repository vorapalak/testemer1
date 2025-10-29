using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Mas.Fx.Shell.Services;
using Microsoft.UI.Xaml.Controls;
using Moq;

namespace Mas.Fx.Shell.Tests
{
    public class SelfUpdaterServiceTests
    {
        private readonly Mock<ILocalSettingsService> _localSettings = new();
        private readonly Mock<IUtilityService> _utilityService = new();
        private readonly Mock<IStorageService> _storageService = new();
        private readonly Mock<IOverlayService> _overlayService = new();
        private readonly Mock<IWinUIService> _winUIService = new();
        private readonly Mock<IAzureApiService> _azureApiService = new();

        private SelfUpdaterService CreateService()
        {
            return new SelfUpdaterService(
                _localSettings.Object,
                _utilityService.Object,
                _storageService.Object,
                _overlayService.Object,
                _winUIService.Object,
                _azureApiService.Object);
        }

        [Fact]
        public async Task BypassFlagTrue_ExitsImmediately()
        {
            _localSettings.Setup(s => s.GetSettingAsBool("BypassSelfUpdateCheck", true))
                          .Returns(true);

            var svc = CreateService();
            await svc.SelfUpdateIfNeededAsync(null);

            _overlayService.Verify(o => o.Initialize(It.IsAny<Grid>()), Times.Never);
            _storageService.Verify(s => s.DownloadFilesAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _winUIService.Verify(w => w.StartProcess(It.IsAny<System.Diagnostics.ProcessStartInfo>()), Times.Never);
        }

        [Fact]
        public async Task VersionsMatch_ExitsWithoutUpdating()
        {
            _localSettings.Setup(s => s.GetSettingAsBool("BypassSelfUpdateCheck", true)).Returns(false);
            _winUIService.Setup(w => w.PackageVersion).Returns("1.0.0");
            _utilityService.Setup(u => u.NormalizeVersion(new Version(1, 0, 0))).Returns(new Version(1, 0, 0, 0));
            _localSettings.Setup(s => s.GetSetting("ThisWorkstationShellVersion", true)).Returns("1.0.0");
            _utilityService.Setup(u => u.NormalizeVersion("1.0.0")).Returns(new Version(1, 0, 0, 0));

            var workstationConfig = new MasAzureWorkstationConfig()
            {
                ShellVersion = "1.0.0"
            };

            _azureApiService.Setup(p => p.GetWorkstationConfigAsync()).ReturnsAsync(workstationConfig);


            var svc = CreateService();
            await svc.SelfUpdateIfNeededAsync(null);

            _overlayService.Verify(o => o.Initialize(It.IsAny<Grid>()), Times.Never);
            _storageService.Verify(s => s.DownloadFilesAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task VersionsDiffer_FindsMsixAndStartsProcess()
        {
            _localSettings.Setup(s => s.GetSettingAsBool("BypassSelfUpdateCheck", true)).Returns(false);
            _winUIService.Setup(w => w.PackageVersion).Returns("1.0.0");
            _utilityService.Setup(u => u.NormalizeVersion("1.0.0")).Returns(new Version(1, 0, 0, 0));
            _localSettings.Setup(s => s.GetSetting("ThisWorkstationShellVersion", true)).Returns("2.0.0");
            _utilityService.Setup(u => u.NormalizeVersion("2.0.0")).Returns(new Version(2, 0, 0, 0));

            var workstationConfig = new MasAzureWorkstationConfig()
            {
                ShellVersion = "2.0.0"
            };

            _azureApiService.Setup(p => p.GetWorkstationConfigAsync()).ReturnsAsync(workstationConfig);

            // fake download
            _storageService.Setup(s => s.DownloadFilesAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                           .Returns(Task.CompletedTask);

            // create a temp folder and msix file
            var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);
            var msixPath = Path.Combine(tempDir, "test.msixbundle");
            File.WriteAllText(msixPath, "dummy");

            // run update
            var svc = CreateService();
            await svc.SelfUpdateIfNeededAsync(null, tempDir);

            _storageService.Verify(s => s.DownloadFilesAsync(
                "installmedia",
                It.Is<string>(p => p.Contains("v2.0.0")),
                It.IsAny<string>()), Times.Once);

            _winUIService.Verify(w => w.StartProcess(It.IsAny<System.Diagnostics.ProcessStartInfo>()), Times.Once);
            _winUIService.Verify(w => w.ExitApplication(), Times.Once);

            Directory.Delete(tempDir, true);
        }

        [Fact]
        public async Task VersionsDiffer_NoMsixFound_ShowsErrorAndExits()
        {
            _localSettings.Setup(s => s.GetSettingAsBool("BypassSelfUpdateCheck", true)).Returns(false);
            _winUIService.Setup(w => w.PackageVersion).Returns("1.0.0");
            _utilityService.Setup(u => u.NormalizeVersion("1.0.0")).Returns(new Version(1, 0, 0, 0));
            _localSettings.Setup(s => s.GetSetting("ThisWorkstationShellVersion", true)).Returns("3.0.0");
            _utilityService.Setup(u => u.NormalizeVersion("3.0.0")).Returns(new Version(3, 0, 0, 0));

            var workstationConfig = new MasAzureWorkstationConfig()
            {
                ShellVersion = "3.0.0"
            };

            _azureApiService.Setup(p => p.GetWorkstationConfigAsync()).ReturnsAsync(workstationConfig);

            _storageService.Setup(s => s.DownloadFilesAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                           .Returns(Task.CompletedTask);

            var svc = CreateService();
            await svc.SelfUpdateIfNeededAsync(null);

            _overlayService.Verify(o => o.Show(It.Is<string>(msg => msg.Contains("No *.msixbundle found"))), Times.Once);
            _winUIService.Verify(w => w.ExitApplication(), Times.AtLeastOnce);
            _winUIService.Verify(w => w.StartProcess(It.IsAny<System.Diagnostics.ProcessStartInfo>()), Times.Never);
        }
    }
}
