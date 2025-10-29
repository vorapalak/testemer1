using Mas.Common.DllWrap;
namespace Mas.Nic.Poc
{
    public class Program
    {
        protected Program()
        {
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter name of task to be created");
            var taskName = Console.ReadLine();
            if (string.IsNullOrEmpty(taskName))
            {
                Console.WriteLine("Task name cannot be empty. Exiting.");
                return;
            }

            ////var taskName = "ConfigureNI9482";

            var taskPointer = NIcWrapper.CreateTask(taskName);

            Console.WriteLine("Enter name of Channel to be created");
            var switchName = Console.ReadLine();

            if (string.IsNullOrEmpty(switchName))
            {
                Console.WriteLine("Channel name cannot be empty. Exiting.");
                return;
            }


#pragma warning disable S125 // Sections of code should not be commented out
            //var switchName = "cDAQ1Mod1/port0/line0:3";
            taskPointer.CreateChannel(switchName, "", 0);
#pragma warning restore S125 // Sections of code should not be commented out

            Console.WriteLine("Enter Value for NumberSampsPerChannel");
            var numberSampsPerChannelString = Console.ReadLine();
            if (!int.TryParse(numberSampsPerChannelString, out var numberSampsPerChannel))
            {
                Console.WriteLine($"Error while converting {numberSampsPerChannelString} to valid value, defaulting to 1");
                numberSampsPerChannel = 1;
            }

            Console.WriteLine("Enter Value for autoStart,\nPress 0 for false\nPress 1 for true");
            var autoStartString = Console.ReadLine();
            bool autoStart;
            switch (autoStartString)
            {
                case "0":
                    autoStart = false;
                    break;
                case "1":
                    autoStart = true;
                    break;
                default:
                    Console.WriteLine($"Enter value {autoStartString} is not valid, defaulting to true");
                    autoStart = true;
                    break;
            }
#pragma warning disable S125 // Sections of code should not be commented out
            //var autoStart = true;
#pragma warning restore S125 // Sections of code should not be commented out
            Console.WriteLine($"Enter value of timeout e.g. 10.0");
            var timeOutString = Console.ReadLine();
            if (!double.TryParse(numberSampsPerChannelString, out var timeOut))
            {
                Console.WriteLine($"Error while converting {timeOutString} to valid value, defaulting to 10.0");
                timeOut = 10.0d;
            }
#pragma warning disable S125 // Sections of code should not be commented out
            //var timeOut = 10.0d;
#pragma warning restore S125 // Sections of code should not be commented out
            Console.WriteLine($"Task '{taskName}' with channel '{switchName}' created successfully.");
            Console.WriteLine("Enter 8 bit pattern CSV e.g. 1,1,0,0,0,0,0,0");
            var bitString = Console.ReadLine();
            var bitStringArray = string.IsNullOrEmpty(bitString) ? new List<string> { "0", "0" } : bitString.Split(",").ToList();
            var byteArray = new List<byte>();
            for (int i = 0; i < 8; i++)
            {
                if (bitStringArray.Count > i)
                {
                    var flag = int.TryParse(bitStringArray[i], out var num);
                    if (flag && (num == 0 || num == 1))
                    {
                        byteArray.Add(Convert.ToByte(num));
                        continue;
                    }
                }

                byteArray.Add(Convert.ToByte(0));
            }
#pragma warning disable S125 // Sections of code should not be commented out
            //var byteArray = new List<byte> { 1, 1, 0, 0, 0, 0, 0, 0 };
#pragma warning restore S125 // Sections of code should not be commented out
            var sampsPerChannelWritten = taskPointer.WriteDigitalLines(numberSampsPerChannel, autoStart, timeOut, true, byteArray);

            Console.WriteLine($"Task '{taskName}' with channel '{switchName}' WriteDigitalLines done successfully with sampsPerChannelWritten {sampsPerChannelWritten}");

            taskPointer.StartTask();

            Console.WriteLine($"Task '{taskName}' started successfully.");

            Console.WriteLine("Press any key to clear the task...");
            Console.ReadKey();
            taskPointer.StopTask();
            taskPointer.ClearTask();
        }
    }
}
