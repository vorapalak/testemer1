using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Models
{
    public partial class SelectTestModel : ObservableObject
    {
        [ObservableProperty]
        private int processId;
        public ObservableCollection<ManufacturingWorkUnit> Units { get; set; }
        public ObservableCollection<FunctionTestModel> FunctionTests { get; private set; }

        public int LocationId = 1;
        public int ResourceGroupId = 51;
        public int WorkUnitId = 1;

        public SelectTestModel()
        {
            FunctionTests = new ObservableCollection<FunctionTestModel>();
        }

    }
    public partial class FunctionTestModel : ObservableObject
    {
        [ObservableProperty]
        private int functionId;

        [ObservableProperty]
        private string functionName;

        public bool Default { get; set; }

        [ObservableProperty]
        private bool readOnly;

        [ObservableProperty]
        private bool showAll;

        [ObservableProperty]
        private bool isSelected;

        public bool CanContinueIfFailed { get; set; }

        public List<MasSscFunctionStep> FunctionSteps { get; set; } = new();
    }
}
