using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Logging.Poc.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Mas.Logging.Poc.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class MariaDbPage : Page
{
    public EmployeeViewModel ViewModel { get; }
    private IMySqlDbRepository _mySqlLocalDbRepository;
    private IMySqlDbRepository _mySqlEmersonDbRepository;
    public MariaDbPage()
    {
        InitializeComponent();
        ViewModel = new EmployeeViewModel();
        _mySqlLocalDbRepository = null!;
    }

    protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        if (e.Parameter is MariaDbDatabasePageParameters parameters)
        {
            _mySqlLocalDbRepository = parameters.Repository;
            _mySqlEmersonDbRepository = parameters.EmersonDbRepository;
        }
        else
        {
            _mySqlLocalDbRepository = App.Services.GetService<IMySqlDbRepository>();
        }
        base.OnNavigatedTo(e);
    }

    public void UpdateParameters(MariaDbDatabasePageParameters parameters)
    {
        _mySqlLocalDbRepository = parameters.Repository;
    }

    private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
    {
        // Add your delete employee logic here
    }

    private void UpdateEmployee_Click(object sender, RoutedEventArgs e)
    {
        // Add your update employee logic here
        var updateId = Int32.Parse(UpdateIdInput.Text);
        var updateNameText = UpdateNameInput.Text;
        var result = _mySqlLocalDbRepository.ExecuteNonQuery("update employees set name = @name where id = @id",
            new List<MySqlDbParameter>
            {
                new MySqlDbParameter { Name = "@name", Value = updateNameText, Type = MySqlConnector.MySqlDbType.VarChar },
                new MySqlDbParameter { Name = "@id", Value = updateId, Type = MySqlConnector.MySqlDbType.Int32 }
            });

        if (result.Output >= 0)
        {

            UpdateStatusIndicator.Fill = new SolidColorBrush(Colors.Green);
            UpdateStatusText.Text = "Status: Created";

        }
        else
        {
            UpdateStatusIndicator.Fill = new SolidColorBrush(Colors.Red);
            UpdateStatusText.Text = "Status: Failed";
        }
    }

    private void CreateEmployee_Click(object sender, RoutedEventArgs e)
    {
        var nameText = NameInput.Text;
        var joiningDateText = DateOfJoining.Date.Value.Date.ToString("yyyy-MM-dd");
        var result = _mySqlLocalDbRepository.ExecuteNonQuery("insert into employees (name, DOJ) values (@name, @date_of_joining)",
            new List<MySqlDbParameter>
            {
                new MySqlDbParameter { Name = "name", Value = nameText, Type = MySqlConnector.MySqlDbType.VarChar },
                new MySqlDbParameter { Name = "date_of_joining", Value = joiningDateText, Type = MySqlConnector.MySqlDbType.Date }
            });

        if (result.Output >= 0)
        {

            StatusIndicator.Fill = new SolidColorBrush(Colors.Green);
            StatusText.Text = "Status: Created";
        }
        else
        {
            StatusIndicator.Fill = new SolidColorBrush(Colors.Red);
            StatusText.Text = "Status: Failed";
        }
    }

    private void SearchEmployees_Click(object sender, RoutedEventArgs e)
    {
        var dateText = SearchDateOfJoining.Date.Value.Date.ToString("yyyy-MM-dd");
        var result = _mySqlLocalDbRepository.ExecuteStoredProcedure("usp_getEmployeeCount", new List<MySqlDbParameter> {
                new MySqlDbParameter { Name= "checkDate", Value=dateText, Direction=System.Data.ParameterDirection.Input, Type=MySqlConnector.MySqlDbType.Date },
                new MySqlDbParameter { Name= "count", Type=MySqlConnector.MySqlDbType.Int32, Direction = System.Data.ParameterDirection.Output }
            });
        var list = result?.ResponseParameters.Select(x => x?.Value.ToString()).ToList();
        SearchEmployeeCountText.Text = string.Join(",", list);
    }

    private void RefreshAll_Click(object sender, RoutedEventArgs e)
    {
        var dateText = SearchDateOfJoining.Date.Value.Date.ToString("yyyy-MM-dd");
        var result = _mySqlLocalDbRepository.ExecuteStoredProcedure<Employee>("usp_getAllEmployees", new List<MySqlDbParameter> {
                new MySqlDbParameter { Name= "checkDate", Value=dateText, Direction=System.Data.ParameterDirection.Input, Type=MySqlConnector.MySqlDbType.Date }
            });

        ViewModel.LoadEmployees(result);
    }

    private void CallFunction_Click(object sender, RoutedEventArgs e)
    {
        var val1 = int.Parse(FP_LOV_LIST_ID.Text);
        var val2 = int.Parse(FP_LOV_VALUE.Text);
        var result = _mySqlEmersonDbRepository.ExecuteScaler<string>("select LOOKUP_LOV_VALUE_DEFINITION(@val1, @val2)",
                new MySqlDbParameter { Name = "@val1", Value = val1, Direction = System.Data.ParameterDirection.Input, Type = MySqlConnector.MySqlDbType.Int32 },
                new MySqlDbParameter { Name = "@val2", Value = val2, Direction = System.Data.ParameterDirection.Input, Type = MySqlConnector.MySqlDbType.Int32 }
            );
        Function_response.Text = result?.ToString() ?? "0";
    }
}

public class MariaDbDatabasePageParameters
{
    public string LogText { get; set; }
    public IMySqlDbRepository Repository { get; set; }
    public IMySqlDbRepository EmersonDbRepository { get; set; }
    public MariaDbDatabasePageParameters(string logText, IMySqlDbRepository repo, IMySqlDbRepository emersonRepo)
    {
        LogText = logText;
        Repository = repo;
        EmersonDbRepository = emersonRepo;
    }
}
