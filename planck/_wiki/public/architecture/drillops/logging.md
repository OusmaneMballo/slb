# Logging

## Introduction

The `Slb.Planck.Core.Logging.Library` nuget package is the supported logging library for Planck. It is based on [Serilog](https://serilog.net) and is threadsafe.

The log files:

- Are stored in the following location: `{PLANCK_DATA_DIR}\Services\Logs\{ProcessName}\`. The logger will look for the environment variable `PLANCK_DATA_DIR` as a base directory, otherwise use the local directory the process is running in. Each process will have it's own directory for the log files it creates. The `PLANCK_DATA_DIR` environment variable currently points to: `C:\PlanckData`.
- Have the `.logx` file extension with the format `{ProcessName}-yyyymmdd.logx`
- Are rotated when one of the following conditions are met
  - Reaches 32 MB
  - Reaches end of the day

## Log Format

The logging library follows the structured logging pattern, where each log entry in the file is a JSON object with predefined properties. The log file can be uploaded to a structured log analysis tool like SEQ where you can query by each property.

```json
{
    "@t": "2023-07-14T13:33:53.3037039Z", // timestamp
    "@l": "Debug", // log level (Verbose, Debug, Information, Warning, Error, Fatal)
    "@m": "\"/api/businesses/getActiveWellInfo\"", // message
    "path": "/api/businesses/getActiveWellInfo", // path if rpc
    "trace": "f9a7e3153e7ef359:f641901bce0c871e:f9a7e3153e7ef359", // trace ID
    "status": 200, // http result code
    "method": "POST", // http method
    "duration": 0.0184, // duration the RPC took (ms)
    "corr": "BoaisrBxuc9", // correlation ID
    "caller": "Trajectory", // service that made this call
    "proc": "Businesses" // process that logged this message
}
```

## SEQ

The logging library has support for writing log messages to [SEQ](https://datalust.co/seq) if it is configured. It uses the `Serilog.Sinks.Seq` nugget package to accomplish this. Refer to [seq log aggregation](./../../developer-onboarding/how-to/seq-log-aggregation.md) for more details on how to configure SEQ.

## Usage

### Manually Creating Logger

```cs
var (ILogger Logger, ILogLevelSwitch Switch) = PlanckLoggerFactory.CreateLogger(new Dictionary<string, object> { ["proc"] = "ServiceName" });
```

Creates a logger instance and sets the `proc` property. Every log message will contain the `proc` property which has the value `ServiceName`.

**Note:** Make sure to dispose of the logger once you're done, so that all messages will be flushed to all of the "sinks" (e.g., file, seq).

### Application Library
Most applications within DrillOps use the nuget package `Slb.Planck.Extensions.Application.Library` to bootstrap their service/plugin. The `Setup()` extension method will configure the logger for you, and will add the proper context such as `proc="ServiceName"` to the logger. You don't need to manually configure the logger in this scenario.

```cs
public static class Program
{
  public static void Main(string[] args)
  {
    var builder = PlanckApplication.CreateBuilder(args)
      .Setup( // Setup() will configure the logger for you
        new ComponentInfo[] { 
          new GeneralInfo { Name = "ServiceName" },
          new ServerInfo {
            HttpPort = 12345,                
          },
          new MessagingInfo {                
          }
      });
        
      var app = builder.Build();

      app
        .SetupMiddleware()           
        .Go();
    }
}
```

### Minimum Log Level

The minimum log level is a global setting in the system today. Therefore, each service is responsible for fetching that setting from the `Settings` service, and updating the logger's `ILogLevelSwitch.MinimumLogLevel` property. Since the user can change that property anytime, each service needs to periodically check the value, and update it's state.
