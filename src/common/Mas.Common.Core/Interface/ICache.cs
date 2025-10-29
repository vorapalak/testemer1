using Mas.Common.Configuration.Interface;

namespace Mas.Common.Core.Interface
{
    /// <summary>
    /// Specifies the contract for a cache.
    /// </summary>
    public interface ICache
    {
        /// <summary>
        /// Returns an object associated with the provided key
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <returns>An item associated with the provided key.</returns>
        T? GetCache<T>(string key);

        /// <summary>
        /// Create or overwrite an entry in the cache.
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <param name="value">The value of the cache entry.</param>
        void SetCache<T>(string key, T value);

        /// <summary>
        /// Create or overwrite an entry in the cache.
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <param name="value">The value of the cache entry.</param>
        /// <param name="settings">The settings from <see cref="ICacheSettings"/>.</param>
        void SetCache<T>(string key, T value, ICacheSettings settings);
    }
}
