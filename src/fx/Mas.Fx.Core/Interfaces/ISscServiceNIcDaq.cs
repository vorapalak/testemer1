using Mas.Fx.Core.Models;

namespace Mas.Fx.Core.Interfaces
{
    public interface ISscServiceNIcDaq
    {
        void StopClearTask();
        void NIcConfigure(NIcDaqRequestDto request);
        void Reset(string resourceName);
        /// <summary>
        /// Connect Hart Channel
        /// Data bytes of request would be set to:
        /// 0,0,1,1,0,0,0,0,0
        /// </summary>
        /// <param name="request"></param>
        void ConnectHartCh(NIcDaqRequestDto request);
        /// <summary>
        /// Connect Modbus Channel
        /// Data bytes of request would be set to:
        /// 1,1,0,0,0,0,0,0,0
        /// </summary>
        /// <param name="request"></param>
        void ConnectModbusCh(NIcDaqRequestDto request);
    }
}
