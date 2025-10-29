using Mas.Common.Configuration.Impl;
using Mas.Common.Logging.Configuration;

namespace Mas.Xmtr.Ft1600.App.Config
{
    public interface IAppConfiguration
    {
        LogConfiguration LogConfiguration { get; set; }
        DbConfiguration MariaDbConfiguration { get; set; }
        Ft1600Config Ft1600Config { get; set; }
    }
}
