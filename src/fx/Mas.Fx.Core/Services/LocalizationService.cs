using Mas.Fx.Core.Interfaces;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using System;
using System.IO;

namespace Mas.Fx.Core.Services
{
    public class LocalizationService : ILocalizationService
    {
        public void ApplyLocalization(DependencyObject root, string resourceMapName)
        {
            // recursively loop through all elements in the specified UI element. For each, check if the element's name 
            // has a resource defined in the specifed resource map, and if so, replace its text with the 
            // language-specific resource value

            if (root == null)
            {
                return;
            }

            // recurse into children first
            int count = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
            {
                ApplyLocalization(VisualTreeHelper.GetChild(root, i), resourceMapName);
            }

            // process this element
            if (root is FrameworkElement fe && !string.IsNullOrEmpty(fe.Name))
            {
                string key = fe.Name;
                string value = GetLocalizedString(key, resourceMapName);
                if (string.IsNullOrEmpty(value))
                {
                    return;
                }

                switch (root)
                {
                    case TextBlock tb:
                        tb.Text = value;
                        break;
                    case TextBox textBox:
                        textBox.PlaceholderText = value;
                        break;
                    case Button button:
                        button.Content = value;
                        break;
                    case ContentControl contentControl:
                        contentControl.Content = value;
                        break;
                    case Run run:
                        run.Text = value;
                        break;

                        // add other specific control cases the need is identified...
                }
            }
        }
        public string GetLocalizedString(string key, string resourceMapName)
        {
            _ = Windows.Globalization.ApplicationLanguages.PrimaryLanguageOverride;

            _ = Windows.ApplicationModel.Resources.Core.ResourceManager.Current;

            var allMaps = Windows.ApplicationModel.Resources.Core.ResourceManager.Current.AllResourceMaps;

            var foundIt = allMaps.TryGetValue(resourceMapName, out var pluginMap);
            if (!foundIt)
            {
                throw new FileNotFoundException($"Can't find resource map {resourceMapName}!");
            }

            var context = new Windows.ApplicationModel.Resources.Core.ResourceContext();
            var resource = pluginMap.GetValue($"{resourceMapName}/Resources/{key}", context);
            var text = resource?.ValueAsString;
            return text;
        }
    }
}
