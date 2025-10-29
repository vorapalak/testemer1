using Mas.Fx.Shell.Helpers;
using Mas.Fx.Shell.Interfaces;
using Microsoft.UI.Xaml;
using Windows.Foundation;

namespace Mas.Fx.Shell.Tests;
public class WindowHelperTests
{
    [Fact]
    public void TrackWindow_AddsWindowToActiveWindows()
    {
        // Arrange
        var window = new TestWindow();
        WindowHelper.ActiveWindows.Clear();

        // Act
        WindowHelper.TrackWindow(window as dynamic);

        // Assert
        Assert.Single(WindowHelper.ActiveWindows);
        Assert.Contains(window as dynamic, WindowHelper.ActiveWindows);
    }

    [Fact]
    public void TrackWindow_RemovesWindow_WhenClosedEventRaised()
    {
        var window = new TestWindow();
        WindowHelper.ActiveWindows.Clear();

        WindowHelper.TrackWindow(window as dynamic);

        // Act
        window.Close();

        // Assert
        Assert.Empty(WindowHelper.ActiveWindows);
    }

    // Minimal test double for Window
    private class TestWindow : IWindow
    {
        public event TypedEventHandler<object, WindowEventArgs> Closed;

        public UIElement Content { get; set; }

        public void Close()
        {
            Closed?.Invoke(this, null);
        }
    }
}