using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Services;
using Moq;
using System.Net;

namespace Mas.Fx.Core.Tests
{
    public class AzureApiServiceTests
    {
        private class TestHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
            public List<HttpRequestMessage> Requests { get; } = new();
            public TestHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
            {
                _responder = responder;
            }
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Requests.Add(request);
                return Task.FromResult(_responder(request));
            }
        }

        private AzureApiService CreateService(TestHttpMessageHandler handler, Mock<IWinUIService> winUiMock)
        {
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("http://localhost")
            };
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(f => f.CreateClient("MasAzureApiClient")).Returns(httpClient);
            return new AzureApiService(factory.Object, winUiMock.Object);
        }

        [Fact]
        public async Task GetSecretAsync_ReturnsContent_AndSetsHeaders()
        {
            var handler = new TestHttpMessageHandler(req =>
            {
                Assert.Equal("/api/Secrets/secret/mySecret", req.RequestUri!.AbsolutePath);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("secret-value")
                };
            });
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwd123");
            var svc = CreateService(handler, winUiMock);

            var result = await svc.GetSecretAsync("mySecret");

            Assert.Equal("secret-value", result);
            Assert.Single(handler.Requests);
            var req = handler.Requests[0];
            Assert.Contains("x-mas-machine-password", req.Headers.ToString());
            Assert.Contains("x-mas-machine-name", req.Headers.ToString());
            // Verify cache is updated on success
            winUiMock.Verify(w => w.SetPasswordVault("Mas.Fx.Shell", "mySecret", "secret-value"), Times.Once);
        }

        [Fact]
        public void GetSecret_Sync_ReturnsContent()
        {
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("sync-secret")
            });
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwdSync");
            var svc = CreateService(handler, winUiMock);

            var result = svc.GetSecret("any");

            Assert.Equal("sync-secret", result);
            Assert.Single(handler.Requests);
            var req = handler.Requests[0];
            Assert.Equal("/api/Secrets/secret/any", req.RequestUri!.AbsolutePath);
            // Verify cache is updated on success
            winUiMock.Verify(w => w.SetPasswordVault("Mas.Fx.Shell", "any", "sync-secret"), Times.Once);
        }

        [Fact]
        public async Task GetWorkstationConfigAsync_Deserializes()
        {
            var json = "{\"WorkstationName\":\"WS1\",\"ShellVersion\":\"1.0\",\"PluginName\":\"Plug\",\"PluginVersion\":\"2.0\",\"SscLocationId\":1,\"SscResourceGroupId\":2,\"WorkStationApiVersion\":3,\"WorkUnitItemsApiVersion\":4,\"ResourceFunctionsApiVersion\":5,\"WorkUnitResultsApiVersion\":6,\"AppInsightsConnectionString\":\"InstrumentationKey=abc\"}";
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            });
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwdCfg");
            var svc = CreateService(handler, winUiMock);

            var cfg = await svc.GetWorkstationConfigAsync();

            Assert.Equal("WS1", cfg.WorkstationName);
            Assert.Equal("Plug", cfg.PluginName);
            Assert.Equal(1, cfg.SscLocationId);
            Assert.Equal("InstrumentationKey=abc", cfg.AppInsightsConnectionString);
            // Verify file is saved on success
            winUiMock.Verify(w => w.SaveLocalFile(It.IsAny<object>(), "WorkstationConfig.json", true), Times.Once);
        }

        [Fact]
        public async Task SubsequentCalls_ResetHeaders()
        {
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("ok")
            });
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.SetupSequence(w => w.RetrieveMachinePassword())
                .Returns("first")
                .Returns("second");
            var svc = CreateService(handler, winUiMock);

            await svc.GetSecretAsync("a");
            await svc.GetSecretAsync("b");

            Assert.Equal(2, handler.Requests.Count);
            var firstReq = handler.Requests[0];
            var secondReq = handler.Requests[1];
            Assert.Contains("first", string.Join(";", firstReq.Headers.GetValues("x-mas-machine-password")));
            Assert.Contains("second", string.Join(";", secondReq.Headers.GetValues("x-mas-machine-password")));
            // Each request should have exactly one machine name header value
            Assert.Single(firstReq.Headers.GetValues("x-mas-machine-name"));
            Assert.Single(secondReq.Headers.GetValues("x-mas-machine-name"));
        }

        [Fact]
        public async Task GetSecretAsync_FallsBackToVault_OnHttpFailure()
        {
            // Arrange: force HTTP error so EnsureSuccessStatusCode throws
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwd");
            winUiMock.Setup(w => w.GetPasswordVault("Mas.Fx.Shell", "cachedSecret")).Returns("cached-value");
            var svc = CreateService(handler, winUiMock);

            // Act
            var result = await svc.GetSecretAsync("cachedSecret");

            // Assert: value comes from cache and SetPasswordVault is not called
            Assert.Equal("cached-value", result);
            winUiMock.Verify(w => w.SetPasswordVault(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void GetSecret_Sync_FallsBackToVault_OnHttpFailure()
        {
            // Arrange
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwd");
            winUiMock.Setup(w => w.GetPasswordVault("Mas.Fx.Shell", "syncSecret")).Returns("sync-cached");
            var svc = CreateService(handler, winUiMock);

            // Act
            var result = svc.GetSecret("syncSecret");

            // Assert
            Assert.Equal("sync-cached", result);
            winUiMock.Verify(w => w.SetPasswordVault(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetSecretAsync_FallsBack_Throws_WhenNoCache()
        {
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwd");
            winUiMock.Setup(w => w.GetPasswordVault("Mas.Fx.Shell", "missing")).Returns((string?)null);
            var svc = CreateService(handler, winUiMock);

            await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GetSecretAsync("missing"));
        }

        [Fact]
        public void GetSecret_Sync_FallsBack_Throws_WhenNoCache()
        {
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwd");
            winUiMock.Setup(w => w.GetPasswordVault("Mas.Fx.Shell", "missing")).Returns((string?)null);
            var svc = CreateService(handler, winUiMock);

            Assert.Throws<InvalidOperationException>(() => svc.GetSecret("missing"));
        }

        [Fact]
        public async Task GetWorkstationConfigAsync_FallsBackToLocalFile_OnHttpFailure()
        {
            // Arrange: return 500 so HTTP call fails and fallback path is used
            var json = "{\"WorkstationName\":\"WS-OFFLINE\"}";
            var handler = new TestHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwd");
            winUiMock.Setup(w => w.LoadLocalFileAsync("WorkstationConfig.json")).ReturnsAsync(json);
            var svc = CreateService(handler, winUiMock);

            // Act
            var cfg = await svc.GetWorkstationConfigAsync();

            // Assert
            Assert.Equal("WS-OFFLINE", cfg.WorkstationName);
            winUiMock.Verify(w => w.SaveLocalFile(It.IsAny<object>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
            winUiMock.Verify(w => w.LoadLocalFileAsync("WorkstationConfig.json"), Times.Once);
        }


        [Fact]
        public async Task SaveTestExecutionLogAsync_PostsMultipartWithHeaders_AndSucceeds()
        {
            // Arrange
            var handler = new TestHttpMessageHandler(req =>
            {
                // endpoint & method
                Assert.Equal(HttpMethod.Post, req.Method);
                Assert.Equal("/api/blobStorage/fileUpload", req.RequestUri!.AbsolutePath);

                // headers set by SetHeaders()
                Assert.True(req.Headers.Contains("x-mas-machine-password"));
                Assert.True(req.Headers.Contains("x-mas-machine-name"));

                // content-type is multipart/form-data
                Assert.NotNull(req.Content);
                Assert.NotNull(req.Content.Headers.ContentType);
                Assert.Equal("multipart/form-data", req.Content.Headers.ContentType!.MediaType);

                // inspect multipart payload as raw text (sufficient for unit verification)
                var body = req.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();

                // basic field presence checks
                Assert.Contains("name=MachineName", body);
                Assert.Contains(Environment.MachineName, body);
                Assert.Contains("name=TestExecutionDateTime", body); // ISO-8601 string created in method
                Assert.Contains("name=TestExecutionId", body);
                Assert.Contains("name=FileExtension", body);
                Assert.Contains("\r\n\r\ntxt\r\n", body); // value for FileExtension

                // file part checks
                Assert.Contains("name=File; filename=doesnotmatter.txt;", body);
                Assert.Contains("Content-Type: text/plain", body);

                // return success so EnsureSuccessStatusCode() passes
                return new HttpResponseMessage(HttpStatusCode.OK);
            });

            var winUiMock = new Mock<IWinUIService>();
            winUiMock.Setup(w => w.RetrieveMachinePassword()).Returns("pwdLogs");

            var svc = CreateService(handler, winUiMock);

            // Act
            await svc.SaveTestExecutionLogAsync("hello world\nline2");

            // Assert: exactly one request issued
            Assert.Single(handler.Requests);

            // Assert: confirm the password header value on the recorded request
            var req = handler.Requests[0];
            var pwdHeader = Assert.Single(req.Headers.GetValues("x-mas-machine-password"));
            Assert.Equal("pwdLogs", pwdHeader);

            // Assert: confirm machine name header has exactly one value
            Assert.Single(req.Headers.GetValues("x-mas-machine-name"));
        }
    }
}
