using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class AddWorkUnitViewModel :
        ObservableObject, ICommonPageViewModel<AddWorkUnitModel>
    {

        private ISscApiService _sscApiService;

        int workUnitApiVersion;
        [ObservableProperty]
        private AddWorkUnitModel model = new();

        [ObservableProperty]
        private bool isLoading;


        private WorkUnit selectedWorkUnit;
        public WorkUnit SelectedWorkUnit
        {
            get => selectedWorkUnit;
            set
            {
                selectedWorkUnit = value;
                OnPropertyChanged();
            }
        }

        [ObservableProperty]
        private bool showError;

        private ObservableCollection<WorkUnit> workUnitCollection;
        public ObservableCollection<WorkUnit> WorkUnitCollection
        {
            get { return workUnitCollection; }
            private set
            {
                workUnitCollection = value;
                OnPropertyChanged();
            }
        }

        private string serialNumber;
        public string SerialNumber
        {
            get => serialNumber;
            set
            {
                if (IsNumeric(value))
                {
                    serialNumber = value;
                    OnPropertyChanged();
                }
                else
                {
                    serialNumber = string.Empty;
                    ValidateInput();
                }
            }
        }

        private string textBoxVisualState = "Normal";
        public string TextBoxVisualState
        {
            get => textBoxVisualState;
            set
            {
                textBoxVisualState = value;
                OnPropertyChanged();
            }
        }

        private string errorMessage = string.Empty;


        public string ErrorMessage
        {
            get => errorMessage;
            set
            {
                errorMessage = value;
                OnPropertyChanged();
                if (errorMessage != string.Empty)
                {
                    ShowError = true;
                }
                else
                {
                    ShowError = false;
                }
            }
        }

        public AddWorkUnitViewModel(
            IAzureApiService azureApiService,
            ISscApiService sscApiService,
            IPluginManagerService pluginManagerService,
            ISelfUpdaterService selfUpdaterService,
            MasAzureWorkstationConfig masAzureWorkstationConfig,
            IMasLogger<MainViewModel> masLogger)
        {
            _sscApiService = sscApiService;
            workUnitApiVersion = masAzureWorkstationConfig.WorkUnitItemsApiVersion;
        }

        [RelayCommand]
        private async void OnEnter()
        {
            ValidateInput();
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            if (IsExistingUnit(SelectedWorkUnit.Name))
            {
                await SetIManufacturingTems();
                return;
            }

            var newUnit = new ManufacturingWorkUnit { WorkUnitName = SelectedWorkUnit.Name };
            int insertIndex = GetInsertIndex(SelectedWorkUnit.Name);
            Model.Units.Insert(insertIndex, newUnit);

            await SetIManufacturingTems();
        }

        private bool IsExistingUnit(string unitName)
        {
            return Model.Units.Any(x => x.WorkUnitName == unitName);
        }

        private int GetInsertIndex(string selectedUnitName)
        {
            int selectedIndex = GetWorkUnitIndex(selectedUnitName);
            for (int i = 0; i < Model.Units.Count; i++)
            {
                int currentIndex = GetWorkUnitIndex(Model.Units[i].WorkUnitName);
                if (currentIndex > selectedIndex)
                {
                    return i;
                }
            }
            return Model.Units.Count;
        }

        private int GetWorkUnitIndex(string unitName)
        {
            for (int i = 0; i < WorkUnitCollection.Count; i++)
            {
                if (WorkUnitCollection[i].Name == unitName)
                {
                    return i;
                }
            }
            return -1;
        }

        [RelayCommand]
        private async void OnDelete(object obj)
        {
            ManufacturingItem itemToDelete = obj as ManufacturingItem;
            ManufacturingWorkUnit selectedUnit = Model.Units.FirstOrDefault(x => x.WorkUnitName == itemToDelete.WorkUnitName);
            if (selectedUnit != null)
            {
                var recoredForDelete = selectedUnit.Items.FirstOrDefault(p => p.SerialNumber == itemToDelete.SerialNumber);

                selectedUnit.Items.Remove(recoredForDelete);

                if (selectedUnit.Items.Count == 0)
                {
                    Model.Units.Remove(selectedUnit);
                    if (!string.IsNullOrEmpty(ErrorMessage))
                    {
                        ValidateInput();
                    }
                }
                if (Model.Units.Count == 0)
                {
                    WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(false));
                }
            }
        }


        private static bool IsNumeric(string input)
        {
            return string.IsNullOrEmpty(input) || input.All(char.IsDigit);
        }

        private async Task SetIManufacturingTems()
        {
            try
            {
                bool isValid = Int32.TryParse(SerialNumber, NumberStyles.Integer, CultureInfo.InvariantCulture, out int srNumber);
                if (isValid)
                {
                    //MasSscInitWorkUnitItemsResponse 
                    IsLoading = true;
                    var responseModel = await _sscApiService.InitWorkUnitItems(workUnitApiVersion, srNumber, Model.ProcessId);
                    var response = responseModel.Value as MasSscInitWorkUnitItemsResponse;
                    var items = response.WorkUnitItems;
                    ManufacturingWorkUnit unit = Model.Units.FirstOrDefault(x => x.WorkUnitName == SelectedWorkUnit.Name);
                    if (unit != null)
                    {
                        foreach (var item in items)
                        {
                            unit.Items.Add(new ManufacturingItem
                            {
                                WorkUnitName = SelectedWorkUnit.Name,
                                Order = item.MfgOrder,
                                Item = item.MfgItem,
                                EtoItem = item.MfgItemEto,
                                SerialNumber = item.SerialNumber,
                                LotNumber = "-",
                                SalesOrder = item.SalesOrder,
                                Line = item.SalesOrderLine
                            });
                        }
                    }
                    IsLoading = false;
                }
            }
            catch (Exception ex)
            {
                var messageWindow = new MessageWindow("Catastrophic failure Work Item Lookup!\n\n" + ex.ToString());
                messageWindow.Activate();
            }
        }

        private void ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(SerialNumber))
            {
                TextBoxVisualState = "Error";
                ErrorMessage = "Invalid serial number. Please re-enter and try again.";
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(false));
            }
            else if (CheckForDuplicateSerialNumber())
            {
                TextBoxVisualState = "Error";
                ErrorMessage = "Serial number already added. Please re-enter and try again.";
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(true));
            }
            else
            {
                TextBoxVisualState = "NoError";
                ErrorMessage = string.Empty;
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(true));
            }
        }

        partial void OnModelChanged(AddWorkUnitModel value)
        {
            // if the model changes we must redo any of our view model state that depends on it
            LoadWorkUnits();
        }

        public void LoadWorkUnits()
        {
            WorkUnitCollection = new ObservableCollection<WorkUnit>();

            for (var i = 1; i < model.WorkUnitCount + 1; i++)
            {
                WorkUnitCollection.Add(new WorkUnit { Name = i.ToString(CultureInfo.InvariantCulture) });
            }
            SelectedWorkUnit = WorkUnitCollection.FirstOrDefault();
        }

        private bool CheckForDuplicateSerialNumber()
        {
            return Model.Units.Any(u => u.Items.Any(i => i.SerialNumber == SerialNumber));
        }
    }

    public class WorkUnit
    {
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
