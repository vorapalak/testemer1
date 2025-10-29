using Microsoft.UI.Dispatching;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.Interfaces
{
    public interface IPluginManagerService
    {
        Task Initialize(string pluginName, IPluginShellCallback pluginShellCallback);
        Assembly PluginAssembly { get; }
        IMasPlugin CreatePluginInstance(MasSscResource resource, List<MasSscProcess> processes, List<string> validOperatorIds, IPluginShellCallback pluginShellCallback, DispatcherQueue dispatcherQueue);
        IMasPlugin GetPluginInstance(int index);
        Task CancelPluginExecutingTestsAsync(int index);
        Task CancelAllPluginsExecutingTestsAsync();
    }
}
