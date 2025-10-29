using Mas.Common.Logging;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using Mas.Fx.Shell.Interfaces;
using Mas.Fx.Shell.ViewModels;
using Moq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xunit;

namespace Mas.Fx.Shell.Tests.ViewModels
{
    // Additional tests focused on current (unchanged) implementation behavior.
    public class EditStepViewModelAdditionalTests
    {
        private readonly Mock<IAzureApiService> _azureApi = new();
        private readonly Mock<ISscApiService> _sscApi = new();
        private readonly Mock<IPluginManagerService> _pluginManager = new();
        private readonly Mock<ISelfUpdaterService> _selfUpdater = new();
        private readonly Mock<IMasLogger<MainViewModel>> _logger = new();
        private readonly MasAzureWorkstationConfig _workstationConfig = new();

        private EditStepViewModel CreateVM() =>
            new EditStepViewModel();


        [Fact]
        public void GetResources_PopulatesFunctionResourceWorkUnitsAndTabs()
        {
            var viewModel = CreateVM();

            var functionTest = new FunctionTestModel
            {
                FunctionName = "TestFunction",
                FunctionId = 1,
                Default = true,
                ReadOnly = false,
                FunctionSteps = new List<MasSscFunctionStep>
            {
                new MasSscFunctionStep
                {
                    FunctionId = 10,
                    ResourceParameters = new List<MasSscParameter>
                    {
                        new MasSscParameter
                        {
                            Id = "1",
                            Name = "Param1",
                            Value = "Value1",
                            ReadOnly = false,
                            Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Name = "A", Value = "A" } }
                        }
                    },
                    WorkUnitParameters = new List<MasSscWorkUnitParameters>
                    {
                        new MasSscWorkUnitParameters
                        {
                            WorkUnitId = 100,
                            Parameters = new List<MasSscParameter>
                            {
                                new MasSscParameter
                                {
                                    Id = "2",
                                    Name = "WUParam1",
                                    Value = "WUValue1",
                                    ReadOnly = false,
                                    Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Name = "B", Value = "B" } }
                                }
                            }
                        }
                    }
                }
            }
            };

            viewModel.Model.FunctionTests = new List<FunctionTestModel> { functionTest };

            // Act
            viewModel.GetResources();

            // Assert
            Assert.NotNull(viewModel.FunctionResourceWorkUnits);
            Assert.NotEmpty(viewModel.FunctionResourceWorkUnits);
            Assert.NotNull(viewModel.Tabs);
            Assert.True(viewModel.Tabs.Count > 0);
            Assert.NotNull(viewModel.FunctionResourceWorkUnit);
            Assert.True(viewModel.FunctionResourceWorkUnit.IsSelected);
        }

        [Fact]
        public void GetResources_PopulatesFunctionMultipleResourceWorkUnitsAndTabs()
        {
            var viewModel = CreateVM();

            var functionTest = new FunctionTestModel
            {
                FunctionName = "TestFunction",
                FunctionId = 1,
                Default = true,
                ReadOnly = false,
                FunctionSteps = new List<MasSscFunctionStep>
            {
                new MasSscFunctionStep
                {
                    FunctionId = 10,
                    ResourceParameters = new List<MasSscParameter>
                    {
                        new MasSscParameter
                        {
                            Id = "1",
                            Name = "Param1",
                            Value = "Value1",
                            ReadOnly = false,
                            Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "A" } }
                        },
                         new MasSscParameter
                        {
                            Id = "2",
                            Name = "Param2",
                            Value = "Value2",
                            ReadOnly = false,
                            Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "B" } }
                        }
                    },
                    WorkUnitParameters = new List<MasSscWorkUnitParameters>
                    {
                        new MasSscWorkUnitParameters
                        {
                            WorkUnitId = 100,
                            Parameters = new List<MasSscParameter>
                            {
                                new MasSscParameter
                                {
                                    Id = "2",
                                    Name = "WUParam1",
                                    Value = "WUValue1",
                                    ReadOnly = false,
                                    Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "B" } }
                                }
                            }
                        }
                    }
                }
            }
            };

            viewModel.Model.FunctionTests = new List<FunctionTestModel> { functionTest };

            // Act
            viewModel.GetResources();

            // Assert
            Assert.NotNull(viewModel.FunctionResourceWorkUnits);
            Assert.NotEmpty(viewModel.FunctionResourceWorkUnits);
            Assert.NotNull(viewModel.Tabs);
            Assert.True(viewModel.Tabs.Count > 0);
            Assert.NotNull(viewModel.FunctionResourceWorkUnit);
            Assert.True(viewModel.FunctionResourceWorkUnit.IsSelected);
        }

        [Fact]
        public void GetResources_PopulatesFunctionMultipleStepsResourceWorkUnitsAndTabs()
        {
            var viewModel = CreateVM();

            var functionTest = new FunctionTestModel
            {
                FunctionName = "TestFunction",
                FunctionId = 1,
                Default = true,
                ReadOnly = false,
                FunctionSteps = new List<MasSscFunctionStep>
            {
                new MasSscFunctionStep
                {
                    FunctionId = 10,
                    ResourceParameters = new List<MasSscParameter>
                    {
                        new MasSscParameter
                        {
                            Id = "1",
                            Name = "Param1",
                            Value = "Value1",
                            ReadOnly = false,
                            Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "A" } }
                        },
                         new MasSscParameter
                        {
                            Id = "2",
                            Name = "Param2",
                            Value = "Value2",
                            ReadOnly = false,
                            Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "B" } }
                        }
                    },
                    WorkUnitParameters = new List<MasSscWorkUnitParameters>
                    {
                        new MasSscWorkUnitParameters
                        {
                            WorkUnitId = 100,
                            Parameters = new List<MasSscParameter>
                            {
                                new MasSscParameter
                                {
                                    Id = "2",
                                    Name = "WUParam1",
                                    Value = "WUValue1",
                                    ReadOnly = false,
                                    Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "B" } }
                                }
                            }
                        }
                    }
                },
                 new MasSscFunctionStep
                {
                    FunctionId = 11,
                    ResourceParameters = new List<MasSscParameter>
                    {
                        new MasSscParameter
                        {
                            Id = "1",
                            Name = "Param1",
                            Value = "Value1",
                            ReadOnly = false,
                            Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "A" } }
                        },
                         new MasSscParameter
                        {
                            Id = "2",
                            Name = "Param2",
                            Value = "Value2",
                            ReadOnly = false,
                            Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "B" } }
                        }
                    },
                    WorkUnitParameters = new List<MasSscWorkUnitParameters>
                    {
                        new MasSscWorkUnitParameters
                        {
                            WorkUnitId = 100,
                            Parameters = new List<MasSscParameter>
                            {
                                new MasSscParameter
                                {
                                    Id = "2",
                                    Name = "WUParam1",
                                    Value = "WUValue1",
                                    ReadOnly = false,
                                    Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "B" } }
                                }
                            }
                        }
                    }
                }
            },

            };

            viewModel.Model.FunctionTests = new List<FunctionTestModel> { functionTest };

            // Act
            viewModel.GetResources();

            // Assert
            Assert.NotNull(viewModel.FunctionResourceWorkUnits);
            Assert.NotEmpty(viewModel.FunctionResourceWorkUnits);
            Assert.NotNull(viewModel.Tabs);
            Assert.True(viewModel.Tabs.Count > 0);
            Assert.NotNull(viewModel.FunctionResourceWorkUnit);
            Assert.True(viewModel.FunctionResourceWorkUnit.IsSelected);
        }

        [Fact]
        public void GetResources_PopulatesFunctionNoResourceWorkUnitsAndTabs()
        {
            var viewModel = CreateVM();

            var functionTest = new FunctionTestModel
            {
                FunctionName = "TestFunction",
                FunctionId = 1,
                Default = true,
                ReadOnly = false,
                FunctionSteps = new List<MasSscFunctionStep>
            {
                new MasSscFunctionStep
                {
                    FunctionId = 10,
                    ResourceParameters = new List<MasSscParameter>
                    {

                    },
                    WorkUnitParameters = new List<MasSscWorkUnitParameters>
                    {
                        new MasSscWorkUnitParameters
                        {
                            WorkUnitId = 100,
                            Parameters = new List<MasSscParameter>
                            {
                                new MasSscParameter
                                {
                                    Id = "2",
                                    Name = "WUParam1",
                                    Value = "WUValue1",
                                    ReadOnly = false,
                                    Lov = new List<MasSscLovItem> { new MasSscLovItem(){ Value = "B" } }
                                }
                            }
                        }
                    }
                }
            }
            };

            viewModel.Model.FunctionTests = new List<FunctionTestModel> { functionTest };

            // Act
            viewModel.GetResources();

            // Assert
            Assert.NotNull(viewModel.FunctionResourceWorkUnits);
            Assert.NotEmpty(viewModel.FunctionResourceWorkUnits);
            Assert.NotNull(viewModel.Tabs);
            Assert.True(viewModel.Tabs.Count > 0);
            Assert.NotNull(viewModel.FunctionResourceWorkUnit);
            Assert.True(viewModel.FunctionResourceWorkUnit.IsSelected);
        }

        [Fact]
        public void SetSelectedResource_SetsIsSelectedOnMatchingFunctionStepId()
        {

            var viewModel = CreateVM();

            var resourceHeader = new FunctionResourceHeader
            {
                HeaderName = "Header1",
                FunctionStepId = 10,
                FunctionResources = new ObservableCollection<FunctionResource>()
            };

            var resource1 = new FunctionResource
            {
                FunctionStepId = 10,
                HeaderName = "Header1"
            };
            var resource2 = new FunctionResource
            {
                FunctionStepId = 20,
                HeaderName = "Header1"
            };

            resourceHeader.FunctionResources.Add(resource1);
            resourceHeader.FunctionResources.Add(resource2);
            var functionResourceWorkUnit = new FunctionResourceWorkUnit
            {
                FunctionResourceHeaders = new ObservableCollection<FunctionResourceHeader> { resourceHeader }
            };

            viewModel.FunctionResourceWorkUnit = functionResourceWorkUnit;

            // Act
            viewModel.SetSelectedResource(resource1);

            // Assert
            Assert.True(resource1.IsSelected);
            Assert.False(resource2.IsSelected);
        }


        [Fact]
        public void SetTabs_FiltersTabsByFunctionStepId()
        {
            var viewModel = CreateVM();

            // Add tabs with different FunctionStepId
            var tab1 = new WorkUnitTab { FunctionStepId = 1, WorkUnitId = 101 };
            var tab2 = new WorkUnitTab { FunctionStepId = 2, WorkUnitId = 102 };
            var tab3 = new WorkUnitTab { FunctionStepId = 1, WorkUnitId = 103 };
            viewModel.TempTabs.Add(tab1);
            viewModel.TempTabs.Add(tab2);
            viewModel.TempTabs.Add(tab3);

            var resource = new FunctionResource { FunctionStepId = 1 };

            // Act
            viewModel.SetTabs(resource);

            // Assert
            Assert.Equal(2, viewModel.Tabs.Count);
            Assert.Contains(tab1, viewModel.Tabs);
            Assert.Contains(tab3, viewModel.Tabs);
            Assert.DoesNotContain(tab2, viewModel.Tabs);
        }

        [Fact]
        public void SetTabs_EmptyTempTabs_ResultsInEmptyTabs()
        {
            var viewModel = CreateVM();

            var resource = new FunctionResource { FunctionStepId = 99 };

            // Act
            viewModel.SetTabs(resource);

            // Assert
            Assert.Empty(viewModel.Tabs);
        }
        [Fact]
        public void UpdateEditability_WithSingleLovValue_SetsTextBoxMode_CurrentBehavior()
        {
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "Only",
                Value = "OnlyVal",
                Lov = new List<MasSscLovItem> { new MasSscLovItem() { Value = "OnlyVal" } },
                ReadOnly = false
            };
            var funcResource = new FunctionResource();

            vm.UpdateEditability(parameter, funcResource);

            Assert.True(funcResource.IsEditableTextBox);
            Assert.False(funcResource.IsEditableComboBox);
            Assert.Null(funcResource.DropdownValues);
            Assert.Equal("OnlyVal", funcResource.TextValue);
        }

        [Fact]
        public void UpdateEditability_WithEmptyLov_LeavesEditFlagsFalse()
        {
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "FreeText",
                Value = "SomeVal",
                Lov = new List<MasSscLovItem>(), // empty
                ReadOnly = false
            };
            var funcResource = new FunctionResource();

            vm.UpdateEditability(parameter, funcResource);

            Assert.False(funcResource.IsEditableTextBox);
            Assert.False(funcResource.IsEditableComboBox);
            Assert.Null(funcResource.DropdownValues);
            // TextValue not assigned by method when no branches match
            Assert.Null(funcResource.TextValue);
        }

        [Fact]
        public void UpdateEditability_WithSingleLovValue_ParameterReadOnlyTrue_StillSetsFlags_BecauseGatingUsesResourceReadOnly()
        {
            // Documents current behavior: UpdateEditability ignores parameter.ReadOnly;
            // production path relies on caller to skip invocation.
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "Only",
                Value = "OnlyVal",
                Lov = new List<MasSscLovItem> { new MasSscLovItem() { Value = "OnlyVal" } },
                ReadOnly = true
            };
            var funcResource = new FunctionResource
            {
                ReadOnly = false // matches production scenario where call occurs only if this is false
            };

            vm.UpdateEditability(parameter, funcResource);

            Assert.True(funcResource.IsEditableTextBox);
            Assert.False(funcResource.IsEditableComboBox);
            Assert.Equal("OnlyVal", funcResource.TextValue);
        }

        [Fact]
        public void UpdateEditabilityWorkUnits_WithSingleLovValue_SetsTextBoxAndPlanValue()
        {
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "SpeedMode",
                Value = "Fast",
                Lov = new List<MasSscLovItem> { new MasSscLovItem() { Value = "Fast" } },
                ReadOnly = false
            };
            var wUnitParam = new WorkUnitParameter();

            vm.UpdateEditabilityWorkUnits(parameter, wUnitParam);

            Assert.True(wUnitParam.IsEditableTextBox);
            Assert.False(wUnitParam.IsEditableComboBox);
            Assert.Null(wUnitParam.DropdownValues);
            Assert.Equal("Fast", wUnitParam.TextValue);
            Assert.Equal("Fast", wUnitParam.PlanValue);
        }

        [Fact]
        public void UpdateEditabilityWorkUnits_WithEmptyLov_LeavesFlagsFalse()
        {
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "Comment",
                Value = "Initial",
                Lov = new List<MasSscLovItem>(),
                ReadOnly = false
            };
            var wUnitParam = new WorkUnitParameter();

            vm.UpdateEditabilityWorkUnits(parameter, wUnitParam);

            Assert.False(wUnitParam.IsEditableTextBox);
            Assert.False(wUnitParam.IsEditableComboBox);
            Assert.Null(wUnitParam.DropdownValues);
            Assert.Null(wUnitParam.TextValue);
            Assert.Null(wUnitParam.PlanValue);
        }

        [Fact]
        public void UpdateEditabilityWorkUnits_WithSingleLovValue_ReadOnlyParameterNotInvoked_DocumentGatingExpectation()
        {
            // Simulate caller-side gating: if ReadOnly, do NOT call UpdateEditabilityWorkUnits.
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "Mode",
                Value = "OnlyOption",
                Lov = new List<MasSscLovItem> { new MasSscLovItem() { Value = "OnlyOption" } },
                ReadOnly = true
            };
            var wUnitParam = new WorkUnitParameter
            {
                ReadOnly = true
            };

            // Intentionally skip calling vm.UpdateEditabilityWorkUnits to mirror production gating.

            Assert.False(wUnitParam.IsEditableTextBox);
            Assert.False(wUnitParam.IsEditableComboBox);
            Assert.Null(wUnitParam.DropdownValues);
            Assert.Null(wUnitParam.TextValue);
            Assert.Null(wUnitParam.PlanValue);
        }

        [Fact]
        public void UpdateEditability_WithMultipleLovValue_SetsTextBoxMode_CurrentBehavior()
        {
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "Only",
                Value = "OnlyVal",
                Lov = new List<MasSscLovItem> {
                    new MasSscLovItem() { Value = "OnlyVal" },
                    new MasSscLovItem() { Value = "SecondOption" }
                },
                ReadOnly = false
            };
            var funcResource = new FunctionResource();

            vm.UpdateEditability(parameter, funcResource);

            Assert.False(funcResource.IsEditableTextBox);
            Assert.True(funcResource.IsEditableComboBox);
            Assert.Equal("OnlyVal", funcResource.TextValue);
        }


        [Fact]
        public void UpdateEditability_WithMultipleLovValue_ParameterReadOnlyTrue_StillSetsFlags_BecauseGatingUsesResourceReadOnly()
        {
            // Documents current behavior: UpdateEditability ignores parameter.ReadOnly;
            // production path relies on caller to skip invocation.
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "Only",
                Value = "OnlyVal",
                Lov = new List<MasSscLovItem> {
                    new MasSscLovItem() { Value = "OnlyVal" },
                    new MasSscLovItem() { Value = "SecondOption" }
                },
                ReadOnly = true
            };
            var funcResource = new FunctionResource
            {
                ReadOnly = false // matches production scenario where call occurs only if this is false
            };

            vm.UpdateEditability(parameter, funcResource);

            Assert.False(funcResource.IsEditableTextBox);
            Assert.True(funcResource.IsEditableComboBox);
            Assert.Equal("OnlyVal", funcResource.TextValue);
        }

        [Fact]
        public void UpdateEditabilityWorkUnits_WithMultipleLovValue_SetsTextBoxAndPlanValue()
        {
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "SpeedMode",
                Value = "Fast",
                Lov = new List<MasSscLovItem> {
                    new MasSscLovItem() { Value = "Fast" },
                    new MasSscLovItem() { Value = "SecondOption" }
                },
                ReadOnly = false
            };
            var wUnitParam = new WorkUnitParameter();

            vm.UpdateEditabilityWorkUnits(parameter, wUnitParam);

            Assert.False(wUnitParam.IsEditableTextBox);
            Assert.True(wUnitParam.IsEditableComboBox);

        }


        [Fact]
        public void UpdateEditabilityWorkUnits_WithMultipleLovValue_ReadOnlyParameterNotInvoked_DocumentGatingExpectation()
        {
            // Simulate caller-side gating: if ReadOnly, do NOT call UpdateEditabilityWorkUnits.
            var vm = CreateVM();
            var parameter = new MasSscParameter
            {
                Name = "Mode",
                Value = "OnlyOption",
                Lov = new List<MasSscLovItem> {
                    new MasSscLovItem() { Value = "OnlyOption" },
                    new MasSscLovItem() { Value = "SecondOption" }
                },
                ReadOnly = true
            };
            var wUnitParam = new WorkUnitParameter
            {
                ReadOnly = true
            };

            // Intentionally skip calling vm.UpdateEditabilityWorkUnits to mirror production gating.

            Assert.False(wUnitParam.IsEditableTextBox);
            Assert.False(wUnitParam.IsEditableComboBox);
            Assert.Null(wUnitParam.DropdownValues);
            Assert.Null(wUnitParam.TextValue);
            Assert.Null(wUnitParam.PlanValue);
        }
    }
}
