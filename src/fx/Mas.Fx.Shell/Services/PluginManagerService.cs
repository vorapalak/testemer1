using Mas.Common.Guard;
using Microsoft.UI.Dispatching;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Windows.Storage;

namespace Mas.Fx.Shell.Services
{
    public class PluginManagerService : IPluginManagerService
    {
        private readonly ILocalSettingsService _localSettingsService;
        private readonly IUtilityService _utilityService;
        private readonly IStorageService _storageService;
        private readonly IAzureApiService _azureApiService;
        private readonly string _appLocalCacheFolderPath;

        private Type _pluginImplementerType;
        private readonly List<IMasPlugin> _resourcePlugins = new();

        public Assembly PluginAssembly => _pluginImplementerType?.Assembly ?? throw new InvalidOperationException("PluginManagerService not initialized.");

        public PluginManagerService(ILocalSettingsService localSettingsService, IUtilityService utilityService, IStorageService storageService, IAzureApiService azureApiService, string appLocalCacheFolder = null)
        {
            _localSettingsService = localSettingsService ?? throw new ArgumentNullException(nameof(localSettingsService));
            _utilityService = utilityService ?? throw new ArgumentNullException(nameof(utilityService));
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
            _azureApiService = azureApiService ?? throw new ArgumentNullException(nameof(azureApiService));

            // note - will only be specified by unit tests
            _appLocalCacheFolderPath = appLocalCacheFolder;
        }

        public async Task Initialize(string pluginName, IPluginShellCallback pluginShellCallback)
        {
            Verify.If.NullOrEmpty(pluginName, nameof(pluginName));
            Verify.If.Null(pluginShellCallback, nameof(pluginShellCallback));

            // get the location of this plugin on this workstation (this call will download it from Azure if needed)
            var pluginLocalFolder = await GetPluginLocalFolderPathAsync(pluginName);

            // load pri file
            string pluginPriPath = Path.Combine(pluginLocalFolder, $"{pluginName}.pri");

            if (!File.Exists(pluginPriPath))
            {
                throw new FileNotFoundException($"PRI file not found: {pluginPriPath}");
            }

            var priStorageFile = await Windows.Storage.StorageFile.GetFileFromPathAsync(pluginPriPath);
            Windows.ApplicationModel.Resources.Core.ResourceManager.Current.LoadPriFiles(new[] { priStorageFile });

            // load assembly and find its IMasPlugin implementer
            string pluginAssemblyPath = Path.Combine(pluginLocalFolder, $"{pluginName}.dll");

            if (!File.Exists(pluginAssemblyPath))
            {
                throw new FileNotFoundException($"Plugin DLL not found: {pluginAssemblyPath}");
            }

            // validate that the loaded assembly has exactly one 
            var pluginAssembly = Assembly.LoadFrom(pluginAssemblyPath);
            var pluginTypes = pluginAssembly
                .GetTypes()
                .Where(t => typeof(IMasPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .ToList();

            // make sure we found exactly one implementer
            if (pluginTypes.Count == 0)
            {
                throw new ArgumentNullException($"No type implementing IMasPlugin was in assembly '{pluginAssemblyPath}'.");
            }

            if (pluginTypes.Count > 1)
            {
                throw new ArgumentNullException($"Multiple types implementing IMasPlugin were found in assembly '{pluginAssemblyPath}'.");
            }

            // save the implementer's type for future use
            _pluginImplementerType = pluginTypes[0];
        }

        public IMasPlugin CreatePluginInstance(MasSscResource resource, List<MasSscProcess> processes, List<string> validOperatorIds, IPluginShellCallback pluginShellCallback, DispatcherQueue dispatcherQueue)
        {
            // make sure we have loaded the plugin's assembly, etc
            if (_pluginImplementerType == null)
                throw new InvalidOperationException("PluginManagerService not initialized. ");

            var pluginInstance = Activator.CreateInstance(_pluginImplementerType) as IMasPlugin;
            if (pluginInstance == null)
            {
                throw new ArgumentNullException($"Could not create IMasPlugin instance from {_pluginImplementerType}'");
            }

            // initialize the plugin with the passed-in resource
            pluginInstance.Start(resource, processes, validOperatorIds, pluginShellCallback, dispatcherQueue);

            // save it in our list
            _resourcePlugins.Add(pluginInstance);

            // give the loaded plugin back to our caller
            return pluginInstance;
        }

        public IMasPlugin GetPluginInstance(int index)
        {
            if (_resourcePlugins == null || index > _resourcePlugins.Count - 1)
                return null;

            return _resourcePlugins[index];
        }

        internal async Task<string> GetPluginLocalFolderPathAsync(string pluginName)
        {
            // if we should load the plugin from an override location, do so
            var pluginOverrideLocation = _localSettingsService.GetSetting("PluginLocationOverride", isRequired: false);
            if (string.IsNullOrWhiteSpace(pluginOverrideLocation) == false)
            {
                // if the override location is relative, convert it to an absolute path
                if (pluginOverrideLocation.StartsWith("."))
                {
                    var basePath = AppContext.BaseDirectory;
                    var absolutePath = Path.GetFullPath(Path.Combine(basePath, pluginOverrideLocation));
                    pluginOverrideLocation = absolutePath;
                }

                // make sure it exists
                if (Directory.Exists(pluginOverrideLocation) == false)
                {
                    throw new ArgumentNullException($"Specified plugin override folder '{pluginOverrideLocation}' for plugin '{pluginName}' does not exist");
                }

                return pluginOverrideLocation;
            }


            // if we are here we have a lot of work to do...

            // assume we don't need to download
            var mustDownload = false;
            var localCacheRootPath = _appLocalCacheFolderPath ?? ApplicationData.Current.LocalCacheFolder.Path;
            var localPluginFolderPath = System.IO.Path.Combine(localCacheRootPath, pluginName);
            var localPluginAssemblyPath = System.IO.Path.Combine(localPluginFolderPath, pluginName + ".dll");

            // call the MAS API to determine what version of the plugin this workstation should have. for now, get it from local settings
            var pluginRequiredVersion = _utilityService.NormalizeVersion((await _azureApiService.GetWorkstationConfigAsync()).PluginVersion);

            // look for the assembly in our LocalCacheFolder
            if (File.Exists(localPluginAssemblyPath))
            {
                // get its version
                var localPluginVersion = _utilityService.NormalizeVersion(AssemblyName.GetAssemblyName(localPluginAssemblyPath).Version);

                // if its version is not equal to the target version, re-download (will address rollback too)
                if (localPluginVersion != pluginRequiredVersion)
                {
                    mustDownload = true;
                }
            }
            else
            {
                mustDownload = true;
            }

            if (mustDownload == false)
            {
                return localPluginFolderPath;
            }

            // if we are here, we must download the app from Azure...

            // delete the download destination, if it exists
            if (Directory.Exists(localPluginFolderPath))
            {
                Directory.Delete(localPluginFolderPath, recursive: true);
            }

            // create it fresh
            Directory.CreateDirectory(localPluginFolderPath);

            // go to azure storage for the storage account/container/apps/{appName}/{targetVersion} and download every file therein into the localCache folder

            var blobFolder = $"{pluginName.ToLower()}/v{pluginRequiredVersion.ToString(fieldCount: 3)}";
            await _storageService.DownloadFilesAsync("installmedia", blobFolder, localPluginFolderPath);

            // return the download target path to the caller
            return localPluginFolderPath;
        }

        public async Task CancelPluginExecutingTestsAsync(int index)
        {
            if (_resourcePlugins == null || index > _resourcePlugins.Count - 1)
                throw new InvalidOperationException("There are no plugins loaded by the plugin manager.");

            await _resourcePlugins[index].CancelExecutingTestsAsync();
        }

        public async Task CancelAllPluginsExecutingTestsAsync()
        {
            if (_resourcePlugins == null)
                return;

            // each plugin may wait while background threads end, so do them all in parallel so the waits don't stack up
            var tasks = _resourcePlugins.Select(p => p.CancelExecutingTestsAsync());
            await Task.WhenAll(tasks);
        }
    }
}
