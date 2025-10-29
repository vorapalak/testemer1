using Mas.Common.Configuration.Impl;

namespace Mas.Api.WebApi.Config
{
    public class ApiConfiguration: IApiConfiguration
    {
        public VaultSettings KeyVaultSettings { get; set; }
        public DbConfiguration MongoDbConfiguration { get; set; }
        public ApplicationInsightsConfig ApplicationInsights { get; set; }
        public BlobStorageConfig BlobStorageConfig { get; set; }
    }
}
