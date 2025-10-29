using Microsoft.Extensions.DependencyInjection;

namespace Mas.Common.Core.Provider
{
    /// <summary>
    /// Provides a static wrapper for accessing services from a configured <see cref="IServiceProvider"/>.
    /// Allows setting the service provider and retrieving registered services, including keyed services.
    /// </summary>
    public static class CommonServiceProvider
    {
        private static IServiceProvider? _provider;

        /// <summary>
        /// Sets the underlying <see cref="IServiceProvider"/> instance to be used for service resolution.
        /// </summary>
        /// <param name="provider">The <see cref="IServiceProvider"/> to use.</param>
        public static void SetProvider(IServiceProvider provider)
        {
            _provider = provider;
        }

        /// <summary>
        /// Gets a required service of type <typeparamref name="T"/> from the provider.
        /// Throws an exception if the service is not found or the provider is not set.
        /// </summary>
        /// <typeparam name="T">The type of service to retrieve.</typeparam>
        /// <returns>The resolved service instance.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the provider is not set.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the service is not found.</exception>
        public static T GetRequiredService<T>() where T : notnull
        {
            if (_provider == null)
            {
                throw new ArgumentNullException(typeof(T).Name, "ServiceProvider has not been set.");
            }

            return _provider.GetRequiredService<T>();
        }

        /// <summary>
        /// Gets a service of type <typeparamref name="T"/> from the provider.
        /// Returns null if the service is not found or the provider is not set.
        /// </summary>
        /// <typeparam name="T">The type of service to retrieve.</typeparam>
        /// <returns>The resolved service instance, or null if not found.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the provider is not set.</exception>
        public static T? GetService<T>() where T : notnull
        {
            if (_provider == null)
            {
                throw new ArgumentNullException(typeof(T).Name, "ServiceProvider has not been set.");
            }

            return _provider.GetService<T>();
        }

        /// <summary>
        /// Gets a required keyed service of type <typeparamref name="T"/> from the provider.
        /// Throws an exception if the service is not found or the provider is not set.
        /// </summary>
        /// <typeparam name="T">The type of service to retrieve.</typeparam>
        /// <param name="serviceKey">The key associated with the service.</param>
        /// <returns>The resolved service instance.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the provider is not set.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the service is not found.</exception>
        public static T? GetRequiredKeyedService<T>(object serviceKey) where T : notnull
        {
            if (_provider == null)
            {
                throw new ArgumentNullException(typeof(T).Name, "ServiceProvider has not been set.");
            }

            return _provider.GetRequiredKeyedService<T>(serviceKey);
        }

        /// <summary>
        /// Gets a keyed service of type <typeparamref name="T"/> from the provider.
        /// Returns null if the service is not found or the provider is not set.
        /// </summary>
        /// <typeparam name="T">The type of service to retrieve.</typeparam>
        /// <param name="serviceKey">The key associated with the service.</param>
        /// <returns>The resolved service instance, or null if not found.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the provider is not set.</exception>
        public static T? GetKeyedService<T>(object serviceKey) where T : notnull
        {
            if (_provider == null)
            {
                throw new ArgumentNullException(typeof(T).Name, "ServiceProvider has not been set.");
            }

            return _provider.GetKeyedService<T>(serviceKey);
        }
    }
}
