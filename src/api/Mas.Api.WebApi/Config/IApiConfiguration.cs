using Mas.Common.Configuration.Impl;

namespace Mas.Api.WebApi.Config
{
    public interface IApiConfiguration
    {
        VaultSettings KeyVaultSettings { get; set; }
        DbConfiguration MongoDbConfiguration { get; set; }
        ApplicationInsightsConfig ApplicationInsights { get; set; }
        BlobStorageConfig BlobStorageConfig { get; set; }
    }
}
