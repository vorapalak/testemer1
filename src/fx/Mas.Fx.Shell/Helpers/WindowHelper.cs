using Microsoft.UI.Xaml;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Windows.Foundation;

namespace Mas.Fx.Shell.Helpers
{
    public static class WindowHelper
    {
        public static List<IWindow> ActiveWindows { get; } = new();

        public static void TrackWindow(IWindow window)
        {
            window.Closed += (sender, args) =>
            {
                ActiveWindows.Remove(window);
            };
            ActiveWindows.Add(window);
        }
    }

    [ExcludeFromCodeCoverage]
    public class WinUIWindowAdapter : IWindow
    {
        private readonly Window _window;

        public WinUIWindowAdapter(Window window)
        {
            _window = window;
        }

        public event TypedEventHandler<object, WindowEventArgs> Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public UIElement Content
        {
            get => _window.Content;
            set => _window.Content = value;
        }
    }
}
