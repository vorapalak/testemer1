using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.Services
{
    public class SelfUpdaterService : ISelfUpdaterService
    {
        private readonly ILocalSettingsService _localSettingsService;
        private readonly IUtilityService _utilityService;
        private readonly IStorageService _storageService;
        private readonly IOverlayService _overlayService;
        private readonly IWinUIService _winUIService;
        private readonly IAzureApiService _azureApiService;

        public SelfUpdaterService(ILocalSettingsService localSettingsService,
                                  IUtilityService utilityService,
                                  IStorageService storageService,
                                  IOverlayService overlayService,
                                  IWinUIService winUIService,
                                  IAzureApiService azureApiService)
        {
            _localSettingsService = localSettingsService ?? throw new ArgumentNullException(nameof(localSettingsService));
            _utilityService = utilityService ?? throw new ArgumentNullException(nameof(utilityService));
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
            _overlayService = overlayService ?? throw new ArgumentNullException(nameof(overlayService));
            _winUIService = winUIService ?? throw new ArgumentNullException(nameof(winUIService));
            _azureApiService = azureApiService ?? throw new ArgumentNullException(nameof(azureApiService));
        }

        public async Task SelfUpdateIfNeededAsync(Grid parent, string msixDownloadFolder = null)
        {
            // (note parent will be null when executed from unit tests, since the tests can't use XAML types
            // also, msixDownloadFolder will be set so that the test can control where this method expects to find the MSIX)

            // check if we should skip this altogether
            if (_localSettingsService.GetSettingAsBool("BypassSelfUpdateCheck"))
            {
                return;
            }

            // get the version of this pacakage installed locally
            var v = _winUIService.PackageVersion;
            var thisVersion = _utilityService.NormalizeVersion(v);

            // get the target version we should be running on this workstation
            var targetVersion = _utilityService.NormalizeVersion((await _azureApiService.GetWorkstationConfigAsync()).ShellVersion);

            // if they match, no need to self-update 
            if (thisVersion == targetVersion)
            {
                return;
            }

            // if we are here, we need to self update...

            // let the user know we are self-updating
            _overlayService.Initialize(parent);
            var pauseTime = TimeSpan.FromSeconds(7);
            _overlayService.Show($"Updating shell version from {thisVersion} to {targetVersion}.");
            await Task.Delay(pauseTime);

            // create a new temp folder for the download
            var tempFolder = msixDownloadFolder ?? Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempFolder);

            // go to azure storage for the storage account/container/apps/{appName}/{targetVersion} and download every file therein
            // into the temp folder
            _overlayService.Show($"Downloading requested version...");
            await Task.Delay(pauseTime);
            var blobFolder = $"{Assembly.GetExecutingAssembly().GetName()?.Name?.ToLower()}/v{targetVersion.ToString(fieldCount: 3)}";
            await _storageService.DownloadFilesAsync("installmedia", blobFolder, tempFolder);

            _overlayService.Show($"Launching downloaded installer...");
            await Task.Delay(pauseTime);
            var msixFile = Directory
                .EnumerateFiles(tempFolder, "*.msixbundle", SearchOption.TopDirectoryOnly)
                .FirstOrDefault();

            // make sure we found an msix
            if (msixFile == null)
            {
                _overlayService.Show($"No *.msixbundle found in downloaded folder '{tempFolder}', attempted shell version was {targetVersion}. Contact support. The app will now terminate.");
                await Task.Delay(pauseTime);
                _winUIService.ExitApplication();

                // if we are running from a unit test, the _winUIService.ExitApplication() won't actually close the app, since it is a mock
                // so just return immediately
                if (parent == null)
                    return;

                await Task.Delay(5000);  // just block to give the app time to close
            }

            _overlayService.Show($"Closing this running instance. Goodbye.");
            await Task.Delay(pauseTime);

            // start the msix and close this instance of the app
            var startInfo = new ProcessStartInfo
            {
                FileName = msixFile,
                UseShellExecute = true
            };

            _winUIService.StartProcess(startInfo);
            _winUIService.ExitApplication();
        }
    }
}
