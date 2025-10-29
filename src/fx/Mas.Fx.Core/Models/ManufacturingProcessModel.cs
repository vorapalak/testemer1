using CommunityToolkit.Mvvm.ComponentModel;

namespace Mas.Fx.Core.Models
{
    public partial class ManufacturingProcessModel : ObservableObject
    {
        [ObservableProperty]
        private string id;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private bool isEnabled;

        [ObservableProperty]
        private bool isSelected;

        public string DisplayName => $"{Name} ({Id})";
    }
}
