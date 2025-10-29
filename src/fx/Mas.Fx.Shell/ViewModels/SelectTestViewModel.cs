using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class SelectTestViewModel :
        ObservableObject, ICommonPageViewModel<SelectTestModel>
    {

        [ObservableProperty]
        private bool isAllAvailable;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private SelectTestModel model = new();
        private IAzureApiService _azureApiService;
        private ISscApiService _sscApiService;
        private IPluginManagerService _pluginManagerService;
        private readonly MasAzureWorkstationConfig _masAzureWorkstationConfig;


        [ObservableProperty]
        private bool showError;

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



        public SelectTestViewModel(IAzureApiService azureApiService, ISscApiService sscApiService, IPluginManagerService pluginManagerService, MasAzureWorkstationConfig masAzureWorkstationConfig)
        {
            _azureApiService = azureApiService;
            _sscApiService = sscApiService;
            _pluginManagerService = pluginManagerService;
            _masAzureWorkstationConfig = masAzureWorkstationConfig;

        }

        List<MasSscFunction> functions = new List<MasSscFunction>();
        public async Task LoadFunctions()
        {

            var request = new MasSscInitResourceFunctionsRequest()
            {
                Request = new MasSscInitResourceFunctionsRequestBody()
                {
                    LocationId = Model.LocationId,
                    ProcessId = Model.ProcessId,
                    ResourceGroupId = Model.ResourceGroupId,
                    WorkUnits = new List<MasSscFilledWorkUnit>()
                {
                    new MasSscFilledWorkUnit()
                    {
                        WorkUnitId = Model.WorkUnitId,
                        WorkUnitItems= CreateUnitItemsFromUnits()
                    }
                }
                }
            };
            IsLoading = true;
            var functionResponse = await _sscApiService.InitResourceFunctions(request);

            if (functionResponse.Value == null)
            {
                ErrorMessage = functionResponse.Message;
                WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(false));
                Model.FunctionTests.Clear();
                IsLoading = false;
                return;
            }

            functions = (functionResponse.Value as MasSscInitResourceFunctionsResponse).Functions.ToList();

            Model.FunctionTests.Clear();
            ShowFuncitons(functions, IsAllAvailable);
            IsLoading = false;
        }

        private List<MasSscWorkUnitItem> CreateUnitItemsFromUnits()
        {
            var UnitItemValue = Model.Units.SelectMany(u => u.Items).Select(i => new MasSscWorkUnitItem
            {
                MfgOrder = i.Order,
                MfgItem = i.Item,
                MfgItemEto = i.EtoItem,
                SerialNumber = i.SerialNumber,
                SalesOrder = i.SalesOrder,
                SalesOrderLine = i.Line
            }).ToList();

            return UnitItemValue;
        }

        private void ShowFuncitons(List<MasSscFunction> functions, bool viewAll)
        {
            foreach (var func in functions)
            {
                var record = new FunctionTestModel
                {
                    FunctionId = func.FunctionId,
                    FunctionName = func.FunctionName,
                    FunctionSteps = func.FunctionSteps,
                    Default = func.Default,
                    IsSelected = func.Default ? true : false,
                    ShowAll = viewAll || func.Default ? true : false,
                    ReadOnly = func.ReadOnly,
                    CanContinueIfFailed = func.CanContinueIfFailed
                };

                Model.FunctionTests.Add(record);

            }

        }

        public void IsFunctionSelected()
        {
            if (Model.FunctionTests.Count == 0)
            {
                return;
            }
            foreach (var item in Model.FunctionTests)
            {
                if (item.IsSelected == true || item.Default == true)
                {
                    WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(true));
                    ErrorMessage = string.Empty;
                    return;
                }
            }
            WeakReferenceMessenger.Default.Send(new NextPrevExecuteMessage(false));
            ErrorMessage = "Please Select the Step";
        }

        [RelayCommand]
        private void ToggleAvailableFunction(object obj)
        {
            foreach (var item in Model.FunctionTests)
            {
                item.ShowAll = IsAllAvailable || item.Default;

            }

        }

    }

}
