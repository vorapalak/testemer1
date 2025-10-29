using Mas.Common.Database.Interface;
using Mas.Common.Logging;
using Mas.Logging.Poc.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Mas.Logging.Poc
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private readonly IMySqlDbRepository _mariaDbPage;
        private readonly IMySqlDbRepository _mariaEmersonDbRepository;
        private readonly IOracleDbRepository _oracleDbPage;
        private readonly IOracleDbRepository _localOracleDbPage;
        private readonly IMasLogger _logger;

        public MainWindow(
            [FromKeyedServices("MariaLocalDb")] IMySqlDbRepository mySqlLocalDbRepository,
            [FromKeyedServices("MariaEmersonDb")] IMySqlDbRepository mySqlEmersonDbRepository,
            [FromKeyedServices("OracleEmersonDb")] IOracleDbRepository oracleDbRepository,
            [FromKeyedServices("OracleLocalDb")] IOracleDbRepository localOracleDbRepository,
            IMasLogger masLogger)
        {
            InitializeComponent();
            _mariaDbPage = mySqlLocalDbRepository;
            _mariaEmersonDbRepository = mySqlEmersonDbRepository;
            _oracleDbPage = oracleDbRepository;
            _localOracleDbPage = localOracleDbRepository;
            _logger = masLogger;

            // Navigate to first page by default
            ContentFrame.Navigate(typeof(Logging_Page), new LoggingPageParameters("hello", _logger));
            NavView.SelectedItem = NavView.MenuItems[0];
        }

        private void NavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer != null)
            {
                var navItemTag = args.SelectedItemContainer.Tag.ToString();
                if (navItemTag != null)
                {
                    NavigateToPage(navItemTag);
                }
            }
        }

        private void NavigateToPage(string navItemTag)
        {
            switch (navItemTag)
            {
                case "LoggingPage":
                    _ = ContentFrame.Navigate(typeof(Logging_Page), new LoggingPageParameters("hello", _logger));
                    break;
                case "MariaDbPage":
                    _ = ContentFrame.Navigate(typeof(MariaDbPage), new MariaDbDatabasePageParameters("25-06-01", _mariaDbPage, _mariaEmersonDbRepository));
                    break;
                case "OracleDbPage":
                    _ = ContentFrame.Navigate(typeof(OracleDbPage), new OracleDbDatabasePageParameters(_oracleDbPage, _localOracleDbPage));
                    break;
                case "NicDaqPage":
                    _ = ContentFrame.Navigate(typeof(NicDaqPage));
                    break;
                case "ChartsPage":
                    _ = ContentFrame.Navigate(typeof(Charts), new ChartsPageParameters(_mariaDbPage));
                    break;
                default:
                    break;
            }
        }
    }
}
