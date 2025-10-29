using Mas.Fx.Core.Models;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface IAzureApiService
    {
        Task<string> GetSecretAsync(string secretName);

        Task<MasAzureWorkstationConfig> GetWorkstationConfigAsync();

        Task SaveTestExecutionLogAsync(string logText);

        string GetSecret(string secretName);
    }
}
