using Mas.Api.Core;
using Mas.Api.Core.Models;
using Mas.Common.Core.Interface;
using Mas.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using Mas.Api.WebApi.Middleware;
using Mas.Common.Logging.Extensions;
using Azure;
using System.Net;

namespace Mas.Api.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [MachineCredential]
    public class SecretsController : ControllerBase
    {
        private readonly IMasLogger<SecretsController> _logger;
        private readonly IKeyVaultSecrets _keyVaultService;
        private static readonly string FailedToGetSecret = "Failed to get secret from Key Vault";
        public SecretsController(IKeyVaultSecrets keyVaultService, IMasLogger<SecretsController> logger)
        {
            _keyVaultService = keyVaultService;
            _logger = logger;
        }
        [HttpGet("secret/{secretName}")]
        public async Task<IActionResult> GetSecret(string secretName)
        {
            try
            {
                _logger.LogInformation("SecretController_GetSecret method started.");
                var secret = await _keyVaultService.GetSecretValueAsync<object>(secretName);

                if (secret == null)
                {
                    return NotFound(new ActionResponse
                    {
                        Success = false,
                        Message = Constants.Error
                    });
                }
                return Ok(secret);
            }
            catch (RequestFailedException rfEx) when (rfEx.Status == (int)HttpStatusCode.NotFound)
            {
                _logger.LogError(rfEx, FailedToGetSecret);
                return NotFound(new ActionResponse
                {
                    Success = false,
                    Message = Constants.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, FailedToGetSecret);
                throw;
            }
        }
    }
}
