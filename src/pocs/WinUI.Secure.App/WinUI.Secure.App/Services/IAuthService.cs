using System.Threading.Tasks;

namespace WinUI.Secure.App.Services.Services
{
    public interface IAuthService
    {
        Task<string> AuthenticateAsync();
    }
}
