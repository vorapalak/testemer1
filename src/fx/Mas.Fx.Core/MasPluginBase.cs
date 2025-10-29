using Mas.Common.Core.Extensions;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Mas.Fx.Core
{
    public abstract class MasPluginBase : IMasPlugin
    {
        private readonly CancellationTokenSource _cancellationTokenSource = new();

        protected string CurrentPageTypeName;

        // models used by the common pages
        protected ObservableCollection<ManufacturingProcessModel> ManufacturingProcessesModel;
        protected OperatorLoginModel OperatorLoginModel = new();
        protected AddWorkUnitModel AddWorkUnitModel = new();
        protected EditStepModel EditStepModel = new();
        protected ResourceExecutionContext ResourceExecutionContext;
        protected SelectTestModel SelectTestModel = new();

        // we don't have the common page for this yet, but eventually the plugin will tell the shell to show it, and we will expect the response to end up here
        protected MasSscInitResourceFunctionsResponse ResourceFunctions = new();

        // data we were initialized with
        protected List<MasSscProcess> AllProcesses;
        protected List<string> ValidOperatorIds;
        protected IPluginShellCallback PluginShellCallback;

        // the order of pages to be shown by this plugin (will be specified by the actual plugin)
        protected abstract IReadOnlyList<string> PageFlow { get; }

        // the list of functions supported by the plugin, with pointers to their code (will be populated by the plugin)
        protected virtual IReadOnlyList<PluginFunctionMap> PluginFunctionDelegates{ get; set; }

        // the generic object we will populate with the model when we ask the shell to show a common page. the shell will know what actual type to expect based
        // on what common page was requested
        public object CurrentPageModel { get; set; }

        public void Start(MasSscResource resource, List<MasSscProcess> processes, List<string> validOperatorIds, IPluginShellCallback pluginShellCallback, DispatcherQueue dispatcherQueue)
        {
            // save the info about our instance of the plugin
            ResourceExecutionContext = CreateResourceExecutionContext(resource, dispatcherQueue);
            AllProcesses = processes;
            ValidOperatorIds = validOperatorIds;
            PluginShellCallback = pluginShellCallback;

            // populate the processes model based on what is defined for this workstation in SSC
            ManufacturingProcessesModel = new ObservableCollection<ManufacturingProcessModel>();
            foreach (var p in AllProcesses)
                ManufacturingProcessesModel.Add(new ManufacturingProcessModel() { Id = p.ProcessId.ToString(), Name = p.ProcessName, IsEnabled = true });

            // set up to show our first page
            CurrentPageTypeName = PageFlow?.FirstOrDefault() ?? throw new InvalidOperationException("Internal error - plugin's PageFlow is not defined.");

            // tell the shell we are idle
            SignalResourceExecutionStatusChange(ExecutionStatus.Idle);
        }

        #region Page and Model Handling

        public virtual string CurrentPage()
        {
            // if we are showing a common page that is implemented by the shell, provide the model the shell will push into it

            if (CurrentPageTypeName == CommonPages.SelectManufacturingProcessPage)
                CurrentPageModel = ManufacturingProcessesModel;

            if (CurrentPageTypeName == CommonPages.OperatorLoginPage)
            {
                OperatorLoginModel.ValidOperatorIds = ValidOperatorIds;
                CurrentPageModel = OperatorLoginModel;
            }

            if (CurrentPageTypeName == CommonPages.AddWorkUnitPage)
            {
                AddWorkUnitModel.WorkUnitCount = ResourceExecutionContext.Definition.WorkUnits.Count;
                var selectedProcess = ManufacturingProcessesModel.FirstOrDefault(x => x.IsSelected);
                AddWorkUnitModel.ProcessId = int.Parse(selectedProcess != null ? selectedProcess.Id : null);
                CurrentPageModel = AddWorkUnitModel;
            }

            if (CurrentPageTypeName == CommonPages.SelectTestPage)
            {
                SelectTestModel.ProcessId = AddWorkUnitModel.ProcessId;
                SelectTestModel.Units = AddWorkUnitModel.Units;
                CurrentPageModel = SelectTestModel;
            }

            if (CurrentPageTypeName == CommonPages.EditStepPage)
            {
                EditStepModel.FunctionTests = SelectTestModel.FunctionTests.Where(x=>x.IsSelected).ToList();
                CurrentPageModel = EditStepModel;
            }

            // eventually handle these
            //CommonPages.SelectStepsToExecute

            if (CurrentPageTypeName == CommonPages.ExecutePage)
            {
                // if we have landed on the CommonPages.ExecutePage and the resource execution context is idle, start executing!
                if (ResourceExecutionContext.ExecutionStatus == ExecutionStatus.Idle)
                    StartTestExecution();

                CurrentPageModel = ResourceExecutionContext;
            }

            return CurrentPageTypeName;
        }

        // required by IMasPlugin interface - empty default implementation
        public virtual void SetCurrentPageModel(Page page) { }



        public virtual void MoveToNextPage()
        {
            var index = PageFlow.ToList().IndexOf(CurrentPageTypeName);

            if (index == -1 || index == PageFlow.Count - 1)
                throw new InvalidOperationException($"Unexpected or final page: {CurrentPageTypeName}. Cannot move to next page.");

            CurrentPageTypeName = PageFlow[index + 1];
        }

        public virtual void MoveToPreviousPage()
        {
            var index = PageFlow.ToList().IndexOf(CurrentPageTypeName);

            if (index <= 0)
                throw new InvalidOperationException($"Unexpected or first page: {CurrentPageTypeName}. Cannot move to previous page.");

            CurrentPageTypeName = PageFlow[index - 1];
        }
        
        public virtual bool ThereIsANextPage()
        {
            if (ResourceExecutionContext.ExecutionStatus == ExecutionStatus.Running)
                return false;

            return CurrentPageTypeName != PageFlow[^1];
        }
        
        public virtual bool ThereIsAPreviousPage()
        {
            if (ResourceExecutionContext.ExecutionStatus == ExecutionStatus.Running)
                return false;

            return CurrentPageTypeName != PageFlow[0];
        }

        #endregion

        #region Test Execution

        private async Task StartTestExecution()
        {
            // initialize the ResourceExecutionContext for this run
            BuildFunctionsExecutionContexts();
            BuildWorkUnitsExecutionContexts();
            BuildEmptyFunctionLogs();

            // select the first WU
            ResourceExecutionContext.SelectedWorkUnit = ResourceExecutionContext.WorkUnits[0];

            // set up a background thread to consume from the UIMessage channel
            _ = Task.Run(async () =>
            {
                try
                {
                    var reader = ResourceExecutionContext.Channel.Reader;

                    await foreach (var message in reader.ReadAllAsync(_cancellationTokenSource.Token))
                    {
                        if (ResourceExecutionContext.DispatcherQueue != null)
                            ResourceExecutionContext.DispatcherQueue.TryEnqueue(() => ProcessMessage(message));
                        else
                            ProcessMessage(message);
                    }

                }
                catch (OperationCanceledException)
                {
                    ResourceExecutionContext.ExecutionStatus = ExecutionStatus.Cancelled;
                }
            }, _cancellationTokenSource.Token);

            // start the resource task as a background thread - this is what kicks off actual test execution!
            _ = Task.Run(async () => await ExecuteAllFunctions(_cancellationTokenSource.Token));
        }

        private async Task ExecuteAllFunctions (CancellationToken token)
        {
            bool ok;

            try
            {
                // note the fact that we are starting execution
                ResourceExecutionContext.ExecutionStatus = ExecutionStatus.Running;
                SignalResourceExecutionStatusChange(ResourceExecutionContext.ExecutionStatus);

                // perform test initializion work
                await InitializeTestAsync(token);

                // assume we will get through all the functions successfully
                var overallStatus = ExecutionStatus.FinishedOK;

                // loop through all the functions...
                foreach (var function in ResourceExecutionContext.Functions)
                {
                    // signal that this function is executing
                    SignalFunctionExecutionStatusChange(function, ExecutionStatus.Running);

                    // actually run the function
                    ok = await ExecuteFunctionAsync(function, token);

                    // evaluate the result
                    SignalFunctionExecutionStatusChange(function, (ok) ? ExecutionStatus.FinishedOK : ExecutionStatus.FinishedError);

                    if (ok != true)
                    {
                        if (function.Definition.CanContinueIfFailed == false)
                        {
                            await WriteResourceLogMessageAsync($"Function execution is stopping because required function {function.Definition.FunctionName} did not complete successfully.");
                            overallStatus = ExecutionStatus.FinishedError;
                            break;
                        }
                        else
                        {
                            await WriteResourceLogMessageAsync($"Optional function {function.Definition.FunctionName} did not complete successfully. Execution will continue.");
                        }
                    }
                }

                // perform overall test finalization work
                await FinalizeTestAsync(token);

                // note the fact that we are done execution
                ResourceExecutionContext.ExecutionStatus = overallStatus;
                SignalResourceExecutionStatusChange(ResourceExecutionContext.ExecutionStatus);
            }
            catch (Exception ex)
            {
                await WriteResourceLogMessageAsync($"Unexpected exception encountered. Execution is stopping. Exception is:");
                await WriteResourceLogMessageAsync($"{ex.ToString()}");
                ResourceExecutionContext.ExecutionStatus = ExecutionStatus.FinishedError;
                SignalFunctionExecutionStatusChange(ResourceExecutionContext.CurrentFunction, ExecutionStatus.FinishedError);
                SignalResourceExecutionStatusChange(ExecutionStatus.FinishedError);

                // pause to let any pending UI messages (e.g. these log messages!) be processed
                await Task.Delay(2000);
            }
            finally
            {
                // send logs to blob storage
                await SaveWorkUnitLogsAsync();
            }
        }

        private async Task SaveWorkUnitLogsAsync()
        {
            // this method will consolidate all of the work unit / function logs into a single text document, and then send it to 
            // the MAS Azure API, which will in turn save it to blob storage

            var sb = new StringBuilder();

            foreach (var wu in ResourceExecutionContext.WorkUnits)
            {
                sb.Append($"============================> WORK UNIT LOGS: {wu.Definition.WorkUnitName} <============================\n\n\n ");

                foreach (var func in ResourceExecutionContext.Functions)
                {
                    sb.Append($"       ---------------- FUNCTION {func.Definition.FunctionName} ----------------\n\n\n ");
                    var logs = ResourceExecutionContext.GetFunctionSpecificLogs(func, wu);
                    sb.AppendLine(string.Join(Environment.NewLine, logs));
                    sb.AppendLine("\n\n");
                }
            }

            sb.Append($"======> End of File <=======");

            var text = sb.ToString();

            var apiService = ServiceLocator.Get<IAzureApiService>();

            await apiService.SaveTestExecutionLogAsync(text);

        }

        private async Task<bool> ExecuteFunctionAsync (FunctionExecutionContext function, CancellationToken token)
        {
            await SetCurrentFunctionAsync(function);

            // point all work units logs to their function-specific instances
            foreach (var wu in ResourceExecutionContext.WorkUnits)
                if (ResourceExecutionContext.DispatcherQueue != null)
                    ResourceExecutionContext.DispatcherQueue.TryEnqueue(() =>
                    {
                        wu.Logs = ResourceExecutionContext.GetFunctionSpecificLogs(function, wu);
                    });
                else
                    wu.Logs = ResourceExecutionContext.GetFunctionSpecificLogs(function, wu);

            // find this function in the plugin-supplied function map - must exist exactly once
            var mapEntries = PluginFunctionDelegates.Where(x => x.FunctionId == function.Definition.FunctionId);
            if (mapEntries.Count() == 0)
                throw new InvalidOperationException($"Plugin does not implement function {function.Definition.FunctionId}: {function.Definition.FunctionName} ");
            if (mapEntries.Count() > 1)
                throw new InvalidOperationException($"Plugin defines multiple map entries for function {function.Definition.FunctionId}: {function.Definition.FunctionName} ");
            var mapEntry = mapEntries.First();

            // initialize the function
            if (await mapEntry.InitializeFunctionAsync(function, token) == false)
                return false;

            // execute the function steps
            foreach (var step in function.FunctionSteps)
            {
                // populate the work unit execution contexts with the parameters for this function step
                // TODO - actually push values in once EditStepSettings is ready
                foreach (var wu in ResourceExecutionContext.WorkUnits)
                    wu.Parameters = new();

                // run the function step (this will invoke code in the plugin)
                step.StartDateTime = DateTime.UtcNow;
                var ok = await mapEntry.ExecuteFunctionStepAsync(function, step, token);
                step.StopDateTime = DateTime.UtcNow;

                // evaluate the result
                if (ok != true && function.Definition.CanContinueIfFailed == false)
                    return false;
            }

            // perform function finalization work
            if (await mapEntry.FinalizeFunctionAsync(function, token) == false)
                return false;

            // if we made it to here, everything worked
            return true;
        }

        public virtual async Task<bool> CancelExecutingTestsAsync()
        {
            if (ResourceExecutionContext.ExecutionStatus == ExecutionStatus.Running)
            {
                _cancellationTokenSource.Cancel();
                await Task.Delay(5000).ConfigureAwait(false);    // wait a little to let the background threads shutdown gracefully
                ResourceExecutionContext.ExecutionStatus = ExecutionStatus.Cancelled;
                return true;
            }
            else
                return false;
        }

        #endregion

        #region default no-op function implementations 

        // plugins can use as the delegates for a function that they want in their map but don't have implemented yet

        protected Task<bool> InitializeFunctionNoOp(FunctionExecutionContext function, CancellationToken token)
            => Task.FromResult(true);

        protected Task<bool> FinalizeFunctionNoOp(FunctionExecutionContext function, CancellationToken token)
            => Task.FromResult(true);

        protected Task<bool> ExecuteFunctionStepNoOp(FunctionExecutionContext function, FunctionStepExecutionContext step, CancellationToken token)
            => Task.FromResult(true);

        #endregion

        #region base class defualt implementations for function execution - plugins can override themm is they like
        protected virtual async Task InitializeTestAsync(CancellationToken token)
        {
        }

        protected virtual async Task<bool> InitializeFunctionAsync (FunctionExecutionContext function, CancellationToken token)
        {
            await WriteResourceLogMessageAsync($"Initializing function {function.Definition.FunctionName}!");
            return true;
        }
        protected virtual async Task<bool> ExecuteFunctionStepAsync (FunctionExecutionContext function, FunctionStepExecutionContext step, CancellationToken token)
        {
            await WriteResourceLogMessageAsync($"Executing function step!");
            return true;
        }

        protected virtual async Task<bool> FinalizeFunctionAsync (FunctionExecutionContext function, CancellationToken token)
        {
            await WriteResourceLogMessageAsync($"Finalizing function {function.Definition.FunctionName}!");
            await ShowResourceConfirmPromptAsync($"Ready to move on? {function.Definition.FunctionName}");
            return true;
        }

        protected virtual async Task FinalizeTestAsync (CancellationToken token)
        {
        }

        #endregion

        #region UI messaging - processing loop and helpers

        private void ProcessMessage(ExecutePageMessage message)
        {
            // this method updates the ResourceExecutionContext to reflect the message, and since that is an ObservableObject the ExecutePage's UI will also
            // update to show these UI changes. Note that this is called within _executionContext.DispatcherQueue.TryEnqueue() to marshall these
            // updates onto the UI thread

            // if it is a log message, simply add it to the specific TargetLogs collection (resource or WU)
            if (message.TargetLogs != null)
            {
                message.TargetLogs.Add(message.ToString());
                return;
            }

            // if we are here it is a prompt of some sort (either choice or confirm, and either resource or WU)..

            if (message.TargetWorkUnit == null)
            {
                ResourceExecutionContext.ResourcePromptMessage = message;

                if (message.Type == MessageType.ChoicePrompt && message.Choices is { Count: > 0 })
                {
                    _ = ApplyDeferredSelectionAsync(message);
                }

                return;
            }

            if (message.TargetWorkUnit != null)
            {
                message.TargetWorkUnit.PromptMessage = message;

                if (message.Type == MessageType.ChoicePrompt && message.Choices is { Count: > 0 })
                {
                    _ = ApplyDeferredSelectionAsync(message);
                }

                return;
            }

            throw new InvalidOperationException($"Cannot determine how to process {nameof(message)}.");
        }

        protected async Task<string> ShowResourceChoicePromptAsync(string message, string[] choices)
        {
            // tell the shell and the function that we have a prompt
            SignalFunctionExecutionStatusChange(ResourceExecutionContext.CurrentFunction, ExecutionStatus.Prompt);
            SignalResourceExecutionStatusChange(ExecutionStatus.Prompt);

            // issue the choice UI message and wait for the result
            var choice = await ResourceExecutionContext.Channel.Writer.ChoiceResourceAsync(message, choices);

            // tell the shell and the function that we are back to running
            SignalFunctionExecutionStatusChange(ResourceExecutionContext.CurrentFunction, ExecutionStatus.Running);
            SignalResourceExecutionStatusChange(ExecutionStatus.Running);

            // return the choice to the caller
            return choice;
        }

        protected async Task ShowResourceConfirmPromptAsync(string message)
        {
            // tell the shell and the function that we have a prompt
            SignalFunctionExecutionStatusChange(ResourceExecutionContext.CurrentFunction, ExecutionStatus.Prompt);
            SignalResourceExecutionStatusChange(ExecutionStatus.Prompt);

            // issue the confirm UI message and wait for it to be completed
            await ResourceExecutionContext.Channel.Writer.ConfirmResourceAsync(message);

            // tell the shell and the function that we are back to running
            SignalFunctionExecutionStatusChange(ResourceExecutionContext.CurrentFunction, ExecutionStatus.Running);
            SignalResourceExecutionStatusChange(ExecutionStatus.Running);
        }

        protected void SignalResourceExecutionStatusChange(ExecutionStatus executionStatus)
        {
            // track the current status in the Resource
            ResourceExecutionContext.ExecutionStatus = executionStatus;

            // if we have no callback, no work to do
            if (PluginShellCallback == null)
                return;

            // get the message (we only have one if we are executing a function)
            string message = null;
            if ((executionStatus == ExecutionStatus.Running || executionStatus == ExecutionStatus.Prompt) && ResourceExecutionContext.CurrentFunction != null)
                message = BuildResourceExecutionStatusMessage();

            // tell the shell about the status change
            PluginShellCallback.OnResourceExecutionStatusChange(ResourceExecutionContext.Definition.ResourceName, executionStatus, message);
        }

        protected async Task<string> ShowWorkUnitChoicePromptAsync(WorkUnitExecutionContext workUnitExecutionContext, string message, string[] choices)
        {
            // tell the ExecutePage we have a prompt for the work unit
            SignalWorkUnitExecutionStatusChange(workUnitExecutionContext, ExecutionStatus.Prompt);

            // issue the choice UI message and wait for the result
            var choice = await ResourceExecutionContext.Channel.Writer.ChoiceAsync(workUnitExecutionContext, message, choices);

            // tell the ExecutePage we are back to running
            SignalWorkUnitExecutionStatusChange(workUnitExecutionContext, ExecutionStatus.Running);

            // return the choice to the caller
            return choice;
        }

        protected async Task ShowWorkUnitConfirmPromptAsync(WorkUnitExecutionContext workUnitExecutionContext, string message)
        {
            // tell the ExecutePage we have a prompt for the work unit
            SignalWorkUnitExecutionStatusChange(workUnitExecutionContext, ExecutionStatus.Prompt);

            // issue the choice UI message and wait for the result
            await ResourceExecutionContext.Channel.Writer.ConfirmAsync(workUnitExecutionContext, message);

            // tell the ExecutePage we are back to running
            SignalWorkUnitExecutionStatusChange(workUnitExecutionContext, ExecutionStatus.Running);
        }

        protected void SignalWorkUnitExecutionStatusChange(WorkUnitExecutionContext workUnitExecutionContext, ExecutionStatus executionStatus)
        {
            // track the current status in the Work Unit (make this change on the UI thread so the Binding sees it
            if (ResourceExecutionContext.DispatcherQueue != null)
                ResourceExecutionContext.DispatcherQueue.TryEnqueue(() =>
                {
                    workUnitExecutionContext.ExecutionStatus = executionStatus;
                });
            else
                workUnitExecutionContext.ExecutionStatus = executionStatus;

            // if we have no callback, do not signal anything higher (this will happen when running from unit tests)
            if (PluginShellCallback == null)
                return;

            // build a list of all the WU statuses
            // (since we queue the status change above, it does not happen synchronously, so we build a temp list that reflects the change we just made)
            var workUnitExecutionStatuses = ResourceExecutionContext.WorkUnits.ToDictionary(wu => wu.Definition.WorkUnitName, wu => wu.ExecutionStatus);
            workUnitExecutionStatuses[workUnitExecutionContext.Definition.WorkUnitName] = executionStatus;

            // if any WU is at prompt, the Resource and Function are also at Prompt. If no WU is at prompt, by definition everthing higher is back to Running
            var anyWorkUnitAtPromptStatus = workUnitExecutionStatuses.Values.Any(v => v == ExecutionStatus.Prompt);
            var status = anyWorkUnitAtPromptStatus ? ExecutionStatus.Prompt : ExecutionStatus.Running;

            // tell the shell and the function about the current status
            SignalFunctionExecutionStatusChange(ResourceExecutionContext.CurrentFunction, status);
            SignalResourceExecutionStatusChange(status);
        }

        protected async Task WriteResourceLogMessageAsync(string message)
        {
            // when the resource thread logs a message, we copy it to the logs for each work unit

            foreach (var wu in ResourceExecutionContext.WorkUnits)
                await WriteWorkUnitLogMessageAsync(wu, "RESOURCE-> " + message);
        }

        protected async Task WriteWorkUnitLogMessageAsync(WorkUnitExecutionContext wu, string message)
        {
            // find the WU logs for the current function
            var logs = ResourceExecutionContext.GetFunctionSpecificLogs(ResourceExecutionContext.CurrentFunction, wu);

            await ResourceExecutionContext.Channel.Writer.LogAsync(logs, message);
        }

        private async Task ApplyDeferredSelectionAsync(ExecutePageMessage message)
        {
            // this method applies UI nudging to get the selected radio button in a choice prompt to render visually

            await Task.Delay(100); // let layout finish (100ms was an arbitrary choice)

            // even though the call to ProcessMessage is already enqueued to the Dispatcher, it seems like this subsequent enqueue() call here is
            // important to the ObservableProperty change firing its UI update

            if (ResourceExecutionContext.DispatcherQueue != null)    
                ResourceExecutionContext.DispatcherQueue.TryEnqueue(() =>
                {
                    message.SelectedChoice = null;
                    message.SelectedChoice = message.Choices[0];
                });
            else
            {
                message.SelectedChoice = null;
                message.SelectedChoice = message.Choices[0];
            }
        }

        private string BuildResourceExecutionStatusMessage()
        {
            var name = ResourceExecutionContext.CurrentFunction.Definition.FunctionName;
            var index = ResourceExecutionContext.Functions.IndexOf(ResourceExecutionContext.CurrentFunction) + 1;
            var count = ResourceExecutionContext.Functions.Count + 1;
            return $"{name} ({index} of {count})";
        }

        protected void SignalFunctionExecutionStatusChange(FunctionExecutionContext function, ExecutionStatus executionStatus)
        {
            // track the current status in the function (change this on the UI thread since the UI is bound to it)
            if (ResourceExecutionContext.DispatcherQueue != null)
                ResourceExecutionContext.DispatcherQueue.TryEnqueue(() => 
                {
                    function.ExecutionStatus = executionStatus;
                });
            else
                function.ExecutionStatus = executionStatus;

        }

        private async Task SetCurrentFunctionAsync (FunctionExecutionContext function)
        {
            // because ResourceExecutionContext is an ObservableProperty, we must only change it on the UI thread, so use this methoid

            var done = false;
            if (ResourceExecutionContext.DispatcherQueue != null)
                ResourceExecutionContext.DispatcherQueue.TryEnqueue(() =>
                {
                    ResourceExecutionContext.CurrentFunction = function;
                    done = true;
                });
            else
            {
                ResourceExecutionContext.CurrentFunction = function;
                done = true;
            }

            // give this enqueued data change a chance to complete
            while (!done)
                {
                    await Task.Delay(100);
                }
        }

        #endregion

        #region ExecutionContext creation

        protected ResourceExecutionContext CreateResourceExecutionContext(MasSscResource resource, DispatcherQueue dispatcherQueue)
        {
            var executionContext = new ResourceExecutionContext(resource);
            executionContext.ExecutionStatus = ExecutionStatus.Idle;
            executionContext.DispatcherQueue = dispatcherQueue;
            executionContext.Channel = Channel.CreateUnbounded<ExecutePageMessage>();
            executionContext.Plugin = this;

            return executionContext;
        }

        private void BuildFunctionsExecutionContexts()
        {
            // this method creates the function execution contexts for all the functions that the user decided to run
            // on the SelectTests page

            var functions = new ObservableCollection<FunctionExecutionContext>();

            foreach (var f in SelectTestModel.FunctionTests.Where(f => f.IsSelected))
            {
                // the SelectTest model does not preserve the MasSscFunction object we got from the SscApi originally, so reconstitute one   
                var masSscFunction = new MasSscFunction();
                masSscFunction.FunctionName = f.FunctionName;
                masSscFunction.ReadOnly = f.ReadOnly;
                masSscFunction.CanContinueIfFailed = f.CanContinueIfFailed;
                masSscFunction.FunctionId = f.FunctionId;
                masSscFunction.FunctionSteps = f.FunctionSteps;

                // build our function execution context for this function
                var functionExecutionContext = new FunctionExecutionContext(masSscFunction);

                // build the function step execution contexts for this function
                functionExecutionContext.FunctionSteps = new();
                foreach (var s in masSscFunction.FunctionSteps)
                {
                    var stepExecutionContext = new FunctionStepExecutionContext(s);
                    functionExecutionContext.FunctionSteps.Add(stepExecutionContext);
                }

                SignalFunctionExecutionStatusChange(functionExecutionContext, ExecutionStatus.Idle);
                functions.Add(functionExecutionContext);
            }

            ResourceExecutionContext.Functions = functions;
        }

        private void BuildWorkUnitsExecutionContexts()
        {
            ResourceExecutionContext.WorkUnits = new();

            // create an execution context for each work unit that had items added to it (collected by AddWorkUnit page)
            foreach (var wu in AddWorkUnitModel.Units)
            {
                // the wu "name" provided is really the index into the list, 1-based
                int index = int.TryParse(wu.WorkUnitName, out var v) ? v : throw new InvalidOperationException($"WorkUnitName {wu.WorkUnitName} is invalid.");
                if (index > ResourceExecutionContext.Definition.WorkUnits.Count)
                    throw new InvalidOperationException($"WorkUnitName {wu.WorkUnitName} is out of range.");

                // find this one in the resource's definition
                var defWU = ResourceExecutionContext.Definition.WorkUnits[index - 1];

                var wuExecutionContext = new WorkUnitExecutionContext(defWU);
                wuExecutionContext.Items = wu.Items.ToList();
                ResourceExecutionContext.WorkUnits.Add(wuExecutionContext);
            }
        }

        private void BuildEmptyFunctionLogs()
        {
            // this method precreates a logs collection for all the function / work unit combinations, so that there is something
            // to bind to if the user clicks a function in the UI before it has run
            foreach (var function in ResourceExecutionContext.Functions)
                foreach (var wu in ResourceExecutionContext.WorkUnits)
                {
                    var f = new FunctionWorkUnitLogs()
                    {
                        FunctionId = function.Definition.FunctionId,
                        WorkUnitId = wu.Definition.WorkUnitId,
                        Logs = new ObservableCollection<string>() 
                        { 
                            $"----- Logs for function {function.Definition.FunctionName}, work unit {wu.Definition.WorkUnitName} -----" 
                        }
                    };

                    ResourceExecutionContext.Logs.Add(f);
                }
        }

        #endregion

        #region work unit work dispatch helpers
        protected async Task<bool> ExecuteForAllWorkUnits(Func<WorkUnitExecutionContext, 
                                                               CancellationToken, 
                                                               Task<bool>> theDelegate, 
                                                               CancellationToken token)
        {
            // this method takes a delegate intended to do non function specific work on a single work unit and runs it for all the work units under test

            var tasks = ResourceExecutionContext.WorkUnits
                .Select(wu =>
                {
                    SignalWorkUnitExecutionStatusChange(wu, ExecutionStatus.Running);

                    var result = theDelegate(wu, token);
                    SignalWorkUnitExecutionStatusChange(wu, ExecutionStatus.Idle);
                    return result;

                })
                .ToList();

            var results = await Task.WhenAll(tasks).ConfigureAwait(false);

            return results.All(r => r == true);
        }
        
        protected async Task<bool> ExecuteForAllWorkUnits(FunctionExecutionContext function,
                                                          FunctionStepExecutionContext step,
                                                          Func<WorkUnitExecutionContext,
                                                               FunctionExecutionContext,
                                                               FunctionStepExecutionContext, 
                                                               CancellationToken, 
                                                               Task<bool>> theDelegate,
                                                          CancellationToken token)
        {
            // this method takes a delegate intended to execute a function step on a single work unit and runs it for all the work units under test

            var tasks = ResourceExecutionContext.WorkUnits
                .Select(wu =>
                {
                    SignalWorkUnitExecutionStatusChange(wu, ExecutionStatus.Running);

                    var result = theDelegate(wu, function, step, token);
                    SignalWorkUnitExecutionStatusChange(wu, ExecutionStatus.Idle);
                    return result;

                })
                .ToList();

            var results = await Task.WhenAll(tasks).ConfigureAwait(false);

            return results.All(r => r == true);
        }

        #endregion
    }


    public class WorkUnitWorkResult
    {
        // this class is used to enable a work unit thread to communicate its results to the resource thread, which is what will have invoked it

        public WorkUnitExecutionContext WorkUnitExecutionContext { get; set; }
        public WorkUnitStatus Status { get; set; }
        public string ErrorMessage { get; set; }
    }


    public enum WorkUnitStatus
    {
        Success,
        Failure,
        Exception
    }


    public class PluginFunctionMap
    {
        // this class specifies the Initialize, ExecuteStep, and Finalize delegates for a function that the Plugin knows how to run
        public int FunctionId { get; set; }
        public Func<FunctionExecutionContext, CancellationToken, Task<bool>> InitializeFunctionAsync { get; set; }
        public Func<FunctionExecutionContext, FunctionStepExecutionContext, CancellationToken, Task<bool>> ExecuteFunctionStepAsync { get; set; }
        public Func<FunctionExecutionContext, CancellationToken, Task<bool>> FinalizeFunctionAsync { get; set; }

        public PluginFunctionMap (int functionId,
            Func<FunctionExecutionContext, CancellationToken, Task<bool>> initializeFunctionAsync, 
            Func<FunctionExecutionContext, FunctionStepExecutionContext, CancellationToken, Task<bool>> executeFunctionStepAsync, 
            Func<FunctionExecutionContext, CancellationToken, Task<bool>> finalizeFunctionAsync)
        {
            FunctionId = functionId;
            InitializeFunctionAsync = initializeFunctionAsync;
            ExecuteFunctionStepAsync = executeFunctionStepAsync;
            FinalizeFunctionAsync = finalizeFunctionAsync;
        }
    }
}
