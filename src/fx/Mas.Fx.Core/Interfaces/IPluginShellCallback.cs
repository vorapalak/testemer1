using Mas.Fx.Core.Models;

namespace Mas.Fx.Core.Interfaces
{
    public interface IPluginShellCallback
    {
        void OnResourceExecutionStatusChange (string resourceName, ExecutionStatus executionStatus, string executionStatusMessage);
    }
}
