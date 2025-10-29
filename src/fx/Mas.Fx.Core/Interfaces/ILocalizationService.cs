using Microsoft.UI.Xaml;

namespace Mas.Fx.Core.Interfaces
{
    public interface ILocalizationService
    {
        void ApplyLocalization(DependencyObject root, string resourceMapName);
        string GetLocalizedString(string key, string resourceMapName);
    }
}
