using Mas.Common.Configuration.Interface;
using Mas.Xmtr.Ft1600.NicDaq;
using Mas.Xmtr.Ft1600.XmtrDb;
using Microsoft.Extensions.DependencyInjection;

namespace Mas.Xmtr.Ft1600.U700
{
    public static class U700Extensions
    {
        public static void AddU700Singleton(this IServiceCollection services, IDbConfiguration dbConfiguration)
        {
            services.AddNIcDaqScoped();
            services.AddMariaDbScoped(dbConfiguration, string.Empty);
            services.AddSingleton<IU700Operations, U700Operations>();
        }
    }
}
