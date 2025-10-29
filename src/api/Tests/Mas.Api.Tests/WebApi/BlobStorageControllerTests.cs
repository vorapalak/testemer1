using Mas.Api.Core.Interface;
using Mas.Api.Core.Models;
using Mas.Api.WebApi.Controllers;
using Mas.Common.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Mas.Api.Tests.WebApi
{
    public class BlobStorageControllerTests
    {
        private readonly Mock<IBlobStorageService> _mockBlobStorageService;
        private readonly Mock<IMasLogger<BlobStorageController>> _mockLogger;
        private readonly BlobStorageController _controller;

        public BlobStorageControllerTests()
        {
            _mockBlobStorageService = new Mock<IBlobStorageService>();
            _mockLogger = new Mock<IMasLogger<BlobStorageController>>();
            _controller = new BlobStorageController(_mockBlobStorageService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task UploadFileToBlob_ModelStateInvalid_ReturnsPayloadTooLarge()
        {
            // Arrange
            var request = new FileUploadRequest
            {
                File = null,
                MachineName = null,
                TestExecutionDateTime = null,
                TestExecutionId = null
            };
            _controller.ModelState.AddModelError("File", "Required");

            // Act
            var result = await _controller.UploadFileToBlob(request);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            var value = objectResult.Value;
            var messageProp = value.GetType().GetProperty("message");
            var message = messageProp.GetValue(value) as string;
            Assert.Equal("PAYLOAD TOO LARGE", message);
            Assert.Equal(413, objectResult.StatusCode);
        }

        [Fact]
        public async Task UploadFileToBlob_ValidRequest_ReturnsServiceStatusCodeAndMessage()
        {
            // Arrange
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.Length).Returns(1024);
            mockFile.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[] { 1, 2, 3 }));

            var request = new FileUploadRequest
            {
                File = mockFile.Object,
                MachineName = "TestMachine",
                TestExecutionDateTime = DateTime.UtcNow,
                TestExecutionId = Guid.NewGuid().ToString()
            };

            var serviceResponse = new ActionResponse
            {
                StatusCode = 201,
                Message = "Created",
                Success = true
            };

            _mockBlobStorageService
                .Setup(s => s.SaveFileToBlobAsync(It.IsAny<FileUploadRequest>()))
                .ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.UploadFileToBlob(request);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            var value = objectResult.Value;
            var messageProp = value.GetType().GetProperty("message");
            var message = messageProp.GetValue(value) as string;
            Assert.Equal(201, objectResult.StatusCode);
            Assert.Equal("Created", message);
        }

        [Fact]
        public async Task UploadFileToBlob_ServiceReturnsError_ReturnsErrorStatusCodeAndMessage()
        {
            // Arrange
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.Length).Returns(1024);
            mockFile.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[] { 1, 2, 3 }));

            var request = new FileUploadRequest
            {
                File = mockFile.Object,
                MachineName = "TestMachine",
                TestExecutionDateTime = DateTime.UtcNow,
                TestExecutionId = Guid.NewGuid().ToString()
            };

            var serviceResponse = new ActionResponse
            {
                StatusCode = 500,
                Message = "Error occurred while uploading file.",
                Success = false
            };

            _mockBlobStorageService
                .Setup(s => s.SaveFileToBlobAsync(It.IsAny<FileUploadRequest>()))
                .ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.UploadFileToBlob(request);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            var value = objectResult.Value;
            var messageProp = value.GetType().GetProperty("message");
            var message = messageProp.GetValue(value) as string;
            Assert.Equal(500, objectResult.StatusCode);
            Assert.Equal("Error occurred while uploading file.", message);
        }
    }
}
