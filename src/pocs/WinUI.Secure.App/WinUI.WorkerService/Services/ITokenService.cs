namespace WinUI.WorkerService.Services
{
    public interface ITokenService
    {
        Task<string> GetAccessTokenAsync();
    }
}
