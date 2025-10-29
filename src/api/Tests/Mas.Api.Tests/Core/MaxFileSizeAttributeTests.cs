using Mas.Api.Core.Attributes;
using Microsoft.AspNetCore.Http;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace Mas.Api.Tests.Core
{
    public class MaxFileSizeAttributeTests
    {
        [Fact]
        public void IsValid_FileIsNull_ReturnsSuccess()
        {
            // Arrange
            var attribute = new MaxFileSizeAttribute(1024 * 1024); // 1 MB

            // Act
            var result = attribute.GetValidationResult(null, new ValidationContext(new object()));

            // Assert
            Assert.Equal(ValidationResult.Success, result);
        }

        [Fact]
        public void IsValid_FileWithinLimit_ReturnsSuccess()
        {
            // Arrange
            var attribute = new MaxFileSizeAttribute(1024 * 1024); // 1 MB
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.Length).Returns(512 * 1024); // 512 KB

            // Act
            var result = attribute.GetValidationResult(mockFile.Object, new ValidationContext(new object()));

            // Assert
            Assert.Equal(ValidationResult.Success, result);
        }

        [Fact]
        public void IsValid_FileExceedsLimit_ReturnsValidationResultWithErrorMessage()
        {
            // Arrange
            var attribute = new MaxFileSizeAttribute(1024 * 1024); // 1 MB
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.Length).Returns(2 * 1024 * 1024); // 2 MB

            // Act
            var result = attribute.GetValidationResult(mockFile.Object, new ValidationContext(new object()));

            // Assert
            Assert.NotNull(result);
            Assert.Contains("Maximum allowed file size is 1 MB.", result.ErrorMessage);
        }
    }
}
