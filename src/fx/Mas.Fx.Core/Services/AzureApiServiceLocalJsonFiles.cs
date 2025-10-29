using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Services
{
    public class AzureApiServiceLocalJsonFiles : IAzureApiService
    {
        private static readonly Lazy<MasAzureWorkstationConfig> _lazyWorkstationConfig =
            new(() => InitializeWorkstationConfig());

        private static MasAzureWorkstationConfig _workstationConfig => _lazyWorkstationConfig.Value;

        private static MasAzureWorkstationConfig InitializeWorkstationConfig ()
        {
            const string fileName = "MasAzureGetWorkstationConfigResponse.json";

            // define path to local json file
            var fullPath = Path.Combine(AppContext.BaseDirectory, fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"MasAzureGetWorkstationConfigResponse.json file not found: {fullPath}");

            // read and parse the packaged file
            var json = File.ReadAllText(fullPath);

            var obj = JsonSerializer.Deserialize<MasAzureWorkstationConfig>(json);

            return obj;
        }

        public Task<string> GetSecretAsync(string secretName)
        {
            return Task.Run(() => GetSecret(secretName));
        }

        public Task<MasAzureWorkstationConfig> GetWorkstationConfigAsync()
        {
            return Task.FromResult(_workstationConfig);
        }

        public string GetSecret(string secretName)
        {
            var envVarName = "MAS_" + secretName;
            var v = Environment.GetEnvironmentVariable(envVarName);

            if (string.IsNullOrWhiteSpace(v))
            {
                throw new ArgumentNullException($"Environment variable '{envVarName}' not found.");
            }

            return v;
        }

        public async Task SaveTestExecutionLogAsync(string logText)
        {
            // for now just do nothing with the text
            await Task.CompletedTask;
        }
    }
}
