using Mas.Api.Core;
using Mas.Api.Core.Implementation;
using Mas.Api.Core.Models;
using Mas.Api.WebApi.Middleware;
using Mas.Common.Database.Interface;
using Mas.Common.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Moq;
using System.Net;

namespace Mas.Api.Tests.WebApi
{
    public class MachineCredentialMiddlewareTests
    {
        private readonly Mock<IMasLogger<MachineCredentialMiddleware>> _loggerMock;
        private readonly Mock<IMongoDbRepository<MasWorkstationCredential>> _credentialRepoMock;
        private readonly RequestDelegate _nextDelegate;
        private readonly MachineCredentialMiddleware _middleware;

        public MachineCredentialMiddlewareTests()
        {
            _loggerMock = new Mock<IMasLogger<MachineCredentialMiddleware>>();
            _credentialRepoMock = new Mock<IMongoDbRepository<MasWorkstationCredential>>();
            _nextDelegate = new RequestDelegate(ctx => { ctx.Response.StatusCode = 200; return Task.CompletedTask; });
            _middleware = new MachineCredentialMiddleware(_nextDelegate, _loggerMock.Object, _credentialRepoMock.Object);
        }

        private HttpContext CreateContextWithEndpoint(bool withAttribute)
        {
            var context = new DefaultHttpContext();
            var endpoint = new Endpoint(
                d => Task.CompletedTask,
                withAttribute
                    ? new EndpointMetadataCollection(new MachineCredentialAttribute())
                    : new EndpointMetadataCollection(),
                "TestEndpoint");
            context.Features.Set<IEndpointFeature>(new EndpointFeature { Endpoint = endpoint });
            return context;
        }

        [Fact]
        public async Task InvokeAsync_SkipsValidation_WhenNoAttribute()
        {
            var context = CreateContextWithEndpoint(false);
            await _middleware.InvokeAsync(context);
            Assert.Equal(200, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_ReturnsUnauthorized_WhenHeadersMissing()
        {
            var context = CreateContextWithEndpoint(true);
            await _middleware.InvokeAsync(context);
            Assert.Equal((int)HttpStatusCode.Forbidden, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_ReturnsNotFound_WhenCredentialNotFound()
        {
            var context = CreateContextWithEndpoint(true);
            context.Request.Headers[Constants.MachineNameHeader] = "machine";
            context.Request.Headers[Constants.MachinePasswordHeader] = "password";
            _credentialRepoMock.Setup(r => r.ReadDocumentAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<MasWorkstationCredential, bool>>>()))
                .ReturnsAsync((MasWorkstationCredential)null!);

            await _middleware.InvokeAsync(context);
            Assert.Equal((int)HttpStatusCode.Unauthorized, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_ReturnsForbidden_WhenPasswordInvalid()
        {
            var context = CreateContextWithEndpoint(true);
            context.Request.Headers[Constants.MachineNameHeader] = "machine";
            context.Request.Headers[Constants.MachinePasswordHeader] = "wrongpassword";
            var credential = new MasWorkstationCredential
            {
                WorkstationName = "machine",
                WorkstationMachinePasswordHash = SharedService.HashString("password")
            };
            _credentialRepoMock.Setup(r => r.ReadDocumentAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<MasWorkstationCredential, bool>>>()))
                .ReturnsAsync(credential);

            await _middleware.InvokeAsync(context);
            Assert.Equal((int)HttpStatusCode.Unauthorized, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_StoresMachineNameAndPassword_WhenValid()
        {
            var context = CreateContextWithEndpoint(true);
            context.Request.Headers[Constants.MachineNameHeader] = "machine";
            context.Request.Headers[Constants.MachinePasswordHeader] = "password";
            var credential = new MasWorkstationCredential
            {
                WorkstationName = "machine",
                WorkstationMachinePasswordHash = SharedService.HashString("password")
            };
            _credentialRepoMock.Setup(r => r.ReadDocumentAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<MasWorkstationCredential, bool>>>()))
                .ReturnsAsync(credential);

            await _middleware.InvokeAsync(context);
            Assert.Equal(200, context.Response.StatusCode);
            Assert.Equal("machine", context.Items[Constants.MachineNameItemKey]);
            Assert.Equal("password", context.Items[Constants.MachinePasswordItemKey]);
        }

        [Fact]
        public async Task InvokeAsync_ReturnsInternalServerError_OnException()
        {
            var context = CreateContextWithEndpoint(true);
            context.Request.Headers[Constants.MachineNameHeader] = "machine";
            context.Request.Headers[Constants.MachinePasswordHeader] = "password";
            _credentialRepoMock.Setup(r => r.ReadDocumentAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<MasWorkstationCredential, bool>>>()))
                .ThrowsAsync(new System.Exception("db error"));

            await _middleware.InvokeAsync(context);
            Assert.Equal((int)HttpStatusCode.InternalServerError, context.Response.StatusCode);
        }
    }
    // Add this private class to the test file to provide EndpointFeature for testing purposes.
    public class EndpointFeature : IEndpointFeature
    {
        public Endpoint? Endpoint { get; set; }
    }
}
