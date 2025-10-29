using Mas.Fx.Core.Models;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface ISscApiService
    {
        Task<ResponseModel> InitWorkstation(int sscLocationId, int sscResourceGroupId);
        
        Task<ResponseModel> InitResourceFunctions (MasSscInitResourceFunctionsRequest request);

        Task<ResponseModel> InitWorkUnitItems(int apiVersion, int serialNumber, int processId);

        Task<ResponseModel> WriteResults(int apiVersion, MasSscWriteResultsRequest request);
    }
}
