using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Interface;
using Mas.Common.Guard;

namespace Mas.Common.Core.VaultManager
{
    /// <summary>
    /// Provides a factory for creating instances of <see cref="SecretClient"/>.
    /// </summary>
    [CLSCompliant(false)]
    public class SecretClientFactory : ISecretClientFactory
    {
        /// <inheritdoc/>
        public SecretClient CreateClient(IVaultSettings settings, SecretClientOptions? secretClientOptions)
        {
            Verify.If.Null(settings);
            DefaultAzureCredential credential;
            if (!string.IsNullOrWhiteSpace(settings.ClientId))
            {
                var options = new DefaultAzureCredentialOptions
                {
                    ManagedIdentityClientId = settings.ClientId
                };
                credential = new DefaultAzureCredential(options);
            }
            else
            {
                credential = new DefaultAzureCredential();
            }
            return new SecretClient(new Uri(settings.VaultAddress!), credential, secretClientOptions);
        }
    }
}
