using Mas.Fx.Core;
using Mas.Fx.Core.Interfaces;
using Mas.Plugin.SscEaDiagnostics.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace Mas.Plugin.SscEaDiagnostics.Views
{
    public sealed partial class ShowSelectionsPage : Page
    {
        public ShowSelectionsPage()
        {
            //InitializeComponent();
            InitializeComponentCustom();

            // note - must set DataContext in code rather than declaratively in xaml
            DataContext ??= new ShowSelectionsViewModel(); 


            var thisResourceMapName = GetType().Assembly.GetName().Name;
            var lh = ServiceLocator.Get<ILocalizationService>();

            this.Loaded += (_, _) => lh.ApplyLocalization(this, thisResourceMapName);
        }

        private void InitializeComponentCustom()
        {
            if (_contentLoaded)
                return;

            PageHelper.InitializeComponentForDynamicallyLoadedPage(this);

            _contentLoaded = true;
        }
    }
}
