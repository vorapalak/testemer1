using Mas.Fx.Core;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Mas.Plugin.SscEaDiagnostics.Models;
using Mas.Plugin.SscEaDiagnostics.ViewModels;
using Mas.Plugin.SscEaDiagnostics.Views;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mas.Plugin.SscEaDiagnostics
{
    public class SscEaDiagnosticsPlugin : MasPluginBase
    {
        // the ordered list of pages to be shown by this plugin
        protected override IReadOnlyList<string> PageFlow { get; } =
            new[]
            {
                CommonPages.OperatorLoginPage,
                CommonPages.SelectManufacturingProcessPage,
                CommonPages.AddWorkUnitPage,
                CommonPages.SelectTestPage,
                CommonPages.EditStepPage,
                CommonPages.ExecutePage,

                // not really important, but leaving it in as an example of how to show a custom plugin page, rather than a common page
                typeof(ShowSelectionsPage).FullName
            };

        public SscEaDiagnosticsPlugin()
        {
            // SUPER IMPORTANT: this map defines all the functions that this plugin knows how to execute
            // any delegate name that ends in NoOp is a simple default implementation in MasPluginBase

            PluginFunctionDelegates = new[]
            {
                // ------- the real ones -------

                // 1600 work unit information
                new PluginFunctionMap(712, WorkUnitInformation_Initialize, WorkUnitInformation_ExecuteStep, WorkUnitInformation_Finalize),

                // 1600 cha-a switch test
                new PluginFunctionMap(710, ChASwitchTest_Initialize, ChASwitchTest_ExecuteStep, ChASwitchTest_Finalize),


                // ------- these are the fake ones for the functions defined in MasSscInitResourceFunctionsResponse.json -------

                // 1600 work unit information
                new PluginFunctionMap(1712, Fake1600WorkUnitInfo_Initialize, Fake1600WorkUnitInfo_ExecuteStep, Fake1600WorkUnitInfo_Finalize),

                // work unit information
                new PluginFunctionMap(2710, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, ConditionalFail),

                // 1600 transmitter setup
                new PluginFunctionMap(3712, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, ConditionalFail),

                // 1600 functional test
                new PluginFunctionMap(5715, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, FinalizeFunctionNoOp),

                // 1600 test 1
                new PluginFunctionMap(4714, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, FinalizeFunctionNoOp),

                // 1600 test 2
                new PluginFunctionMap(6712, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, FinalizeFunctionNoOp),

                // 1600 test 3
                new PluginFunctionMap(7712, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, FinalizeFunctionNoOp),

                // 1600 test 4
                new PluginFunctionMap(8712, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, FinalizeFunctionNoOp),

                // 1600 test 5
                new PluginFunctionMap(9712, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, FinalizeFunctionNoOp),

                // 1600 ch-a switch test 2
                new PluginFunctionMap(10712, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, ConditionalFail),

                // 1600 1600 switch test 3
                new PluginFunctionMap(11713, InitializeFunctionNoOp, ExecuteFunctionStepNoOp, FinalizeFunctionNoOp),
            };
        }

        #region Function Implementations

        protected async Task<bool> WorkUnitInformation_Initialize(FunctionExecutionContext function, CancellationToken token)
        {
            return true;
        }

        protected async Task<bool> WorkUnitInformation_ExecuteStep(FunctionExecutionContext function, FunctionStepExecutionContext step, CancellationToken token)
        {
            await WriteResourceLogMessageAsync("WorkUnitInformation_ExecuteStep() function is not build yet, so immediately returing.");
            return true;
        }
        
        protected async Task<bool> WorkUnitInformation_Finalize(FunctionExecutionContext function, CancellationToken token)
        {
            return true;
        }

        protected async Task<bool> ChASwitchTest_Initialize(FunctionExecutionContext function, CancellationToken token)
        {
            // this function is only ever 1 step, so I will just do all the initialization and finalization work there
            return true;
        }

        protected async Task<bool> ChASwitchTest_ExecuteStep(FunctionExecutionContext function, FunctionStepExecutionContext step, CancellationToken token)
        {
            // execute the function step for each work unit
            return await ExecuteForAllWorkUnits(function, step, ExecuteChannelASwitchTestForAllWorkUnits, token);
        }

        private async Task<bool> ExecuteChannelASwitchTestForAllWorkUnits(WorkUnitExecutionContext workUnit, FunctionExecutionContext function, FunctionStepExecutionContext step, CancellationToken token)
        {
            await WriteWorkUnitLogMessageAsync(workUnit, $"Executing {function.Definition.FunctionName} on work unit {workUnit.Definition.WorkUnitName}...");

            // validate that there is only one work unit item connected to the work unit
            if (workUnit.Items.Count != 1)
                throw new InvalidOperationException($"Invalid configuration: work unit {workUnit.Definition.WorkUnitName} has more than one work unit item connected to it.");

            // set up our params...

            // function parameters (hardcoded for now, until EditStepSettings starts passing us data)
            var requestedChannelAProtocol = "1";   // HART=1, MODBUS=2
            if (new[] { "1", "2" }.Contains(requestedChannelAProtocol) == false)
                throw new InvalidOperationException($"requestedChannelAProtocol '{requestedChannelAProtocol}' is invalid.");

            // hardcoded for now while Harsha thinks about how we will get these!
            var taskName = "ConfigureNI9482";
            var switchName = "/port0/line0:3";

            // work item info
            var manufacturingItemNumber = workUnit.Items[0].Item ?? throw new InvalidOperationException($"manufacturingItemNumber could not be set.");
            
            // workstation config data
            var oraUutParams1366 = workUnit.GetComChannelAddressByName("RS-485") ?? throw new InvalidOperationException($"oraUutParams1366 could not be set.");
            var oraUutParams1367 = workUnit.GetComChannelAddressByName("BELL-202") ?? throw new InvalidOperationException($"oraUutParams1367 could not be set.");
            var resourceName = workUnit.GetComChannelAddressByName("NI-9485") ?? throw new InvalidOperationException($"resourceName could not be set.");
            
            await WriteWorkUnitLogMessageAsync(workUnit, $"Parameters are: {manufacturingItemNumber}, {requestedChannelAProtocol}, {switchName}, {oraUutParams1366}, {oraUutParams1367}, {resourceName}");


            // time to execute!

            // get the services we will need
            var niCDaqService = ServiceLocator.Get<ISscServiceNIcDaq>();
            var mariaDBService = ServiceLocator.Get<ISscServiceMariaDb>("XmtrTickerMariaDB");

            await WriteWorkUnitLogMessageAsync(workUnit, $"Checking NI device is connected...");
            niCDaqService.Reset(resourceName);

            if (requestedChannelAProtocol == "1")
            {
                // customer requested work unit item to be configured for HART
                return await TestForHart(workUnit, taskName, switchName, oraUutParams1367, resourceName, niCDaqService, mariaDBService);
            }
            else if (requestedChannelAProtocol == "2")
            {
                // customer requested work unit item to be configured for MODBUS
                return await TestForModbus(workUnit, taskName, switchName, oraUutParams1366, resourceName, niCDaqService, mariaDBService);
            }
            else
                throw new InvalidOperationException($"Unknown requested protocol: {requestedChannelAProtocol}");
        }

        private async Task<bool> TestForHart(WorkUnitExecutionContext workUnit, string taskName, string switchName, string comChannel, string resourceName, ISscServiceNIcDaq niCDaqService, ISscServiceMariaDb mariaDBService)
        {
            await WriteWorkUnitLogMessageAsync(workUnit, $"XMTR Type from product code: [ HART ]");
            await WriteWorkUnitLogMessageAsync(workUnit, "Initializing NI interface to connect HART...");

            niCDaqService.ConnectHartCh(new NIcDaqRequestDto
            {
                ResourceName = resourceName,
                SwitchName = switchName,
                TaskName = taskName,
                LineGrouping = 0,
                NumberSampsPerChannel = 1,
                AutoStart = true,
                Timeout = 10.0,
                DataLayout = true
            });

            await WriteWorkUnitLogMessageAsync(workUnit, $"Waiting for 5 seconds...");
            await Task.Delay(5000);
            await WriteWorkUnitLogMessageAsync(workUnit, $"Querying COM port status...");
            var status = await mariaDBService.GetCommStatusByDisplayName(comChannel);

            if (status == 7)
            {
                await WriteWorkUnitLogMessageAsync(workUnit, $"Success! XMTR switch is in the HART position.");
                return true;
            }
            else
            {
                await WriteWorkUnitLogMessageAsync(workUnit, $"XMTR switch is not in the HART position.");
                await WriteWorkUnitLogMessageAsync(workUnit, $"Change the switch position to RIGHT and retry test.");
                return false;
            }
        }

        private async Task<bool> TestForModbus(WorkUnitExecutionContext workUnit, string taskName, string switchName, string comChannel, string resourceName, ISscServiceNIcDaq niCDaqService, ISscServiceMariaDb mariaDBService)
        {
            await WriteWorkUnitLogMessageAsync(workUnit, $"XMTR Type From Product Code : [ MODBUS ]");
            await WriteWorkUnitLogMessageAsync(workUnit, "Initializing NI interface to connect MODBUS...");
            
            await mariaDBService.SetFieldValueByDisplayNameMbus(comChannel, 543, "C", "TRUE", true, true);    // for MODBUS we need to write to coil 543

            niCDaqService.ConnectModbusCh(new NIcDaqRequestDto
            {
                ResourceName = resourceName,
                SwitchName = switchName,
                TaskName = taskName,
                LineGrouping = 0,
                NumberSampsPerChannel = 1,
                AutoStart = true,
                Timeout = 10.0,
                DataLayout = true
            });

            await WriteWorkUnitLogMessageAsync(workUnit, $"Waiting for 5 seconds...");
            await Task.Delay(5000);
            await WriteWorkUnitLogMessageAsync(workUnit, $"Querying COM port status...");
            var status = await mariaDBService.GetCommStatusByDisplayName(comChannel);

            if (status == 7)
            {
                await WriteWorkUnitLogMessageAsync(workUnit, $"Success! XMTR switch is in the MODBUS position.");
                return true;
            }
            else
            {
                await WriteWorkUnitLogMessageAsync(workUnit, $"XMTR switch is not in the MODBUS position.");
                await WriteWorkUnitLogMessageAsync(workUnit, $"Change the switch position to LEFT and retry test.");
                return false;
            }
        }

        protected async Task<bool> ChASwitchTest_Finalize(FunctionExecutionContext function, CancellationToken token)
        {
            // this function is only ever 1 step, so I will just do all the initialization and finalization work there
            return true;
        }

        #endregion


        #region Fake 1600 Function Implementations (for fake functions from MasSscInitResourceFunctionsResponse.json)

        protected async Task<bool> Fake1600WorkUnitInfo_Initialize(FunctionExecutionContext function, CancellationToken token)
        {
            await WriteResourceLogMessageAsync("I am in the code of The1600WorkUnitInfo_Initialize()");
            return true;
        }

        protected async Task<bool> Fake1600WorkUnitInfo_ExecuteStep(FunctionExecutionContext function, FunctionStepExecutionContext step, CancellationToken token)
        {
            await WriteResourceLogMessageAsync("I am in the code of The16990WorkUnitInfo_ExecuteStep()");
            await WriteResourceLogMessageAsync("Checking the status of each work unit...");
            var foo = await ExecuteForAllWorkUnits(CheckWorkUnitStatus, token);
            await WriteResourceLogMessageAsync("Status check for all work units is complete.");

            return true;
        }

        private async Task<bool> CheckWorkUnitStatus (WorkUnitExecutionContext wu, CancellationToken token)
        {
            await WriteWorkUnitLogMessageAsync(wu, $"I am in the code of CheckWorkUnitStatus() for work unit {wu.Definition.WorkUnitName}");
            return true;
        }

        protected async Task<bool> Fake1600WorkUnitInfo_Finalize(FunctionExecutionContext function, CancellationToken token)
        {
            await WriteResourceLogMessageAsync("I am in the code of The1600WorkUnitInfo_Finalize()");
            return true;
        }

        protected async Task<bool> ConditionalFail (FunctionExecutionContext function, CancellationToken token)
        {
            await WriteResourceLogMessageAsync("Asking whether we should pass or fail this function");
            var choice = await ShowResourceChoicePromptAsync("Should we pass or fail this function execution?", ["Pass", "Fail"]);
            return choice == "Pass";
        }

        #endregion

        // models used by our plugin-specific pages (currently we only have the one)
        private ShowSelectionsModel _showSelectionsModel = new();

        public override string CurrentPage()
        {
            // we must set up the model for the current page...


            // give MasPluginBase the chance to handle the model for all common pages
            base.CurrentPage();

            // if this is a plugin-specific page, set its model here (if needed - not all pages may have a model)
            if (CurrentPageTypeName == typeof(ShowSelectionsPage).FullName)
                CurrentPageModel = _showSelectionsModel;

            // tell the shell what the current page currently is
            return CurrentPageTypeName;
        }

        public override void SetCurrentPageModel(Page page)
        {
            // if the current page is plugin-specific, the shell will call this method for us to provide the page's model

            if (page is ShowSelectionsPage)
            {
                var pageVM = page.DataContext as ShowSelectionsViewModel;

                var model = new ShowSelectionsModel
                {
                    LoggedInOperator = OperatorLoginModel.OperatorId,
                    SelectedProcess = ManufacturingProcessesModel.SingleOrDefault(mp => mp.IsSelected).DisplayName
                };

                pageVM.Model = model;
            }
        }

        protected override async Task InitializeTestAsync(CancellationToken token)
        {
            // if the plugin wants to control the test initialization process it can do so in this override

            // in our case, just fall back to the base class
            base.InitializeTestAsync(token);
        }
    }
}
