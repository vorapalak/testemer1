using Mas.Fx.Core.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface IMasPlugin
    {
        void Start(MasSscResource resource, List<MasSscProcess> processes, List<string> validOperatorIds, IPluginShellCallback pluginShellCallback, DispatcherQueue dispatcherQueue);
        void MoveToNextPage();
        void MoveToPreviousPage();
        Task<bool> CancelExecutingTestsAsync();
        bool ThereIsANextPage();
        bool ThereIsAPreviousPage();
        string CurrentPage();
        void SetCurrentPageModel(Page page);
        object CurrentPageModel { get; }
    }
}
