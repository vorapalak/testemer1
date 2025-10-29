using Mas.Common.DllWrap.Implementation;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Microsoft.Extensions.DependencyModel;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Services
{
    public class AzureApiService : IAzureApiService
    {
        private const string resourceName = "Mas.Fx.Shell";
        private readonly HttpClient _httpClient;
        private readonly IWinUIService _winUIService;

        public AzureApiService(
            IHttpClientFactory httpClientfactory,
            IWinUIService winUIService
            )
        {
            this._httpClient = httpClientfactory.CreateClient("MasAzureApiClient");
            this._winUIService = winUIService;
        }

        public async Task<string> GetSecretAsync(string secretName)
        {
            return await HandleConnectivityIssuesAsync(async () =>
            {
                var response = await this.GetAsync($"/api/Secrets/secret/{secretName}").ConfigureAwait(false);
                _winUIService.SetPasswordVault(resourceName, secretName, response);
                return response;
            }, async () =>
            {
                var response = _winUIService.GetPasswordVault(resourceName, secretName);
                if (string.IsNullOrEmpty(response))
                {
                    throw new InvalidOperationException($"No cached secret for {secretName}");
                }


                return await Task.Run(() => response);
            });
        }

        public string GetSecret(string secretName)
        {
            return HandleConnectivityIssues<string>(() =>
            {
                var response = this.Get($"/api/Secrets/secret/{secretName}");
                _winUIService.SetPasswordVault(resourceName, secretName, response);
                return response;
            }, () =>
            {
                var response = _winUIService.GetPasswordVault(resourceName, secretName);
                if (string.IsNullOrEmpty(response))
                {
                    throw new InvalidOperationException($"No cached secret for {secretName}");
                }
                else
                {
                    return response;
                }
            });
        }

        public async Task<MasAzureWorkstationConfig> GetWorkstationConfigAsync()
        {
            return await HandleConnectivityIssuesAsync<MasAzureWorkstationConfig>(
                async () =>
            {
                var data = await GetAsync("/api/Workstation/GetWorkStationConfig");
                var serData = JsonConvert.DeserializeObject<MasAzureWorkstationConfig>(data);
                await _winUIService.SaveLocalFile(serData, "WorkstationConfig.json", true).ConfigureAwait(false);
                return serData;
            },
                async () =>
                {
                    var data = await _winUIService.LoadLocalFileAsync("WorkstationConfig.json").ConfigureAwait(false);
                    return JsonConvert.DeserializeObject<MasAzureWorkstationConfig>(data);
                });
        }

        public async Task SaveTestExecutionLogAsync(string logText)
        {
            try
            {
                var testExecutionDateTime = DateTime.UtcNow.ToString("o");
                var testExecutionId = Guid.NewGuid().ToString();

                using var content = new MultipartFormDataContent
                {
                    { new StringContent(Environment.MachineName), "MachineName" },
                    { new StringContent(testExecutionDateTime), "TestExecutionDateTime" },
                    { new StringContent(testExecutionId), "TestExecutionId" },
                    { new StringContent("txt"), "FileExtension" }
                };

                // add the logtext as an actual file
                var fileBytes = Encoding.UTF8.GetBytes(logText);
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
                content.Add(fileContent, "File", $"doesnotmatter.txt");

                this.SetHeaders();
                var response = await _httpClient.PostAsync("/api/blobStorage/fileUpload", content);
                response.EnsureSuccessStatusCode();

            }
            catch (Exception ex)
            {
                // interesting problem - because we must call the Azure API to get the App Insights connection string, we do this early in 
                // the startup lifecycle, before an IMasLogger is added to the services collection. Thus we cannot inject this 
                // dependency into this class in its constructor. Therefore, if we need to log to app insights in this class,
                // we must acquire our logger just-in-time via this pattern.

                var logger = ServiceLocator.Get<IMasLogger<AzureApiService>>();
                logger.LogError(ex, $"Exception encountered while trying to save test results to blob storage: {ex.Message}");
                throw;
            }
        }


        private static async Task<T> HandleConnectivityIssuesAsync<T>(Func<Task<T>> action, Func<Task<T>> failedAction)
        {
            if (InternetAvailability.IsInternetAvailable())
            {
                try
                {
                    return await action();
                }
                catch
                {
                    // in case of any exception, fall back to failed action
                }
            }

            return await failedAction();
        }

        private static T HandleConnectivityIssues<T>(Func<T> action, Func<T> failedAction)
        {
            if (InternetAvailability.IsInternetAvailable())
            {
                try
                {
                    return action();
                }
                catch
                {
                    // in case of any exception, fall back to failed action
                }
            }

            return failedAction();
        }

        private void SetHeaders()
        {
            this._httpClient.DefaultRequestHeaders.Remove("x-mas-machine-name");
            this._httpClient.DefaultRequestHeaders.Remove("x-mas-machine-password");

            this._httpClient.DefaultRequestHeaders.Add("x-mas-machine-password", _winUIService.RetrieveMachinePassword());
            this._httpClient.DefaultRequestHeaders.Add("x-mas-machine-name", Environment.MachineName);
        }

        private async Task<string> GetAsync(string url, bool setSecurityHeaders = true)
        {
            if (setSecurityHeaders)
            {
                this.SetHeaders();
            }

            var response = await this._httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        private string Get(string url, bool setSecurityHeaders = true)
        {
            if (setSecurityHeaders)
            {
                this.SetHeaders();
            }

            var response = this._httpClient.GetAsync(url).ConfigureAwait(false).GetAwaiter().GetResult();
            response.EnsureSuccessStatusCode();
            return response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
        }
    }

}
