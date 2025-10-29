using Mas.Fx.Shell.Services;
using System.Diagnostics;
using Windows.Security.Credentials;

namespace Mas.Fx.Shell.Tests.Services
{
    public class WinUIServiceTests
    {
        [Fact]
        public void StoreMachinePassword_StoresPassword()
        {
            var service = new WinUIService();
            service.StoreMachinePassword("test123");
            var vault = new PasswordVault();
            var cred = vault.Retrieve("Mas.Fx.Shell", "MachinePassword");
            cred.RetrievePassword();
            Assert.Equal("test123", cred.Password);
        }

        [Fact]
        public void RetrieveMachinePassword_ReturnsPasswordOrNull()
        {
            var service = new WinUIService();
            service.StoreMachinePassword("abc");
            var password = service.RetrieveMachinePassword();
            Assert.Equal("abc", password);

            // Remove credential for negative test
            var vault = new PasswordVault();
            var cred = vault.Retrieve("Mas.Fx.Shell", "MachinePassword");
            vault.Remove(cred);

            var password2 = service.RetrieveMachinePassword();
            Assert.Null(password2);
        }

        [Fact]
        public void GetLocalSetting_NullKey_Throws()
        {
            var service = new WinUIService();
            Assert.Throws<ArgumentNullException>(() => service.GetLocalSetting(null!));
        }

        [Fact]
        public void SetLocalSetting_NullArgs_Throw()
        {
            var service = new WinUIService();
            Assert.Throws<ArgumentNullException>(() => service.SetLocalSetting(null!, "x"));
            Assert.Throws<ArgumentNullException>(() => service.SetLocalSetting("k", null!));
        }

        [Fact]
        public async Task SaveLocalFile_NullArgs_Throw()
        {
            var service = new WinUIService();
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await service.SaveLocalFile<string>(null!, "file.txt", false));
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await service.SaveLocalFile("content", null!, false));
        }

        [Fact]
        public async Task LoadLocalFileAsync_NullArg_Throws()
        {
            var service = new WinUIService();
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await service.LoadLocalFileAsync(null!));
        }

        [Fact]
        public void StartProcess_StartsWithoutError()
        {
            var service = new WinUIService();
            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c exit 0",
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            // Verify no exception is thrown
            var ex = Record.Exception(() => service.StartProcess(psi));
            Assert.Null(ex);
        }

        [Fact]
        public void PasswordVault_CustomResource_RoundTrips()
        {
            var service = new WinUIService();
            var resource = $"Res_{Guid.NewGuid():N}";
            var user = "UserX";
            var secret = "Secret!";

            service.SetPasswordVault(resource, user, secret);
            var retrieved = service.GetPasswordVault(resource, user);

            Assert.Equal(secret, retrieved);
        }
    }
}
