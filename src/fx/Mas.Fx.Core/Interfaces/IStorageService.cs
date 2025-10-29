using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface IStorageService
    {

        Task DownloadFilesAsync(string containerName, string virtualFolder, string downloadTargetPath);
    }
}
