using Mas.Api.Core.Interface;
using Mas.Api.Core.Models;
using Mas.Common.Core.Interface;
using Mas.Common.Database.Interface;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Net;

namespace Mas.Api.Core.Implementation
{
    public class WorkstationService : IWorkstationService
    {
        private readonly ILogger<WorkstationService> _logger;
        private readonly IKeyVaultSecrets _keyVaultService;
        private readonly IMongoDbRepository<MasWorkstationConfig> _configRepository;

        public WorkstationService(
            IKeyVaultSecrets keyVaultService,
            IMongoDbRepository<MasWorkstationConfig> configRepository,
            ILogger<WorkstationService> logger)
        {
            if (logger == null)
            {
                throw new ArgumentNullException(nameof(logger), "Logger cannot be null");
            }
            _logger = logger;
            _keyVaultService = keyVaultService;
            _configRepository = configRepository;
        }

        public async Task<ActionResponse> GetWorkstationConfig(string machineName)
        {
            ActionResponse response = new ActionResponse();
            _logger.LogInformation("Fetching workstation configuration started for {Machine}", machineName);
            try
            {
                // get configuration details
                MasWorkstationConfig config = await GetWorkstationConfigByMachineName(machineName);
                if (config == null)
                {
                    _logger.LogWarning("Workstation configuration does not exist for {Machine}.", machineName);
                    response.Success = false;
                    response.Message = Constants.NotFoundMessage;
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    return response;
                }

                // semantic validation of configuration
                if (!IsValidConfig(config))
                {
                    _logger.LogWarning("Semantic errors in the payload for {Machine}.", machineName);
                    response.Success = false;
                    response.Message = Constants.UnprocessableContent;
                    response.StatusCode = (int)HttpStatusCode.UnprocessableContent;
                    return response;
                }

                // Map config response
                WorkstationConfigResponse configResponse = MapConfigResponse(config);

                //Get the application insight url from key vault
                configResponse.AppInsightsConnectionString = await _keyVaultService.GetSecretValueAsync<string>(Constants.appInConn);


                //Update the document
                response.Success = true;
                response.Message = Constants.Success;
                response.StatusCode = (int)HttpStatusCode.OK;
                response.Value = configResponse;
                _logger.LogWarning("Fetching workstation configuration event completed for {Machine}.", machineName);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching workstation configuration for {Machine}", machineName);
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        private WorkstationConfigResponse MapConfigResponse(MasWorkstationConfig config)
        {
            return new WorkstationConfigResponse
            {
                WorkstationName = config.WorkstationName,
                PluginName = config.PluginName,
                PluginVersion = config.PluginVersion,
                ShellVersion = config.ShellVersion,
                SscLocationId = config.SscLocationId,
                SscResourceGroupId = config.SscResourceGroupId,
                ResourceFunctionsApiVersion = config.ResourceFunctionsApiVersion,
                WorkStationApiVersion = config.WorkStationApiVersion,
                WorkUnitItemsApiVersion = config.WorkUnitItemsApiVersion,
                WorkUnitResultsApiVersion = config.WorkUnitResultsApiVersion
            };
        }

        private async Task<MasWorkstationConfig> GetWorkstationConfigByMachineName(string machineName)
        {
            //Get the configuration from cosmos by machine name
            Expression<Func<MasWorkstationConfig, bool>> configPredicate =
                x => x.WorkstationName == machineName;
            return await _configRepository.ReadDocumentAsync(configPredicate);
        }

        private static bool IsValidConfig(MasWorkstationConfig config)
        {
            var requiredFields = new[]
                                {
                                    config.WorkstationName,
                                    config.PluginName,
                                    config.PluginVersion,
                                    config.ShellVersion
                                };

            bool hasEmptyField = requiredFields.Any(string.IsNullOrEmpty);
            bool hasInvalidIds = config.SscLocationId == 0 || config.SscResourceGroupId == 0;
            return !hasEmptyField && !hasInvalidIds;
        }
    }
}
