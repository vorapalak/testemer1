using Mas.Common.Configuration.Impl;
using Mas.Common.Logging.Configuration;

namespace Mas.Xmtr.Ft1600.App.Config
{
    public class AppConfiguration: IAppConfiguration
    {
        public LogConfiguration LogConfiguration { get; set; }
        public DbConfiguration MariaDbConfiguration { get; set; }
        public Ft1600Config Ft1600Config { get; set; }
    }
}
