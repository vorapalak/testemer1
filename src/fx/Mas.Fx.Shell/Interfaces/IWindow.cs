using Microsoft.UI.Xaml;
using Windows.Foundation;

namespace Mas.Fx.Shell.Interfaces
{
    public interface IWindow
    {
        event TypedEventHandler<object, WindowEventArgs> Closed;

        UIElement Content { get; set; }
    }
}
