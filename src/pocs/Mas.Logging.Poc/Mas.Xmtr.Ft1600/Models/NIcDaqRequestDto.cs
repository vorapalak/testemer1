namespace Mas.Xmtr.Ft1600.Models
{
    public class NIcDaqRequestDto
    {
        public NIcDaqRequestDto()
        {
            ResourceName = "cDAQ1Mod1";
            TaskName = "ConfigureNI9482";
            SwitchName = "cDAQ1Mod1/port0/line0:3";
            AnsiString = "";
            LineGrouping = 0;
            NumberSampsPerChannel = 1;
            AutoStart = true;
            Timeout = 10.0d;
            DataLayout = true;
            DataBytes = new List<byte>
            {
                0,0,0,0,0,0,0,0
            };
        }

        public string ResourceName { get; set; }
        public string TaskName { get; set; }
        public string SwitchName { get; set; }
        public string AnsiString { get; set; }
        public int LineGrouping { get; set; }
        public int NumberSampsPerChannel { get; set; }
        public bool AutoStart { get; set; }
        public double Timeout { get; set; }
        public bool DataLayout { get; set; }
        public IEnumerable<byte> DataBytes { get; set; }

    }
}
