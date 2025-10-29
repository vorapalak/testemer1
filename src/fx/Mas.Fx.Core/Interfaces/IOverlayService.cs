using Microsoft.UI.Xaml.Controls;

namespace Mas.Fx.Core.Interfaces
{
    public interface IOverlayService
    {
        void Initialize(Grid host);
        void Show(string message);
        void Hide();
        bool IsVisible { get; }
    }
}
