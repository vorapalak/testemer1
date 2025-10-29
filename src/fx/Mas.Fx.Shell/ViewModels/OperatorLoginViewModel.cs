using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class OperatorLoginViewModel
        : ObservableObject, ICommonPageViewModel<OperatorLoginModel>
    {

        [ObservableProperty]
        private OperatorLoginModel model = new();

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private string operatorId = string.Empty;

        [ObservableProperty]
        private bool isInValid;


        private string textBoxVisualState;
        public string TextBoxVisualState
        {
            get => textBoxVisualState;
            set
            {
                textBoxVisualState = value;
                OnPropertyChanged();
            }
        }

        public OperatorLoginViewModel()
        {
            TextBoxVisualState = "Normal";
        }

        [RelayCommand]
        private async Task OnProceedAsync()
        {
            await ValidateInput();
            if (!IsInValid)
            {
                WeakReferenceMessenger.Default.Send(new NotificationMessage(new MessageHeader { EventName = "Operator Login", IsPrevClick = false }));
            }
        }

        private async Task ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(OperatorId))
            {
                SetValidationError("Invalid employee ID. Please re-enter and try again.");
                return;
            }

            if (model.ValidOperatorIds.Contains(OperatorId))
            {
                SetValidationSuccess();
            }
            else
            {
                SetValidationError("Invalid employee ID. Please re-enter and try again.");
            }
        }

        private void SetValidationError(string message)
        {
            TextBoxVisualState = "Error";
            IsInValid = true;
            ErrorMessage = message;
        }

        private void SetValidationSuccess()
        {
            TextBoxVisualState = "Normal";
            IsInValid = false;
            ErrorMessage = string.Empty;
            Model.SelectedOperatorId = OperatorId;
        }
    }
}
