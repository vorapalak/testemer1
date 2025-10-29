using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.Views
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    public sealed partial class ExecutePage : Page
    {
        public ExecutePage()
        {
            InitializeComponent();
        }

        private async void SelectWorkUnitButton_Click(object sender, RoutedEventArgs e)
        {
            // note - we bind the button in the XAML to this, rather that using a Command= attribute, because we want to run the UI specific code 
            // after the RelayCommand finishes

            if (sender is FrameworkElement fe && fe.DataContext is WorkUnitExecutionContext ctx)
            {
                // execute the RelayCommand in the view model
                var vm = (ExecuteViewModel)DataContext;
                vm.SelectWorkUnitCommand.Execute(ctx);

                // UI cludge to get a radio button selected when changing selected work unit - unfortunately must always fall back to item [0]
                // even if something was selected by the user
                if (ctx.PromptMessage?.Type == MessageType.ChoicePrompt)
                {
                    await Task.Delay(100); // let layout finish (100ms was an arbitrary choice)
                    PageRoot.DispatcherQueue.TryEnqueue(() =>
                    {
                        WorkUnitChoiceRadioButtons.SelectedItem = null;
                        WorkUnitChoiceRadioButtons.SelectedItem = ctx.PromptMessage.Choices[0];
                        WorkUnitChoiceRadioButtons.UpdateLayout();
                    });
                }
            }
        }

        private async void FunctionButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is FunctionExecutionContext function)
            {
                // mark the row (ListViewItem) as selected (for hilighting)
                FunctionsListView.SelectedItem = function;

                var vm = (ExecuteViewModel)DataContext;
                vm.SelectFunction(function);
            }
        }
    }
}
