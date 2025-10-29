using Mas.Fx.Core.Interfaces;
using Mas.Fx.Shell.Interfaces;
using Mas.Fx.Shell.ViewModels;
using Microsoft.UI.Xaml;
using Moq;

namespace Mas.Fx.Shell.Tests.ViewModels
{
    public class ShellSettingsUserControlTests
    {
        private readonly Mock<IDialogService> _mockDialogService;
        private readonly Mock<IWinUIService> _mockWinUIService;
        private readonly Mock<ILocalizationService> _mockLocalizationService;
        private readonly ShellSettingsViewModel _vm;
        private readonly Mock<IResourceLoader> _mockResourceLoader;

        public ShellSettingsUserControlTests()
        {
            _mockDialogService = new Mock<IDialogService>();
            _mockLocalizationService = new Mock<ILocalizationService>();
            _mockWinUIService = new Mock<IWinUIService>();
            _mockResourceLoader = new Mock<IResourceLoader>();
            _mockWinUIService.SetupProperty(x => x.CurrentLanguage, "en-US");
            _mockWinUIService.SetupGet(x => x.PackageVersion).Returns("1.2.3");
            _mockResourceLoader.Setup(r => r.GetString("ChangeLanguageConfirmationMessage")).Returns("Are you sure?");
            _mockResourceLoader.Setup(r => r.GetString("ChangeLanguageConfirmationTitle")).Returns("Confirm");
            _mockResourceLoader.Setup(r => r.GetString("OkButtonText")).Returns("OK");
            _mockResourceLoader.Setup(r => r.GetString("CancelButtonText")).Returns("Cancel");


            _vm = new ShellSettingsViewModel(_mockDialogService.Object, 
                _mockWinUIService.Object, 
                _mockLocalizationService.Object,
                _mockResourceLoader.Object);
        }

        [Fact]
        public void Constructor_SetsSelectedLanguage_MatchingCurrentLanguage()
        {
            _mockWinUIService.Object.CurrentLanguage = "ro-RO";
            var vm = new ShellSettingsViewModel(_mockDialogService.Object, 
                _mockWinUIService.Object, 
                _mockLocalizationService.Object,
                _mockResourceLoader.Object);

            Assert.Equal("ro-RO", vm.SelectedLanguage.Locale);
        }

        [Fact]
        public void Constructor_DefaultsToEnglish_WhenLanguageNotFound()
        {
            _mockWinUIService.Object.CurrentLanguage = "xx-XX";
            var vm = new ShellSettingsViewModel(_mockDialogService.Object,
                _mockWinUIService.Object, 
                _mockLocalizationService.Object,
                _mockResourceLoader.Object);

            Assert.Equal("en-US", vm.SelectedLanguage.Locale);
        }

        [Fact]
        public async Task SaveAsync_PromptsToRestart_OnLanguageChange_Confirmed()
        {
            _mockWinUIService.SetupGet(s => s.CurrentLanguage).Returns("en-US");
            _mockDialogService.Setup(d => d.ShowOkCancelDialogAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UIElement>()))
                              .ReturnsAsync(true);

            _vm.SelectedLanguage = _vm.Languages.First(l => l.Locale == "es-MX");

            await _vm.SaveAsync(null);

            _mockWinUIService.VerifySet(s => s.CurrentLanguage = "es-MX", Times.Once);
            _mockWinUIService.Verify(s => s.ExitApplication(), Times.Once);
        }

        [Fact]
        public async Task SaveAsync_DoesNotExit_IfUserCancels()
        {
            _mockWinUIService.SetupGet(s => s.CurrentLanguage).Returns("en-US");
            _mockDialogService.Setup(d => d.ShowOkCancelDialogAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UIElement>()))
                              .ReturnsAsync(false);

            _vm.SelectedLanguage = _vm.Languages.First(l => l.Locale == "es-MX");

            await _vm.SaveAsync(null);

            _mockWinUIService.VerifySet(s => s.CurrentLanguage = It.IsAny<string>(), Times.Never);
            _mockWinUIService.Verify(s => s.ExitApplication(), Times.Never);
        }

        [Fact]
        public void Constructor_SetsWorkStationName_FromEnvironment()
        {
            Assert.Equal(Environment.MachineName, _vm.WorkStationName);
        }

        [Fact]
        public void Constructor_SetsShellVersion_FromService()
        {
            Assert.Equal("1.2.3", _vm.ShellVersion);
        }

        [Fact]
        public void Constructor_SetsLoadedPlugin_ToNone_WhenUnset()
        {
            Assert.Equal("(none)", _vm.LoadedPlugin);
        }
    }
}
