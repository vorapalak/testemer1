using Mas.Common.Database.Model;

namespace Mas.Api.Core.Models
{
    [MasMongoDbCollection("WorkstationCredential")]
    public class MasWorkstationCredential : Entity
    {
        public string? WorkstationName { get; set; }
        public string? WorkstationMachinePasswordHash { get; set; }
    }
}
