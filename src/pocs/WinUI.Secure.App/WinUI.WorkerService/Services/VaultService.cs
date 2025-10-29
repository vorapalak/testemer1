using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using System.Security.Cryptography.X509Certificates;

namespace WinUI.WorkerService.Services
{
    public class VaultService : IVaultService
    {
        private readonly IConfiguration _configuration;

        public VaultService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> GetValueAsync()
        {
            // Load certificate from local store or file
            var cert = GetCertificateFromStore("CN=mas-app");
            // Create credential
            var credential = new ClientCertificateCredential(_configuration["TenantId"], _configuration["ClientId"], cert);
            // Access Key Vault
            var secretClient = new SecretClient(new Uri(_configuration["keyVaultUrl"]), credential);
            KeyVaultSecret? secret = null;

            secret = await secretClient.GetSecretAsync("DbConnectionString");

            return secret.Value;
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
