using Mas.Common.DllWrap.Exceptions;
using Mas.Xmtr.Ft1600.Exceptions;
using Mas.Xmtr.Ft1600.Models;
using Mas.Xmtr.Ft1600.NicDaq;
using Mas.Xmtr.Ft1600.XmtrDb;
using MongoDB.Driver;

namespace Mas.Xmtr.Ft1600.U700
{
    internal class U700Operations : IU700Operations
    {

        public int ExitCode { get; private set; }
        public string ExitMessage { get; private set; } = "";
        private readonly INIcDaq1600 _nicDaq1600;
        private readonly IMariaDbAction _mariaDbAction;
        public U700Operations(
            INIcDaq1600 nicDaq,
            IMariaDbAction mariaDbAction
            )
        {
            _nicDaq1600 = nicDaq;
            _mariaDbAction = mariaDbAction;
        }

        public void Execute(FunctionalTest1600Parameters ft1600Request)
        {
            ExitCode = 0;
            Console.WriteLine("F700_OmniWorker XMTR Type Switch Check...");
            try
            {
                var lvNIresourceName = ft1600Request.ResourceName;

                Console.WriteLine("Checking NI Device Connected...");
                _nicDaq1600.Reset(lvNIresourceName!); // TODO : Implement this method in INIcDaq1600
                var lvXmtrType = "";
                if (ExitCode == 0)
                {
                    Console.WriteLine("Getting XMTR Type From Product Code...");
                    ////var lvXmtrType = self.OraPlanParams.Values["1368"];
                    lvXmtrType = CheckModelStringInput(ft1600Request.TestString);
                    var lvXmtrStatus = 0;
                    switch (lvXmtrType)
                    {
                        case "1":
                            {
                                Console.WriteLine("XMTR Type From Product Code : [ HART ]");
                                Console.WriteLine("Initializing NI interface to Connect Hart...");
                                _nicDaq1600.ConnectHartCh(new NIcDaqRequestDto
                                {
                                    ResourceName = lvNIresourceName!,
                                    SwitchName = $"{lvNIresourceName}{ft1600Request.SwitchNameSuffix}",
                                    TaskName = ft1600Request.TaskName,
                                    LineGrouping = ft1600Request.LineGrouping,
                                    NumberSampsPerChannel = ft1600Request.NumberSampsPerChannel,
                                    AutoStart = ft1600Request.AutoStart,
                                    Timeout = ft1600Request.Timeout,
                                    DataLayout = ft1600Request.DataLayout
                                });

                                var lvComm = ft1600Request.OraUUTParams1367;
                                ft1600Request.OraUUTParams7228 = ft1600Request.OraUUTParams1367;
                                Console.WriteLine("Waiting 10 Sec to XMTR response...");
                                Thread.Sleep(ft1600Request.ThreadSleepTime);
                                lvXmtrStatus = _mariaDbAction.GetCommStatusByDisplayName(lvComm);

                                if (lvXmtrStatus == 7)
                                {
                                    Console.WriteLine("XMTR SWITCH is in  HART position");
                                    ////self.OraResultParams.AddPair('1368', lvXmtrType);
                                    ExitMessage = "XMTR SWITCH is in HART position";
                                    ExitCode = 0;
                                }
                                else
                                {
                                    Console.WriteLine("XMTR SWITCH is NOT HART position");
                                    Console.WriteLine("Change the SWITCH position to RIGHT and Retry Test.");
                                    ExitMessage = "XMTR SWITCH is not in HART position, change the SWITCH position to RIGHT and Retry Test..";
                                    ExitCode = 1;
                                }
                            }
                            break;
                        case "2":
                            {
                                //// Simulating Write Coil 543 
                                //this.SetFieldByDisplayName("7228", 543, "C", "TRUE", true, true);
                                ft1600Request.OraUUTParams7228 = ft1600Request.OraUUTParams1366;
                                this.SetFieldByDisplayName(ft1600Request.OraUUTParams7228, 543, "C", "TRUE", true, true);
                                Console.WriteLine("Initializing NI interface to Connect MODBUS ...");
                                this._nicDaq1600.ConnectModbusCh(new NIcDaqRequestDto
                                {
                                    ResourceName = lvNIresourceName!,
                                    SwitchName = $"{lvNIresourceName}{ft1600Request.SwitchNameSuffix}",
                                    TaskName = ft1600Request.TaskName,
                                    LineGrouping = ft1600Request.LineGrouping,
                                    NumberSampsPerChannel = ft1600Request.NumberSampsPerChannel,
                                    AutoStart = ft1600Request.AutoStart,
                                    Timeout = ft1600Request.Timeout,
                                    DataLayout = ft1600Request.DataLayout
                                });

                                ////lvComm := self.OraUUTParams.Values['1366'];
                                var lvComm = ft1600Request.OraUUTParams1366;
                                ft1600Request.OraUUTParams7228 = ft1600Request.OraUUTParams1366;


                                Console.WriteLine("Waiting 10 Sec to XMTR response...");
                                Thread.Sleep(ft1600Request.ThreadSleepTime);
                                lvXmtrStatus = this._mariaDbAction.GetCommStatusByDisplayName(lvComm);

                                if (lvXmtrStatus == 7)
                                {
                                    Console.WriteLine("XMTR SWITCH is in MODBUS position");
                                    ///self.OraResultParams.AddPair('1368', lvXmtrType);
                                    ExitMessage = "XMTR SWITCH is in MODBUS position";
                                    ExitCode = 0;
                                }
                                else
                                {
                                    Console.WriteLine("XMTR SWITCH is NOT MODBUS position");
                                    Console.WriteLine("Change the SWITCH position to LEFT and Retry Test.");
                                    ExitMessage = "XMTR SWITCH is not in MODBUS position, change the SWITCH position to LEFT and Retry Test.";
                                    ExitCode = 1;
                                }
                            }
                            break;
                        default:
                            _nicDaq1600.Reset(lvNIresourceName!);
                            Console.WriteLine("WRONG XMTR TYPE FOR THIS TEST.");
                            throw new U700OperationException("\"WRONG XMTR TYPE FOR THIS TEST.");
                    }
                }
                else
                {
                    ////ShowRety(false);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Exit Code is non 0");
                    Console.ResetColor();
                }

                if (ExitCode == 0)
                {
                    this.SetFieldByDisplayName(ft1600Request.OraUUTParams7228, 8715, "R", lvXmtrType, true, true);
                }

                _nicDaq1600.StopClearTask();
            }
            catch (NIcDaqException ex)
            {
                throw new U700OperationException($"Error while performing action {nameof(U700Operations)} {nameof(Execute)}", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="oraUttParamValue"></param>
        /// <param name="startAdderss"></param>
        private void SetFieldByDisplayName(string oraUttParamValue, int startAdderss, string fpMBus, string fpNewValue, bool pfBlock, bool raiseExceptionOnReject)
        {
            try
            {
                Console.WriteLine($"Writting {startAdderss} Coil for 1600...");
                ////CommChannel:= self.OraUUTParams.Values['7228'];
                var commChannel = oraUttParamValue;
                this._mariaDbAction.SetFieldValueByDisplayNameMBUS(commChannel, startAdderss, fpMBus, fpNewValue, pfBlock, raiseExceptionOnReject);
            }
            catch
            {
                throw new U700OperationException($"Error While Performing action {nameof(U700Operations)} {nameof(SetFieldByDisplayName)}");
            }
        }

        private static string CheckModelStringInput(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                throw new ArgumentException("Input cannot be null or empty", nameof(input));
            }
            if (input.Length < 16)
            {
                throw new ArgumentException("Input must be atleast 16 characters long", nameof(input));
            }
            
            var elementAt8 = input.ElementAt(7);
            var elementAt16 = input.ElementAt(15);

            if (elementAt8 == elementAt16)
            { 
                if(elementAt8 == 'A')
                {
                    return "1";
                }
                if(elementAt8 == 'M')
                {
                    return "2";
                }
            }

            return "-1";
        }

    }
}
