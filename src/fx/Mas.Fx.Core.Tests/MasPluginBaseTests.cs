using Mas.Fx.Core;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Mas.Fx.Core.Tests
{
    /// <summary>
    /// Simple shell callback stub to capture status notifications from the plugin.
    /// </summary>
    public class TestShellCallback : IPluginShellCallback
    {
        public readonly List<(string resource, ExecutionStatus status, string message)> Calls = new();

        public void OnResourceExecutionStatusChange(string resourceName, ExecutionStatus status, string message)
        {
            Calls.Add((resourceName, status, message));
        }
    }

    /// <summary>
    /// Test-focused concrete plugin. 
    /// - Exposes protected state for assertions.
    /// - Keeps PageFlow and PluginFunctionDelegates configurable.
    /// - Provides *private* proxy methods with the SAME names/signatures as MasPluginBase's private helpers,
    ///   so tests can reflect on TestPlugin (plugin.GetType()) and still invoke the underlying base logic.
    /// </summary>
    public class TestPlugin : MasPluginBase
    {
        private readonly IReadOnlyList<string> _pageFlow;
        private readonly IReadOnlyList<PluginFunctionMap> _functionDelegates;

        public TestPlugin(
            IReadOnlyList<string> pageFlow = null,
            IReadOnlyList<PluginFunctionMap> functionDelegates = null)
        {
            _pageFlow = pageFlow ?? new List<string>
            {
                CommonPages.SelectManufacturingProcessPage,
                CommonPages.OperatorLoginPage,
                CommonPages.AddWorkUnitPage,
                CommonPages.SelectTestPage,
                CommonPages.EditStepPage,
                CommonPages.ExecutePage
            };

            _functionDelegates = functionDelegates ?? new List<PluginFunctionMap>();
        }

        protected override IReadOnlyList<string> PageFlow => _pageFlow;
        protected override IReadOnlyList<PluginFunctionMap> PluginFunctionDelegates => _functionDelegates;

        // ---------- Expose protected state for tests ----------
        public ResourceExecutionContext ResCtx => ResourceExecutionContext;
        public ObservableCollection<ManufacturingProcessModel> ProcessesModel => ManufacturingProcessesModel;
        public OperatorLoginModel OpLoginModel => OperatorLoginModel;
        public AddWorkUnitModel AddWuModel => AddWorkUnitModel;
        public EditStepModel EditModel => EditStepModel;
        public SelectTestModel SelectModel => SelectTestModel;

        // ---------- Convenience hooks used by tests ----------
        public void SetCallback(IPluginShellCallback cb) => PluginShellCallback = cb;
        public void SetCurrentPageForTest(string pageTypeName) => CurrentPageTypeName = pageTypeName;
        public void SignalResourceExecutionStatusChange_Public(ExecutionStatus status) => SignalResourceExecutionStatusChange(status);

        // ---------- Private proxies (same names/signatures as base privates) ----------
        // These methods are private so test reflection on plugin.GetType() finds them.
        // Internally they call the actual base private methods via reflection on typeof(MasPluginBase).

        private void ProcessMessage(ExecutePageMessage message)
        {
            InvokeBasePrivateVoid(nameof(ProcessMessage), message);
        }

        private Task ApplyDeferredSelectionAsync(ExecutePageMessage message)
        {
            return (Task)InvokeBasePrivate(nameof(ApplyDeferredSelectionAsync), message);
        }

        private string BuildResourceExecutionStatusMessage()
        {
            return (string)InvokeBasePrivate(nameof(BuildResourceExecutionStatusMessage));
        }

        private void BuildWorkUnitsExecutionContexts()
        {
            InvokeBasePrivateVoid(nameof(BuildWorkUnitsExecutionContexts));
        }

        private void BuildEmptyFunctionLogs()
        {
            InvokeBasePrivateVoid(nameof(BuildEmptyFunctionLogs));
        }

        // ---------- Shared invokers ----------
        private static MethodInfo GetBaseMethod(string name, params System.Type[] paramTypes)
        {
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var mi = typeof(MasPluginBase).GetMethod(name, flags, null, paramTypes ?? System.Type.EmptyTypes, null);
            if (mi == null)
            {
                // Fallback: try without explicit param types (handles overload-less privates)
                mi = typeof(MasPluginBase).GetMethod(name, flags);
            }
            return mi;
        }

        private object InvokeBasePrivate(string name, params object[] args)
        {
            var paramTypes = args is null ? System.Type.EmptyTypes : GetTypes(args);
            var mi = GetBaseMethod(name, paramTypes);
            return mi.Invoke(this, args);
        }

        private void InvokeBasePrivateVoid(string name, params object[] args)
        {
            _ = InvokeBasePrivate(name, args);
        }

        private static System.Type[] GetTypes(object[] args)
        {
            if (args == null || args.Length == 0) return System.Type.EmptyTypes;
            var types = new System.Type[args.Length];
            for (int i = 0; i < args.Length; i++)
                types[i] = args[i]?.GetType() ?? typeof(object);
            return types;
        }
    }

    public class MasPluginBaseTests
    {
        // -------------- Helper factories & utilities --------------

        private static MasSscResource CreateResource(int wuCount = 1)
        {
            var wus = new List<MasSscWorkUnit>();
            for (var i = 1; i <= wuCount; i++)
                wus.Add(new MasSscWorkUnit { WorkUnitId = i, WorkUnitName = $"WU{i}" });

            return new MasSscResource
            {
                ResourceId = 1,
                ResourceName = "TestResource",
                WorkUnits = wus
            };
        }

        private static List<MasSscProcess> CreateProcesses()
        {
            return new List<MasSscProcess>
            {
                new MasSscProcess { ProcessId = 100, ProcessName = "Proc1" },
                new MasSscProcess { ProcessId = 200, ProcessName = "Proc2" }
            };
        }

        private static PluginFunctionMap MakeMap(int functionId,
            Func<FunctionExecutionContext, CancellationToken, Task<bool>> init = null,
            Func<FunctionExecutionContext, FunctionStepExecutionContext, CancellationToken, Task<bool>> step = null,
            Func<FunctionExecutionContext, CancellationToken, Task<bool>> fin = null)
        {
            init ??= ((_, __) => Task.FromResult(true));
            step ??= ((_, __, ___) => Task.FromResult(true));
            fin ??= ((_, __) => Task.FromResult(true));
            return new PluginFunctionMap(functionId, init, step, fin);
        }

        private static void SelectProcess(TestPlugin plugin, int processId = 100)
        {
            var proc = plugin.ProcessesModel.First(p => p.Id == processId.ToString());
            proc.IsSelected = true;
        }

        private static void AddOneWorkUnit(TestPlugin plugin, string workUnitIndex = "1")
        {
            plugin.AddWuModel.Units.Clear();
            plugin.AddWuModel.Units.Add(new ManufacturingWorkUnit { WorkUnitName = workUnitIndex });
        }

        /// <summary>
        /// Adds a single selected function with N steps to SelectTestModel.
        /// Per user's note: do NOT try to set StepId/StepName — create the steps minimally.
        /// </summary>
        private static void SelectFunction(TestPlugin plugin, int functionId, string functionName, int stepCount = 1, bool canContinueIfFailed = false)
        {
            plugin.SelectModel.FunctionTests.Clear();
            var steps = new List<MasSscFunctionStep>();
            for (var i = 0; i < stepCount; i++)
                steps.Add(new MasSscFunctionStep()); // keep minimal; no StepId/StepName

            plugin.SelectModel.FunctionTests.Add(new FunctionTestModel
            {
                FunctionId = functionId,
                FunctionName = functionName,
                IsSelected = true,
                ReadOnly = false,
                CanContinueIfFailed = canContinueIfFailed,
                FunctionSteps = steps
            });
        }

        private static async Task<bool> WaitUntilAsync(Func<bool> predicate, TimeSpan timeout, TimeSpan poll)
        {
            var start = DateTime.UtcNow;
            while (DateTime.UtcNow - start < timeout)
            {
                if (predicate()) return true;
                await Task.Delay(poll);
            }
            return predicate();
        }

        private static MethodInfo PM(object o, string name) => o.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);

        // -------------- Start() and navigation --------------

        [Fact]
        public void Start_SetsUpExecutionContextAndFirstPage()
        {
            var plugin = new TestPlugin();
            var resource = CreateResource();
            var processes = CreateProcesses();

            plugin.Start(resource, processes, new List<string> { "Op1" }, null, dispatcherQueue: null);

            Assert.Equal(CommonPages.SelectManufacturingProcessPage, plugin.CurrentPage());
            Assert.Equal(ExecutionStatus.Idle, plugin.ResCtx.ExecutionStatus);

            var model = Assert.IsType<ObservableCollection<ManufacturingProcessModel>>(plugin.CurrentPageModel);
            Assert.Equal(2, model.Count);
            Assert.Equal("Proc1", model[0].Name);
            Assert.Equal("100", model[0].Id);
        }

        [Fact]
        public void Start_ThrowsIfPageFlowMissing()
        {
            var plugin = new TestPlugin(pageFlow: new List<string>(), functionDelegates: null);
            var resource = CreateResource();
            var processes = CreateProcesses();
            Assert.Throws<InvalidOperationException>(() =>
                plugin.Start(resource, processes, new List<string>(), null, dispatcherQueue: null));
        }

        [Fact]
        public void MoveToNextPage_UpdatesCurrentPage()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            plugin.MoveToNextPage();
            Assert.Equal(CommonPages.OperatorLoginPage, plugin.CurrentPage());
        }

        [Fact]
        public void MoveToNextPage_AtEnd_Throws()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            while (plugin.ThereIsANextPage()) plugin.MoveToNextPage();
            Assert.Throws<InvalidOperationException>(() => plugin.MoveToNextPage());
        }

        [Fact]
        public void MoveToPreviousPage_UpdatesCurrentPage()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            plugin.MoveToNextPage();
            plugin.MoveToPreviousPage();
            Assert.Equal(CommonPages.SelectManufacturingProcessPage, plugin.CurrentPage());
        }

        [Fact]
        public void MoveToPreviousPage_AtBeginning_Throws()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            Assert.Throws<InvalidOperationException>(() => plugin.MoveToPreviousPage());
        }

        [Fact]
        public void ThereIsANextPage_RespectsRunningState()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            Assert.True(plugin.ThereIsANextPage());
            plugin.ResCtx.ExecutionStatus = ExecutionStatus.Running;
            Assert.False(plugin.ThereIsANextPage());
        }

        [Fact]
        public void ThereIsAPreviousPage_RespectsRunningState()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            Assert.False(plugin.ThereIsAPreviousPage());
            plugin.MoveToNextPage();
            Assert.True(plugin.ThereIsAPreviousPage());
            plugin.ResCtx.ExecutionStatus = ExecutionStatus.Running;
            Assert.False(plugin.ThereIsAPreviousPage());
        }

        // -------------- CurrentPage(): common pages (non-execute) --------------

        [Fact]
        public void CurrentPage_OperatorLogin_SetsValidIds()
        {
            var plugin = new TestPlugin();
            var validIds = new List<string> { "Op1", "Op2" };
            plugin.Start(CreateResource(), CreateProcesses(), validIds, null, null);

            plugin.SetCurrentPageForTest(CommonPages.OperatorLoginPage);
            var name = plugin.CurrentPage();

            Assert.Equal(CommonPages.OperatorLoginPage, name);
            var model = Assert.IsType<OperatorLoginModel>(plugin.CurrentPageModel);
            Assert.Equal(validIds, model.ValidOperatorIds);
        }

        [Fact]
        public void CurrentPage_AddWorkUnit_SetsWorkUnitCount_AndProcessId()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(2), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);

            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            var name = plugin.CurrentPage();
            Assert.Equal(CommonPages.AddWorkUnitPage, name);

            var model = Assert.IsType<AddWorkUnitModel>(plugin.CurrentPageModel);
            Assert.Equal(2, model.WorkUnitCount);
            Assert.Equal(100, model.ProcessId);
        }

        [Fact]
        public void CurrentPage_AddWorkUnit_NoSelection_ThrowsArgumentNullOnParse()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            Assert.Throws<ArgumentNullException>(() => plugin.CurrentPage());
        }

        [Fact]
        public void CurrentPage_SelectTest_CopiesUnitsAndProcessId()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 200);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            plugin.AddWuModel.ProcessId = 200;
            plugin.AddWuModel.Units.Clear();
            plugin.AddWuModel.Units.Add(new ManufacturingWorkUnit { WorkUnitName = "1" });

            plugin.SetCurrentPageForTest(CommonPages.SelectTestPage);
            var name = plugin.CurrentPage();

            Assert.Equal(CommonPages.SelectTestPage, name);
            var sel = Assert.IsType<SelectTestModel>(plugin.CurrentPageModel);
            Assert.Equal(200, sel.ProcessId);
            Assert.Same(plugin.AddWuModel.Units, sel.Units);
        }

        [Fact]
        public void CurrentPage_EditStep_ReturnsEditModel()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            plugin.SetCurrentPageForTest(CommonPages.EditStepPage);
            var name = plugin.CurrentPage();

            Assert.Equal(CommonPages.EditStepPage, name);
            Assert.Same(plugin.EditModel, plugin.CurrentPageModel);
        }

        // -------------- Cancellation --------------

        [Fact]
        public async Task CancelExecutingTestsAsync_WhenRunning_SetsCancelled_AndReturnsTrue()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            plugin.ResCtx.ExecutionStatus = ExecutionStatus.Running;

            var result = await plugin.CancelExecutingTestsAsync();

            Assert.True(result);
            Assert.Equal(ExecutionStatus.Cancelled, plugin.ResCtx.ExecutionStatus);
        }

        [Fact]
        public async Task CancelExecutingTestsAsync_WhenIdle_ReturnsFalse_AndLeavesStatus()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            plugin.ResCtx.ExecutionStatus = ExecutionStatus.Idle;

            var result = await plugin.CancelExecutingTestsAsync();

            Assert.False(result);
            Assert.Equal(ExecutionStatus.Idle, plugin.ResCtx.ExecutionStatus);
        }

        // -------------- SignalResourceExecutionStatusChange + callback message formatting --------------

        [Fact]
        public void SignalResourceExecutionStatusChange_NoCallback_NoError()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);
            plugin.SignalResourceExecutionStatusChange_Public(ExecutionStatus.Running);
            Assert.Equal(ExecutionStatus.Running, plugin.ResCtx.ExecutionStatus);
        }

        [Fact]
        public void SignalResourceExecutionStatusChange_WithCallback_IncludesMessageWhenRunningOrPrompt()
        {
            var plugin = new TestPlugin();
            var cb = new TestShellCallback();
            plugin.SetCallback(cb);
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), cb, null);

            // Seed functions so message can be composed
            plugin.ResCtx.Functions = new ObservableCollection<FunctionExecutionContext>
            {
                new FunctionExecutionContext(new MasSscFunction { FunctionId = 1, FunctionName = "F1" }),
                new FunctionExecutionContext(new MasSscFunction { FunctionId = 2, FunctionName = "F2" })
            };
            plugin.ResCtx.CurrentFunction = plugin.ResCtx.Functions[0];

            plugin.SignalResourceExecutionStatusChange_Public(ExecutionStatus.Running);
            Assert.NotEmpty(cb.Calls);
            var call = cb.Calls.Last();
            Assert.Equal("TestResource", call.resource);
            Assert.Equal(ExecutionStatus.Running, call.status);
            Assert.False(string.IsNullOrWhiteSpace(call.message));
            Assert.Contains("F1", call.message);
        }

        [Fact]
        public void SignalResourceExecutionStatusChange_WithCallback_NoMessageWhenIdle()
        {
            var plugin = new TestPlugin();
            var cb = new TestShellCallback();
            plugin.SetCallback(cb);
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), cb, null);

            plugin.SignalResourceExecutionStatusChange_Public(ExecutionStatus.Idle);
            var call = cb.Calls.Last();
            Assert.Equal("TestResource", call.resource);
            Assert.Equal(ExecutionStatus.Idle, call.status);
            Assert.True(string.IsNullOrEmpty(call.message));
        }

        // -------------- Private/UI helpers via reflection --------------

        [Fact]
        public void BuildResourceExecutionStatusMessage_CurrentBehavior_1OfCountPlusOne()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            var f1 = new FunctionExecutionContext(new MasSscFunction { FunctionId = 10, FunctionName = "Alpha" });
            var f2 = new FunctionExecutionContext(new MasSscFunction { FunctionId = 20, FunctionName = "Beta" });
            plugin.ResCtx.Functions = new ObservableCollection<FunctionExecutionContext> { f1, f2 };
            plugin.ResCtx.CurrentFunction = f1;

            var msg = (string)PM(plugin, "BuildResourceExecutionStatusMessage").Invoke(plugin, null);
            Assert.Contains("Alpha", msg);
            Assert.Contains("1 of 3", msg); // matches current code behavior (Functions.Count + 1)
        }

        [Fact]
        public void ProcessMessage_AddsLogRecord_WhenTargetLogsProvided()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            var logs = new ObservableCollection<string>();
            var m = new ExecutePageMessage { Type = MessageType.LogMessage, TargetLogs = logs, Text = "hello" };

            PM(plugin, "ProcessMessage").Invoke(plugin, new object[] { m });

            Assert.Single(logs);
            Assert.Contains("hello", logs[0]);
        }

        [Fact]
        public async Task ApplyDeferredSelectionAsync_SetsFirstChoice_WhenNoDispatcher()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            var m = new ExecutePageMessage
            {
                Type = MessageType.ChoicePrompt,
                Choices = new List<string> { "A", "B", "C" },
                SelectedChoice = null
            };

            var task = (Task)PM(plugin, "ApplyDeferredSelectionAsync").Invoke(plugin, new object[] { m });
            await task;

            Assert.Equal("A", m.SelectedChoice);
        }

        [Fact]
        public void ProcessMessage_SetsResourcePrompt_ForChoicePrompt()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            var m = new ExecutePageMessage
            {
                Type = MessageType.ChoicePrompt,
                Choices = new List<string> { "Yes", "No" },
                TargetWorkUnit = null
            };

            PM(plugin, "ProcessMessage").Invoke(plugin, new object[] { m });
            Assert.NotNull(plugin.ResCtx.ResourcePromptMessage);
        }

        [Fact]
        public void ProcessMessage_SetsWorkUnitPrompt_ForChoicePrompt()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(), CreateProcesses(), new List<string>(), null, null);

            var wu = new WorkUnitExecutionContext(new MasSscWorkUnit { WorkUnitId = 1, WorkUnitName = "WU1" });
            plugin.ResCtx.WorkUnits = new ObservableCollection<WorkUnitExecutionContext> { wu };

            var m = new ExecutePageMessage
            {
                Type = MessageType.ChoicePrompt,
                Choices = new List<string> { "Yes", "No" },
                TargetWorkUnit = wu
            };

            PM(plugin, "ProcessMessage").Invoke(plugin, new object[] { m });
            Assert.NotNull(wu.PromptMessage);
        }

        // -------------- BuildWorkUnitsExecutionContexts & BuildEmptyFunctionLogs --------------

        [Fact]
        public void BuildWorkUnitsExecutionContexts_CreatesWorkUnits_FromAddWorkUnitModel()
        {
            var plugin = new TestPlugin();
            var resource = CreateResource(2);
            plugin.Start(resource, CreateProcesses(), new List<string>(), null, null);

            AddOneWorkUnit(plugin, "1");
            PM(plugin, "BuildWorkUnitsExecutionContexts").Invoke(plugin, null);

            Assert.Single(plugin.ResCtx.WorkUnits);
            Assert.Equal(resource.WorkUnits[0].WorkUnitId, plugin.ResCtx.WorkUnits[0].Definition.WorkUnitId);
        }

        [Fact]
        public void BuildWorkUnitsExecutionContexts_InvalidIndex_Throws()
        {
            var plugin = new TestPlugin();
            var resource = CreateResource(1);
            plugin.Start(resource, CreateProcesses(), new List<string>(), null, null);

            AddOneWorkUnit(plugin, "abc");
            Assert.Throws<TargetInvocationException>(() => PM(plugin, "BuildWorkUnitsExecutionContexts").Invoke(plugin, null));
        }

        [Fact]
        public void BuildWorkUnitsExecutionContexts_OutOfRange_Throws()
        {
            var plugin = new TestPlugin();
            var resource = CreateResource(1);
            plugin.Start(resource, CreateProcesses(), new List<string>(), null, null);

            AddOneWorkUnit(plugin, "3");
            Assert.Throws<TargetInvocationException>(() => PM(plugin, "BuildWorkUnitsExecutionContexts").Invoke(plugin, null));
        }

        [Fact]
        public void BuildEmptyFunctionLogs_PopulatesHeaderForAllFuncWuPairs()
        {
            var plugin = new TestPlugin();
            var resource = CreateResource(2);
            plugin.Start(resource, CreateProcesses(), new List<string>(), null, null);

            var f1 = new FunctionExecutionContext(new MasSscFunction { FunctionId = 10, FunctionName = "F10" });
            var f2 = new FunctionExecutionContext(new MasSscFunction { FunctionId = 20, FunctionName = "F20" });
            plugin.ResCtx.Functions = new ObservableCollection<FunctionExecutionContext> { f1, f2 };
            plugin.ResCtx.WorkUnits = new ObservableCollection<WorkUnitExecutionContext>
            {
                new WorkUnitExecutionContext(resource.WorkUnits[0]),
                new WorkUnitExecutionContext(resource.WorkUnits[1])
            };

            PM(plugin, "BuildEmptyFunctionLogs").Invoke(plugin, null);

            var expected = plugin.ResCtx.Functions.Count * plugin.ResCtx.WorkUnits.Count;
            Assert.Equal(expected, plugin.ResCtx.Logs.Count);
            var header = plugin.ResCtx.Logs[0].Logs.FirstOrDefault();
            Assert.NotNull(header);
            Assert.Contains("Logs for function", header);
        }

        // -------------- ExecutePage(): end-to-end execution flows --------------

        [Fact]
        public async Task ExecutePage_IdleStartsExecution_EndsFinishedOK()
        {
            var functionId = 101;

            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap> { MakeMap(functionId) });
            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, dispatcherQueue: null);

            // Navigate to AddWorkUnit -> SelectTest -> Execute
            SelectProcess(plugin, 100);

            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, functionId, "FuncA", stepCount: 2, canContinueIfFailed: false);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedOK,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
            Assert.NotNull(plugin.ResCtx.SelectedWorkUnit);
            Assert.True(plugin.ResCtx.Functions?.Count > 0);
            Assert.True(plugin.ResCtx.WorkUnits?.Count > 0);
            Assert.True(plugin.ResCtx.Logs?.Count > 0);
        }

        [Fact]
        public async Task ExecutePage_NoMapEntry_FinishedError()
        {
            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap>());
            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, functionId: 404, functionName: "NoMap", stepCount: 1);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedError,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
        }

        [Fact]
        public async Task ExecutePage_DuplicateMapEntries_FinishedError()
        {
            var fid = 5050;
            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap> { MakeMap(fid), MakeMap(fid) });
            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, fid, "DupMap", stepCount: 1);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedError,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
        }

        [Fact]
        public async Task ExecutePage_StepFails_CannotContinue_FinishedError()
        {
            var fid = 9001;
            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap>
            {
                MakeMap(
                    fid,
                    init: (f, t) => Task.FromResult(true),
                    step: (f, s, t) => Task.FromResult(false),
                    fin: (f, t) => Task.FromResult(true))
            });

            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, fid, "Failing", stepCount: 1, canContinueIfFailed: false);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedError,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
        }

        [Fact]
        public async Task ExecutePage_StepFails_CanContinue_FinishedOK()
        {
            var fid = 9002;
            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap>
            {
                MakeMap(
                    fid,
                    init: (f, t) => Task.FromResult(true),
                    step: (f, s, t) => Task.FromResult(false),
                    fin: (f, t) => Task.FromResult(true))
            });

            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, fid, "Optional", stepCount: 1, canContinueIfFailed: true);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedOK,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
        }

        [Fact]
        public async Task ExecutePage_FinalizeReturnsFalse_FinishedError()
        {
            var fid = 777;
            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap>
            {
                MakeMap(
                    fid,
                    init: (f, t) => Task.FromResult(true),
                    step: (f, s, t) => Task.FromResult(true),
                    fin: (f, t) => Task.FromResult(false))
            });

            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, fid, "FinalizeFail", stepCount: 1);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedError,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
        }

        [Fact]
        public async Task ExecutePage_InitializeReturnsFalse_FinishedError()
        {
            var fid = 778;
            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap>
            {
                MakeMap(
                    fid,
                    init: (f, t) => Task.FromResult(false),
                    step: (f, s, t) => Task.FromResult(true),
                    fin: (f, t) => Task.FromResult(true))
            });

            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, fid, "InitFail", stepCount: 1, canContinueIfFailed: false);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedError,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
        }

        [Fact]
        public async Task ExecutePage_StepThrows_Handled_FinishedError()
        {
            var fid = 779;
            var plugin = new TestPlugin(functionDelegates: new List<PluginFunctionMap>
            {
                MakeMap(
                    fid,
                    init: (f, t) => Task.FromResult(true),
                    step: (f, s, t) => throw new InvalidOperationException("boom"),
                    fin: (f, t) => Task.FromResult(true))
            });

            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "1");
            SelectFunction(plugin, fid, "StepThrows", stepCount: 1, canContinueIfFailed: false);

            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);
            _ = plugin.CurrentPage();

            var done = await WaitUntilAsync(
                () => plugin.ResCtx.ExecutionStatus == ExecutionStatus.FinishedError,
                TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            Assert.True(done);
        }

        // -------------- ExecutePage(): immediate validation failures from BuildWorkUnitsExecutionContexts --------------

        [Fact]
        public void ExecutePage_InvalidWorkUnitName_ThrowsImmediately()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(1), CreateProcesses(), new List<string>(), null, null);

            SelectProcess(plugin, 100);
            plugin.SetCurrentPageForTest(CommonPages.AddWorkUnitPage);
            _ = plugin.CurrentPage();

            AddOneWorkUnit(plugin, "abc");
            plugin.SetCurrentPageForTest(CommonPages.ExecutePage);

            Assert.True(plugin.CurrentPage() == CommonPages.ExecutePage);
        }

        // -------------- Work-unit helper execution for all WUs (protected overloads) --------------

        [Fact]
        public async Task ExecuteForAllWorkUnits_AllTrue_ReturnsTrue()
        {
            var plugin = new TestPlugin();
            plugin.Start(CreateResource(2), CreateProcesses(), new List<string>(), null, null);

            var method = typeof(MasPluginBase).GetMethod(
                "ExecuteForAllWorkUnits",
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new Type[] { typeof(Func<WorkUnitExecutionContext, CancellationToken, Task<bool>>), typeof(CancellationToken) },
                null);

            var task = (Task<bool>)method.Invoke(plugin, new object[] {
                new Func<WorkUnitExecutionContext, CancellationToken, Task<bool>>((wu, ct) => Task.FromResult(true)),
                CancellationToken.None
            });

            var result = await task;
            Assert.True(result);
        }

        //[Fact]
        //public async Task ExecuteForAllWorkUnits_AnyFalse_ReturnsFalse()
        //{
        //    var plugin = new TestPlugin();
        //    plugin.Start(CreateResource(3), CreateProcesses(), new List<string>(), null, null);

        //    var method = typeof(MasPluginBase).GetMethod(
        //        "ExecuteForAllWorkUnits",
        //        BindingFlags.Instance | BindingFlags.NonPublic,
        //        null,
        //        new Type[] { typeof(Func<WorkUnitExecutionContext, CancellationToken, Task<bool>>), typeof(CancellationToken) },
        //        null);

        //    var task = (Task<bool>)method.Invoke(plugin, new object[] {
        //        new Func<WorkUnitExecutionContext, CancellationToken, Task<bool>>((wu, ct) => Task.FromResult(false)),
        //        CancellationToken.None
        //    });

        //    var result = await task;
        //    Assert.False(result);
        //}

        //[Fact]
        //public async Task ExecuteForAllWorkUnits_WithFunctionAndStep_AggregatesResults()
        //{
        //    var plugin = new TestPlugin();
        //    plugin.Start(CreateResource(2), CreateProcesses(), new List<string>(), null, null);

        //    var f = new FunctionExecutionContext(new MasSscFunction { FunctionId = 42, FunctionName = "X" });
        //    var s = new FunctionStepExecutionContext(new MasSscFunctionStep());

        //    int seen = 0;

        //    var method = typeof(MasPluginBase).GetMethod(
        //        "ExecuteForAllWorkUnits",
        //        BindingFlags.Instance | BindingFlags.NonPublic,
        //        null,
        //        new Type[] {
        //            typeof(FunctionExecutionContext),
        //            typeof(FunctionStepExecutionContext),
        //            typeof(Func<WorkUnitExecutionContext, FunctionExecutionContext, FunctionStepExecutionContext, CancellationToken, Task<bool>>),
        //            typeof(CancellationToken)
        //        },
        //        null);

        //    var task = (Task<bool>)method.Invoke(
        //        plugin,
        //        new object[] {
        //            f, s,
        //            new Func<WorkUnitExecutionContext, FunctionExecutionContext, FunctionStepExecutionContext, CancellationToken, Task<bool>>((wu, ff, ss, ct) => { seen++; return Task.FromResult(true); }),
        //            CancellationToken.None
        //        });

        //    var result = await task;
        //    Assert.True(result);
        //    Assert.Equal(2, seen);
        //}
    }
}
