# IMasLogger Usage Guide

This guide provides comprehensive examples for integrating `IMasLogger` into different types of .NET applications including Console Apps, WinUI 3 Apps, and ASP.NET Core APIs.

## Overview

`IMasLogger<T>` is a custom logging interface built on top of Serilog and Microsoft Application Insights. It provides structured logging capabilities with support for multiple sinks including file logging and Azure Application Insights.

### Key Features

- **Structured Logging**: Built on Serilog for powerful structured logging
- **Multiple Sinks**: Support for file logging, Application Insights, or both
- **Generic Interface**: Type-safe logging with `IMasLogger<T>`
- **Dependency Injection**: Full integration with Microsoft.Extensions.DependencyInjection
- **Custom Events**: Track custom telemetry events with properties and metrics
- **Telemetry Filtering**: Built-in processors to filter unwanted telemetry data
- **Configuration Extensions**: Helper methods for streamlined configuration setup

## Core Components

### IMasLogger Interface

The `IMasLogger<T>` interface provides the following methods:

- `LogInformation(string message, params object?[]? propertyValues)` - Logs informational messages
- `LogWarning(string message, params object?[]? propertyValues)` - Logs warning messages  
- `LogError(Exception? exception, string message, params object?[]? propertyValues)` - Logs error messages with exception details
- `LogEvent(string eventName, Dictionary<string, string>? properties, Dictionary<string, double>? metrics)` - Logs custom telemetry events

### MasLogger Implementation

The `MasLogger<T>` class implements `IMasLogger<T>` and uses:
- **Serilog** for structured logging to various sinks (file, console, etc.)
- **TelemetryClient** for Application Insights telemetry tracking

### StaticFileTelemetryProcessor

The `StaticFileTelemetryProcessor` is a custom telemetry processor that filters out static file requests from Application Insights telemetry to prevent telemetry overflow.

#### Purpose
- Reduces telemetry noise by excluding requests for static assets (.json, .html, .css, .js files)
- Improves Application Insights performance and reduces costs
- Focuses telemetry on actual application logic rather than static content

#### How it works
```csharp
// Excluded file extensions
private static readonly string[] _excludedExtensions = new[] { ".json", ".html", ".css", ".js" };

public void Process(ITelemetry item)
{
    if (item is RequestTelemetry request && 
        _excludedExtensions.Any(ext => request.Url.AbsolutePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
    {
        return; // Skip processing static files
    }
    
    _next.Process(item); // Continue with next processor
}
```

### StaticFileTelemetryProcessorFactory

The `StaticFileTelemetryProcessorFactory` creates instances of `StaticFileTelemetryProcessor` following the factory pattern required by Application Insights.

#### Usage in ASP.NET Core
```csharp
// Register the telemetry processor factory
builder.Services.AddApplicationInsightsTelemetryProcessor<StaticFileTelemetryProcessor>();
```

### ConfigurationExtensions

The `ConfigurationExtensions` class provides helper methods for configuration management:

#### ConfigureApp()
Sets up the base configuration builder with appsettings.json:
```csharp
public static IConfigurationBuilder ConfigureApp()
{
    return new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
}
```

#### GetConfigurationSection<T>()
Retrieves and binds configuration sections to strongly-typed objects:
```csharp
public static T? GetConfigurationSection<T>(this IConfiguration configuration, string sectionKey)
{
    var section = configuration.GetSection(sectionKey);
    if (section != null && section.Exists())
    {
        return section.Get<T>();
    }
    return default;
}
```

## Installation

Add the following package reference to your project:

> Note: Choose the right `Version=0.0.0` at the time of installation.

```xml
<PackageReference Include="Mas.Common.Logging" Version="1.0.0" />
```

### Console and WinUI 3 Applications: Application Insights Telemetry

To enable Application Insights telemetry in Console and WinUI 3 applications, you must also install the `Microsoft.ApplicationInsights.WorkerService` NuGet package:

**.NET CLI:**
```sh
dotnet add package Microsoft.ApplicationInsights.WorkerService
```

**Or add to your .csproj:**
```xml
<PackageReference Include="Microsoft.ApplicationInsights.WorkerService" Version="*" />
```

This package is required for the `AddApplicationInsightsTelemetryWorkerService()` extension method used in the examples for Console and WinUI 3 apps.

### ASP.NET Core API: Application Insights Telemetry

For ASP.NET Core API projects, install the `Microsoft.ApplicationInsights.AspNetCore` NuGet package:

**.NET CLI:**
```sh
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

**Or add to your .csproj:**
```xml
<PackageReference Include="Microsoft.ApplicationInsights.AspNetCore" Version="*" />
```

This package is required for the `AddApplicationInsightsTelemetry()` extension method used in the ASP.NET Core API example.

## Configuration

### appsettings.json Configuration

Create an `appsettings.json` file with logging configuration:

```json
{
  "ApplicationInsights": {
    "ConnectionString": "your-application-insights-connection-string",
    "EnableAdaptiveSampling": true,
    "EnableRequestTrackingTelemetryModule": true,
    "EnableDependencyTrackingTelemetryModule": false,
    "SamplingSettings": {
      "MaxTelemetryItemsPerSecond": 5.0,
      "ExcludedTypes": "Event;Trace;Exception;Request"
    }
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning",
        "Microsoft.AspNetCore.Hosting.Diagnostics": "Error",
        "Microsoft.AspNetCore.Mvc.Infrastructure": "Error"
      }
    },
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "<Path>/Logs/app-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 7,
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "ApplicationInsights"
      }
    ],
    "Enrich": [ "FromLogContext", "WithMachineName", "WithEnvironmentUserName", "WithProcessId", "WithThreadId" ],
    "Properties": {
      "Application": "MyApiService"
    }
  }
}
```

### LogSource Options

The `LogSource` enum provides the following options:

- `None`: Default to file logging
- `File`: File logging only
- `ApplicationInsights`: Application Insights logging only  
- `Both`: Both file and Application Insights logging

## Usage Examples

### 1. Console Application

#### Program.cs

```csharp
using Mas.Common.Configuration.Extensions;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ConsoleApp.Example
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Build configuration using ConfigurationExtensions
            var configuration = ConfigurationExtensions.ConfigureApp().Build();

            // Create host builder
            var builder = Host.CreateDefaultBuilder(args)
                .ConfigureLogging(logging =>
                {
                    // Clear default providers to let Serilog take over
                    logging.ClearProviders();

                    // add if you want to view the message on console
                    // Keep only console
                    logging.AddConsole();
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddApplicationInsightsTelemetryWorkerService();
                    
                    // Configure Mas Logger
                    services.UseLogger(configuration);
                    
                    // Register application services
                    services.AddTransient<SampleApplication>();
                });
                

            // Build and run the application
            using var host = builder.Build();
            
            var app = host.Services.GetRequiredService<SampleApplication>();
            await app.RunAsync();
            await Task.Delay(5000);
        }
    }

    public class SampleApplication
    {
        private readonly IMasLogger<SampleApplication> _logger;

        public SampleApplication(IMasLogger<SampleApplication> logger)
        {
            _logger = logger;
        }

        public async Task RunAsync()
        {
            _logger.LogInformation("Console application started");

            try
            {
                // Your application logic here
                await ProcessDataAsync();
                
                _logger.LogInformation("Application completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during application execution");
            }
        }

        private async Task ProcessDataAsync()
        {
            _logger.LogInformation("Processing data started at {StartTime}", DateTime.UtcNow);

            // Simulate work
            await Task.Delay(1000);

            // Log custom event with metrics
            _logger.LogEvent("DataProcessed", 
                new Dictionary<string, string> { { "Operation", "ProcessData" } },
                new Dictionary<string, double> { { "ProcessingTimeMs", 1000 } });

            _logger.LogInformation("Data processing completed");
        }
    }
}
```

### 2. WinUI 3 Application

#### App.xaml.cs

```csharp
using Mas.Common.Configuration.Extensions;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;

namespace WinUI3App.Example
{
    public partial class App : Application
    {
        public static IHost? HostInstance { get; private set; }
        public static IServiceProvider? Services { get; private set; }

        public App()
        {
            InitializeComponent();
            
            // Build configuration using ConfigurationExtensions
            var configuration = ConfigurationExtensions.ConfigureApp().Build();

            // Create host builder
            var builder = Host.CreateDefaultBuilder()
                .ConfigureLogging(logging =>
                {
                    // Serilog takes over Microsoft ILogger
                    logging.ClearProviders();
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddApplicationInsightsTelemetryWorkerService();
                    
                    // Configure Mas Logger
                    services.UseLogger(configuration);

                    // Register application services
                    services.AddSingleton<MainWindow>();
                    services.AddSingleton<MainViewModel>();
                })


            HostInstance = builder.Build();
            Services = HostInstance.Services;
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            var window = Services?.GetService<MainWindow>();
            window?.Activate();
        }
    }
}
```

#### MainWindow.xaml.cs

```csharp
using Mas.Common.Logging;
using Microsoft.UI.Xaml;

namespace WinUI3App.Example
{
    public sealed partial class MainWindow : Window
    {
        private readonly IMasLogger<MainWindow> _logger;

        public MainWindow(IMasLogger<MainWindow> logger)
        {
            InitializeComponent();
            _logger = logger;
            
            _logger.LogInformation("MainWindow initialized");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Button clicked by user");
            
            // Log custom event
            _logger.LogEvent("UserInteraction", 
                new Dictionary<string, string> { { "Action", "ButtonClick" } });
        }
    }
}
```

#### MainViewModel.cs

```csharp
using Mas.Common.Logging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WinUI3App.Example
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IMasLogger<MainViewModel> _logger;

        public MainViewModel(IMasLogger<MainViewModel> logger)
        {
            _logger = logger;
            _logger.LogInformation("MainViewModel created");
        }

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            _logger.LogInformation("Loading data started");
            
            try
            {
                // Simulate data loading
                await Task.Delay(2000);
                
                _logger.LogInformation("Data loaded successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load data");
            }
        }
    }
}
```

### 3. ASP.NET Core API

#### Program.cs

```csharp
using Mas.Common.Configuration.Extensions;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Mas.Common.Logging.Processor;

var builder = WebApplication.CreateBuilder(args);

// Build configuration using ConfigurationExtensions
var configuration = ConfigurationExtensions.ConfigureApp().Build();

// Use Application Insights
// For enabling middleware to track Request Telemetry; Dependency Telemetry
builder.Services.AddApplicationInsightsTelemetry();

// Register the Static File Telemetry Processor to filter out static file requests
builder.Services.AddApplicationInsightsTelemetryProcessor<StaticFileTelemetryProcessor>();

// Clear default providers to let Serilog take over
builder.Logging.ClearProviders();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Mas Logger
builder.Services.UseLogger(configuration);

// Register application services
builder.Services.AddScoped<IWorkstationService, WorkstationService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

#### Controller Example

```csharp
using Mas.Common.Logging;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Example.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkstationController : ControllerBase
    {
        private readonly IMasLogger<WorkstationController> _logger;
        private readonly IWorkstationService _service;

        public WorkstationController(
            IMasLogger<WorkstationController> logger,
            IWorkstationService service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkstation(string id)
        {
            _logger.LogInformation("Getting workstation with ID: {WorkstationId}", id);

            try
            {
                var result = await _service.GetWorkstationAsync(id);
                
                if (result == null)
                {
                    _logger.LogWarning("Workstation not found: {WorkstationId}", id);
                    return NotFound();
                }

                _logger.LogInformation("Successfully retrieved workstation: {WorkstationId}", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving workstation: {WorkstationId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkstation([FromBody] CreateWorkstationRequest request)
        {
            _logger.LogInformation("Creating new workstation");

            try
            {
                var result = await _service.CreateWorkstationAsync(request);
                
                _logger.LogEvent("WorkstationCreated", 
                    new Dictionary<string, string> 
                    { 
                        { "WorkstationId", result.Id },
                        { "Success", "true" }
                    });

                _logger.LogInformation("Workstation created successfully: {WorkstationId}", result.Id);
                return CreatedAtAction(nameof(GetWorkstation), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating workstation");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
```

#### Service Example

```csharp
using Mas.Common.Logging;

namespace WebApi.Example.Services
{
    public interface IWorkstationService
    {
        Task<Workstation?> GetWorkstationAsync(string id);
        Task<Workstation> CreateWorkstationAsync(CreateWorkstationRequest request);
    }

    public class WorkstationService : IWorkstationService
    {
        private readonly IMasLogger<WorkstationService> _logger;

        public WorkstationService(IMasLogger<WorkstationService> logger)
        {
            _logger = logger;
        }

        public async Task<Workstation?> GetWorkstationAsync(string id)
        {
            _logger.LogInformation("Fetching workstation from database: {WorkstationId}", id);

            try
            {
                // Your data access logic here
                var workstation = await FetchFromDatabaseAsync(id);
                
                if (workstation != null)
                {
                    _logger.LogInformation("Workstation found in database: {WorkstationId}", id);
                }
                else
                {
                    _logger.LogWarning("Workstation not found in database: {WorkstationId}", id);
                }

                return workstation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error while fetching workstation: {WorkstationId}", id);
                throw;
            }
        }

        public async Task<Workstation> CreateWorkstationAsync(CreateWorkstationRequest request)
        {
            _logger.LogInformation("Creating workstation: {WorkstationName}", request.Name);

            try
            {
                var workstation = new Workstation
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = request.Name,
                    CreatedAt = DateTime.UtcNow
                };

                // Your data persistence logic here
                await SaveToDatabaseAsync(workstation);

                _logger.LogInformation("Workstation created successfully: {WorkstationId}, {WorkstationName}", 
                    workstation.Id, workstation.Name);

                return workstation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating workstation: {WorkstationName}", request.Name);
                throw;
            }
        }

        private async Task<Workstation?> FetchFromDatabaseAsync(string id)
        {
            // Implementation details
            await Task.Delay(100); // Simulate database call
            return null; // Placeholder
        }

        private async Task SaveToDatabaseAsync(Workstation workstation)
        {
            // Implementation details
            await Task.Delay(100); // Simulate database call
        }
    }
}
```

## Advanced Configuration

### Custom Telemetry Processors

You can create custom telemetry processors similar to `StaticFileTelemetryProcessor`:

```csharp
public class CustomTelemetryProcessor : ITelemetryProcessor
{
    private readonly ITelemetryProcessor _next;

    public CustomTelemetryProcessor(ITelemetryProcessor next)
    {
        _next = next;
    }

    public void Process(ITelemetry item)
    {
        // Add your custom filtering/modification logic here
        
        if (ShouldProcess(item))
        {
            _next.Process(item);
        }
    }

    private bool ShouldProcess(ITelemetry item)
    {
        // Your custom logic
        return true;
    }
}

// Register in Program.cs
builder.Services.AddApplicationInsightsTelemetryProcessor<CustomTelemetryProcessor>();
```

### Configuration Sections

Use `ConfigurationExtensions.GetConfigurationSection<T>()` to bind configuration sections:

```csharp
// Define a configuration class
public class ApplicationInsightsConfig
{
    public string ConnectionString { get; set; } = string.Empty;
    public bool EnableAdaptiveSampling { get; set; }
}

// Use in your application
var configuration = ConfigurationExtensions.ConfigureApp().Build();
var appInsightsConfig = configuration.GetConfigurationSection<ApplicationInsightsConfig>("ApplicationInsights");

if (appInsightsConfig != null)
{
    // Use the configuration
    Console.WriteLine($"Connection String: {appInsightsConfig.ConnectionString}");
}
```

### Non-Generic IMasLogger Usage

For scenarios where you need to use IMasLogger without generics (legacy compatibility):

```csharp
public class LegacyService
{
    private readonly IMasLogger _logger;

    public LegacyService(IMasLogger logger)
    {
        _logger = logger;
    }

    public void DoWork()
    {
        _logger.LogInformation("Legacy service doing work");
        
        // Log with properties
        _logger.LogEvent("LegacyOperation", 
            new Dictionary<string, string> { { "Service", "Legacy" } });
    }
}
```

## Best Practices

### 1. Structured Logging

Use structured logging with named parameters:

**Use {} for scalar (stringified) values.**
```csharp
// Good
_logger.LogInformation("User {UserId} logged in at {LoginTime}", userId, DateTime.UtcNow);

// Avoid
_logger.LogInformation($"User {userId} logged in at {DateTime.UtcNow}");
```

**Use {@} for structured / semantic logging of objects, arrays, and generic types.**
```csharp
// Good
_logger.LogInformation("User {@User} logged in at {LoginTime}", [ User:{ Name : John}], DateTime.UtcNow);

// Avoid
_logger.LogInformation($"User {User} logged in at {DateTime.UtcNow}", JsonConvert.SerializeObject(User));
```

### 2. Log Levels

Use appropriate log levels:

- **Information**: General application flow
- **Warning**: Unexpected situations that don't prevent the application from working
- **Error**: Error events that might still allow the application to continue

```csharp
_logger.LogInformation("Processing started");
_logger.LogWarning("Retry attempt {Attempt} failed", attemptNumber);
_logger.LogError(exception, "Critical operation failed");
```

### 3. Custom Events

Use custom events for business metrics:

```csharp
_logger.LogEvent("OrderProcessed",
    new Dictionary<string, string>
    {
        { "OrderId", order.Id },
        { "CustomerId", order.CustomerId },
        { "Status", "Success" }
    },
    new Dictionary<string, double>
    {
        { "OrderValue", order.TotalAmount },
        { "ProcessingTimeMs", stopwatch.ElapsedMilliseconds }
    });
```

### 4. Exception Logging

Always include the exception object when logging errors:

```csharp
try
{
    // Your code here
}
catch (Exception ex)
{
    _logger.LogError(ex, "Operation failed for {ResourceId}", resourceId);
    throw; // Re-throw if needed
}
```

### 5. Performance Considerations

For high-performance scenarios, consider using conditional logging:

```csharp
if (_logger.Logger.IsEnabled(LogEventLevel.Debug))
{
    _logger.LogInformation("Expensive operation result: {Result}", ExpensiveOperation());
}
```

### 6. Telemetry Filtering

Use telemetry processors to filter unwanted data:

- Static files (using `StaticFileTelemetryProcessor`)
- Health check endpoints
- Monitoring endpoints
- Debug/test requests

## Configuration Examples by LogSource

### Console Window Configuration
- Microsoft.Extensions.Logging.Console (if you want only console logging)
- Serilog.Sinks.Console (if you want Serilog console logging)

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj} {NewLine}{Exception}"
        }
      }
    ]
  }
}

```
### File Only Configuration

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "<Path>/Logs/app-.log",
          "rollingInterval": "Day"
        }
      }
    ]
  }
}
```

### Application Insights Only Configuration

```json
{
  "ApplicationInsights": {
    "ConnectionString": "your-connection-string"
  },
  "Serilog": {
    "WriteTo": [
      {
        "Name": "ApplicationInsights"
      }
    ]
  }
}
```

### Both File and Application Insights Configuration

```json
{
  "ApplicationInsights": {
    "ConnectionString": "your-connection-string"
  },
  "Serilog": {
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "<Path>/Logs/app-.log",
          "rollingInterval": "Day"
        }
      },
      {
        "Name": "ApplicationInsights"
      }
    ]
  }
}
```

## Troubleshooting

### Common Issues

1. **Application Insights not receiving logs**: Verify the connection string in appsettings.json
2. **File logs not created**: Check file path permissions and disk space
3. **Missing log entries**: Verify minimum log level configuration
4. **Performance issues**: Consider enabling adaptive sampling for high-traffic applications
5. **Too much telemetry from static files**: Ensure `StaticFileTelemetryProcessor` is registered

### Debugging Configuration

Enable Serilog self-logging to troubleshoot configuration issues:

```csharp
Serilog.Debugging.SelfLog.Enable(Console.Error);
```

### Testing Logger Configuration

Create unit tests to verify your logging configuration:

```csharp
[Test]
public void Logger_ShouldLogInformation()
{
    // Arrange
    var telemetryClient = new Mock<TelemetryClient>();
    var serilogLogger = new Mock<ILogger>();
    var logger = new MasLogger<TestClass>(telemetryClient.Object, serilogLogger.Object);

    // Act
    logger.LogInformation("Test message");

    // Assert
    serilogLogger.Verify(l => l.Information("Test message", It.IsAny<object[]>()), Times.Once);
}

[Test]
public void StaticFileTelemetryProcessor_ShouldFilterStaticFiles()
{
    // Arrange
    var nextProcessor = new Mock<ITelemetryProcessor>();
    var processor = new StaticFileTelemetryProcessor(nextProcessor.Object);
    var request = new RequestTelemetry
    {
        Url = new Uri("https://example.com/static/style.css")
    };

    // Act
    processor.Process(request);

    // Assert - should not call next processor for static files
    nextProcessor.Verify(p => p.Process(It.IsAny<ITelemetry>()), Times.Never);
}
```

## ILogger Guide

### From Microsoft.Extensions.Logging.ILogger

Mas Framework is designed to support standard ILogger:

```csharp
// using ILogger way
private readonly ILogger<MyService> _logger;

public MyService(ILogger<MyService> logger)
{
    _logger = logger;
}

public void DoWork()
{
    _logger.LogInformation("Work started");
}

// New way with IMasLogger
private readonly IMasLogger<MyService> _logger;

public MyService(IMasLogger<MyService> logger)
{
    _logger = logger;
}

public void DoWork()
{
    _logger.LogInformation("Work started");
    
    // Additional capability: Custom events
    _logger.LogEvent("WorkCompleted", 
        new Dictionary<string, string> { { "Service", nameof(MyService) } });
}
```

## Conclusion

The `IMasLogger<T>` provides a powerful, structured logging solution that integrates seamlessly with different types of .NET applications. By following the examples and best practices in this guide, you can implement comprehensive logging that provides valuable insights into your application's behavior and performance.

Key benefits include:
- Unified logging interface across all application types
- Built-in Application Insights integration
- Structured logging capabilities
- Custom event tracking
- Performance optimizations through adaptive sampling and telemetry filtering
- Easy testing and debugging capabilities
- Streamlined configuration through helper extensions
- Reduced telemetry noise through static file filtering