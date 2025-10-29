using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Mas.Fx.Shell.Views
{
    [ExcludeFromCodeCoverage(Justification = "Window, Page, FrameworkElement, and similar types require a running XAML runtime with a DispatcherQueue and a CoreWindow UI thread.")]
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class EditStepPage : Page, IRecipient<EditStepLoaded>
    {
        IMasLogger<MainViewModel> masLogger;

        public EditStepPage()
        {
            InitializeComponent();

            var azureApiService = ServiceLocator.Get<IAzureApiService>();
            var sscApiService = ServiceLocator.Get<ISscApiService>();
            var selfUpdaterService = ServiceLocator.Get<ISelfUpdaterService>();
            var masWorkStationConfig = ServiceLocator.Get<MasAzureWorkstationConfig>();
            var pluginManagerService = ServiceLocator.Get<IPluginManagerService>();
            masLogger = ServiceLocator.Get<IMasLogger<MainViewModel>>();
            this.Loaded += EditStepPage_Loaded;
            this.DataContext = new EditStepViewModel();
            WeakReferenceMessenger.Default.Register<EditStepLoaded>(this);
        }

        private void EditStepPage_Loaded(object sender, RoutedEventArgs e)
        {
            WeakReferenceMessenger.Default.Send(new NextContentMessage("Execute"));
            (this.DataContext as EditStepViewModel).GetResources();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var vm = (EditStepViewModel)DataContext;
            foreach (var item in vm.FunctionResourceWorkUnits)
            {
                item.IsSelected = false;
            }
            vm.FunctionResourceWorkUnit = (sender as Button).DataContext as FunctionResourceWorkUnit;
            vm.SetFunctionSelected();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            FunctionResource resource = (sender as Button).DataContext as FunctionResource;
            resource.IsSelected = true;
            var vm = (this.DataContext as EditStepViewModel);
            vm.SetTabs(resource);
            LoadTabs();
            vm.SetSelectedResource(resource);
        }

        private void LoadTabs()
        {
            EditStepViewModel vm = (this.DataContext as EditStepViewModel);
            if (tabs.TabItems.Count > 0)
            {
                tabs.TabItems.Clear();
            }
            foreach (var tab in vm.Tabs)
            {
                var tabViewItem = new TabViewItem
                {
                    Header = SetHeader(tab),
                    Content = SetContent(tab.Content),
                    Tag = tab // Store reference to model
                };
                tabViewItem.IsClosable = false;
                tabViewItem.VerticalAlignment = VerticalAlignment.Center;
                tabViewItem.HorizontalAlignment = HorizontalAlignment.Left;
                tabs.TabItems.Add(tabViewItem);
            }

            tabs.SelectedItem = tabs.TabItems.FirstOrDefault();
        }

        private static TabViewHeaderUserControl SetHeader(WorkUnitTab workUnitTab)
        {
            var tabViewHeaderUC = new TabViewHeaderUserControl();
            tabViewHeaderUC.DataContext = workUnitTab;
            return tabViewHeaderUC;
        }

        private static WorkunitParametersUserControl SetContent(TabContent content)
        {
            var userControl = new WorkunitParametersUserControl();
            userControl.DataContext = content;
            return userControl;
        }

        public void Receive(EditStepLoaded message)
        {
            LoadTabs();
        }
    }
}
