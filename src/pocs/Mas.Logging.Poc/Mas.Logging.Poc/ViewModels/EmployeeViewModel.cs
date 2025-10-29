using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Mas.Logging.Poc.ViewModels
{
    public partial class EmployeeViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Employee> _employees = new();

        [ObservableProperty]
        private bool isCreationSuccessful = false;

        public void LoadEmployees(IEnumerable<Employee> employeeList)
        {
            _employees.Clear();
            foreach (var emp in employeeList)
            {
                _employees.Add(emp);
            }
        }
    }
}
