using System.Threading.Tasks;

namespace Mas.Fx.Core.Interfaces
{
    public interface ISscServiceMariaDb
    {
        Task SetFieldValueByDisplayNameMbus(string displayName, int fpMBusStartAddr, string fpMBusRegOrCoil, string fpNewValue, bool fpBlock, bool fpRaiseExceptionOnRejection);
        Task<int> GetCommStatusByDisplayName(string displayName);
    }
}
