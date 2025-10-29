using Mas.Common.DllWrap.Interfaces;
using Mas.Common.DllWrap.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Mas.Xmtr.Ft1600.NicDaq
{
    internal static class NIcDaqServiceExtensions
    {
        public static void AddNIcDaqSingleton(this IServiceCollection services) 
        {
            services.AddScoped<INIcWrapper, NIcWrapper>();
            services.AddSingleton<INIcDaq1600, NicDaq1600>();
        }

        public static void AddNIcDaqScoped(this IServiceCollection services)
        {
            services.AddScoped<INIcWrapper, NIcWrapper>();
            services.AddScoped<INIcDaq1600, NicDaq1600>();
        }

        public static void AddNIcDaqTransient(this IServiceCollection services)
        {
            services.AddScoped<INIcWrapper, NIcWrapper>();
            services.AddTransient<INIcDaq1600, NicDaq1600>();
        }
    }
}
