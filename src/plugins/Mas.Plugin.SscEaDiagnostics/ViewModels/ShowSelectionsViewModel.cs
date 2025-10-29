using CommunityToolkit.Mvvm.ComponentModel;
using Mas.Plugin.SscEaDiagnostics.Models;

namespace Mas.Plugin.SscEaDiagnostics.ViewModels
{
    public partial class ShowSelectionsViewModel : ObservableObject
    {
        [ObservableProperty]
        private ShowSelectionsModel model = new();
    }
}
