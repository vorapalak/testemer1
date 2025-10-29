using Microsoft.Windows.ApplicationModel.Resources;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.Services
{
    [ExcludeFromCodeCoverage(Justification = "Direct unit testing is not possible. It depends on the WinRT resource system")]
    public class ResourceLoaderAdapter : IResourceLoader
    {
        private readonly ResourceLoader _resourceLoader = new();

        public string GetString(string resource) => _resourceLoader.GetString(resource);
    }
}
