using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.ViewModels
{
    public sealed partial class MainViewModel : ObservableObject, IRecipient<NotificationMessage>, IRecipient<NextPrevExecuteMessage>, IRecipient<NextContentMessage>, IPluginShellCallback
    {
        public ObservableCollection<LeftNavItem> Resources { get; } = new();
        private IMasPlugin _activePlugin;

        private readonly IDialogService _dialogService;
        private readonly IWinUIService _winUIService;
        private ISscApiService _sscApiService;     // intentionally not readonly - see hack in MainGrid_Loaded() below
        private readonly IPluginManagerService _pluginManagerService;
        private readonly ISelfUpdaterService _selfUpdaterService;
        private readonly MasAzureWorkstationConfig _masAzureWorkstationConfig;
        private readonly IMasLogger<MainViewModel> _masLogger;
        private readonly IResourceLoader _resourceLoader;
        private readonly IImageLoader _imageLoader;

        private bool _isExpanded;

        [ObservableProperty]
        private GridLength _panelWidth = new GridLength(60);

        [ObservableProperty]
        private Visibility _listItemGridVisibility = Visibility.Collapsed;

        [ObservableProperty]
        private HorizontalAlignment _buttonAlignment = HorizontalAlignment.Center;

        [ObservableProperty]
        private BitmapImage _logoImage;

        [ObservableProperty]
        private BitmapImage _emersonLogo;

        [ObservableProperty]
        private BitmapImage _backgroundImage;

        [ObservableProperty]
        private Page? _framePage;

        [ObservableProperty]
        private bool _nextButtonEnable;

        [ObservableProperty]
        private bool _previousButtonEnable;

        [ObservableProperty]
        private bool _exitButtonEnable;

        [ObservableProperty]
        private LeftNavItem _selectedResource;

        [ObservableProperty]
        private string _machineName;

        [ObservableProperty]
        private string _nextButtonContent;

        [ObservableProperty]
        private MasSscWorkstation _resourceGroup;

        [ObservableProperty]
        private Visibility _footerVisibility = Visibility.Visible;
        public Visibility CollapsedPanelVisibility => IsExpanded ? Visibility.Collapsed : Visibility.Visible;

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                _isExpanded = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CollapsedPanelVisibility));
            }
        }
        public MainViewModel(IDialogService dialogService,
                            IWinUIService winUIService,
                            ISscApiService sscApiService,
                            IPluginManagerService pluginManagerService,
                            ISelfUpdaterService selfUpdaterService,
                            MasAzureWorkstationConfig masAzureWorkstationConfig,
                            IMasLogger<MainViewModel> masLogger,
                            IResourceLoader resourceLoader,
                            IImageLoader imageLoader)
        {
            _imageLoader = imageLoader ?? throw new ArgumentNullException(nameof(imageLoader));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _winUIService = winUIService ?? throw new ArgumentNullException(nameof(winUIService));
            _sscApiService = sscApiService ?? throw new ArgumentException(nameof(sscApiService));
            _pluginManagerService = pluginManagerService ?? throw new ArgumentException(nameof(pluginManagerService));
            _selfUpdaterService = selfUpdaterService ?? throw new ArgumentException(nameof(selfUpdaterService));
            _masLogger = masLogger ?? throw new ArgumentException(nameof(masLogger));
            _resourceLoader = resourceLoader ?? throw new ArgumentNullException(nameof(resourceLoader));
            NextButtonContent = _resourceLoader.GetString("NextButton");
            NextButtonEnable = false;
            PreviousButtonEnable = false;
            ExitButtonEnable = true;
            _masAzureWorkstationConfig = masAzureWorkstationConfig;
            WeakReferenceMessenger.Default.Register<NotificationMessage>(this);
            WeakReferenceMessenger.Default.Register<NextPrevExecuteMessage>(this);
            WeakReferenceMessenger.Default.Register<NextContentMessage>(this);
            _imageLoader = imageLoader;
        }


        [RelayCommand]
        public async Task OnResourceSelectionChangedAsync()
        {
            int selectedIndex = Resources.IndexOf(SelectedResource);
            _activePlugin = _pluginManagerService.GetPluginInstance(selectedIndex);

            if (_activePlugin != null)
            {
                ShowPluginCurrentPage();
                ShowRandomImage();
            }
        }

        [RelayCommand]
        public async Task OnSettingAsync()
        {
            WeakReferenceMessenger.Default.Send(new NotificationMessage(new MessageHeader { EventName = "Settings" }));
        }

        [RelayCommand]
        public async Task OnPreviousAsync()
        {
            if (_activePlugin.CurrentPage() == CommonPages.SelectManufacturingProcessPage)
            {
                WeakReferenceMessenger.Default.Send(new NotificationMessage(new MessageHeader { EventName = "Operator Login", IsPrevClick = true }));
            }

            _activePlugin.MoveToPreviousPage();
            ShowPluginCurrentPage();
            ShowRandomImage();

        }

        [RelayCommand]
        public async Task OnNextAsync()
        {
            if (_activePlugin.CurrentPage() == CommonPages.AddWorkUnitPage)
            {
                WeakReferenceMessenger.Default.Send(new NotificationMessage(new MessageHeader { EventName = "Operator Login", IsPrevClick = true }));
            }
            _activePlugin.MoveToNextPage();
            ShowPluginCurrentPage();
            ShowRandomImage();
        }

        [RelayCommand]
        public async Task OnExitAsync(object anchorElement)
        {
            var root = anchorElement as UIElement;

            string exitMessage = _resourceLoader.GetString("ExitConfirmationMessage");
            string exitTitle = _resourceLoader.GetString("ExitConfirmationTitle");
            var okButtonText = _resourceLoader.GetString("OkButtonText");
            var cancelButtonText = _resourceLoader.GetString("CancelButtonText");

            var result = await _dialogService.ShowOkCancelDialogAsync(okButtonText, cancelButtonText, exitMessage, exitTitle, root);

            if (result)
            {
                await _pluginManagerService.CancelAllPluginsExecutingTestsAsync();
                _winUIService.ExitApplication();
            }
        }

        public async Task MainGrid_Loaded(Grid grid)
        {
            _masLogger.LogInformation("MainGrid_Loaded from model initiated");

            // call the MAS Azure API to get essential info about what this workstation needs to be doing
            // (this is redundant to the call we just added in app.xaml.cs, but don't worry about this for now)
            int sscLocationId = _masAzureWorkstationConfig.SscLocationId;
            int sscResourceGroupId = _masAzureWorkstationConfig.SscResourceGroupId;
            var pluginName = _masAzureWorkstationConfig.PluginName;

            _masLogger.LogInformation($"The MAS Shell is starting on workstation {_masAzureWorkstationConfig.WorkstationName}. Shell version is {_masAzureWorkstationConfig.ShellVersion}. Plugin is {_masAzureWorkstationConfig.PluginName} - {_masAzureWorkstationConfig.PluginVersion}");

            // see if we need to self-update the shell (if so, this call may end up exiting the process)
            await _selfUpdaterService.SelfUpdateIfNeededAsync(grid);

            // if we are here, we did not need to update and we are ready to run...

            // set up our plugin manager service with  the plugin this workstation will run
            await _pluginManagerService.Initialize(pluginName, (IPluginShellCallback)this);

            // call the SSC Oracle Procedure for InitWorkstation
            var resourceGroupResponse = await _sscApiService.InitWorkstation(sscLocationId, sscResourceGroupId);
            ResourceGroup = resourceGroupResponse?.Value as MasSscWorkstation ?? throw new InvalidOperationException("SSC Resource group could not be acquired.");

            // set up the listbox
            Resources.Clear();

            // create an instance of the plugin implementer for each resource in this resource group
            foreach (var rg in ResourceGroup.Resources)
            {
                _pluginManagerService.CreatePluginInstance(rg, ResourceGroup.Processes, ResourceGroup.ValidEmployees.Select(ve => ve.EmployeeId).ToList(), this, _winUIService.DispatcherQueue);
                Resources.Add(new LeftNavItem(rg.ResourceName));
            }

            if (Resources.Count > 0)
            {
                SelectedResource = Resources.FirstOrDefault();
                WeakReferenceMessenger.Default.Send(new NotificationMessage(new MessageHeader { EventName = "Resource Loaded", IsPrevClick = false }));
            }

            TogglePanel();

            Microsoft.UI.Xaml.Controls.Image image = new Microsoft.UI.Xaml.Controls.Image();
            image.Stretch = Stretch.UniformToFill;

            LoadStaticImages();
        }

        public void TogglePanel()
        {
            if (Resources.Count > 1) // Make sure Resources is accessible in your VM
            {
                PanelWidth = new GridLength(320);
                ListItemGridVisibility = Visibility.Visible;
                IsExpanded = true;
            }
            else
            {
                PanelWidth = new GridLength(60);
                ListItemGridVisibility = Visibility.Collapsed;
                IsExpanded = false;
            }
        }

        public void ShowPluginCurrentPage()
        {
            var pageTypeName = _activePlugin.CurrentPage();
            if (pageTypeName == null)
            {
                throw new InvalidOperationException($"Plugin current page '{pageTypeName}' not found.");
            }

            // create an instance of the page type
            var pageType = pageTypeName.ToUpperInvariant().StartsWith("MAS.FX.SHELL", StringComparison.Ordinal) ?
               Type.GetType(pageTypeName, false, true) :
                _activePlugin.GetType().Assembly.GetType(pageTypeName, false, true);

            if (pageType == null || !typeof(Page).IsAssignableFrom(pageType))
            {
                throw new InvalidOperationException($"Plugin current page Type '{pageType?.FullName}' not found or not a Page.");
            }

            try
            {
                // create the page instance and load it
                var pageInstance = Activator.CreateInstance(pageType) as Page;
                FramePage = pageInstance;
                FooterVisibility = Visibility.Visible;

                // set the model for the page...

                if (!pageTypeName.ToUpperInvariant().StartsWith("MAS.FX.SHELL", StringComparison.Ordinal))
                {
                    // if this page is defined in the plugin itself, have the plugin set its model
                    _activePlugin.SetCurrentPageModel(pageInstance);
                }
                else
                {
                    // otherwise, the shell owns the page, so set its model accordingly
                    SetModelForCommonPage(pageTypeName, pageInstance);
                }

                // enable the next/prev buttons
                NextButtonEnable = _activePlugin.ThereIsANextPage();
            }
            catch (Exception ex)
            {
                _masLogger.LogError($"Exception occurred while trying to create or initialize page '{pageTypeName}': {ex}");
            }
        }

        private void SetModelForCommonPage(string pageTypeName, Page? pageInstance)
        {
            if (pageInstance is null)
            {
                throw new ArgumentNullException(nameof(pageInstance));
            }

            if (pageTypeName == CommonPages.SelectManufacturingProcessPage)
            {
                SetModelForPage<ObservableCollection<ManufacturingProcessModel>>(pageInstance);
                return;
            }

            if (pageTypeName == CommonPages.OperatorLoginPage)
            {
                SetModelForPage<OperatorLoginModel>(pageInstance);
                var model = (OperatorLoginModel)_activePlugin.CurrentPageModel;
                model.WorkStationName = _masAzureWorkstationConfig.WorkstationName;
                model.ResourceGroup = ResourceGroup.ResourceGroupName;
                model.Resource = "not available";
                model.MasShellVersion = _winUIService.PackageVersion;
                var response = _pluginManagerService.PluginAssembly.GetName();
                model.MasPluginName = response.Name.ToString();
                model.MasPluginVersion = response.Version.ToString();
                FooterVisibility = Visibility.Collapsed;
                return;
            }

            if (pageTypeName == CommonPages.AddWorkUnitPage)
            {
                SetModelForPage<AddWorkUnitModel>(pageInstance);
                FooterVisibility = Visibility.Visible;
                return;
            }

            if (pageTypeName == CommonPages.SelectTestPage)
            {
                SetModelForPage<SelectTestModel>(pageInstance);
                FooterVisibility = Visibility.Visible;
                return;
            }
            if (pageTypeName == CommonPages.EditStepPage)
            {
                SetModelForPage<EditStepModel>(pageInstance);
                FooterVisibility = Visibility.Visible;
                return;
            }

            if (pageTypeName == CommonPages.ExecutePage)
            {
                SetModelForPage<ResourceExecutionContext>(pageInstance);
                return;
            }

            throw new InvalidOperationException($"Unknown common page type: {pageTypeName}");
        }

        private void SetModelForPage<TModel>(Page pageInstance)
        {
            if (!(_activePlugin.CurrentPageModel is TModel model))
            {
                throw new InvalidOperationException(
                    $"Internal error: plugin CurrentPageModel is not a {typeof(TModel).Name}");
            }

            if (!(pageInstance.DataContext is ICommonPageViewModel<TModel> vm))
            {
                throw new InvalidOperationException(
                    $"Internal error: The page's DataContext is not an ICommonPageViewModel<{typeof(TModel).Name}>");
            }

            vm.Model = model;
        }

        void IPluginShellCallback.OnResourceExecutionStatusChange(string resourceName, ExecutionStatus executionStatus, string executionStatusMessage)
        {
            // this method is called by a plugin to communicate to the shell a change in the plugin's resource's "function execution status" 

            _winUIService.DispatcherQueue.TryEnqueue(() =>
            {
                // for now, use the message string to also show the function status; Yogesh and Nikhil will need to style
                // this more thoroughly
                var resource = Resources.SingleOrDefault(r => r.Name == resourceName);

                if (resource == null)
                    throw new InvalidOperationException($"Specified resource '{resourceName}' is not in our list");

                resource.Status = executionStatus;

                resource.Message = $"{executionStatusMessage}";
            });
        }

        public void Receive(NextContentMessage message)
        {
            NextButtonContent = message.Value;
        }
    }

    public partial class LeftNavItem : ObservableObject
    {
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string message;

        [ObservableProperty]
        private ExecutionStatus status;

        public LeftNavItem(string name)
        {
            Name = name;
        }
    }
}
