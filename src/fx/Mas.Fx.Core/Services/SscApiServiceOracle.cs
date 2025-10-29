using Mas.Common.Database.Extensions;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Services
{
    /// <summary>
    /// Service to call SSC API functions in Oracle database
    /// </summary>
    public class SscApiServiceOracle : ISscApiService
    {
        private readonly IOracleDbRepository _dbRepository;
        private readonly IMasLogger<SscApiServiceOracle> _masLogger;

        // Initialize the static field inline
        private static readonly JsonSerializerSettings _camelCaseSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };
        
        public SscApiServiceOracle([FromKeyedServices("Emerson_Oracle_Db")]IOracleDbRepository dbRepository, IMasLogger<SscApiServiceOracle> masLogger)
        {
            _dbRepository = dbRepository;
            _masLogger = masLogger;
        }

        /// <summary>
        /// Implementation of SSC.LIB_MAS.INITRESOURCEFUNCTIONS
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<ResponseModel> InitResourceFunctions(MasSscInitResourceFunctionsRequest request)
        {
            _masLogger.LogInformation("InitResourceFunctions service initiated");
            if (request == null || request.Request == null)
            {
                _masLogger.LogError("Error occured in InitResourceFunctions for {0}", nameof(request));
                throw new ArgumentNullException(nameof(request));
            }
            string jsonRequest = JsonConvert.SerializeObject(request, _camelCaseSettings);

            var parameters = new List<OracleDbParameter>();
            parameters.AddParam(Constants.Result, OracleDbType.Clob, ParameterDirection.ReturnValue);
            parameters.AddParam(Constants.ApiVersion, OracleDbType.Double, DBNull.Value, ParameterDirection.Input);
            parameters.AddParam(Constants.JsonRequest, OracleDbType.Clob, jsonRequest, ParameterDirection.Input);
            parameters.AddParam(Constants.ResponseCode, OracleDbType.Int32, ParameterDirection.Output);
            parameters.AddParam(Constants.ResponseDescription, OracleDbType.Varchar2, 100, DBNull.Value, ParameterDirection.Output);

            var result = await _dbRepository.ExecuteWithPollyAsync(
                async () => { return await _dbRepository.ExecuteFunctionNonQueryAsync(OracleSqlConstants.INIT_RESOURCE_FUNCTIONS, parameters: parameters.ToArray()); }, 
                ActionOnPollyRetry);
            return MapOracleOutputResponse<MasSscInitResourceFunctionsResponse>(result, nameof(InitResourceFunctions));
        }

        /// <summary>
        /// Implementation of SSC.LIB_MAS.INITWORKSTATION
        /// </summary>
        /// <param name="sscLocationId"></param>
        /// <param name="sscResourceGroupId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> InitWorkstation(int sscLocationId, int sscResourceGroupId)
        {
            _masLogger.LogInformation("InitWorkstation service initiated");

            var parameters = new List<OracleDbParameter>();
            parameters.AddParam(Constants.Result, OracleDbType.Clob, ParameterDirection.ReturnValue);
            parameters.AddParam(Constants.ApiVersion, OracleDbType.Int32, 1, ParameterDirection.Input);
            parameters.AddParam(Constants.Location, OracleDbType.Int32, sscLocationId, ParameterDirection.Input);
            parameters.AddParam(Constants.ResourceGroupId, OracleDbType.Int32, sscResourceGroupId, ParameterDirection.Input);
            parameters.AddParam(Constants.ResponseCode, OracleDbType.Int32, ParameterDirection.Output);
            parameters.AddParam(Constants.ResponseDescription, OracleDbType.Varchar2, 100, DBNull.Value, ParameterDirection.Output);
            var result = await _dbRepository.ExecuteWithPollyAsync(
                async () => { return await _dbRepository.ExecuteFunctionNonQueryAsync(OracleSqlConstants.INIT_WORK_STATION, parameters: parameters.ToArray()); }, 
                ActionOnPollyRetry);
            return MapOracleOutputResponse<MasSscWorkstation>(result, nameof(InitWorkstation));
        }

        /// <summary>
        /// Implementation of SSC.LIB_MAS.INITWORKUNITITEMS
        /// </summary>
        /// <param name="apiVersion"></param>
        /// <param name="serialNumber"></param>
        /// <param name="processId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> InitWorkUnitItems(int apiVersion, int serialNumber, int processId)
        {
            _masLogger.LogInformation("InitWorkUnitItems service initiated");

            var parameters = new List<OracleDbParameter>();
            parameters.AddParam(Constants.Result, OracleDbType.Clob, ParameterDirection.ReturnValue);
            parameters.AddParam(Constants.ApiVersion, OracleDbType.Int32, apiVersion, ParameterDirection.Input);
            parameters.AddParam(Constants.SerialNumber, OracleDbType.Int64, serialNumber, ParameterDirection.Input);
            parameters.AddParam(Constants.ProcessId, OracleDbType.Int32, processId, ParameterDirection.Input);
            parameters.AddParam(Constants.ResponseCode, OracleDbType.Int32, ParameterDirection.Output);
            parameters.AddParam(Constants.ResponseDescription, OracleDbType.Varchar2, 100, DBNull.Value, ParameterDirection.Output);

            var result = await _dbRepository.ExecuteWithPollyAsync(
                async () => { return await _dbRepository.ExecuteFunctionNonQueryAsync(OracleSqlConstants.INIT_WORK_UNIT_ITEMS, parameters: parameters.ToArray()); },
                ActionOnPollyRetry);

            return MapOracleOutputResponse<MasSscInitWorkUnitItemsResponse>(result, nameof(InitWorkUnitItems));
        }

        /// <summary>
        /// Implementation of SSC.LIB_MAS.WRITERESULTS
        /// </summary>
        /// <param name="apiVersion"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel> WriteResults(int apiVersion, MasSscWriteResultsRequest request)
        {
            _masLogger.LogInformation("WriteResults service initiated");

            if (request == null)
            {
                _masLogger.LogError("Error occured in WriteResults for {0}", nameof(request));
                throw new ArgumentNullException(nameof(request));
            }
            string jsonRequest = JsonConvert.SerializeObject(request, _camelCaseSettings);

            var parameters = new List<OracleDbParameter>();
            parameters.AddParam(Constants.Result, OracleDbType.Clob, ParameterDirection.ReturnValue);
            parameters.AddParam(Constants.ApiVersion, OracleDbType.Int32, apiVersion, ParameterDirection.Input);
            parameters.AddParam(Constants.JsonRequest, OracleDbType.Clob, jsonRequest, ParameterDirection.Input);
            parameters.AddParam(Constants.ResponseCode, OracleDbType.Int32, ParameterDirection.Output);
            parameters.AddParam(Constants.ResponseDescription, OracleDbType.Varchar2, 100, DBNull.Value, ParameterDirection.Output);

            var result = await _dbRepository.ExecuteWithPollyAsync(
                async () => { return await _dbRepository.ExecuteFunctionNonQueryAsync(OracleSqlConstants.INIT_WRITE_RESULTS, parameters: parameters.ToArray()); },
                ActionOnPollyRetry);

            return MapOracleOutputResponse<string>(result, nameof(WriteResults));
        }

        /// <summary>
        /// Method to map Oracle output response to ResponseModel
        /// </summary>
        /// <typeparam name="T1"></typeparam>
        /// <param name="result"></param>
        /// <param name="callerMethodName"></param>
        /// <returns></returns>
        private ResponseModel MapOracleOutputResponse<T1>(OracleNonQueryResult result, string callerMethodName) where T1 : class
        {
            ResponseModel responseModel = new ResponseModel();
            T1 response = null;
            var response_code = result.ResponseParameters.FirstOrDefault(p => p.Name == Constants.ResponseCode);
            if (response_code != null && response_code.Value.ToString() == Constants.SuccessCode)
            {
                var jsonResult = result.ResponseParameters.FirstOrDefault(p => p.Name == Constants.Result)?.Value?.ToString();

                if(callerMethodName != nameof(WriteResults))
                {
                    response = jsonResult != null
                    ? JsonConvert.DeserializeObject<T1>(jsonResult)
                    : null;
                    responseModel.Value = response;
                }
                else
                {
                    responseModel.Value = jsonResult as T1;
                }
            }

            responseModel.StatusCode = Convert.ToInt32(response_code?.Value);
            responseModel.Message = result.ResponseParameters.FirstOrDefault(p => p.Name == Constants.ResponseDescription)?.Value?.ToString();

            _masLogger.LogInformation("{CallerMethodName} service completed with status code {response_code.Value}", callerMethodName, response_code?.Value);
            return responseModel;
        }

        private int ActionOnPollyRetry(int retryCount, Exception ex) {
            _masLogger.LogError(ex, "Retrying database call. Attempt {retryCount}", retryCount);
            return retryCount;
        }
    }
}
