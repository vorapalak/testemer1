using Azure.Security.KeyVault.Secrets;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Extensions;
using Mas.Common.Core.Interface;
using Mas.Common.Guard;
using Newtonsoft.Json;
using System.Globalization;

namespace Mas.Common.Core.VaultManager
{
    [CLSCompliant(false)]
    /// <summary>
    /// Provides implementation for Azure key vault
    /// </summary>
    public class AzureKeyVaultSecrets : IKeyVaultSecrets
    {
        private readonly ICache _cacheService;
        private readonly SecretClient _vaultClient;
        private readonly IVaultSettings? _vaultSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="AzureKeyVaultSecrets" /> class.
        /// </summary>
        /// <param name="secretClientFactory">Factory used to create <see cref="SecretClientFactory"/> instances.</param>
        /// <param name="vaultSettings">Settings containing vault configuration information.</param>
        /// <param name="cacheService">Cache service used to store and retrieve secrets efficiently.</param>
        public AzureKeyVaultSecrets(ISecretClientFactory secretClientFactory, IVaultSettings vaultSettings, ICache cacheService)
        {
            var clientFactory = Verify.If.Null(secretClientFactory);
            _cacheService = Verify.If.Null(cacheService);
            _vaultSettings = Verify.If.Null(vaultSettings);

            Verify.If.Null(_vaultSettings.VaultAddress);
            _vaultClient = clientFactory.CreateClient(_vaultSettings, null);
        }

        /// <inheritdoc />
        public async Task<T> GetSecretValueAsync<T>(string key)
        {
            Verify.If.NullOrWhitespace(key);

            T? value = (T)Convert.ChangeType(key, typeof(T), CultureInfo.InvariantCulture);

            var response = string.Empty;
            if (_cacheService != null)
            {
                response = _cacheService.GetCache<string>(key);
                value = string.IsNullOrWhiteSpace(response) ? default : response.GetSecretFromCache<T>();
            }

            if (string.IsNullOrWhiteSpace(response))
            {
                var secret = await _vaultClient.GetSecretAsync(key).ConfigureAwait(false);
                value = SetCacheAndReturn(key, value, secret);
            }
            return value!;
        }

        public async Task<T> GetSecretValueTransformAsync<T>(string key)
        {
            Verify.If.NullOrWhitespace(key);
            T? value = (T)Convert.ChangeType(key, typeof(T), CultureInfo.InvariantCulture);
            if (!ReadKeyValueFromVault(key))
            {
                return value!;
            }

            return await GetSecretValueAsync<T>(key);
        }

        /// <inheritdoc />
        public T? GetSecretValue<T>(string key)
        {
            Verify.If.NullOrWhitespace(key);
            T? value = (T)Convert.ChangeType(key, typeof(T), CultureInfo.InvariantCulture);

            var response = string.Empty;
            if (_cacheService != null)
            {
                response = _cacheService.GetCache<string>(key);
                value = string.IsNullOrWhiteSpace(response) ? default : response.GetSecretFromCache<T>();
            }

            if (string.IsNullOrWhiteSpace(response))
            {
                var secret = _vaultClient.GetSecret(key);
                value = SetCacheAndReturn(key, value, secret);
            }

            return value;
        }

        public T? GetSecretValueTransform<T>(string key)
        {
            Verify.If.NullOrWhitespace(key);
            T? value = (T)Convert.ChangeType(key, typeof(T), CultureInfo.InvariantCulture);
            if (!ReadKeyValueFromVault(key))
            {
                return value;
            }

            return GetSecretValue<T>(key);
        }

        private T? SetCacheAndReturn<T>(string key, T? value, Azure.Response<KeyVaultSecret> secret)
        {
            if (!string.IsNullOrWhiteSpace(secret?.Value?.Value))
            {
                var updatedValue = (T)Convert.ChangeType(secret.Value.Value, typeof(T));

                if (EqualityComparer<T>.Default.Equals(value, default))
                {
                    _cacheService?.SetCache(key, JsonConvert.SerializeObject(updatedValue));
                }

                return updatedValue;
            }

            return value;
        }

        private bool ReadKeyValueFromVault(string key)
        {
            var array = key.Split(Convert.ToChar(_vaultSettings!.Delimiter!, CultureInfo.InvariantCulture));
            return array.Any(x => x.Equals(_vaultSettings.KeyVaultIdentifierPrefix, StringComparison.OrdinalIgnoreCase));
        }
    }
}
