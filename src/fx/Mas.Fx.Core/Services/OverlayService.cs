using Mas.Fx.Core.Interfaces;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace Mas.Fx.Core.Services
{
    public class OverlayService : Grid, IOverlayService
    {
        private TextBlock _messageTextBlock;

        public void Initialize(Grid host)
        {
            if (host == null)
            {
                throw new ArgumentNullException(nameof(host));
            }

            HorizontalAlignment = HorizontalAlignment.Stretch;
            VerticalAlignment = VerticalAlignment.Stretch;
            Background = new SolidColorBrush(Color.FromArgb(128, 0, 0, 0)); // dim background
            Visibility = Visibility.Collapsed;
            IsHitTestVisible = false;

            var spinner = new ProgressRing
            {
                Width = 48,
                Height = 48,
                IsActive = true,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            _messageTextBlock = new TextBlock
            {
                FontSize = 18,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var contentPanel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Spacing = 16
            };

            contentPanel.Children.Add(spinner);
            contentPanel.Children.Add(_messageTextBlock);

            var whiteBox = new Border
            {
                Background = new SolidColorBrush(Colors.White),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(32),
                Child = contentPanel,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            Children.Add(whiteBox);

            Grid.SetRow(this, 0);
            Grid.SetRowSpan(this, int.MaxValue);

            host.Children.Add(this);
        }

        public void Show(string message)
        {
            _messageTextBlock.Text = message;
            Visibility = Visibility.Visible;
            IsHitTestVisible = true;
        }

        public void Hide()
        {
            Visibility = Visibility.Collapsed;
            IsHitTestVisible = false;
        }

        public bool IsVisible => Visibility == Visibility.Visible;
    }
}
