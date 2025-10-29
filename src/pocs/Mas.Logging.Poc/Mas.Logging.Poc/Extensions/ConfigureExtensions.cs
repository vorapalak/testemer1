using Mas.Common.Logging.Configuration;
using Microsoft.Extensions.Configuration;
using System;

namespace Mas.Logging.Poc.Extensions
{
    public static class ConfigureExtensions
    {
        public static IConfigurationBuilder ConfigureApp()
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            return config;
        }

        public static LogConfiguration Configure(this IConfigurationRoot config)
        {
            ArgumentNullException.ThrowIfNull(config);

            var section = config.GetSection("LogConfiguration");
            if (section != null)
            {
                return section.Get<LogConfiguration>();
            }
            return null;
        }
    }
}
