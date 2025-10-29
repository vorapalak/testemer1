using Azure.Security.KeyVault.Secrets;
using Mas.Common.Configuration.Impl;
using Mas.Common.Configuration.Interface;

namespace Mas.Common.Core.Interface
{
    /// <summary>
    /// Provides a factory for creating instances of <see cref="SecretClient"/>.
    /// </summary>
    [CLSCompliant(false)]
    public interface ISecretClientFactory
    {
        /// <summary>
        /// Creates a new instance of <see cref="SecretClient"/> for the specified vault address.
        /// </summary>
        /// <param name="settings">Settings for connection to keyvault</param>
        /// <param name="secretClientOptions">Optional settings to configure the <see cref="SecretClientOptions"/> instance.</param>
        /// <returns>A new instance of <see cref="SecretClient"/> connected to the specified vault.</returns>
        SecretClient CreateClient(IVaultSettings settings, SecretClientOptions? secretClientOptions);
    }
}
