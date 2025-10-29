using Microsoft.UI.Xaml.Media.Imaging;
using System;

namespace Mas.Fx.Shell.Interfaces
{
    public interface IImageLoader
    {
        BitmapImage Load(Uri uri);
    }
}
