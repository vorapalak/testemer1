using System.Threading.Tasks;

namespace WinUI.Secure.App.Services.Services
{
    public interface IApiService
    {
        Task<string> GetSecretFromApiAsync(string accessToken);
    }
}
