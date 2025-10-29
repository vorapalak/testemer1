using CommunityToolkit.Mvvm.ComponentModel;

namespace Mas.Plugin.SscEaDiagnostics.Models
{
    public partial class ShowSelectionsModel : ObservableObject
    {
        [ObservableProperty]
        private string loggedInOperator = string.Empty;

        [ObservableProperty]
        private string selectedProcess = string.Empty;
    }
}
