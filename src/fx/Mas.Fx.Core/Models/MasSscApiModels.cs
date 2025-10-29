using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Mas.Fx.Core.Models
{

    #region -------------- InitWorkstation() models --------------

    public class MasSscWorkstation
    {
        [JsonPropertyName("resourceGroupName")]
        public string ResourceGroupName { get; set; }

        [JsonPropertyName("resources")]
        public List<MasSscResource> Resources { get; set; } = new();

        [JsonPropertyName("processes")]
        public List<MasSscProcess> Processes { get; set; } = new();

        [JsonPropertyName("validEmployees")]
        public List<MasSscEmployee> ValidEmployees { get; set; } = new();
    }

    public class MasSscResource
    {
        [JsonPropertyName("resourceId")]
        public int ResourceId { get; set; }

        [JsonPropertyName("resourceName")]
        public string ResourceName { get; set; }

        [JsonPropertyName("workUnits")]
        public List<MasSscWorkUnit> WorkUnits { get; set; } = new();

        [JsonPropertyName("resourceComChannels")]
        public List<MasSscComChannel> ResourceComChannels { get; set; } = new();
    }

    public class MasSscWorkUnit
    {
        [JsonPropertyName("workUnitId")]
        public int WorkUnitId { get; set; }

        [JsonPropertyName("workUnitName")]
        public string WorkUnitName { get; set; }

        [JsonPropertyName("workunitComChannels")]
        public List<MasSscComChannel> WorkunitComChannels { get; set; } = new();
    }

    public class MasSscComChannel
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }
    }

    public class MasSscProcess
    {
        [JsonPropertyName("processId")]
        public int ProcessId { get; set; }

        [JsonPropertyName("processName")]
        public string ProcessName { get; set; }
    }

    public class MasSscEmployee
    {
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }

        [JsonPropertyName("employeeName")]
        public string EmployeeName { get; set; }
    }

    #endregion

    #region -------------- InitResourceFunctions() models --------------

    public class MasSscInitResourceFunctionsRequest
    {
        [JsonPropertyName("request")]
        public MasSscInitResourceFunctionsRequestBody Request { get; set; }
    }

    public class MasSscInitResourceFunctionsRequestBody
    {
        [JsonPropertyName("locationId")]
        public int LocationId { get; set; }

        [JsonPropertyName("resourceGroupId")]
        public int ResourceGroupId { get; set; }

        [JsonPropertyName("processId")]
        public int ProcessId { get; set; }

        [JsonPropertyName("workUnits")]
        public List<MasSscFilledWorkUnit> WorkUnits { get; set; } = new();
    }

    public class MasSscFilledWorkUnit
    {
        [JsonPropertyName("workUnitId")]
        public int WorkUnitId { get; set; }

        [JsonPropertyName("workUnitItems")]
        public List<MasSscWorkUnitItem> WorkUnitItems { get; set; } = new();
    }

    public class MasSscWorkUnitItem
    {
        [JsonPropertyName("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonPropertyName("mfgOrder")]
        public string MfgOrder { get; set; }

        [JsonPropertyName("mfgItem")]
        public string MfgItem { get; set; }

        [JsonPropertyName("mfgItemEto")]
        public string MfgItemEto { get; set; }

        [JsonPropertyName("salesOrder")]
        public string SalesOrder { get; set; }

        [JsonPropertyName("salesOrderLine")]
        public string SalesOrderLine { get; set; }

    }

    public class MasSscInitResourceFunctionsResponse
    {
        [JsonPropertyName("functions")]
        public List<MasSscFunction> Functions { get; set; }
    }

    public class MasSscFunction
    {
        [JsonPropertyName("functionId")]
        public int FunctionId { get; set; }

        [JsonPropertyName("functionName")]
        public string FunctionName { get; set; }

        [JsonPropertyName("default")]
        public bool Default { get; set; }

        [JsonPropertyName("readOnly")]
        public bool ReadOnly { get; set; }

        [JsonPropertyName("canContinueIfFailed")]
        public bool CanContinueIfFailed { get; set; }

        [JsonPropertyName("functionSteps")]
        public List<MasSscFunctionStep> FunctionSteps { get; set; } = new();
    }

    public class MasSscFunctionStep
    {
        [JsonPropertyName("functionId")]
        public int FunctionId { get; set; }

        [JsonPropertyName("resourceParameters")]
        public List<MasSscParameter> ResourceParameters { get; set; } = new();

        [JsonPropertyName("workUnitParameters")]
        public List<MasSscWorkUnitParameters> WorkUnitParameters { get; set; } = new();
    }

    public class MasSscResourceParameter
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("value")]
        public object Value { get; set; }

        [JsonPropertyName("readOnly")]
        public bool ReadOnly { get; set; }

        [JsonPropertyName("addToWorkUnitCaption")]
        public bool AddToWorkUnitCaption { get; set; }

        [JsonPropertyName("lov")]
        public List<string> Lov { get; set; } = new();
    }

    public class MasSscWorkUnitParameters
    {
        [JsonPropertyName("workUnitId")]
        public int WorkUnitId { get; set; }

        [JsonPropertyName("parameters")]
        public List<MasSscParameter> Parameters { get; set; } = new();
    }

    public class MasSscParameter
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("value")]
        public object Value { get; set; }

        [JsonPropertyName("readOnly")]
        public bool ReadOnly { get; set; }

        [JsonPropertyName("dataType")]
        public string DataType { get; set; }

        [JsonPropertyName("parameterGroupName")]
        public string ParameterGroupName { get; set; }

        [JsonPropertyName("lov")]
        public List<MasSscLovItem> Lov { get; set; } = new();
    }

    public class MasSscLovItem
    {
        [JsonPropertyName("LOV_name")]
        public string Name { get; set; }
        [JsonPropertyName("LOV_value")]
        public string Value { get; set; }
    }

    #endregion

    #region -------------- InitWorkUnitItems() models --------------

        public class MasSscInitWorkUnitItemsResponse
    {
        [JsonPropertyName("workUnitItems")]
        public List<MasSscWorkUnitItemLookup> WorkUnitItems { get; set; } = new();
    }

    public class MasSscWorkUnitItemLookup
    {
        [JsonPropertyName("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonPropertyName("mfgOrder")]
        public string MfgOrder { get; set; }

        [JsonPropertyName("mfgItem")]
        public string MfgItem { get; set; }

        [JsonPropertyName("mfgItemEto")]
        public string MfgItemEto { get; set; }

        [JsonPropertyName("salesOrder")]
        public string SalesOrder { get; set; }

        [JsonPropertyName("salesOrderLine")]
        public string SalesOrderLine { get; set; }

        [JsonPropertyName("mfgOrderParts")]
        public List<MasSscMfgOrderPart> MfgOrderParts { get; set; } = new();
    }

    public class MasSscMfgOrderPart
    {
        [JsonPropertyName("partNumber")]
        public string PartNumber { get; set; }

        [JsonPropertyName("partDescription")]
        public string PartDescription { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("revision")]
        public string Revision { get; set; }
    }

    #endregion

    #region -------------- WriteResults() models --------------

    public class MasSscWriteResultsRequest
    {
        [JsonPropertyName("locationId")]
        public int LocationId { get; set; }

        [JsonPropertyName("resourceGroupId")]
        public int ResourceGroupId { get; set; }

        [JsonPropertyName("resourceId")]
        public int ResourceId { get; set; }

        [JsonPropertyName("processId")]
        public int ProcessId { get; set; }

        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }

        [JsonPropertyName("workUnits")]
        public List<MasSscWriteResultsWorkUnit> WorkUnits { get; set; } = new();

    }

    public class MasSscWriteResultsWorkUnit
    {
        [JsonPropertyName("workUnitId")]
        public int WorkUnitId { get; set; }

        [JsonPropertyName("startTimestamp")]
        public DateTime StartTimestamp { get; set; }

        [JsonPropertyName("finishTimestamp")]
        public DateTime FinishTimestamp { get; set; }

        [JsonPropertyName("resultParameters")]
        public List<MasSscWriteResultsParameterValue> ResultParameters { get; set; } = new();

        [JsonPropertyName("workUnitItems")]
        public List<MasSscWriteResultsWorkUnitItem> WorkUnitItems { get; set; } = new();

        [JsonPropertyName("plan")]
        public MasSscWriteResultsPlan Plan { get; set; }

        [JsonPropertyName("results")]
        public MasSscWriteResultsResults Results { get; set; }
    }

    public class MasSscWriteResultsParameterValue
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }
    }

    public class MasSscWriteResultsWorkUnitItem
    {
        [JsonPropertyName("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonPropertyName("mfgOrder")]
        public string MfgOrder { get; set; }

        [JsonPropertyName("mfgItem")]
        public string MfgItem { get; set; }

        [JsonPropertyName("mfgItemEto")]
        public string MfgItemEto { get; set; }

        [JsonPropertyName("salesOrder")]
        public string SalesOrder { get; set; }

        [JsonPropertyName("salesOrderLine")]
        public string SalesOrderLine { get; set; }
    }

    public class MasSscWriteResultsPlan
    {
        [JsonPropertyName("functions")]
        public List<MasSscWriteResultsPlanFunction> Functions { get; set; } = new();
    }

    public class MasSscWriteResultsPlanFunction
    {
        [JsonPropertyName("functionId")]
        public int FunctionId { get; set; }

        [JsonPropertyName("functionSteps")]
        public List<MasSscWriteResultsPlanFunctionStep> FunctionSteps { get; set; } = new();

    }

    public class MasSscWriteResultsPlanFunctionStep
    {
        [JsonPropertyName("functionId")]
        public int FunctionId { get; set; }

        [JsonPropertyName("resourceParameters")]
        public List<MasSscWriteResultsParameterValue> ResourceParameters { get; set; } = new();

        [JsonPropertyName("workUnitParameters")]
        public List<MasSscWriteResultsParameterValue> WorkUnitParameters { get; set; } = new();

    }

    public class MasSscWriteResultsResults
    {
        [JsonPropertyName("functions")]
        public List<MasSscWriteResultsResultsFunction> Functions { get; set; } = new();
    }

    public class MasSscWriteResultsResultsFunction
    {
        [JsonPropertyName("functionId")]
        public int FunctionId { get; set; }

        [JsonPropertyName("startTimestamp")]
        public DateTime StartTimestamp { get; set; }

        [JsonPropertyName("finishTimestamp")]
        public DateTime FinishTimestamp { get; set; }

        [JsonPropertyName("resultParameters")]
        public List<MasSscWriteResultsParameterValue> ResultParameters { get; set; } = new();

        [JsonPropertyName("functionsSteps")]
        public List<MasSscWriteResultsResultsFunctionStep> FunctionSteps { get; set; } = new();

    }

    public class MasSscWriteResultsResultsFunctionStep
    {
        [JsonPropertyName("functionId")]
        public int FunctionId { get; set; }

        [JsonPropertyName("startTimestamp")]
        public DateTime StartTimestamp { get; set; }

        [JsonPropertyName("finishTimestamp")]
        public DateTime FinishTimestamp { get; set; }

        [JsonPropertyName("resultParameters")]
        public List<MasSscWriteResultsParameterValue> ResultParameters { get; set; } = new();
    }

    #endregion

}
