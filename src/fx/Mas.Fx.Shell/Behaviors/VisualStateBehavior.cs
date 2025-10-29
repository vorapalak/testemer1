using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Xaml.Interactivity;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.Behaviors
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public class VisualStateBehavior : Behavior<TextBox>
    {
        public static readonly DependencyProperty StateNameProperty =
            DependencyProperty.Register(
                nameof(StateName),
                typeof(string),
                typeof(VisualStateBehavior),
                new PropertyMetadata(null, OnStateNameChanged));

        public string StateName
        {
            get => (string)GetValue(StateNameProperty);
            set => SetValue(StateNameProperty, value);
        }

        private static void OnStateNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is VisualStateBehavior behavior && behavior.AssociatedObject != null)
            {
                VisualStateManager.GoToState(behavior.AssociatedObject, e.NewValue?.ToString() ?? "Normal", true);
            }
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            if (!string.IsNullOrEmpty(StateName))
            {
                VisualStateManager.GoToState(AssociatedObject, StateName, false);
            }
        }
    }
}
