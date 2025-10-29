using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mas.Logging.Poc.Model
{
    public class JsonResponse
    {
        public ResourceGroup Result { get; set; }
    }

    public class ResourceGroup
    {
        [JsonProperty("resourceGroupName")]
        public string ResourceGroupName { get; set; }
        [JsonProperty("resources")]
        public IEnumerable<Resources> Resources { get; set; }
        [JsonProperty("validEmployees")]
        public IEnumerable<Employee> ValidEmployees { get; set; }
    }

    public class Resources
    {
        [JsonProperty("resourceId")]
        public int ResourceId { get; set; }
        [JsonProperty("resourceName")]
        public string ResourceName { get; set; }
        [JsonProperty("workUnits")]
        public IEnumerable<WorkUnit> WorkUnits { get; set; }
        [JsonProperty("resourceComChannels")]
        public IEnumerable<Channel> ResourceComChannels { get; set; }
    }

    public class  WorkUnit
    {
        [JsonProperty("workUnitId")]
        public int WorkUnitId { get; set; }
        [JsonProperty("workUnitName")]
        public string WorkUnitName { get; set; }
        [JsonProperty("workUnitComChannels")]
        public IEnumerable<Channel> WorkunitComChannels { get; set; }

    }

    public class  Channel
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("address")]
        public string Address { get; set; }
    }

    public class Employee
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
    }
}
