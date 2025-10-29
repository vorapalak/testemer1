using Mas.Xmtr.Ft1600.App.Config;
using Mas.Xmtr.Ft1600.U700;

namespace Mas.Xmtr.Ft1600.App.StartUp
{
    internal class StartUpApplication : IStartUpApplication
    {
        private readonly IU700Operations _u700Operations;
        private readonly IFt1600Config _ft1600Config;
        public StartUpApplication(IU700Operations u700Operations, IFt1600Config ft1600Config)
        {
            _u700Operations = u700Operations;
            _ft1600Config = ft1600Config;
        }
        public void Run()
        {
            Console.Clear();
            Execute();
            
        }

        private void Execute() 
        {
            Console.WriteLine("Please enter your Model test string to proceed");

            var testString = Console.ReadLine();

            if (testString == null || testString.Length < 10)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Enter test string does not have details needed to proceed, please check the string and try again\n");
                Console.ResetColor();
                Execute();
            }

            Console.WriteLine("Enter Resource Name (cDAQ1Mod1):");
            var resourceName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(resourceName)) 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No Value Provided for resource name, using default {_ft1600Config.ResourceName}");
                Console.ResetColor();
                resourceName = _ft1600Config.ResourceName;
            }

            Console.WriteLine("Enter Switch Name (/port0/line0:3):");
            var switchName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(switchName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No Value Provided for Switch Name, using default {_ft1600Config.SwitchNameSuffix}");
                Console.ResetColor();
                switchName = _ft1600Config.SwitchNameSuffix;
            }

            Console.WriteLine("Enter TaskName Name (ConfigureNI9482):");
            var taskName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(taskName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No Value Provided for Switch Name, using default {_ft1600Config.TaskName}");
                Console.ResetColor();
                taskName = _ft1600Config.TaskName;
            }

            Console.WriteLine("Enter OraUUTParams1366 value to be used (COM4):");
            var oraUUTParams1366 = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(oraUUTParams1366))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No Value Provided for Switch Name, using default {_ft1600Config.OraUUTParams1366}");
                Console.ResetColor();
                oraUUTParams1366 = _ft1600Config.OraUUTParams1366;
            }

            Console.WriteLine("Enter OraUUTParams1367 value to be used (COM5):");
            var oraUUTParams1367 = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(oraUUTParams1367))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No Value Provided for Switch Name, using default {_ft1600Config.OraUUTParams1367}");
                Console.ResetColor();
                oraUUTParams1367 = _ft1600Config.OraUUTParams1367;
            }

            _u700Operations.Execute(new Models.FunctionalTest1600Parameters
            {
                ResourceName = resourceName,
                SwitchNameSuffix = switchName,
                TaskName = taskName,
                LineGrouping = _ft1600Config.LineGrouping,
                NumberSampsPerChannel = _ft1600Config.NumberSampsPerChannel,
                AutoStart = _ft1600Config.AutoStart,
                Timeout = _ft1600Config.Timeout,
                DataLayout = _ft1600Config.DataLayout,
                OraPlanParams1368 = _ft1600Config.OraPlanParams,
                OraUUTParams1366 = oraUUTParams1366,
                OraUUTParams1367 = oraUUTParams1367,
                TestString = testString!
            });



            Console.WriteLine("\n\n\n\n");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Please Press 1 to run again, press any other key to exit");
            Console.ResetColor();
            var shouldContinue = Console.ReadKey();
            if (shouldContinue.KeyChar == '1')
            {
                Execute();
            }
        }
    }
}
