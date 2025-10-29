namespace Mas.Fx.Core.Models
{
    public class MasAzureWorkstationConfig
    {
        public string WorkstationName { get; set; }
        public string ShellVersion { get; set; }
        public string PluginName { get; set; }
        public string PluginVersion { get; set; }
        public int SscLocationId { get; set; }
        public int SscResourceGroupId { get; set; }
        public int WorkStationApiVersion { get; set; }
        public int WorkUnitItemsApiVersion { get; set; }
        public int ResourceFunctionsApiVersion { get; set; }
        public int WorkUnitResultsApiVersion { get; set; }
        public string AppInsightsConnectionString { get; set; }
    }
}
