namespace Mas.Common.Core.Interface
{
    /// <summary>
    /// Specifies the contract for a key vault.
    /// </summary>
    public interface IKeyVaultSecrets
    {
        /// <summary>
        /// Return the secret value async
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <returns>The secret value</returns>
        Task<T>? GetSecretValueAsync<T>(string key);

        /// <summary>
        /// Return the secret value async for transform Object
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <returns>The secret value</returns>
        Task<T> GetSecretValueTransformAsync<T>(string key);
        /// <summary>
        /// Return the secret value
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <returns>The secret value</returns>
        T? GetSecretValue<T>(string key);
        /// <summary>
        /// Return the secret value
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <returns>The secret value</returns>
        T? GetSecretValueTransform<T>(string key);
    }
}
