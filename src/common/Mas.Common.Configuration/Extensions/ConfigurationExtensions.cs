using Mas.Common.Guard;
using Microsoft.Extensions.Configuration;

namespace Mas.Common.Configuration.Extensions
{
    /// <summary>
    /// Provides extension methods for configuring and retrieving application configuration sections
    /// </summary>
    public static class ConfigurationExtensions
    {
        /// <summary>
        /// Creates and configures an <see cref="IConfigurationBuilder"/> with the application's base directory
        /// and loads the "appsettings.json" file.
        /// </summary>
        /// <returns>
        /// An <see cref="IConfigurationBuilder"/> pre-configured with the application's base path and JSON settings file.
        /// </returns>
        public static IConfigurationBuilder ConfigureApp()
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            return config;
        }

        /// <summary>
        /// Retrieves a configuration section and binds it to a strongly-typed object.
        /// </summary>
        /// <typeparam name="T">The type to bind the configuration section to.</typeparam>
        /// <param name="configuration">The configuration instance.</param>
        /// <param name="sectionKey">The key of the configuration section.</param>
        /// <returns>
        /// An instance of <typeparamref name="T"/> if the section exists and can be bound; otherwise, <c>default</c>.
        /// </returns>
        public static T? GetConfigurationSection<T>(this IConfiguration configuration, string sectionKey)
        {
            Verify.If.Null(configuration);

            var section = configuration.GetSection(sectionKey);
            if (section != null && section.Exists())
            {
                return section.Get<T>();
            }
            return default;
        }
    }
}

