using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WinUi.Client.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SecretsController : ControllerBase
    {
        private readonly SecretClient _secretClient;

        public SecretsController(IConfiguration config)
        {
            var keyVaultUrl = config["KeyVaultUrl"];
            var credential = new DefaultAzureCredential(); // uses Managed Identity on Azure
            _secretClient = new SecretClient(new Uri(keyVaultUrl), credential);
        }

        [HttpGet]
        public async Task<IActionResult> GetSecret()
        {
            // it is a dummy string format.
            var secret = await _secretClient.GetSecretAsync("DbConnectionString");
            return Ok(secret.Value.Value);
        }
    }
}
