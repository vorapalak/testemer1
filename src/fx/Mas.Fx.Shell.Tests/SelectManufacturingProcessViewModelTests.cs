using Mas.Fx.Core.Models;
using Mas.Fx.Shell.ViewModels;
using System.Collections.ObjectModel;

namespace Mas.Fx.Shell.Tests.ViewModels
{
    public class SelectManufacturingProcessViewModelTests
    {
        [Fact]
        public void Model_Setter_UpdatesProcesses()
        {
            // arrange
            var viewModel = new SelectManufacturingProcessViewModel();
            var processes = new ObservableCollection<ManufacturingProcessModel>
            {
                new() { Id = "P1", Name = "Proc1", IsEnabled = true },
                new() { Id = "P2", Name = "Proc2", IsEnabled = true }
            };

            // act
            viewModel.Model = processes;

            // assert
            Assert.Equal(2, viewModel.Processes.Count);
            Assert.Equal("P1", viewModel.Processes[0].Id);
        }

        [Fact]
        public void SelectProcessCommand_SelectsOnlyOne()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "A", Name = "A", IsEnabled = true };
            var p2 = new ManufacturingProcessModel { Id = "B", Name = "B", IsEnabled = true };
            viewModel.Processes = new ObservableCollection<ManufacturingProcessModel> { p1, p2 };

            viewModel.SelectedProcess = viewModel.Processes[0];
            viewModel.SelectProcessCommand.Execute(p1);

            Assert.True(p1.IsSelected);
            Assert.False(p2.IsSelected);
        }

        [Fact]
        public void PageLoadedCommand_WithSelectedProcess()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "A", Name = "A", IsEnabled = true, IsSelected = true };
            var p2 = new ManufacturingProcessModel { Id = "B", Name = "B", IsEnabled = true };
            viewModel.Processes = new ObservableCollection<ManufacturingProcessModel> { p1, p2 };
            viewModel.PageLoadedCommand.Execute(null);

            Assert.True(!viewModel.Processes.Any(x=>x.IsSelected));
           
        }

        [Fact]
        public void PageLoadedCommand_WithNoSelectedProcess()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "A", Name = "A", IsEnabled = true };
            var p2 = new ManufacturingProcessModel { Id = "B", Name = "B", IsEnabled = true };
            viewModel.Processes = new ObservableCollection<ManufacturingProcessModel> { p1, p2 };
            viewModel.PageLoadedCommand.Execute(null);

            Assert.Null(viewModel.SelectedProcess);

        }

        [Fact]
        public void SelectProcessCommand_TogglesSelection()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "X", Name = "X", IsEnabled = true };
            viewModel.Processes.Add(p1);
            viewModel.SelectedProcess = viewModel.Processes[0];
            viewModel.SelectProcessCommand.Execute(p1);
            Assert.True(p1.IsSelected);

            viewModel.SelectProcessCommand.Execute(p1);
            Assert.False(p1.IsSelected);
        }

        [Fact]
        public void SubmitProcessIdCommand_SelectsMatchingEnabledItem()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "P123", Name = "Alpha", IsEnabled = true };
            var p2 = new ManufacturingProcessModel { Id = "P456", Name = "Beta", IsEnabled = true };
            viewModel.Processes = new ObservableCollection<ManufacturingProcessModel> { p1, p2 };
            viewModel.SelectedProcess = viewModel.Processes[1];
            viewModel.SelectedProcess.IsSelected = true;
            viewModel.SubmitProcessIdCommand.Execute("P456");

            Assert.False(p1.IsSelected);
            Assert.True(p2.IsSelected);
        }

        [Fact]
        public void SubmitProcessIdCommand_IgnoresDisabledItem()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var disabled = new ManufacturingProcessModel { Id = "ZZZ", Name = "Hidden", IsEnabled = false };
            viewModel.Processes = new ObservableCollection<ManufacturingProcessModel> { disabled };
            viewModel.SelectedProcess = viewModel.Processes[0];
            viewModel.SubmitProcessIdCommand.Execute("ZZZ");

            Assert.False(disabled.IsSelected);
        }

        [Fact]
        public void SubmitProcessIdCommand_DoesNothingForUnknownId()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "P1", Name = "Proc", IsEnabled = true };
            viewModel.Processes.Add(p1);

            viewModel.SubmitProcessIdCommand.Execute("P999");

            Assert.False(p1.IsSelected);
        }

        [Fact]
        public void SelectProcessCommand_UnselectsPreviousSelection()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "P1", Name = "First", IsEnabled = true };
            var p2 = new ManufacturingProcessModel { Id = "P2", Name = "Second", IsEnabled = true };
            viewModel.Processes = new ObservableCollection<ManufacturingProcessModel> { p1, p2 };

            viewModel.SelectedProcess = viewModel.Processes[0];
            // first selection
            viewModel.SelectProcessCommand.Execute(p1);
            Assert.True(p1.IsSelected);
            Assert.False(p2.IsSelected);

            // second selection
            viewModel.SelectedProcess = viewModel.Processes[1];
            viewModel.SelectProcessCommand.Execute(p2);
            Assert.False(p1.IsSelected);
            Assert.True(p2.IsSelected);
        }

        [Fact]
        public void SelectProcessCommand_OnEnter()
        {
            var viewModel = new SelectManufacturingProcessViewModel();
            var p1 = new ManufacturingProcessModel { Id = "A", Name = "A", IsEnabled = true };
            var p2 = new ManufacturingProcessModel { Id = "B", Name = "B", IsEnabled = true };
            viewModel.Processes = new ObservableCollection<ManufacturingProcessModel> { p1, p2 };


            viewModel.ProcessId = "A";
            viewModel.EnterSelectProcessCommand.Execute(p1);
            
            Assert.True(viewModel.ProcessId==string.Empty);
            Assert.True(viewModel.SelectedProcess == viewModel.Processes[0]);
        }

    }
}
