using Mas.Fx.Core;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Mas.Plugin.SscEaDiagnostics.Models;
using Mas.Plugin.SscEaDiagnostics.Views;
using Moq;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Mas.Plugin.SscEaDiagnostics.Tests
{
    public class SscEaDiagnosticsPluginTests
    {
        private readonly SscEaDiagnosticsPlugin _plugin;

        public SscEaDiagnosticsPluginTests()
        {
            _plugin = new SscEaDiagnosticsPlugin();

            var resource = new MasSscResource
            {
                ResourceId = 1,
                ResourceName = "TestResource"
            };

            var processes = new List<MasSscProcess>
            {
                new MasSscProcess { ProcessId = 100, ProcessName = "Proc1" }
            };

            var validOperatorIds = new List<string> { "operator-123" };

            var shellCallbackMock = new Mock<IPluginShellCallback>();

            // get the plugin into a testable state

            _plugin.Start(resource, processes, validOperatorIds, shellCallbackMock.Object, null);

            var method = typeof(MasPluginBase)
                .GetMethod("StartTestExecution", BindingFlags.NonPublic | BindingFlags.Instance);

            method?.Invoke(_plugin, null);

        }

        [Fact]
        public void PageFlow_ShouldContainCommonAndCustomPages()
        {
            var pageFlow = typeof(SscEaDiagnosticsPlugin)
                .GetProperty("PageFlow", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .GetValue(_plugin) as IReadOnlyList<string>;

            Assert.Contains(CommonPages.OperatorLoginPage, pageFlow);
            Assert.Contains(CommonPages.ExecutePage, pageFlow);
            Assert.Contains(typeof(ShowSelectionsPage).FullName, pageFlow);
        }

        [Fact]
        public void PluginFunctionDelegates_ShouldContainExpectedIds()
        {
            var property = typeof(MasPluginBase)
                .GetProperty("PluginFunctionDelegates",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);

            var delegates = (IReadOnlyList<PluginFunctionMap>)property.GetValue(_plugin);

            var ids = delegates.Select(d => d.FunctionId).ToList();

            Assert.Contains(712, ids);
            Assert.Contains(710, ids);
            Assert.Contains(1712, ids);
            Assert.Contains(11713, ids);
        }

        [Fact]
        public async Task WorkUnitInformation_ExecuteStep_ShouldReturnTrue()
        {
            var function = new FunctionExecutionContext(new MasSscFunction { FunctionId = 712, FunctionName = "WorkUnit Info" });
            var step = new FunctionStepExecutionContext(new MasSscFunctionStep { FunctionId = 712 });

            var method = typeof(SscEaDiagnosticsPlugin).GetMethod("WorkUnitInformation_ExecuteStep",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var result = await (Task<bool>)method.Invoke(_plugin, new object[] { function, step, CancellationToken.None });

            Assert.True(result);
        }

        [Fact]
        public async Task Fake1600WorkUnitInfo_ExecuteStep_ShouldReturnTrue()
        {
            var function = new FunctionExecutionContext(new MasSscFunction { FunctionId = 1712, FunctionName = "Fake 1600" });
            var step = new FunctionStepExecutionContext(new MasSscFunctionStep { FunctionId = 1712 });

            var method = typeof(SscEaDiagnosticsPlugin).GetMethod("Fake1600WorkUnitInfo_ExecuteStep",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var result = await (Task<bool>)method.Invoke(_plugin, new object[] { function, step, CancellationToken.None });

            Assert.True(result);
        }

        [Fact]
        public void CurrentPage_ShouldReturnCustomPage_WhenShowSelectionsPageIsActive()
        {
            var currentPageTypeNameField = typeof(MasPluginBase)
                .GetField("CurrentPageTypeName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            currentPageTypeNameField.SetValue(_plugin, typeof(ShowSelectionsPage).FullName);

            var page = _plugin.CurrentPage();

            Assert.Equal(typeof(ShowSelectionsPage).FullName, page);
            Assert.IsType<ShowSelectionsModel>(_plugin.CurrentPageModel);
        }
    }
}
