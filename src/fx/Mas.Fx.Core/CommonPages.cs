using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Mas.Fx.Core
{
    public static class CommonPages
    {
        // this class contains the list of common pages that can be used by plugins

        public static readonly ReadOnlyCollection<string> CommonPagesList;

        public static readonly string SelectManufacturingProcessPage = "Mas.Fx.Shell.Views.SelectManufacturingProcessPage";
        public static readonly string OperatorLoginPage = "Mas.Fx.Shell.Views.OperatorLoginPage";
        public static readonly string ExecutePage = "Mas.Fx.Shell.Views.ExecutePage";
        public static readonly string AddWorkUnitPage = "Mas.Fx.Shell.Views.AddWorkUnitPage";
        public static readonly string SelectTestPage = "Mas.Fx.Shell.Views.SelectTestPage";
        public static readonly string EditStepPage = "Mas.Fx.Shell.Views.EditStepPage";

        static CommonPages()
        {
           CommonPagesList = new List<string>
            {
                SelectManufacturingProcessPage,
                OperatorLoginPage,
                ExecutePage,
                AddWorkUnitPage,
                EditStepPage,
                SelectTestPage,
            }.AsReadOnly();
        }
    }
}
