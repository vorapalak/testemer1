namespace WinUI.WorkerService.Services
{
    public interface IVaultService
    {
        Task<string> GetValueAsync();
    }
}
