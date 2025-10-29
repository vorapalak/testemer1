using Microsoft.Extensions.DependencyInjection;
using System;

namespace Mas.Fx.Core
{
    public static class ServiceLocator
    {
        private static IServiceProvider _provider;

        public static void SetProvider(IServiceProvider provider)
        {
            _provider = provider;
        }

        public static T Get<T>() where T : notnull
        {
            if (_provider == null)
            {
                throw new ArgumentNullException(typeof(T).Name, "ServiceProvider has not been set.");
            }

            return _provider.GetRequiredService<T>();
        }

        public static T Get<T>(object key) where T : notnull
        {
            if (_provider == null)
            {
                throw new ArgumentNullException(typeof(T).Name, "ServiceProvider has not been set.");
            }

            return _provider.GetRequiredKeyedService<T>(key);
        }
    }
}
