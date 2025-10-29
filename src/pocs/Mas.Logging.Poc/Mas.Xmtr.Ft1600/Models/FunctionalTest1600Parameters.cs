namespace Mas.Xmtr.Ft1600.Models
{
    public class FunctionalTest1600Parameters
    {
        public FunctionalTest1600Parameters() {
            ResourceName = "";
            OraPlanParams1368 = "";
            OraUUTParams1367 = "";
            OraUUTParams1366 = "";
            OraUUTParams7228 = "";
            SwitchNameSuffix = "";
            TaskName = "";
            TestString = "";
            LineGrouping = 0;
            NumberSampsPerChannel = 0;
            AutoStart = false;
            Timeout = 10.0d;
            DataLayout = false;
            ThreadSleepTime = 10000;
        }

        public string ResourceName { get; set; }
        public string OraPlanParams1368 { get; set; }
        public string OraUUTParams1367 { get; set; }
        public string OraUUTParams1366 { get; set; }
        public string OraUUTParams7228 { get; set; }
        public string SwitchNameSuffix { get; set; }
        public string TaskName { get; set; }
        public int LineGrouping { get; set; }
        public int NumberSampsPerChannel { get; set; }
        public bool AutoStart { get; set; }
        public double Timeout { get; set; }
        public bool DataLayout { get; set; }
        public string TestString { get; set; }
        public int ThreadSleepTime { get; set; }
    }
}
