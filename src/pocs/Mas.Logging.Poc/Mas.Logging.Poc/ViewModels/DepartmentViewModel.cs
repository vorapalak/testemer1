using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Mas.Logging.Poc.ViewModels
{
    public partial class DepartmentViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Locations> _department = new();

        [ObservableProperty]
        private bool isCreationSuccessful = false;

        public void LoadDept(IEnumerable<Locations> departmentList)
        {
            _department.Clear();
            foreach (var dept in departmentList)
            {
                _department.Add(dept);
            }
        }
    }
}
