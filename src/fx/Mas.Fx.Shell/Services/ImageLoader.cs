using Microsoft.UI.Xaml.Media.Imaging;
using System;

namespace Mas.Fx.Shell.Services
{
    public class ImageLoader : IImageLoader
    {
        public BitmapImage Load(Uri uri)
        {
            var bitmap = new BitmapImage
            {
                UriSource = uri
            };
            return bitmap;
        }
    }
}
