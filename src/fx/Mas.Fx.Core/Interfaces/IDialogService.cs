using Microsoft.UI.Xaml;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface IDialogService
    {
        Task ShowOKDialogAsync(string message, string title, UIElement root);
        Task<bool> ShowOkCancelDialogAsync(string okButtonText, string cancelButtonText, string message, string title, UIElement root);
        Task<string> PromptForPasswordAsync(string placeholderText, string title, UIElement root);
    }
}
