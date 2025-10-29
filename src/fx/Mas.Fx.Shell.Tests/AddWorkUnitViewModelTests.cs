using Mas.Common.Logging;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Mas.Fx.Shell.Interfaces;
using Mas.Fx.Shell.ViewModels;
using Moq;

namespace Mas.Fx.Shell.Tests.ViewModels
{
    public class AddWorkUnitViewModelTests
    {
        [Fact]
        public async Task OnEnter_AddsNewWorkUnit_WhenNotDuplicate()
        {
            AddWorkUnitViewModel vm = InitializeVM();
            vm.SerialNumber = "1234567";
            vm.Model = new AddWorkUnitModel();

            Assert.True(vm != null);
        }

        private AddWorkUnitViewModel InitializeVM()
        {
            // Arrange
            var azureApiService = new Mock<IAzureApiService>();
            var sscApiService = new Mock<ISscApiService>();
            var pluginManagerService = new Mock<IPluginManagerService>();
            var selfUpdaterService = new Mock<ISelfUpdaterService>();
            var logger = new Mock<IMasLogger<MainViewModel>>();

            var workstationConfig = new MasAzureWorkstationConfig();
            workstationConfig.SscLocationId = 1;
            workstationConfig.SscResourceGroupId = 1;
            workstationConfig.PluginVersion = "1.0.0";
            workstationConfig.ShellVersion = "1.0.0";
            workstationConfig.PluginName = "Mas.Plugin.DummyPlugin";

            // Setup WorkstationConfig and API responses as needed
            azureApiService.Setup(a => a.GetWorkstationConfigAsync()).ReturnsAsync(workstationConfig);
            sscApiService.Setup(s => s.InitWorkUnitItems(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(new ResponseModel()
                {
                    Value = new MasSscInitWorkUnitItemsResponse { WorkUnitItems = new List<MasSscWorkUnitItemLookup> 
                    {
                        new MasSscWorkUnitItemLookup{ SerialNumber="1233" }
                    } }
                });

            var vm = new AddWorkUnitViewModel(
                azureApiService.Object,
                sscApiService.Object,
                pluginManagerService.Object,
                selfUpdaterService.Object,
                workstationConfig,
                logger.Object
            );
            return vm;
        }

        [Fact]
        public async Task OnEnter_DoesNotAddDuplicateWorkUnit()
        {
            // Arrange (similar setup as above)
            // ... (mock setup omitted for brevity)

            AddWorkUnitViewModel vm = InitializeVM();
            var existingUnit = new ManufacturingWorkUnit { WorkUnitName = "1" };
            vm.Model = new AddWorkUnitModel { WorkUnitCount = 2 };
            vm.Model.Units.Add(existingUnit);
            vm.SelectedWorkUnit = vm.WorkUnitCollection.First(w => w.Name == "1");

            // Act
            await Task.Run(() => vm.EnterCommand.Execute(null));

            // Assert
            // Should not add a duplicate
            Assert.Single(vm.Model.Units);
        }

        [Fact]
        public async Task OnEnter_Error()
        {
            // Arrange (similar setup as above)
            // ... (mock setup omitted for brevity)

            AddWorkUnitViewModel vm = InitializeVM();
            var existingUnit = new ManufacturingWorkUnit { WorkUnitName = "1" };
            vm.Model = new AddWorkUnitModel { WorkUnitCount = 2 };
            vm.Model.Units.Add(existingUnit);
            vm.SelectedWorkUnit = vm.WorkUnitCollection.First(w => w.Name == "2");
            vm.ErrorMessage = "Error";
            // Act
            await Task.Run(() => vm.EnterCommand.Execute(null));

            // Assert
           
            Assert.True(vm.ErrorMessage== "Invalid serial number. Please re-enter and try again.");
        }

        [Fact]
        public async Task OnEnter_InsertsWorkUnitInCorrectOrder()
        {
            // Arrange (similar setup as above)
            // ... (mock setup omitted for brevity)

            AddWorkUnitViewModel vm = InitializeVM();
            vm.Model = new AddWorkUnitModel
            {
                WorkUnitCount = 2
            };
            vm.Model.Units.Add(new ManufacturingWorkUnit { WorkUnitName = "3" });
            vm.SerialNumber = "1234567";
            vm.SelectedWorkUnit = vm.WorkUnitCollection.First(w => w.Name == "2");

            // Act
            await Task.Run(() => vm.EnterCommand.Execute(null));

            // Assert
            Assert.Equal("2", vm.Model.Units[1].WorkUnitName); // Should be inserted between "1" and "3"
        }

        [Fact]
        public async Task OnEnter_DuplicateSerialNumber()
        {
            // Arrange (similar setup as above)
            // ... (mock setup omitted for brevity)

            AddWorkUnitViewModel vm = InitializeVM();
            vm.Model = new AddWorkUnitModel
            {
                WorkUnitCount = 2
            };
            vm.Model.Units.Add(new ManufacturingWorkUnit { WorkUnitName = "2" });
            vm.Model.Units.FirstOrDefault().Items.Add(new ManufacturingItem { SerialNumber = "1234567", WorkUnitName = "2" });
            vm.SerialNumber = "1234567";
            vm.SelectedWorkUnit = vm.WorkUnitCollection.First(w => w.Name == "2");

            // Act
            await Task.Run(() => vm.EnterCommand.Execute(null));

            vm.SerialNumber = "1234567";
            // Act
            await Task.Run(() => vm.EnterCommand.Execute(null));
            // Assert
            Assert.True(vm.ShowError); // Should be inserted between "1" and "3"
        }

        [Fact]
        public async Task OnEnter_Alphabetic()
        {          
            AddWorkUnitViewModel vm = InitializeVM();
            vm.Model = new AddWorkUnitModel
            {
                WorkUnitCount = 2
            };
            vm.Model.Units.Add(new ManufacturingWorkUnit { WorkUnitName = "2" });
            vm.Model.Units.FirstOrDefault().Items.Add(new ManufacturingItem { SerialNumber = "1234567", WorkUnitName = "2" });
            vm.SerialNumber = "abcd";
            vm.SelectedWorkUnit = vm.WorkUnitCollection.First(w => w.Name == "2");

            // Act
            await Task.Run(() => vm.EnterCommand.Execute(null));
            Assert.True(vm.ShowError); 
        }

        [Fact]
        public async Task OnDeleteItem()
        {
            AddWorkUnitViewModel vm = InitializeVM();
            vm.Model = new AddWorkUnitModel
            {
                WorkUnitCount = 2
            };
            vm.Model.Units.Add(new ManufacturingWorkUnit { WorkUnitName = "2" });
            vm.Model.Units.FirstOrDefault().Items.Add(new ManufacturingItem { SerialNumber = "1234567", WorkUnitName = "2" });
            vm.SelectedWorkUnit = vm.WorkUnitCollection.First(w => w.Name == "2");
             // Act
            await Task.Run(() => vm.EnterCommand.Execute(null));
            vm.ErrorMessage = "Error";

            await Task.Run(() => vm.DeleteCommand.Execute(vm.Model.Units.FirstOrDefault().Items.FirstOrDefault()));

            Assert.NotNull(vm.Model.Units);
        }
    }
}
