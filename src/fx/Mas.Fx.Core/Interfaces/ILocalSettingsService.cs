using Microsoft.Extensions.Configuration;
using System.IO;

namespace Mas.Fx.Core.Interfaces
{
    public interface ILocalSettingsService
    {
        string GetSetting(string key, bool isRequired = true);
        bool GetSettingAsBool(string key, bool isRequired = true);
        IConfiguration GetConfigurationFromJson(string fileActualPath);
        IConfiguration GetConfigurationFromStream(Stream dataStream);
    }
}
