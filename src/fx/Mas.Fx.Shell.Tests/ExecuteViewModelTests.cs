using Mas.Fx.Core.Models;
using Mas.Fx.Shell.ViewModels;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Xunit;

namespace Mas.Fx.Shell.Tests.ViewModels
{
    public class ExecuteViewModelTests
    {
        private static ResourceExecutionContext CreateContext()
        {
            var resource = new MasSscResource
            {
                ResourceId = 1,
                ResourceName = "R1",
                WorkUnits = new List<MasSscWorkUnit>
                {
                    new MasSscWorkUnit { WorkUnitId = 1, WorkUnitName = "WU1" }
                }
            };
            return new ResourceExecutionContext(resource)
            {
                WorkUnits = new ObservableCollection<WorkUnitExecutionContext>
                {
                    new WorkUnitExecutionContext(resource.WorkUnits[0])
                }
            };
        }

        [Fact]
        public void SelectWorkUnit_ShouldAssign_WhenValid()
        {
            var ctx = CreateContext();
            var vm = new ExecuteViewModel { Model = ctx };

            var wu = ctx.WorkUnits[0];
            vm.SelectWorkUnitCommand.Execute(wu);

            Assert.Equal(wu, ctx.SelectedWorkUnit);
        }

        [Fact]
        public void SelectWorkUnit_ShouldDoNothing_WhenNulls()
        {
            var vm = new ExecuteViewModel { Model = null };

            // null model, should not throw
            vm.SelectWorkUnitCommand.Execute(new WorkUnitExecutionContext(new MasSscWorkUnit()));

            vm.Model = CreateContext();

            // null param, should not throw
            vm.SelectWorkUnitCommand.Execute(null);

            Assert.Null(vm.Model.SelectedWorkUnit);
        }

        [Fact]
        public async Task ConfirmSelectedWorkUnitPrompt_ShouldSetResult_WithSelectedChoice()
        {
            var ctx = CreateContext();
            var wu = ctx.WorkUnits[0];
            var vm = new ExecuteViewModel { Model = ctx };

            var msg = ExecutePageMessage.Choice("choose", new List<string> { "A", "B" }, wu);
            msg.SelectedChoice = "B";
            wu.PromptMessage = msg;
            ctx.SelectedWorkUnit = wu; // ✅ required

            vm.ConfirmSelectedWorkUnitPromptCommand.Execute(null);

            var result = await msg.Completion!.Task;
            Assert.Equal("B", result);
            Assert.Null(wu.PromptMessage);
        }

        [Fact]
        public async Task ConfirmSelectedWorkUnitPrompt_ShouldPickFirstChoice_WhenNoneSelected()
        {
            var ctx = CreateContext();
            var wu = ctx.WorkUnits[0];
            var vm = new ExecuteViewModel { Model = ctx };

            var msg = ExecutePageMessage.Choice("choose", new List<string> { "X", "Y" }, wu);
            msg.SelectedChoice = null;
            wu.PromptMessage = msg;
            ctx.SelectedWorkUnit = wu; // ✅ required

            vm.ConfirmSelectedWorkUnitPromptCommand.Execute(null);

            var result = await msg.Completion!.Task;
            Assert.Equal("X", result); // first choice
            Assert.Null(wu.PromptMessage);
        }

        [Fact]
        public async Task ConfirmSelectedWorkUnitPrompt_ShouldConfirm_WhenNotChoicePrompt()
        {
            var ctx = CreateContext();
            var wu = ctx.WorkUnits[0];
            var vm = new ExecuteViewModel { Model = ctx };

            var msg = ExecutePageMessage.Confirm("ok", wu);
            wu.PromptMessage = msg;
            ctx.SelectedWorkUnit = wu; // ✅ required

            vm.ConfirmSelectedWorkUnitPromptCommand.Execute(null);

            var result = await msg.Completion!.Task;
            Assert.Equal("Confirmed", result);
            Assert.Null(wu.PromptMessage);
        }

        [Fact]
        public async Task ConfirmResourcePrompt_ShouldSetResult_WithSelectedChoice()
        {
            var ctx = CreateContext();
            var vm = new ExecuteViewModel { Model = ctx };

            var msg = ExecutePageMessage.Choice("pick", new List<string> { "C1", "C2" });
            msg.SelectedChoice = "C2";
            ctx.ResourcePromptMessage = msg;

            vm.ConfirmResourcePromptCommand.Execute(null);

            var result = await msg.Completion!.Task;
            Assert.Equal("C2", result);
            Assert.Null(ctx.ResourcePromptMessage);
        }

        [Fact]
        public async Task ConfirmResourcePrompt_ShouldPickFirstChoice_WhenNoneSelected()
        {
            var ctx = CreateContext();
            var vm = new ExecuteViewModel { Model = ctx };

            var msg = ExecutePageMessage.Choice("pick", new List<string> { "D1", "D2" });
            msg.SelectedChoice = null;
            ctx.ResourcePromptMessage = msg;

            vm.ConfirmResourcePromptCommand.Execute(null);

            var result = await msg.Completion!.Task;
            Assert.Equal("D1", result);
            Assert.Null(ctx.ResourcePromptMessage);
        }

        [Fact]
        public async Task ConfirmResourcePrompt_ShouldConfirm_WhenNotChoicePrompt()
        {
            var ctx = CreateContext();
            var vm = new ExecuteViewModel { Model = ctx };

            var msg = ExecutePageMessage.Confirm("go");
            ctx.ResourcePromptMessage = msg;

            vm.ConfirmResourcePromptCommand.Execute(null);

            var result = await msg.Completion!.Task;
            Assert.Equal("Confirmed", result);
            Assert.Null(ctx.ResourcePromptMessage);
        }
    }
}
