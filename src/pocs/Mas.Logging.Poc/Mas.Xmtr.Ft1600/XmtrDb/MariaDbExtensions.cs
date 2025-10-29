using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Factory;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mas.Xmtr.Ft1600.XmtrDb
{
    internal static class MariaDbExtensions
    {
        public static void AddMariaDbScoped(this IServiceCollection services, IDbConfiguration dbConfiguration, string? keyedInjection)
        {
            if(string.IsNullOrWhiteSpace(keyedInjection))
            {
                services.AddSingleton(dbConfiguration);
                services.AddScoped<IDbClientFactory, MariaDbClientFactory>();
                ////services.AddScoped<IDbClientConnection, MariaDbClientConnection>();
                services.AddScoped<IMySqlDbRepository, MySqlDbRepository>();
                services.AddScoped<IMariaDbAction, MariaDbAction>();
            }
            else
            {
                services.AddKeyedScoped<IDbClientFactory, MariaDbClientFactory>(keyedInjection, (s, p) => new MariaDbClientFactory(dbConfiguration));
                services.AddKeyedScoped<IMySqlDbRepository, MySqlDbRepository>(keyedInjection, (s, p)
                            => new MySqlDbRepository(s.GetRequiredKeyedService<IDbClientFactory>(keyedInjection)));
                services.AddKeyedScoped<IMariaDbAction, MariaDbAction>(keyedInjection, (s, p) => new MariaDbAction(s.GetRequiredKeyedService<IMySqlDbRepository>(keyedInjection)));
            }
        }
    }
}
