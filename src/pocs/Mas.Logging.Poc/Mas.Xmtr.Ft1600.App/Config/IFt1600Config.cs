namespace Mas.Xmtr.Ft1600.App.Config
{
    public interface IFt1600Config
    {
        string ResourceName { get; set; }
        string OraPlanParams { get; set; }
        string OraUUTParams1367 { get; set; }
        string OraUUTParams1366 { get; set; }
        string SwitchNameSuffix { get; set; }
        string TaskName { get; set; }
        int LineGrouping { get; set; }
        int NumberSampsPerChannel { get; set; }
        bool AutoStart { get; set; }
        double Timeout { get; set; }
        bool DataLayout { get; set; }
    }
}
