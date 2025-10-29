using WinUI.WorkerService;
using WinUI.WorkerService.Services;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// Add configuration from appsettings.json
builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

// Configure the host to run as a Windows Service
//builder.Services.AddWindowsService(options =>
//{
//    options.ServiceName = "WinUI.WorkerService";
//});
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IVaultService, VaultService>();
builder.Services.AddHostedService<WorkerService>();
// Add other services here

var host = builder.Build();
await host.RunAsync();