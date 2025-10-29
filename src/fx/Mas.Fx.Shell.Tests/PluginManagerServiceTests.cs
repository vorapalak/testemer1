using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Mas.Fx.Shell.Services;
using Moq;

namespace Mas.Fx.Shell.Tests.Services
{
    public class PluginManagerServiceTests
    {
        private readonly Mock<ILocalSettingsService> _mockLocalSettingsService;
        private readonly Mock<IUtilityService> _mockUtilityService;
        private readonly Mock<IStorageService> _mockStorageService;
        private readonly Mock<IAzureApiService> _mockAzureApiService;

        private readonly PluginManagerService _service;

        public PluginManagerServiceTests()
        {
            _mockLocalSettingsService = new Mock<ILocalSettingsService>();
            _mockUtilityService = new Mock<IUtilityService>();
            _mockStorageService = new Mock<IStorageService>();
            _mockAzureApiService = new Mock<IAzureApiService>();

            _service = new PluginManagerService(_mockLocalSettingsService.Object,
                                               _mockUtilityService.Object,
                                               _mockStorageService.Object,
                                               _mockAzureApiService.Object);
        }

        [Fact]
        public async Task GetPluginLocalFolderPathAsync_ReturnsOverridePath_WhenAbsolutePathExists()
        {
            var overridePath = Path.Combine(Path.GetTempPath(), "OverridePlugin");
            Directory.CreateDirectory(overridePath);

            _mockLocalSettingsService
                .Setup(s => s.GetSetting("PluginLocationOverride", false))
                .Returns(overridePath);

            var result = await _service.GetPluginLocalFolderPathAsync("MyPlugin");

            Assert.Equal(overridePath, result);

            Directory.Delete(overridePath, true);
        }

        [Fact]
        public async Task GetPluginLocalFolderPathAsync_ReturnsAbsolutePath_WhenRelativeOverrideExists()
        {
            var tempSubDir = "RelativePluginTest";
            var overridePath = Path.Combine(AppContext.BaseDirectory, tempSubDir);
            Directory.CreateDirectory(overridePath);

            _mockLocalSettingsService
                .Setup(s => s.GetSetting("PluginLocationOverride", false))
                .Returns("./" + tempSubDir);

            var result = await _service.GetPluginLocalFolderPathAsync("MyPlugin");

            Assert.Equal(Path.GetFullPath(overridePath), result);

            Directory.Delete(overridePath, true);
        }

        [Fact]
        public async Task GetPluginLocalFolderPathAsync_Throws_WhenOverridePathDoesNotExist()
        {
            var badPath = "./nonexistent/folder";
            _mockLocalSettingsService
                .Setup(s => s.GetSetting("PluginLocationOverride", false))
                .Returns(badPath);

            var ex = await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _service.GetPluginLocalFolderPathAsync("MyPlugin"));

            Assert.Contains("does not exist", ex.Message);
        }

        [Fact]
        public async Task GetPluginLocalFolderPathAsync_Downloads_WhenPluginMissingOrWrongVersion()
        {
            var pluginName = "MyPlugin";
            var pluginVersion = new Version("1.2.3");
            var localCachePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var localPluginPath = Path.Combine(localCachePath, pluginName);
            var pluginDllPath = Path.Combine(localPluginPath, pluginName + ".dll");

            Directory.CreateDirectory(localPluginPath);

            _mockLocalSettingsService.Setup(s => s.GetSetting("PluginLocationOverride", false)).Returns((string)null);
            _mockLocalSettingsService.Setup(s => s.GetSetting("PluginRequiredVersion", It.IsAny<bool>())).Returns("1.2.3");
            _mockUtilityService.Setup(s => s.NormalizeVersion("1.2.3")).Returns(pluginVersion);

            _mockStorageService.Setup(s => s.DownloadFilesAsync("installmedia", $"{pluginName.ToLower()}/v1.2.3", It.IsAny<string>()))
                           .Returns(Task.CompletedTask);

            var workstationConfig = new MasAzureWorkstationConfig()
            {
                PluginVersion = "1.2.3"
            };

            _mockAzureApiService.Setup(p => p.GetWorkstationConfigAsync()).ReturnsAsync(workstationConfig);

            var service = new PluginManagerService(_mockLocalSettingsService.Object,
                                   _mockUtilityService.Object,
                                   _mockStorageService.Object,
                                   _mockAzureApiService.Object,
                                   localCachePath);

            // simulate that plugin DLL does not exist → triggers download
            var result = await service.GetPluginLocalFolderPathAsync(pluginName);

            Assert.True(Directory.Exists(result));

            Directory.Delete(localCachePath, true);
        }
    }
}
