using Mas.Xmtr.Ft1600.Models;

namespace Mas.Xmtr.Ft1600.NicDaq
{
    internal interface INIcDaq1600
    {
        public void StopClearTask();
        public void NIcConfigure(NIcDaqRequestDto request);
        public void Reset(string resourceName);
        /// <summary>
        /// Connect Hart Channel
        /// Data bytes of request would be set to:
        /// 0,0,1,1,0,0,0,0,0
        /// </summary>
        /// <param name="request"></param>
        public void ConnectHartCh(NIcDaqRequestDto request);
        /// <summary>
        /// Connect Modbus Channel
        /// Data bytes of request would be set to:
        /// 1,1,0,0,0,0,0,0,0
        /// </summary>
        /// <param name="request"></param>
        public void ConnectModbusCh(NIcDaqRequestDto request);
    }
}
