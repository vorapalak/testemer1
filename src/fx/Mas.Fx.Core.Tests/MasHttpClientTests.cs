using Microsoft.Extensions.DependencyInjection;
using Moq;
using Moq.Protected;
using System.Net;

namespace Mas.Fx.Core.Tests
{
    public class MasHttpClientTests
    {
        [Fact]
        public async Task RetryClient_Retries_On_TransientFailure()
        {
            // NOTE - this test will take ~14 sec to complete, due to the retry policy (2s, 4s, 8s)
            // and the mock handler simulating a transient failure.   

            // arrange
            var callCount = 0;

            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(() =>
                {
                    callCount++;
                    if (callCount < 3)
                        return new HttpResponseMessage(HttpStatusCode.RequestTimeout);
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("mock success")
                    };
                });

            var services = new ServiceCollection();
            services.AddHttpClient("RetryClient")
                .ConfigurePrimaryHttpMessageHandler(() => handlerMock.Object)
                .AddPolicyHandler(PollyRetryPolicy.GetRetryPolicy());

            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IHttpClientFactory>();
            var client = factory.CreateClient("RetryClient");

            // act
            var response = await client.GetAsync("http://test");

            // assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(3, callCount); // retried 2x before succeeding
        }

        [Fact]
        public async Task RetryClient_Returns_Success_From_HttpBin()
        {
            // NOTE - this test actually executes an HTTP GET to httpbin.dev!

            // arrange
            var services = new ServiceCollection();
            services.AddHttpClient("RetryClient")
                .AddPolicyHandler(PollyRetryPolicy.GetRetryPolicy());

            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IHttpClientFactory>();
            var client = factory.CreateClient("RetryClient");

            // act
            var response = await client.GetAsync("https://httpbin.dev/get");

            // assert
            Assert.True(response.IsSuccessStatusCode);
        }

        // commenting this out for now since httpbin.org is returning HTTP 503. Maybe that site is not reliable enough for testing? 
        //[Fact]
        //public async Task RetryClient_Retries_On_HttpBin_Transient()
        //{
        //    // NOTE - this test really executes and HTTP GET to httpbin.org! (not httpbin.dev, since that does not suport chaining status codes)    


        //    // arrange
        //    var services = new ServiceCollection();
        //    services.AddHttpClient("RetryClient")
        //        .AddPolicyHandler(PollyRetryPolicy.GetRetryPolicy());

        //    var provider = services.BuildServiceProvider();
        //    var factory = provider.GetRequiredService<IHttpClientFactory>();
        //    var client = factory.CreateClient("RetryClient");

        //    // httpbin.dev/status/500:200 returns 500 once, then 200
        //    var response = await client.GetAsync("https://httpbin.org/status/500:200");

        //    // assert
        //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        //}
    }
}
