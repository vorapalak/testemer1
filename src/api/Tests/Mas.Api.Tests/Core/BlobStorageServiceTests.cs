using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Mas.Api.Core.Implementation;
using Mas.Api.Core.Models;
using Mas.Common.Logging;
using Microsoft.AspNetCore.Http;
using Moq;

namespace Mas.Api.Tests.Core
{
    public class BlobStorageServiceTests
    {
        private readonly Mock<BlobClient> mockBlobClient;
        private readonly Mock<BlobContainerClient> mockContainerClient;
        private readonly Mock<BlobServiceClient> mockBlobServiceClient;
        private readonly Mock<IMasLogger<BlobStorageService>> mockLogger;
        private readonly Mock<IFormFile> mockFormFile;
        private readonly BlobStorageService service;

        public BlobStorageServiceTests()
        {
            mockBlobClient = new Mock<BlobClient>();
            mockContainerClient = new Mock<BlobContainerClient>();
            mockBlobServiceClient = new Mock<BlobServiceClient>();
            mockLogger = new Mock<IMasLogger<BlobStorageService>>();
            service = new BlobStorageService(mockBlobServiceClient.Object, mockLogger.Object);

            mockFormFile = new Mock<IFormFile>();
            mockFormFile.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[] { 1, 2, 3 }));
        }

        [Fact]
        public async Task SaveFileToBlobAsync_SuccessfulUpload_ReturnsSuccessResponse()
        {
            // Arrange
            var mockUploadResponse = new Mock<Response<BlobContentInfo>>();
            var mockRawResponse = new Mock<Response>();
            mockRawResponse.Setup(r => r.Status).Returns(201);
            mockRawResponse.Setup(r => r.ReasonPhrase).Returns("Created");
            mockUploadResponse.Setup(r => r.GetRawResponse()).Returns(mockRawResponse.Object);

            mockBlobClient
                .Setup(x => x.UploadAsync(It.IsAny<Stream>(), true, It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockUploadResponse.Object);

            mockContainerClient
                .Setup(x => x.GetBlobClient(It.IsAny<string>()))
                .Returns(mockBlobClient.Object);
            mockContainerClient
                .Setup(x => x.CreateIfNotExistsAsync(It.IsAny<PublicAccessType>(), null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Mock.Of<Response<BlobContainerInfo>>());

            mockBlobServiceClient
                .Setup(x => x.GetBlobContainerClient(It.IsAny<string>()))
                .Returns(mockContainerClient.Object);

            var request = new FileUploadRequest
            {
                File = mockFormFile.Object,
                MachineName = "TestMachine",
                TestExecutionDateTime = DateTime.UtcNow,
                TestExecutionId = Guid.NewGuid().ToString(),
                FileExtension = "log",
                ContainerName = "testcontainer"
            };

            // Act
            var result = await service.SaveFileToBlobAsync(request);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(201, result.StatusCode);
            Assert.Equal("Created", result.Message);
        }

        [Fact]
        public async Task SaveFileToBlobAsync_ExceptionThrown_ReturnsFailureResponse()
        {
            // Arrange
            mockBlobClient
                .Setup(x => x.UploadAsync(It.IsAny<Stream>(), true, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Upload failed"));

            mockContainerClient
                .Setup(x => x.GetBlobClient(It.IsAny<string>()))
                .Returns(mockBlobClient.Object);
            mockContainerClient
                .Setup(x => x.CreateIfNotExistsAsync(It.IsAny<PublicAccessType>(), null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Mock.Of<Response<BlobContainerInfo>>());

            mockBlobServiceClient
                .Setup(x => x.GetBlobContainerClient(It.IsAny<string>()))
                .Returns(mockContainerClient.Object);

            var request = new FileUploadRequest
            {
                File = mockFormFile.Object,
                MachineName = "TestMachine",
                TestExecutionDateTime = DateTime.UtcNow,
                TestExecutionId = Guid.NewGuid().ToString(),
                FileExtension = "log",
                ContainerName = "testcontainer"
            };

            // Act
            var result = await service.SaveFileToBlobAsync(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Error occurred while uploading file.", result.Message);
        }

        [Fact]
        public async Task SaveFileToBlobAsync_NullOrEmptyContainerName_DefaultsToTestlogs()
        {
            // Arrange
            var mockUploadResponse = new Mock<Response<BlobContentInfo>>();
            var mockRawResponse = new Mock<Response>();
            mockRawResponse.Setup(r => r.Status).Returns(201);
            mockRawResponse.Setup(r => r.ReasonPhrase).Returns("Created");
            mockUploadResponse.Setup(r => r.GetRawResponse()).Returns(mockRawResponse.Object);

            mockBlobClient
                .Setup(x => x.UploadAsync(It.IsAny<Stream>(), true, It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockUploadResponse.Object);

            mockContainerClient
                .Setup(x => x.GetBlobClient(It.IsAny<string>()))
                .Returns(mockBlobClient.Object);
            mockContainerClient
                .Setup(x => x.CreateIfNotExistsAsync(It.IsAny<PublicAccessType>(), null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Mock.Of<Response<BlobContainerInfo>>());

            mockBlobServiceClient
                .Setup(x => x.GetBlobContainerClient("testlogs"))
                .Returns(mockContainerClient.Object);

            var request = new FileUploadRequest
            {
                File = mockFormFile.Object,
                MachineName = "TestMachine",
                TestExecutionDateTime = DateTime.UtcNow,
                TestExecutionId = Guid.NewGuid().ToString(),
                FileExtension = "log",
                ContainerName = null // Should default to "testlogs"
            };

            // Act
            var result = await service.SaveFileToBlobAsync(request);

            // Assert
            Assert.True(result.Success);
            mockBlobServiceClient.Verify(x => x.GetBlobContainerClient("testlogs"), Times.Once);
        }
    }
}
