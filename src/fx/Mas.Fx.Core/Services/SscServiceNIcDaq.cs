using Mas.Common.DllWrap.Interfaces;
using Mas.Common.Guard;
using Mas.Fx.Core.Interfaces;
using Mas.Fx.Core.Models;
using System.Collections.Generic;

namespace Mas.Fx.Core.Services
{
    public class SscServiceNIcDaq: ISscServiceNIcDaq
    {
        private readonly INIcWrapper _nIcWrapper;

        public SscServiceNIcDaq(INIcWrapper nIcWrapper)
        {
            _nIcWrapper = nIcWrapper;
        }

        public void NIcConfigure(NIcDaqRequestDto request)
        {
            Verify.If.Null(request, nameof(request));
            Verify.If.NullOrWhitespace(request.TaskName, nameof(request.TaskName));
            Verify.If.NullOrWhitespace(request.SwitchName, nameof(request.SwitchName));
            _nIcWrapper.CreateTask(request.TaskName);

            _nIcWrapper.CreateChannel(request.SwitchName, request.AnsiString, request.LineGrouping);

            _nIcWrapper.StartTask();

            _nIcWrapper.WriteDigitalLines(request.NumberSampsPerChannel, request.AutoStart, request.Timeout, request.DataLayout, request.DataBytes);

        }
        public void Reset(string resourceName)
        {
            _nIcWrapper.ResetDevice(resourceName);
        }
        public void StopClearTask()
        {
            _nIcWrapper.StopTask();
            _nIcWrapper.ClearTask();
        }
        /// <summary>
        /// Connect Hart Channel
        /// Data bytes of request would be set to:
        /// 0,0,1,1,0,0,0,
        /// </summary>
        /// <param name="request"></param>
        public void ConnectHartCh(NIcDaqRequestDto request)
        {
            Verify.If.Null(request, nameof(request));

            request.DataBytes = new List<byte>
            {
                0,0,1,1,0,0,0,0,
            };

            this.NIcConfigure(request);
        }
        /// <summary>
        /// Connect Modbus Channel
        /// Data bytes of request would be set to:
        /// 1,1,0,0,0,0,0,0
        /// </summary>
        /// <param name="request"></param>
        public void ConnectModbusCh(NIcDaqRequestDto request)
        {
            Verify.If.Null(request, nameof(request));

            request.DataBytes = new List<byte>
            {
                1,1,0,0,0,0,0,0
            };

            this.NIcConfigure(request);
        }
    }
}
