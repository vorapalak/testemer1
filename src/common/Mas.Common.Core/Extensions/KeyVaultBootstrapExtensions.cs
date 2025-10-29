using Mas.Common.Configuration.Enums;
using Mas.Common.Core.Interface;
using Mas.Common.Core.VaultManager;
using Microsoft.Extensions.DependencyInjection;

namespace Mas.Common.Core.Extensions
{
    /// <summary>
    /// Provide Key vault extensions
    /// </summary>
    public static class KeyVaultBootstrapExtensions
    {
        /// <summary>
        /// Configure and setup a singleton instance of key vault service 
        /// </summary>
        /// <param name="services"><see cref="IServiceCollection"/></param>
        /// <param name="cloudType"><see cref="VaultType"/></param>
        public static void AddKeyVault(this IServiceCollection services, VaultType? cloudType)
        {
            switch (cloudType)
            {
                case VaultType.Azure:
                    services.AddSingleton<IKeyVaultSecrets, AzureKeyVaultSecrets>();
                    break;
                default:
                    throw new ArgumentException("Unsupported vault type", nameof(cloudType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="response"></param>
        /// <returns></returns>
        public static T? GetSecretFromCache<T>(this string response)
        {
            T? value;
            if (string.IsNullOrWhiteSpace(response))
            {
                value = default;
            }
            else
            {
                if (typeof(T).IsPrimitive)
                {
                    return (T)Convert.ChangeType(response, typeof(T));
                }
                else
                {
                    value = response.Deserialize<T>();
                }
            }
            return value;
        }
    }
}
