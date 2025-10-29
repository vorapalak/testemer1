using Azure.Security.KeyVault.Secrets;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
using System.Net.Http.Headers;
using WinUI.WorkerService.Services;

namespace WinUI.WorkerService
{
    public class WorkerService : BackgroundService
    {
        private readonly ILogger<WorkerService> _logger;
        private readonly ITokenService _tokenService;
        private readonly IVaultService _vaultService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly TimeSpan _interval = TimeSpan.FromSeconds(20);

        public WorkerService(ILogger<WorkerService> logger, ITokenService tokenService,
            IHttpClientFactory httpClientFactory, IConfiguration configuration, IVaultService vaultService)
        {
            _logger = logger;
            _tokenService = tokenService;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _vaultService = vaultService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("WorkerService is starting.");
            int counter = 0;
            while (!stoppingToken.IsCancellationRequested)
            {
                var nextRunTime = DateTimeOffset.Now.Add(_interval);
                try
                {
                    counter++;
                    _logger.LogInformation("Executing task at: {time}", DateTimeOffset.Now);
                    if (counter > 2)
                    {
                        throw new Exception("Trigger Backup flow");
                    }
                    await RunTaskAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while executing the task.");
                    var secret = await _vaultService.GetValueAsync();
                    _logger.LogInformation("Key vault Response: {0}", secret);
                }

                var delay = nextRunTime - DateTimeOffset.Now;
                if (delay > TimeSpan.Zero)
                {
                    _logger.LogInformation("Next run in: {delay}", delay);
                    await Task.Delay(delay, stoppingToken);
                }
            }
            _logger.LogInformation("WorkerService is stopping.");
        }

        private async Task RunTaskAsync(CancellationToken cancellationToken)
        {
            string accessToken = await _tokenService.GetAccessTokenAsync();
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetAsync(_configuration["ApiUrl"]);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("API Response: {0}", content);
            }
            else
            {
                _logger.LogWarning("API call failed: {0}", response.StatusCode);
            }
        }
    }
}
