using System.Collections.Generic;
using Mas.Common.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Mas.Logging.Poc.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class Logging_Page : Page
{
    private IMasLogger _logger;
    public Logging_Page()
    {
        _logger = null!;
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        string logText = LogInput.Text;
        _logger.LogInfo(logText, new Dictionary<string, string>() { { "Input", logText } });

    }

    protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        if(e.Parameter is LoggingPageParameters parameters)
        {
            LogInput.Text = parameters.LogText;
            _logger = parameters.Logger;
        }
        else
        {
            _logger = App.Services?.GetService<IMasLogger>();
            LogInput.Text = "Default log text";
        }
        base.OnNavigatedTo(e);
    }

    public void UpdateParameters(LoggingPageParameters parameters)
    {
        LogInput.Text = parameters.LogText;
        _logger = parameters.Logger;
    }
}

public class LoggingPageParameters
{
    public string LogText { get; set; }
    public IMasLogger Logger { get; set; }
    public LoggingPageParameters(string logText, IMasLogger logger)
    {
        LogText = logText;
        Logger = logger;
    }
}
