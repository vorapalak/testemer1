using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class EditStepViewModel : ObservableObject, ICommonPageViewModel<EditStepModel>
    {
        [ObservableProperty]
        private EditStepModel model = new();


        [ObservableProperty]
        private FunctionResourceWorkUnit functionResourceWorkUnit;

        [ObservableProperty]
        private ObservableCollection<FunctionResourceWorkUnit> functionResourceWorkUnits = new();

        public ObservableCollection<WorkUnitTab> TempTabs { get; } = new();

        [ObservableProperty]
        private ObservableCollection<WorkUnitTab> tabs = new();

        [ObservableProperty]
        private bool showResources;

        public EditStepViewModel()
        {

        }

        public void GetResources()
        {
            foreach (var func in model.FunctionTests)
            {
                var functionWorkUnit = new FunctionResourceWorkUnit
                {
                    FunctionId = func.FunctionId,
                    FunctionName = func.FunctionName,
                    Default = func.Default,
                    ReadOnly = func.ReadOnly
                };

                foreach (var step in func.FunctionSteps)
                {
                    var headerNames = step.ResourceParameters
                        .Select(rp => rp.Name)
                        .Distinct();

                    foreach (var headerName in headerNames)
                    {
                        if (!functionWorkUnit.FunctionResourceHeaders.Any(x => x.HeaderName == headerName))
                        {
                            functionWorkUnit.FunctionResourceHeaders.Add(new FunctionResourceHeader
                            {
                                HeaderName = headerName,
                                FunctionStepId = step.FunctionId
                            });
                        }
                    }

                    foreach (var headerName in headerNames)
                    {
                        foreach (var rp in step.ResourceParameters.Where(rp => rp.Name == headerName))
                        {
                            var funcResource = new FunctionResource
                            {
                                FunctionStepId = step.FunctionId,
                                HeaderName = headerName,
                                Lov = rp.Lov.Select(x => x.Value).ToList(),
                                ReadOnly = rp.ReadOnly,
                                ResourceValue = rp.Value?.ToString()
                            };
                            if (!funcResource.ReadOnly)
                            {
                                UpdateEditability(rp, funcResource);
                            }

                            functionWorkUnit.FunctionResources.Add(funcResource);
                        }
                    }

                    foreach (var wuParam in step.WorkUnitParameters)
                    {
                        var workUnitTab = new WorkUnitTab
                        {
                            FunctionId = func.FunctionId,
                            FunctionStepId = step.FunctionId,
                            WorkUnitId = wuParam.WorkUnitId,
                            Content = new TabContent()
                        };
                        foreach (MasSscParameter masParam in wuParam.Parameters)
                        {
                            var wUnitParameter = new WorkUnitParameter
                            {
                                Id = int.TryParse(masParam.Id, out var idVal) ? idVal : 0,
                                Name = masParam.Name,
                                Value = masParam.Value?.ToString(),                              
                                ReadOnly = masParam.ReadOnly,
                                ParameterGroupName = masParam.ParameterGroupName,
                                TextValue = masParam.ReadOnly && masParam.Value!=null ? masParam.Value.ToString() : string.Empty,
                                PlanValue = masParam.ReadOnly && masParam.Value != null ? masParam.Value.ToString() : string.Empty,
                                Lov = masParam.Lov.Select(x => x.Value).ToList()
                            };
                            if (!wUnitParameter.ReadOnly)
                            {
                                UpdateEditabilityWorkUnits(masParam, wUnitParameter);
                            }

                            workUnitTab.Content.WorkParameters.Add(wUnitParameter);
                        }
                        TempTabs.Add(workUnitTab);
                    }
                }

                functionResourceWorkUnits.Add(functionWorkUnit);
            }

            foreach (var func in functionResourceWorkUnits)
            {
                foreach (var headers in func.FunctionResourceHeaders)
                {
                    foreach (var item in func.FunctionResources.Where(item => item.HeaderName == headers.HeaderName))
                    {
                        headers.FunctionResources.Add(item);
                    }
                }
            }

            foreach (var function in functionResourceWorkUnits)
            {
                function.FunctionResources.Clear();
            }

            FunctionResourceWorkUnit = functionResourceWorkUnits.FirstOrDefault()!;
            SetFunctionSelected();
        }

        public void SetFunctionSelected()
        {
            if (FunctionResourceWorkUnit != null)
            {
                FunctionResourceWorkUnit.IsSelected = true;

                if (FunctionResourceWorkUnit.FunctionResourceHeaders.Count > 0)
                {
                    if (FunctionResourceWorkUnit?.FunctionResourceHeaders?.FirstOrDefault()!.FunctionResources.Count > 1)
                    {
                        ShowResources = true;
                    }
                    else
                    {
                        ShowResources = false;
                    }
                }
                SetResources();
            }
        }

        public void SetResources()
        {

            if (FunctionResourceWorkUnit?.FunctionResourceHeaders?.Count > 0)
            {
                var lst = TempTabs.Where(p => p.FunctionId == FunctionResourceWorkUnit.FunctionId).ToList();
                Tabs = new ObservableCollection<WorkUnitTab>(lst);
                var resource = FunctionResourceWorkUnit?.FunctionResourceHeaders.FirstOrDefault()?.FunctionResources.FirstOrDefault();
                if (resource != null)
                {
                    SetSelectedResource(resource);
                    resource.IsSelected = true;
                    SetTabs(resource);
                }
            }
            else
            {
                var resource = FunctionResourceWorkUnit?.FunctionResourceHeaders.FirstOrDefault()?.FunctionResources.FirstOrDefault();

                if (resource == null)
                {
                    var lst = TempTabs.Where(p => p.FunctionId == FunctionResourceWorkUnit.FunctionId).ToList();
                    Tabs = new ObservableCollection<WorkUnitTab>(lst);

                }
            }
            WeakReferenceMessenger.Default.Send(new EditStepLoaded("Loaded"));
        }

        public void SetSelectedResource(FunctionResource? resource)
        {
            if (FunctionResourceWorkUnit == null || resource == null) return;

            foreach (var record in FunctionResourceWorkUnit.FunctionResourceHeaders)
            {
                foreach (var item in record.FunctionResources)
                {
                    item.IsSelected = resource.FunctionStepId == item.FunctionStepId;
                }
            }
        }

        public void UpdateEditability(MasSscParameter parameter, FunctionResource executionParameter)
        {
            if (IsSingleValue(parameter.Lov))
            {
                executionParameter.IsEditableTextBox = true;
                executionParameter.IsEditableComboBox = false;
                executionParameter.TextValue = parameter.Value?.ToString() ?? string.Empty;
            }
            else if (IsMultipleValues(parameter.Lov))
            {
                executionParameter.IsEditableTextBox = false;
                executionParameter.IsEditableComboBox = true;
                executionParameter.DropdownValues = (parameter.Lov.Select(item => item.Value).ToList());
                executionParameter.TextValue = parameter.Value?.ToString() ?? string.Empty;
            }
        }

        public void UpdateEditabilityWorkUnits(MasSscParameter parameter, WorkUnitParameter executionParameter)
        {
            if (IsSingleValue(parameter.Lov))
            {
                executionParameter.IsEditableTextBox = true;
                executionParameter.IsEditableComboBox = false;
                executionParameter.TextValue = parameter.Value?.ToString() ?? string.Empty;
                executionParameter.PlanValue = executionParameter.TextValue;
            }
            else if (IsMultipleValues(parameter.Lov))
            {
                executionParameter.IsEditableTextBox = false;
                executionParameter.IsEditableComboBox = true;
                executionParameter.DropdownValues = (parameter.Lov.Select(item => item.Value).ToList());
                executionParameter.TextValue = parameter.Value?.ToString() ?? string.Empty;
                executionParameter.PlanValue = parameter.Value?.ToString() ?? string.Empty;
            }
        }

        private static bool IsSingleValue(object value)
        {
            return value is IEnumerable<object> enumerable && enumerable.Count() == 1;
        }

        private static bool IsMultipleValues(object value)
        {
            return value is IEnumerable enumerable && !(value is string) && enumerable.Cast<object>().Count() > 1;
        }

        public void SetTabs(FunctionResource resource)
        {
            var lst = TempTabs.Where(p => p.FunctionStepId == resource.FunctionStepId).ToList();
            Tabs = new ObservableCollection<WorkUnitTab>(lst);
        }
    }

}
