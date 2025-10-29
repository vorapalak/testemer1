using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Services
{
    public class SscApiServiceLocalJsonFiles : ISscApiService
    {
        public Task<ResponseModel> InitWorkstation(int sscLocationId, int sscResourceGroupId)
        {
            return Task.FromResult(new ResponseModel
            {
                StatusCode = 200,
                Message = Constants.SuccessMessage,
                Value = DeserializeFromFile<MasSscWorkstation>("MasSscInitWorkstationResponse.json")
            });
        }

        public Task<ResponseModel> InitResourceFunctions(MasSscInitResourceFunctionsRequest request)
        {
            return Task.FromResult(new ResponseModel
            {
                StatusCode = 200,
                Message = Constants.SuccessMessage,
                Value = DeserializeFromFile<MasSscInitResourceFunctionsResponse>("MasSscInitResourceFunctionsResponse.json")
            });
        }

        public Task<ResponseModel> InitWorkUnitItems(int apiVersion, int serialNumber, int processId)
        {
            return Task.FromResult(new ResponseModel
            {
                StatusCode = 200,
                Message = Constants.SuccessMessage,
                Value = DeserializeFromFile<MasSscInitWorkUnitItemsResponse>("MasSscInitWorkUnitItemsResponse.json")
            });
        }

        public Task<ResponseModel> WriteResults(int apiVersion, MasSscWriteResultsRequest request)
        {
            return Task.FromResult(new ResponseModel
            {
                StatusCode = 200,
                Message = Constants.SuccessMessage,
                Value = null
            });
        }

        private static T DeserializeFromFile<T>(string fileName)
        {
            // define path to local json file
            var fullPath = Path.Combine(AppContext.BaseDirectory, fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"{fileName} file not found: {fullPath}");

            // read and parse the packaged file
            var json = File.ReadAllText(fullPath);

            return JsonConvert.DeserializeObject<T>(json)
                   ?? throw new InvalidOperationException($"Failed to deserialize {fileName} into {typeof(T).Name}");
        }
    }
}
