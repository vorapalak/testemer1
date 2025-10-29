using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Mas.Fx.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Services
{
    public class OracleDataService : IOracleDataService
    {
        private readonly IOracleDbRepository _dbRepository;
        private readonly IMasLogger<OracleDataService> _masLogger;

        public OracleDataService([FromKeyedServices("Emerson_Oracle_Db")]IOracleDbRepository dbRepository, IMasLogger<OracleDataService> masLogger)
        {
            _dbRepository = dbRepository;
            _masLogger = masLogger;
        }

        public async Task<string> GetMachineName()
        {
            try
            {
                _masLogger.LogInformation("Fetching machine name from Oracle database");
                var result = await _dbRepository.ExecuteFunctionNonQueryAsync(":result := SSC.GET_MACHINE_NAME", new OracleDbParameter
                {
                    Direction = System.Data.ParameterDirection.ReturnValue,
                    Type = OracleDbType.Varchar2,
                    Name = "result",
                    Size = 100
                });

                return result.ResponseParameters?.Select(x => x.Value?.ToString()).First();
            }
            catch (Exception ex)
            {
                _masLogger.LogError(ex, ex.Message);
                throw;
            }
        }
    }
}
