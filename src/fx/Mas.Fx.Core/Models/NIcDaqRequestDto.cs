using System.Collections.Generic;

namespace Mas.Fx.Core.Models
{
    public class NIcDaqRequestDto
    {
        public NIcDaqRequestDto()
        {
            ResourceName = "";
            TaskName = "";
            SwitchName = "";
            AnsiString = "";
            LineGrouping = 0;
            NumberSampsPerChannel = 0;
            AutoStart = true;
            Timeout = 0;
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
