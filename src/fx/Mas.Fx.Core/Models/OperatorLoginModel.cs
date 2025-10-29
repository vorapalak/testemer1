using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;

namespace Mas.Fx.Core.Models
{
    public partial class OperatorLoginModel : ObservableObject
    {
        // the ID of the user who logged in
        [ObservableProperty]
        private string selectedOperatorId;

        [ObservableProperty]
        private string workStationName;

        [ObservableProperty]
        private string resourceGroup;

        [ObservableProperty]
        private string resource;

        [ObservableProperty]
        private string masShellVersion;

        [ObservableProperty]
        private string masPluginName;

        [ObservableProperty]
        private string masPluginVersion;

        // the list of valid employee IDs
        public IReadOnlyList<string> ValidOperatorIds { get; set; }
    }
}
