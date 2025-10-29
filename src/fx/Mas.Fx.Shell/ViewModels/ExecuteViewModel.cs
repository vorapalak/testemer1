using System.Linq;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class ExecuteViewModel : ObservableObject, ICommonPageViewModel<ResourceExecutionContext>
    {
        [ObservableProperty]
        private ResourceExecutionContext model;

        [RelayCommand]
        private void SelectWorkUnit(WorkUnitExecutionContext? ctx)
        {
            if (Model is null || ctx is null)
                return;

            Model.SelectedWorkUnit = ctx;

        }

        [RelayCommand]
        private void ConfirmSelectedWorkUnitPrompt()
        {
            var msg = Model?.SelectedWorkUnit?.PromptMessage;
            if (msg is null) return;

            if (msg.Type == MessageType.ChoicePrompt && msg.Choices is not null && msg.Choices.Count > 0)
            {
                var selected = msg.SelectedChoice ?? msg.Choices.FirstOrDefault() ?? "Confirmed";
                msg.Completion?.TrySetResult(selected);
            }
            else
            {
                msg.Completion?.TrySetResult("Confirmed");
            }

            Model.SelectedWorkUnit!.PromptMessage = null; // hide UI
            OnPropertyChanged(nameof(Model));
        }

        [RelayCommand]
        private void ConfirmResourcePrompt()
        {
            var msg = Model?.ResourcePromptMessage;
            if (msg is null) return;

            if (msg.Type == MessageType.ChoicePrompt && msg.Choices is not null && msg.Choices.Count > 0)
            {
                var selected = msg.SelectedChoice ?? msg.Choices.FirstOrDefault() ?? "Confirmed";
                msg.Completion?.TrySetResult(selected);
            }
            else
            {
                msg.Completion?.TrySetResult("Confirmed");
            }

            Model.ResourcePromptMessage = null; // hide UI
            OnPropertyChanged(nameof(Model));
        }

        public void SelectFunction(FunctionExecutionContext function)
        {
            // swap in the logs for the selected function onto all the work units, so that that selected function's 
            // logs are what bind to the UI

            var resourceExecutionContext = (ResourceExecutionContext)model;
            foreach (var wu in resourceExecutionContext.WorkUnits)
                wu.Logs = resourceExecutionContext.GetFunctionSpecificLogs(function, wu);
        }
    }
}
