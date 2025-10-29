using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace Mas.Fx.Core.Models
{
    public partial class AddWorkUnitModel : ObservableObject
    {
        // the number of work units associated with the resource
        [ObservableProperty]
        private int workUnitCount;

        [ObservableProperty]
        private int workUnitApiVersion = 2;

        [ObservableProperty]
        private int processId;

        public ObservableCollection<ManufacturingWorkUnit> Units { get; private set; }

        public AddWorkUnitModel()
        {
            Units = new ObservableCollection<ManufacturingWorkUnit>();
        }

    }

    public class ManufacturingWorkUnit
    {
        public string WorkUnitName { get; set; }
        public ObservableCollection<ManufacturingItem> Items { get; private set; }
        public ManufacturingWorkUnit()
        {
            Items = new ObservableCollection<ManufacturingItem>();
        }
    }

    public class ManufacturingItem : ObservableObject
    {
        public string WorkUnitName { get; set; }
        public string Order { get; set; }
        public string Item { get; set; }
        public string EtoItem { get; set; }
        public string SerialNumber { get; set; }
        public string LotNumber { get; set; }
        public string SalesOrder { get; set; }
        public string Line { get; set; }

        private string textBoxVisualState = "Normal";
        public string TextBoxVisualState
        {
            get => textBoxVisualState;
            set
            {
                textBoxVisualState = value;
                OnPropertyChanged();
            }
        }
    }
}
