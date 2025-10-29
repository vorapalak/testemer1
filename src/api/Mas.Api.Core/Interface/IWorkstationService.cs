using Mas.Api.Core.Models;

namespace Mas.Api.Core.Interface
{
    public interface IWorkstationService
    {
        // get workstation configuration
        Task<ActionResponse> GetWorkstationConfig(string machineName);
    }
}
