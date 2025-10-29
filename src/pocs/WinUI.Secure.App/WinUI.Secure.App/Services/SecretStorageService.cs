using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Windows.Storage;
using WinUI.Secure.App.Models;

namespace WinUI.Secure.App.Services.Services
{
    public static class SecretStorageService
    {
        private const string FileName = "app_config.json";

        public static void SaveSecrets(AppSecrets secrets)
        {
            var json = JsonSerializer.Serialize(secrets);
            var encrypted = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(json),
                null,
                DataProtectionScope.CurrentUser);

            var filePath = Path.Combine(ApplicationData.Current.LocalFolder.Path, FileName);
            File.WriteAllBytes(filePath, encrypted);
        }

        public static AppSecrets LoadSecrets()
        {
            var filePath = Path.Combine(ApplicationData.Current.LocalFolder.Path, FileName);
            var encrypted = File.ReadAllBytes(filePath);

            var decrypted = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            return JsonSerializer.Deserialize<AppSecrets>(Encoding.UTF8.GetString(decrypted));
        }
    }
}
