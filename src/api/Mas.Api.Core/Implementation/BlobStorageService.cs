using Azure.Storage.Blobs;
using Mas.Api.Core.Interface;
using Mas.Api.Core.Models;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;

namespace Mas.Api.Core.Implementation
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly IMasLogger<BlobStorageService> _logger;

        public BlobStorageService(BlobServiceClient blobServiceClient, IMasLogger<BlobStorageService> logger)
        {
            _blobServiceClient = blobServiceClient;
            _logger = logger;
        }

        public async Task<ActionResponse> SaveFileToBlobAsync(FileUploadRequest fileUploadRequest)
        {
            ActionResponse response = new ActionResponse();
            _logger.LogInformation($"SaveFileToBlobAsync - Service method initiated from machine {fileUploadRequest.MachineName}");

            try
            {
                fileUploadRequest.ContainerName = string.IsNullOrWhiteSpace(fileUploadRequest.ContainerName) ? "testlogs" : fileUploadRequest.ContainerName;
                var containerClient = _blobServiceClient.GetBlobContainerClient(fileUploadRequest.ContainerName);

                // Ensure the container exists (create if not)
                await containerClient.CreateIfNotExistsAsync();

                var filename = GenerateFileName(fileUploadRequest.MachineName ?? "UnknownMachine",
                    fileUploadRequest.TestExecutionDateTime ?? DateTime.UtcNow,
                    fileUploadRequest.TestExecutionId ?? Guid.NewGuid().ToString(),
                    fileUploadRequest.FileExtension);

                var blobClient = containerClient.GetBlobClient(filename);
                var uploadResponse = await blobClient.UploadAsync(fileUploadRequest.File?.OpenReadStream(), overwrite: true);

                response.StatusCode = uploadResponse.GetRawResponse().Status;
                response.Message = uploadResponse.GetRawResponse().ReasonPhrase;
                response.Success = response.StatusCode == 201;
                _logger.LogInformation($"SaveFileToBlobAsync - Service method completed from machine {fileUploadRequest.MachineName} with message {response.Message}");
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error occurred while uploading file.";
                response.StatusCode = 500;
                _logger.LogError(ex, $"Error occurred while uploading file to blob storage from machine {fileUploadRequest.MachineName}");
                return response;
            }
        }

        private static string GenerateFileName(string machineName, DateTime testExecutionDateTime, string testExecutionId, string? fileExtension)
        {
            string formattedDateTime = testExecutionDateTime.ToString("yyy-MM-dd-HH-mm-ss");
            string ext = string.IsNullOrWhiteSpace(fileExtension) ? "log" : fileExtension;
            string fileName = string.Empty;

            switch (fileExtension)
            {
                default:
                    fileName = $"{machineName}_{formattedDateTime}_{testExecutionId}.{ext}";
                    break;
            }
            return fileName;
        }
    }
}
