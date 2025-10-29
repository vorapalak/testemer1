using Mas.Xmtr.Ft1600.U700;
using Mas.Xmtr.Ft1600.App.Config;
using Mas.Xmtr.Ft1600.App.StartUp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Mas.Xmtr.Ft1600.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            var configuration = new AppConfiguration();
            builder.Configuration.Bind(configuration);
            builder.Services.AddSingleton<IFt1600Config>(configuration.Ft1600Config);
            builder.Services.AddU700Singleton(configuration.MariaDbConfiguration);
            builder.Services.AddTransient<IStartUpApplication, StartUpApplication>();

            using (IHost host = builder.Build())
            {
                // Run the application
                IStartUpApplication startUpApplication = host.Services.GetRequiredService<IStartUpApplication>();
                startUpApplication.Run();
            }

            Console.WriteLine("Good Bye Application");
        }
    }
}
