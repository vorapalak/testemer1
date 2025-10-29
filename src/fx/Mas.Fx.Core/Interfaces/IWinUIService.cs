using Microsoft.UI.Dispatching;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface IWinUIService
    {
        // note, because this interface abstracts WinUI3 application functionality, it's implementer is in Mas.Fx.Shell
        string CurrentLanguage { get; set; }
        void ExitApplication ();
        void StoreMachinePassword (string password);
        string? RetrieveMachinePassword ();
        string? GetLocalSetting(string key);
        void SetLocalSetting(string key, string value);
        string PackageVersion { get; }
        void StartProcess(ProcessStartInfo startInfo);
        DispatcherQueue DispatcherQueue { get; set; }
        Task SaveLocalFile<T>(T content, string filename, bool overwrite);
        Task<string> LoadLocalFileAsync(string filename);
        void SetPasswordVault(string resource, string username, string secretValue);
        string? GetPasswordVault(string resource, string username);
    }
}
