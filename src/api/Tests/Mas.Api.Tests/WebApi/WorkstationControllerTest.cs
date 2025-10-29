using Mas.Api.Core;
using Mas.Api.Core.Interface;
using Mas.Api.Core.Models;
using Mas.Api.WebApi.Controllers;
using Mas.Common.Guard;
using Mas.Common.Logging; // added
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;

namespace Mas.Api.Tests.WebApi
{
    public class WorkstationControllerTest
    {
        private readonly Mock<IWorkstationService> _workstationServiceMock;
        private readonly Mock<IMasLogger<WorkstationController>> _loggerMock; // changed
        private readonly WorkstationController _controller;

        public WorkstationControllerTest()
        {
            _workstationServiceMock = new Mock<IWorkstationService>();
            _loggerMock = new Mock<IMasLogger<WorkstationController>>(); // changed
            _controller = new WorkstationController(_workstationServiceMock.Object, _loggerMock.Object);
        }

        private void SetHttpContext(string? machineName, string? headerName = null)
        {
            var httpContext = new DefaultHttpContext();
            if (!string.IsNullOrEmpty(machineName))
            {
                httpContext.Request.Headers[headerName ?? Constants.MachineNameHeader] = machineName;
            }
            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsBadRequest_WhenHeaderMissing()
        {
            // Arrange
            SetHttpContext(machineName: null);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var actionResponse = Assert.IsType<ActionResponse>(badRequest.Value);
            Assert.False(actionResponse.Success);
            Assert.Equal(Constants.InvalidRequest, actionResponse.Message);
            _workstationServiceMock.Verify(s => s.GetWorkstationConfig(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsBadRequest_WhenHeaderEmpty()
        {
            // Arrange
            SetHttpContext("");

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var actionResponse = Assert.IsType<ActionResponse>(badRequest.Value);
            Assert.False(actionResponse.Success);
            Assert.Equal(Constants.InvalidRequest, actionResponse.Message);
            _workstationServiceMock.Verify(s => s.GetWorkstationConfig(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsOk_WhenServiceSuccess()
        {
            // Arrange
            var machineName = "machine-a";
            SetHttpContext(machineName);
            var expectedValue = new { WorkstationName = machineName, Version = "1.0" };
            var serviceResponse = new ActionResponse
            {
                Success = true,
                StatusCode = (int)HttpStatusCode.OK,
                Value = expectedValue
            };
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedValue, ok.Value);
            _workstationServiceMock.Verify(s => s.GetWorkstationConfig(machineName), Times.Once);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsNotFound_WhenServiceReturnsNotFound()
        {
            // Arrange
            var machineName = "missing-machine";
            SetHttpContext(machineName);
            var serviceResponse = new ActionResponse
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Message = Constants.NotFoundMessage
            };
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(Constants.NotFoundMessage, notFound.Value);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsUnprocessableEntity_WhenServiceReturnsSemanticError()
        {
            // Arrange
            var machineName = "bad-machine";
            SetHttpContext(machineName);
            var serviceResponse = new ActionResponse
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.UnprocessableEntity,
                Message = Constants.UnprocessableContent
            };
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var unprocessable = Assert.IsType<UnprocessableEntityObjectResult>(result);
            Assert.Equal(Constants.UnprocessableContent, unprocessable.Value);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsInternalServerError_WhenServiceReturnsServerError()
        {
            // Arrange
            var machineName = "server-error-machine";
            SetHttpContext(machineName);
            var errorMessage = "Some internal error";
            var serviceResponse = new ActionResponse
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = errorMessage
            };
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(errorMessage, objectResult.Value);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsInternalServerError_WhenServiceThrowsException()
        {
            // Arrange
            var machineName = "exception-machine";
            SetHttpContext(machineName);
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ThrowsAsync(new Exception("fail"));

            // Act
            await Assert.ThrowsAsync<Exception>(() => _controller.GetWorkStationConfig());
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsObjectResult_WhenServiceReturnsUnhandledStatusCode()
        {
            // Arrange
            var machineName = "teapot";
            SetHttpContext(machineName);
            var serviceResponse = new ActionResponse
            {
                Success = false,
                StatusCode = 418, // I'm a teapot
                Message = "Unhandled status"
            };
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
            Assert.Equal("Unknown error", objectResult.Value);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReadsHeader_CaseInsensitive()
        {
            // Arrange
            var machineName = "case-insensitive";
            SetHttpContext(machineName, headerName: Constants.MachineNameHeader.ToLower());
            var serviceResponse = new ActionResponse
            {
                Success = true,
                StatusCode = (int)HttpStatusCode.OK,
                Value = new { WorkstationName = machineName }
            };
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ReturnsAsync(serviceResponse);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
            _workstationServiceMock.Verify(s => s.GetWorkstationConfig(machineName), Times.Once);
        }

        [Fact]
        public async Task GetWorkStationConfig_ReturnsInternalServerError_WhenServiceReturnsNull()
        {
            // Arrange
            var machineName = "null-service";
            SetHttpContext(machineName);
            _workstationServiceMock.Setup(s => s.GetWorkstationConfig(machineName)).ReturnsAsync((ActionResponse?)null);

            // Act
            var result = await _controller.GetWorkStationConfig();

            // Assert
            var objectResult = Assert.IsType<StatusCodeResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
        }
    }
}
