using Microsoft.UI.Xaml.Controls;
using System;
using System.IO;

namespace Mas.Fx.Core
{
    public static class PageHelper
    {
        public static void InitializeComponentForDynamicallyLoadedPage(Page page)
        {
            // when a WinUI3 class library assembly is loaded dynamically, things won't work if we try to use XAML,
            // because the generated InitializeComponent assumes that the assembly's XAML is in the app's package rather than
            // from whereever we loaded the assembly from. Therefore we will not use the generated InitializeComponent and
            // instead use our own.
            // In VS the generated InitializeComponent can be viewed at: obj\Debug\net8.0-windows10.0.19041.0\<PageName>.g.i.cs

            var pageName = page.GetType().Name;
            var pageAssembly = page.GetType().Assembly;
            var pageAssemblyName = pageAssembly.GetName().Name;
            var pageAssemblyFolderPath = Path.GetDirectoryName(pageAssembly.Location);

            var pageXamlPath = Path.Combine(pageAssemblyFolderPath, pageAssemblyName, "Views", pageName + ".xaml");
            var xamlUri = $"ms-appx:///{pageXamlPath.Replace("\\", "/")}";

            var resourceLocator = new Uri(xamlUri);

            Microsoft.UI.Xaml.Application.LoadComponent(page, resourceLocator, Microsoft.UI.Xaml.Controls.Primitives.ComponentResourceLocation.Application);
        }
    }
}
