using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface IOracleDataService
    {
        Task<string> GetMachineName();
    }
}
