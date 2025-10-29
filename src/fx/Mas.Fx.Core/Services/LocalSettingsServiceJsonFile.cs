using Mas.Fx.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Mas.Fx.Core.Services
{
    public class LocalSettingsServiceJsonFile : ILocalSettingsService
    {
        private static readonly Lazy<Dictionary<string, string>> _lazyLocalSettings =
            new(() => InitializeDictionary());

        private static Dictionary<string, string> _localSettings => _lazyLocalSettings.Value;

        private static Dictionary<string, string> InitializeDictionary()
        {
            const string fileName = "localsettings.json";

            // define path to packaged settings file
            var packagedPath = Path.Combine(AppContext.BaseDirectory, fileName);

            if (!File.Exists(packagedPath))
            {
                throw new FileNotFoundException($"Settings file not found: {packagedPath}");
            }

            // read and parse the packaged file
            var json = File.ReadAllText(packagedPath);
            var items = JsonSerializer.Deserialize<List<KeyValuePair<string, string>>>(json);
            return items.ToDictionary(i => i.Key, i => i.Value);
        }

        public string GetSetting(string key, bool isRequired = true)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (!_localSettings.TryGetValue(key, out var entry))
            {
                entry = null;
            }

            if (isRequired && string.IsNullOrWhiteSpace(entry))
            {
                throw new ArgumentNullException($"Required configuration setting '{key}' is not defined.");
            }

            return entry;
        }

        public bool GetSettingAsBool(string key, bool isRequired = true)
        {
            var value = GetSetting(key, isRequired);

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            if (bool.TryParse(value, out var result))
            {
                return result;
            }

            throw new ArgumentNullException($"Configuration setting '{key}' cannot be parsed as a boolean value.");
        }

        public IConfiguration GetConfigurationFromJson(string fileActualPath) 
        {

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(fileActualPath, optional: true, reloadOnChange: true)
                .Build();

            return configuration;
        }

        public IConfiguration GetConfigurationFromStream(Stream dataStream)
        {

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonStream(dataStream)
                .Build();

            return configuration;
        }
    }
}
