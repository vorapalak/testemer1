using Microsoft.Identity.Client;
using System.Security.Cryptography.X509Certificates;

namespace WinUI.WorkerService.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly string[] _scopes;
        private AuthenticationResult? _cachedToken;

        private static readonly object _lock = new();
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
            _scopes = _configuration["Scopes"].Split(",");
        }
        public async Task<string> GetAccessTokenAsync()
        {
            lock (_lock)
            {
                if (_cachedToken != null && _cachedToken.ExpiresOn > DateTimeOffset.UtcNow.AddMinutes(5))
                {
                    return _cachedToken.AccessToken;
                }
            }
            var cert = GetCertificateFromStore("CN=mas-app");
            try
            {
                var app = ConfidentialClientApplicationBuilder
                       .Create(_configuration["ClientId"])
                       .WithCertificate(cert)
                       .WithCacheOptions(CacheOptions.EnableSharedCacheOptions)
                       .WithAuthority(new Uri($"https://login.microsoftonline.com/{_configuration["TenantId"]}"))
                       .Build();

                var result = await app.AcquireTokenForClient(_scopes).ExecuteAsync();

                lock (_lock)
                {
                    _cachedToken = result;
                }
            }
            catch (MsalServiceException ex)
            {
                throw;
            }
            return _cachedToken.AccessToken;
        }

        private static X509Certificate2 GetCertificateFromStore(string subjectName)
        {
            using var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly);
            var certificate = store.Certificates
                .Find(X509FindType.FindBySubjectDistinguishedName, subjectName, false)
                .OfType<X509Certificate2>()
                .FirstOrDefault();

            return certificate!;
        }
    }
}
