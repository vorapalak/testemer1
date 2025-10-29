using Mas.Fx.Core;
using System;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using Xunit;

namespace Mas.Fx.Core.Tests
{
    public class ApiClientSslErrorMessageHandlerTests
    {
        [Fact]
        public void SslErrorHandler_ReturnsDefaultHandler_WhenAllowInvalidCertsIsFalse()
        {
            var handler = new ApiClientSslErrorMessageHandler();
            var result = handler.SslErrorHandler(false);

            Assert.IsType<HttpClientHandler>(result);
            var clientHandler = (HttpClientHandler)result;
            Assert.Null(clientHandler.ServerCertificateCustomValidationCallback);
        }

        [Fact]
        public void SslErrorHandler_AllowsEmrsnOrgDomain_WhenAllowInvalidCertsIsTrue()
        {
            var handler = new ApiClientSslErrorMessageHandler();
            var result = handler.SslErrorHandler(true);

            Assert.IsType<HttpClientHandler>(result);
            var clientHandler = (HttpClientHandler)result;
            Assert.NotNull(clientHandler.ServerCertificateCustomValidationCallback);

            var request = new HttpRequestMessage(HttpMethod.Get, "https://test.emrsn.org");
            var callback = clientHandler.ServerCertificateCustomValidationCallback;
            bool isValid = callback(request, null, null, SslPolicyErrors.RemoteCertificateChainErrors);

            Assert.True(isValid);
        }

        [Fact]
        public void SslErrorHandler_EnforcesNormalChecks_ForNonEmrsnOrgDomain_WhenAllowInvalidCertsIsTrue()
        {
            var handler = new ApiClientSslErrorMessageHandler();
            var result = handler.SslErrorHandler(true);

            var clientHandler = (HttpClientHandler)result;
            var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com");
            var callback = clientHandler.ServerCertificateCustomValidationCallback;

            bool validWhenNoErrors = callback(request, null, null, SslPolicyErrors.None);
            bool validWhenErrors = callback(request, null, null, SslPolicyErrors.RemoteCertificateChainErrors);

            Assert.True(validWhenNoErrors);
            Assert.False(validWhenErrors);
        }
    }
}
