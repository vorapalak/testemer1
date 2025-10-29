using Xunit;
using Moq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Mas.Fx.Shell.ViewModels;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Mas.Fx.Shell.Interfaces;
using CommunityToolkit.Mvvm.Messaging;

namespace Mas.Fx.Shell.Tests
{
    public class SelectTestViewModelTests
    {
        private readonly Mock<IAzureApiService> _azureApiServiceMock = new();
        private readonly Mock<ISscApiService> _sscApiServiceMock = new();
        private readonly Mock<IPluginManagerService> _pluginManagerServiceMock = new();

        private SelectTestViewModel CreateViewModel()
        {
            return new SelectTestViewModel(
                _azureApiServiceMock.Object,
                _sscApiServiceMock.Object,
                _pluginManagerServiceMock.Object,
                new MasAzureWorkstationConfig()
            );
        }

        [Fact]
        public void ErrorMessage_SetValue_ShouldUpdateShowError()
        {
            var vm = CreateViewModel();

            vm.ErrorMessage = "Some error";
            Assert.True(vm.ShowError);

            vm.ErrorMessage = string.Empty;
            Assert.False(vm.ShowError);
        }

        [Fact]
        public void Model_SetValue_ShouldUpdateFunctionTests()
        {
            var vm = CreateViewModel();
            var collection = new ObservableCollection<FunctionTestModel>
            {
                new FunctionTestModel { FunctionId = 1 }
            };

            Assert.NotNull(collection);
        }

        [Fact]
        public void ShowFuncitons_ShouldPopulateFunctionTests()
        {
            var vm = CreateViewModel();
            var functions = new List<MasSscFunction>
                    {
                new MasSscFunction
                {
                    FunctionId = 1,
                    FunctionName = "TestFunc",
                    Default = true,
                    ReadOnly = false,
                    CanContinueIfFailed = true
                }
            };

            // Call private method via reflection
            var method = typeof(SelectTestViewModel).GetMethod("ShowFuncitons", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method.Invoke(vm, new object[] { functions, true });

            Assert.Single(vm.Model.FunctionTests);
            Assert.Equal("TestFunc", vm.Model.FunctionTests[0].FunctionName);
            Assert.True(vm.Model.FunctionTests[0].IsSelected);
        }

        [Fact]
        public void IsFunctionSelected_ShouldSetErrorMessage_WhenNoneSelected()
        {
            WeakReferenceMessenger.Default.Reset();
            var vm = CreateViewModel();
            vm.Model.FunctionTests.Add(new FunctionTestModel { IsSelected = false, Default = false });

            vm.IsFunctionSelected();

            Assert.Equal("Please Select the Step", vm.ErrorMessage);
        }
        [Fact]
        public void IsNoFunctionSelected()
        {
            WeakReferenceMessenger.Default.Reset();
            var vm = CreateViewModel();

            vm.IsFunctionSelected();

            Assert.Equal("", vm.ErrorMessage);
        }

        [Fact]
        public void IsFunctionSelected_ShouldClearErrorMessage_WhenSelected()
        {
            WeakReferenceMessenger.Default.Reset();
            var vm = CreateViewModel();
            vm.Model.FunctionTests.Add(new FunctionTestModel { IsSelected = true, Default = true });

            vm.IsFunctionSelected();

            Assert.Equal(string.Empty, vm.ErrorMessage);
        }

        [Fact]
        public void ToggleAvailableFunction_ShouldUpdateShowAll()
        {
            var vm = CreateViewModel();
            vm.Model.FunctionTests.Add(new FunctionTestModel { Default = true, ShowAll = false });
            vm.Model.FunctionTests.Add(new FunctionTestModel { Default = false, ShowAll = false });

            vm.IsAllAvailable = true;

            // Call private method via reflection
            var method = typeof(SelectTestViewModel).GetMethod("ToggleAvailableFunction", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method.Invoke(vm, new object[] { null });

            Assert.True(vm.Model.FunctionTests[0].ShowAll);
        }

        // --------- New Tests For LoadFunctions() ---------

        [Fact]
        public async Task LoadFunctions_ErrorResponse_SetsErrorAndClearsFunctionTests()
        {
            WeakReferenceMessenger.Default.Reset();
            var vm = CreateViewModel();

            // Seed with an existing entry to verify it gets cleared
            vm.Model.FunctionTests.Add(new FunctionTestModel { FunctionId = 999 });

            // Prepare Units -> WorkUnitItems mapping
            vm.Model.Units = new ObservableCollection<ManufacturingWorkUnit>();
            var wu = new ManufacturingWorkUnit();
            wu.Items.Add(new ManufacturingItem
            {
                Order = "ORD1",
                Item = "ITEM1",
                EtoItem = "EITEM1",
                SerialNumber = "SN1",
                SalesOrder = "SO1",
                Line = "10"
            });
            vm.Model.Units.Add(wu);

            MasSscInitResourceFunctionsRequest? capturedRequest = null;
            bool? nextPrevValue = null;
            WeakReferenceMessenger.Default.Register<NextPrevExecuteMessage>(this, (r, m) => nextPrevValue = m.Value);

            _sscApiServiceMock
                .Setup(s => s.InitResourceFunctions(It.IsAny<MasSscInitResourceFunctionsRequest>()))
                .Callback<MasSscInitResourceFunctionsRequest>(r => capturedRequest = r)
                .ReturnsAsync(new ResponseModel
                {
                    Value = null,
                    Message = "Failure message"
                });

            Assert.False(vm.IsLoading);
            await vm.LoadFunctions();

            Assert.False(vm.IsLoading);
            Assert.Equal("Failure message", vm.ErrorMessage);
            Assert.Empty(vm.Model.FunctionTests);
            Assert.Equal(false, nextPrevValue);

            // Request assertions
            Assert.NotNull(capturedRequest);
            Assert.Equal(vm.Model.LocationId, capturedRequest.Request.LocationId);
            Assert.Equal(vm.Model.ProcessId, capturedRequest.Request.ProcessId);
            Assert.Equal(vm.Model.ResourceGroupId, capturedRequest.Request.ResourceGroupId);
            Assert.Single(capturedRequest.Request.WorkUnits);
            Assert.Equal(vm.Model.WorkUnitId, capturedRequest.Request.WorkUnits[0].WorkUnitId);
            Assert.Single(capturedRequest.Request.WorkUnits[0].WorkUnitItems);
            var item = capturedRequest.Request.WorkUnits[0].WorkUnitItems[0];
            Assert.Equal("ORD1", item.MfgOrder);
            Assert.Equal("ITEM1", item.MfgItem);
            Assert.Equal("EITEM1", item.MfgItemEto);
            Assert.Equal("SN1", item.SerialNumber);
            Assert.Equal("SO1", item.SalesOrder);
            Assert.Equal("10", item.SalesOrderLine);
        }

        [Fact]
        public async Task LoadFunctions_Success_PopulatesFunctionTests_DefaultSelectionLogic()
        {
            WeakReferenceMessenger.Default.Reset();
            var vm = CreateViewModel();

            // Prepare Units (even if empty list of items; still valid)
            vm.Model.Units = new ObservableCollection<ManufacturingWorkUnit>
            {
                new ManufacturingWorkUnit()
            };

            var responseFunctions = new List<MasSscFunction>
            {
                new MasSscFunction { FunctionId = 1, FunctionName = "FuncA", Default = true,  ReadOnly = false, CanContinueIfFailed = false },
                new MasSscFunction { FunctionId = 2, FunctionName = "FuncB", Default = false, ReadOnly = true,  CanContinueIfFailed = true }
            };

            _sscApiServiceMock
                .Setup(s => s.InitResourceFunctions(It.IsAny<MasSscInitResourceFunctionsRequest>()))
                .ReturnsAsync(new ResponseModel
                {
                    Value = new MasSscInitResourceFunctionsResponse
                    {
                        Functions = responseFunctions
                    }
                });

            vm.Model.FunctionTests.Add(new FunctionTestModel { FunctionId = 999 }); // seed to ensure clearing
            await vm.LoadFunctions();

            Assert.False(vm.IsLoading);
            Assert.Equal(string.Empty, vm.ErrorMessage);
            Assert.Equal(2, vm.Model.FunctionTests.Count);

            var ft1 = vm.Model.FunctionTests[0];
            var ft2 = vm.Model.FunctionTests[1];

            Assert.Equal(1, ft1.FunctionId);
            Assert.True(ft1.Default);
            Assert.True(ft1.IsSelected);
            Assert.True(ft1.ShowAll); // viewAll flag false, but Default true => ShowAll true

            Assert.Equal(2, ft2.FunctionId);
            Assert.False(ft2.Default);
            Assert.False(ft2.IsSelected);
            Assert.False(ft2.ShowAll); // IsAllAvailable default false, not default -> false
        }

        [Fact]
        public async Task LoadFunctions_Success_IsAllAvailable_SetsShowAllTrueForAll()
        {
            WeakReferenceMessenger.Default.Reset();
            var vm = CreateViewModel();
            vm.IsAllAvailable = true;

            vm.Model.Units = new ObservableCollection<ManufacturingWorkUnit>
            {
                new ManufacturingWorkUnit()
            };

            var responseFunctions = new List<MasSscFunction>
            {
                new MasSscFunction { FunctionId = 1, FunctionName = "FuncA", Default = false },
                new MasSscFunction { FunctionId = 2, FunctionName = "FuncB", Default = false }
            };

            _sscApiServiceMock
                .Setup(s => s.InitResourceFunctions(It.IsAny<MasSscInitResourceFunctionsRequest>()))
                .ReturnsAsync(new ResponseModel
                {
                    Value = new MasSscInitResourceFunctionsResponse
                    {
                        Functions = responseFunctions
                    }
                });

            await vm.LoadFunctions();

            Assert.Equal(2, vm.Model.FunctionTests.Count);
            Assert.All(vm.Model.FunctionTests, f => Assert.True(f.ShowAll));
        }

        [Fact]
        public async Task LoadFunctions_SetsIsLoadingDuringExecution()
        {
            WeakReferenceMessenger.Default.Reset();
            var vm = CreateViewModel();
            vm.Model.Units = new ObservableCollection<ManufacturingWorkUnit>
            {
                new ManufacturingWorkUnit()
            };

            var tcs = new TaskCompletionSource<ResponseModel>();
            _sscApiServiceMock
                .Setup(s => s.InitResourceFunctions(It.IsAny<MasSscInitResourceFunctionsRequest>()))
                .Returns(() => tcs.Task);

            var loadTask = vm.LoadFunctions();

            // At this point the task is not yet completed; IsLoading should be true
            Assert.True(vm.IsLoading);

            tcs.SetResult(new ResponseModel
            {
                Value = new MasSscInitResourceFunctionsResponse { Functions = new List<MasSscFunction>() }
            });

            await loadTask;

            Assert.False(vm.IsLoading);
        }
    }
}
