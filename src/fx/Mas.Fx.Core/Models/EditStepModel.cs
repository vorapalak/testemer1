using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Models
{
    public partial class EditStepModel:ObservableObject
    {        
        public List<FunctionTestModel> FunctionTests { get; set; }
    }


    public partial class FunctionResourceWorkUnit:ObservableObject
    {
        [ObservableProperty]
        private bool isSelected;
        public string FunctionName { get; set; }
        public bool Default { get; set; }
        public bool ReadOnly { get; set; }

        public int FunctionId { get; set; }
        public ObservableCollection<FunctionResource> FunctionResources { get; set; }
        public ObservableCollection<FunctionResourceHeader> FunctionResourceHeaders { get; set; } = new();
        public FunctionResourceWorkUnit()
        {
            FunctionResourceHeaders = new ObservableCollection<FunctionResourceHeader>();
            FunctionResources = new ObservableCollection<FunctionResource>();
        }
    }

    public class FunctionResourceHeader
    {
        public ObservableCollection<FunctionResource> FunctionResources { get; set;}
        public int FunctionStepId { get; set; }
        public ObservableCollection<WorkUnitTab> WorkUnits { get; set; } = new();
        public string HeaderName { get; set; }
        public FunctionResourceHeader()
        {
            WorkUnits = new ObservableCollection<WorkUnitTab>();
            FunctionResources=new ObservableCollection<FunctionResource>();
        }

    }

    public partial class FunctionResource : ObservableObject
    {
        public ObservableCollection<WorkUnitTab> WorkUnits { get; set; } = new();
        public int FunctionStepId { get; set; }
        public string HeaderName { get; set; }
        public List<string> Lov { get; set; } = new();

        public bool ReadOnly { get; set; }

        [ObservableProperty]
        private bool isSelected;
        public string ResourceValue { get; set; }
        public bool IsEditableTextBox { get; set; }

        public bool IsEditableComboBox { get; set; }
       
        private string textValue;
        public string TextValue
        {
            get => textValue;
            set
            {
                textValue = value;
                OnPropertyChanged();
            }
        }

        
        [ObservableProperty]
        private List<string> dropdownValues;

    }

    public class WorkUnitTab
    {
        public int FunctionId { get; set; }
        public int FunctionStepId { get; set; }
        public int WorkUnitId { get; set; }
        public TabContent Content { get; set; }
    }

    public class TabContent
    {
        public ObservableCollection<WorkUnitParameter> WorkParameters { get; set; } = new();
        public TabContent()
        {
            WorkParameters = new ObservableCollection<WorkUnitParameter>();
        }
    }

    public partial class WorkUnitParameter: ObservableObject
    {
        [ObservableProperty]
        public int id;

       
        private string textValue;
        public string TextValue
        {
            get => textValue;
            set
            {
                textValue = value;
                OnPropertyChanged();
            }
        }

        [ObservableProperty]
        private string planValue;

        [ObservableProperty]
        private List<string> dropdownValues;

        [ObservableProperty]
        public string name;

        [ObservableProperty]
        public string value;

        [ObservableProperty]
        public bool readOnly;

        [ObservableProperty]
        public string executionValue;

        [ObservableProperty]
        public bool isEditableTextBox;

        [ObservableProperty]
        public bool isEditableComboBox;

        [ObservableProperty]
        public string parameterGroupName;

        public List<string> Lov { get; set; } = new();

    }
}
