using Mas.Common.Core.Extensions;
using Microsoft.UI.Dispatching;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Windows.ApplicationModel;
using Windows.Globalization;
using Windows.Security.Credentials;
using Windows.Storage;

namespace Mas.Fx.Shell.Services
{
    public class WinUIService : IWinUIService
    {
        public string CurrentLanguage
        {
            get => ApplicationLanguages.PrimaryLanguageOverride;
            set => ApplicationLanguages.PrimaryLanguageOverride = value;
        }

        public DispatcherQueue DispatcherQueue { get; set; }

        public string PackageVersion
        {
            get
            {
                var v = Package.Current.Id.Version;
                return $"{v.Major}.{v.Minor}.{v.Build}";
            }
        }

        public void ExitApplication() => App.Current.Exit();

        public void StoreMachinePassword(string password)
        {
            SetPasswordVault("Mas.Fx.Shell", "MachinePassword", password);
        }

        public string? RetrieveMachinePassword()
        {
            return GetPasswordVault("Mas.Fx.Shell", "MachinePassword");
        }

        public void StartProcess(ProcessStartInfo startInfo)
        {
            Process.Start(startInfo);
        }

        public string? GetLocalSetting(string key)
        {
            ArgumentNullException.ThrowIfNull(key);
            return ApplicationData.Current.LocalSettings.Values[key]?.ToString();
        }

        public void SetLocalSetting(string key, string value)
        {
            ArgumentNullException.ThrowIfNull(key);
            ArgumentNullException.ThrowIfNull(value);
            ApplicationData.Current.LocalSettings.Values[key] = value;
        }

        public async Task SaveLocalFile<T>(T content, string filename, bool overwrite)
        {
            ArgumentNullException.ThrowIfNull(filename);
            ArgumentNullException.ThrowIfNull(content);
            var currentFolder = ApplicationData.Current.LocalFolder;
            var file = await currentFolder.CreateFileAsync(filename, overwrite ? CreationCollisionOption.ReplaceExisting : CreationCollisionOption.FailIfExists);
            content.SaveToFile(file.Path, overwrite);
        }

        public async Task<string> LoadLocalFileAsync(string filename)
        {
            ArgumentNullException.ThrowIfNull(filename);
            var currentFolder = ApplicationData.Current.LocalFolder;
            var file = await currentFolder.GetFileAsync(filename);
            return await FileIO.ReadTextAsync(file);
        }

        public void SetPasswordVault(string resource, string username, string secretValue)
        {
            var vault = new PasswordVault();
            vault.Add(new PasswordCredential(resource, username, secretValue));
        }

        public string? GetPasswordVault(string resource, string username)
        {
            try
            {
                var vault = new PasswordVault();
                var cred = vault.Retrieve(resource, username);
                cred.RetrievePassword();
                return cred.Password;
            }
            catch
            {
                return null;
            }
        }
    }
}
