using Mas.Common.DllWrap;
using Mas.Common.DllWrap.Interfaces;
using Mas.Common.Guard;
using Mas.Xmtr.Ft1600.Models;

namespace Mas.Xmtr.Ft1600.NicDaq
{
    internal class NicDaq1600 : INIcDaq1600
    {
        private readonly INIcWrapper _nIcWrapper;

        public NicDaq1600(INIcWrapper nIcWrapper)
        {
            _nIcWrapper = nIcWrapper;
        }

        public void NIcConfigure(NIcDaqRequestDto request)
        {
            Verify.If.Null(request, nameof(request), null);

            ////self.FNIDAQmx := TNIDAQmx.Create; //TODO
            ///
            Verify.If.NullOrWhitespace(request.TaskName, nameof(request.TaskName), null);
            Verify.If.NullOrWhitespace(request.SwitchName, nameof(request.SwitchName), null);
            _nIcWrapper.CreateTask(request.TaskName);

            _nIcWrapper.CreateChannel(request.SwitchName, request.AnsiString, request.LineGrouping);

            _nIcWrapper.StartTask();

            _nIcWrapper.WriteDigitalLines(request.NumberSampsPerChannel, request.AutoStart, request.Timeout, request.DataLayout, request.DataBytes);

        }
        public void Reset(string resourceName)
        {
            ////self.FNIDAQmx := TNIDAQmx.Create; //TODO
            _nIcWrapper.ResetDevice(resourceName);
        }
        public void StopClearTask()
        {
            _nIcWrapper.StopTask();
            _nIcWrapper.ClearTask();
            //Free??
        }
        /// <summary>
        /// Connect Hart Channel
        /// Data bytes of request would be set to:
        /// 0,0,1,1,0,0,0,
        /// </summary>
        /// <param name="request"></param>
        public void ConnectHartCh(NIcDaqRequestDto request)
        {
            Verify.If.Null(request, nameof(request), null);

            request.DataBytes = new List<byte>
            {
                0,0,1,1,0,0,0,0,
            };

            Console.WriteLine("Closing switch2, ch2 and ch3...");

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
            Verify.If.Null(request, nameof(request), null);

            request.DataBytes = new List<byte>
            {
                1,1,0,0,0,0,0,0
            };

            Console.WriteLine("Closing switch1, ch0 and ch1...");
            this.NIcConfigure(request);
        }
    }
}
