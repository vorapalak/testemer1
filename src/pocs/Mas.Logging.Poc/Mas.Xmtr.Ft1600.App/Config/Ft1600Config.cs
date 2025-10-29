using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mas.Xmtr.Ft1600.App.Config
{
    public class Ft1600Config: IFt1600Config
    {
        public string ResourceName { get; set; }
        public string OraPlanParams { get; set; }
        public string OraUUTParams1367 { get; set; }
        public string OraUUTParams1366 { get; set; }
        public string SwitchNameSuffix { get; set; }
        public string TaskName { get; set; }
        public int LineGrouping { get; set; }
        public int NumberSampsPerChannel { get; set; }
        public bool AutoStart { get; set; }
        public double Timeout { get; set; }
        public bool DataLayout { get; set; }
    }
}
