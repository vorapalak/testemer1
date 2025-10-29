using Mas.Fx.Core.Interfaces;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Services
{
    public class DialogService : IDialogService
    {
        public async Task ShowOKDialogAsync(string message, string title, UIElement root)
        {
            // simple async dialog for errors

            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = root.XamlRoot
            };
            await dialog.ShowAsync();
        }

        public async Task<string> PromptForPasswordAsync(string placeholderText, string title, UIElement root)
        {
            var passwordBox = new PasswordBox
            {
                PlaceholderText = placeholderText,
                Width = 300
            };

            var dialog = new ContentDialog
            {
                Title = title,
                Content = passwordBox,
                PrimaryButtonText = "OK",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = root.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                return passwordBox.Password;
            }

            return null; // User cancelled
        }

        public async Task<bool> ShowOkCancelDialogAsync(string okButtonText, string cancelButtonText, string message, string title, UIElement root)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = new TextBlock
                {
                    Text = message,
                    TextWrapping = TextWrapping.Wrap
                },
                PrimaryButtonText = okButtonText,
                CloseButtonText = cancelButtonText,
                XamlRoot = root.XamlRoot
            };

            var result = await dialog.ShowAsync();
            return result == ContentDialogResult.Primary;
        }
    }
}
