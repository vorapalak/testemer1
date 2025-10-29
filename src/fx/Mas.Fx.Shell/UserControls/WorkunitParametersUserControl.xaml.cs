using Microsoft.UI.Xaml.Controls;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.UserControls
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class WorkunitParametersUserControl : UserControl
    {
        public WorkunitParametersUserControl()
        {
            InitializeComponent();
        }
    }
}
