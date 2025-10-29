using System.Collections.ObjectModel;
using System.Linq;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class SelectManufacturingProcessViewModel
    : ObservableObject, ICommonPageViewModel<ObservableCollection<ManufacturingProcessModel>>
    {
        private bool _isFromTextSelect;

        [ObservableProperty]
        private ObservableCollection<ManufacturingProcessModel> processes = new();

        public ObservableCollection<ManufacturingProcessModel>? Model
        {
            get => Processes;
            set => Processes = value ?? new();
        }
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

        [ObservableProperty]
        private bool isInValid;

        private ManufacturingProcessModel _selectedProcess;
        public ManufacturingProcessModel SelectedProcess
        {
            get => _selectedProcess;
            set
            {
                _selectedProcess = value;
                OnPropertyChanged("SelectedProcess");
                if (value != null)
                {
                    WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(true));
                }
            }
        }

        [ObservableProperty]
        private string _processId;

        [RelayCommand]
        private void SelectProcess(object obj)
        {
            SelectedProcess = (obj as ManufacturingProcessModel);

            var wasSelected = SelectedProcess.IsSelected;

            foreach (var p in Processes)
                p.IsSelected = false;

            SelectedProcess.IsSelected = !wasSelected;
        }


        [RelayCommand]
        private void PageLoaded(object obj)
        {
            if (Processes != null && Processes.Any(x => x.IsSelected))
            {
                foreach (var item in Processes)
                {
                    item.IsSelected = false;
                }
            }

            if (SelectedProcess != null)
            {
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(true));
            }
            else
            {
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(false));
            }
        }

        [RelayCommand]
        private void EnterSelectProcess(object obj)
        {
            SelectByProcessID();
        }

        [RelayCommand]
        private void SubmitProcessId(string enteredProcessId)
        {
            SelectByProcessID();
        }

        private void SelectByProcessID()
        {
            if (string.IsNullOrWhiteSpace(ProcessId))
            {
                TextBoxVisualState = "Error";
                return;
            }
            var selected = Processes.FirstOrDefault(p => p.Id == ProcessId && p.IsEnabled);
            if (selected != null)
            {
                TextBoxVisualState = "NoError";
                _isFromTextSelect = true;
                SelectProcess(selected);
                ProcessId = string.Empty;
            }
            else
            {
                TextBoxVisualState = "Error";
            }

        }


    }
}

