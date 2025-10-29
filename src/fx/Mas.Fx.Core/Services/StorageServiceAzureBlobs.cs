using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Mas.Fx.Core.Interfaces;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Services
{
    public class StorageServiceAzureBlobs : IStorageService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IAzureApiService _azureService;

        public StorageServiceAzureBlobs(IHttpClientFactory httpClientFactory, IAzureApiService azureService)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _azureService = azureService ?? throw new ArgumentNullException(nameof(azureService));
        }

        public async Task DownloadFilesAsync(string containerName, string virtualFolder, string downloadTargetPath)
        {
            if (containerName != containerName?.ToLower())
            {
                throw new ArgumentNullException(nameof(containerName), "containerName must be all lowercase.");
            }

            if (virtualFolder != virtualFolder?.ToLower())
            {
                throw new ArgumentNullException(nameof(virtualFolder), "virtualFolder name must be all lowercase.");
            }

            var connectionString = await _azureService.GetSecretAsync("AzureStorageConnectionString");

            var containerClient = new BlobContainerClient(connectionString, containerName);

            var blobUriBuilder = new BlobUriBuilder(containerClient.Uri);
            var accountName = blobUriBuilder.AccountName;
            var accountKey = connectionString.Split(';').FirstOrDefault(s => s.StartsWith("AccountKey="))?
                                    .Substring("AccountKey=".Length) ?? throw new InvalidOperationException("Missing AccountKey");
            var credential = new StorageSharedKeyCredential(accountName, accountKey);

            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync(prefix: virtualFolder))
            {
                string blobName = blobItem.Name;   // note .Name property will include full path from the container, so we want to strip off the beginning
                string targetPath = Path.Combine(downloadTargetPath, blobName.Replace(virtualFolder + "/", "").Replace('/', Path.DirectorySeparatorChar));
                string? targetDir = Path.GetDirectoryName(targetPath);

                if (!string.IsNullOrEmpty(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                var blobClient = containerClient.GetBlobClient(blobName);

                // Generate a SAS token
                var sasBuilder = new BlobSasBuilder
                {
                    BlobContainerName = containerName,
                    BlobName = blobName,
                    Resource = "b",
                    ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
                };
                sasBuilder.SetPermissions(BlobSasPermissions.Read);

                string sasToken = sasBuilder.ToSasQueryParameters(credential).ToString();
                Uri sasUri = new Uri($"{blobClient.Uri}?{sasToken}");

                using var httpClient = _httpClientFactory.CreateClient("MasHttpClient");
                using var stream = await httpClient.GetStreamAsync(sasUri);
                using var fileStream = File.Create(targetPath);
                await stream.CopyToAsync(fileStream);
            }
        }
    }
}
