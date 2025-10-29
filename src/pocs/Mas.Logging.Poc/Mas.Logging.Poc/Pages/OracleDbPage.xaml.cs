using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Logging.Poc.Model;
using Mas.Logging.Poc.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Mas.Logging.Poc.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class OracleDbPage : Page
    {
        public DepartmentViewModel ViewModel { get; }
        private IOracleDbRepository _oraclelDbRepository;
        private IOracleDbRepository _localOracleDbRepository;
        public OracleDbPage()
        {
            InitializeComponent();
            ViewModel = new DepartmentViewModel();
            _oraclelDbRepository = null!;
            _localOracleDbRepository = null;
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            if (e.Parameter is OracleDbDatabasePageParameters parameters)
            {
                _oraclelDbRepository = parameters.Repository;
                _localOracleDbRepository = parameters.LocalRepo;
            }
            else
            {
                _oraclelDbRepository = App.Services.GetService<IOracleDbRepository>();
                _localOracleDbRepository = App.Services.GetService<IOracleDbRepository>();
            }
            base.OnNavigatedTo(e);
        }

        public void UpdateParameters(OracleDbDatabasePageParameters parameters)
        {
            _oraclelDbRepository = parameters.Repository;
            _localOracleDbRepository = parameters.LocalRepo;
        }

        private async void RefreshAll_Click(object sender, RoutedEventArgs e)
        {
            var results = await _oraclelDbRepository.ExecuteSqlQueryAsync<Locations>("SELECT MSTR_ID, NAME, DESCRIPTION FROM SSC.LOCTNS_SS");

            ViewModel.LoadDept(results);
        }

        private async void GetMachineName_Click(object sender, RoutedEventArgs e)
        {
            var result = await _oraclelDbRepository.ExecuteFunctionNonQueryAsync(":result := SSC.GET_MACHINE_NAME", new OracleDbParameter
            {
                Direction = System.Data.ParameterDirection.ReturnValue,
                Type = OracleDbType.Varchar2,
                Name = "result",
                Size = 100

            });

            SearchLocationCountText.Text = string.Join(",", result.ResponseParameters?.Select(x => x.Value?.ToString()));
        }

        private async void GetSingleData_Click(object sender, RoutedEventArgs e)
        {
            var results = await _oraclelDbRepository.ExecuteSingleSqlQueryAsync<Locations>("SELECT MSTR_ID, NAME, DESCRIPTION FROM SSC.LOCTNS_SS");
            ViewModel.LoadDept(new List<Locations> { results });
        }

        private async void GetCount_StoredProc_Click(object sender, RoutedEventArgs e)
        {
            int id = 0;
            if (string.IsNullOrEmpty(DepartmentIdText.Text))
            {
                DepartmentCount.Text = "Please enter id";
                DepartmentCount.Foreground = new SolidColorBrush(Colors.Red);
                return;
            }
            else
            {
                id = int.Parse(DepartmentIdText.Text);
                DepartmentCount.Foreground = new SolidColorBrush(Colors.Black);
            }
            /// Create a new class like Locations to test and get data from your stored procedure.
            /// Update the name of the stored procedure and the parameters accordingly.
            var result = await _localOracleDbRepository.ExecuteStoredProcedureAsync("get_departmentcount_by_id",
            new OracleDbParameter
            {
                Direction = System.Data.ParameterDirection.Input,
                Type = OracleDbType.Int32,
                Name = "p_in",
                Value = id
            },
            new OracleDbParameter
            {
                Direction = System.Data.ParameterDirection.Output,
                Type = OracleDbType.Int32,
                Name = "p_count",
            });

            DepartmentCount.Text = "Department Count = " + result?.ResponseParameters.Where(x => x.Direction == System.Data.ParameterDirection.Output).Select(p => p?.Value.ToString()).First();
        }

        private async void GetNames_StoredProc_Click(object sender, RoutedEventArgs e)
        {
            int id = 0;
            if (string.IsNullOrEmpty(DepartmentIdText.Text))
            {
                DepartmentCount.Text = "Please enter id";
                return;
            }
            else
            {
                id = int.Parse(DepartmentIdText.Text);
            }
            /// Create a new class like Locations to test and get data from your stored procedure.
            /// Update the name of the stored procedure and the parameters accordingly.
            var result = await _localOracleDbRepository.ExecuteStoredProcedureAsync<Department>("get_department_by_id",
            new OracleDbParameter
            {
                Direction = System.Data.ParameterDirection.Input,
                Type = OracleDbType.Int32,
                Name = "p_in",
                Value = id
            },
            new OracleDbParameter
            {
                Direction = System.Data.ParameterDirection.Output,
                Type = OracleDbType.RefCursor,
                Name = "p_dept",
            });

            DepartmentName.Text = string.Join(" , ", result.Select(x => x.NAME));
        }

        private void RefreshText(object sender, RoutedEventArgs e)
        {
            DepartmentCount.Text = "";
            DepartmentName.Text = "";
        }

        private async void GetInitWorkspaces_Click(object sender, RoutedEventArgs e)
        {
            var results = await _localOracleDbRepository.ExecuteSqlQueryAsync<string>("select SSC.LIB_MAS.INITWORKSTATION(1,52) from dual");

            var convertedObject = JsonConvert.DeserializeObject<ResourceGroup>(results.FirstOrDefault() ?? string.Empty);

            DepartmentName.Text = results.First();
        }
    }

    public class OracleDbDatabasePageParameters
    {
        public IOracleDbRepository Repository { get; set; }
        public IOracleDbRepository LocalRepo { get; set; }
        public OracleDbDatabasePageParameters(IOracleDbRepository repo, IOracleDbRepository localRepo)
        {
            Repository = repo;
            LocalRepo = localRepo;
        }
    }
}
