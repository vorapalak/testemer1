using Microsoft.UI.Xaml.Controls;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.Interfaces
{
    public interface ISelfUpdaterService
    {
        Task SelfUpdateIfNeededAsync(Grid parent, string msixDownloadFolder = null);
    }
}
