using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Microsoft.Identity.Client.Broker;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WinUI.Secure.App.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private static IPublicClientApplication? _app;
        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration), "Configuration cannot be null or empty.");
        }

        public async Task<string> AuthenticateAsync()
        {
            _app = PublicClientApplicationBuilder
                       .Create(_configuration["ClientId"])
                       .WithBroker(new BrokerOptions(BrokerOptions.OperatingSystems.Windows))
                       .WithParentActivityOrWindow(() => App.WindowHandle)
                       .WithAuthority(string.Format(_configuration["Authority"]!, _configuration["TenantId"]))
                       .WithDefaultRedirectUri()
                       .Build();

            var scopes = _configuration["Scopes"]?.Split(",");

            var accounts = (await _app.GetAccountsAsync()).FirstOrDefault();

            AuthenticationResult result;

            try
            {
                result = await _app.AcquireTokenSilent(scopes, accounts).ExecuteAsync();
            }
            catch (MsalUiRequiredException) // if token do not exist
            {
                result = await _app.AcquireTokenInteractive(scopes)
                                    .ExecuteAsync();
            }
            catch (MsalClientException ex)
            {
                return string.Empty;
            }

            var role = result.ClaimsPrincipal?.Claims.Where(c => c!.Type == ClaimTypes.Role || c.Type == "roles").
                Select(c => c.Value).FirstOrDefault();
            if (role != null && !role.Equals(_configuration["Role"], StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return result.AccessToken;
        }
    }
}
