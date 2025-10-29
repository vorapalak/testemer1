using Mas.Common.Database.Interface;
using Mas.Logging.Poc.Model;
using Mas.Logging.Poc.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace Mas.Logging.Poc.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class Charts : Page
{
    public LiveChartViewModel ViewModel { get; }
    private IMySqlDbRepository _repository;
    private DispatcherTimer _timer;
    public Charts()
    {
        InitializeComponent();
        ViewModel = new LiveChartViewModel();
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(50);
        _timer.Tick += LoadData_Tick;
        _timer.Start(); // Start the timer
    }

    protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        if (e.Parameter is ChartsPageParameters parameters)
        {
            _repository = parameters.Repository;
        }
        else
        {
            _repository = App.Services.GetKeyedService<IMySqlDbRepository>("MariaLocalDbConfiguration");
        }
        base.OnNavigatedTo(e);
    }

    // ...

    private void LoadData_Tick(object sender, object e)
    {
        if (_repository != null)
        {
            _repository.ExecuteStoredProcedure("usp_AddDataForGraph", []);
            var data = _repository.ExecuteSqlQuery<ChartData>("SELECT amount, CONCAT(MONTHNAME(transaction_date), ' ', YEAR(transaction_Date)) AS Month FROM graph_data ORDER BY transaction_date desc LIMIT 10");
            ViewModel.UpdateSeries(data);
        }
    }

    private void NewInterval_Click(object sender, RoutedEventArgs e)
    {
        var interval = int.Parse(IntervalInput.Text);
        // Stop the timer
        _timer.Stop();
        // Restart the timer with a new interval
        _timer.Interval = TimeSpan.FromMilliseconds(interval);
        _timer.Start();
    }   
}


public class ChartsPageParameters
{
    public IMySqlDbRepository Repository { get; set; }
    public ChartsPageParameters(IMySqlDbRepository repo)
    {
        Repository = repo;
    }
}
