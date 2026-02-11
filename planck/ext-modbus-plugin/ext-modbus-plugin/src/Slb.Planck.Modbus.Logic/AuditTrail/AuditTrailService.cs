using System.Text.Json.Nodes;
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.Logic.AuditTrail;

public class AuditTrailService : IAuditTrailService
{
    private const string CONNECT_SCOPE = "Connect";

    private readonly ILogger _logger;

    public AuditTrailService(ILogger logger)
    {
        _logger = logger.ThrowIfNull<ILogger>(nameof(logger));
    }

    public void LogDeviceCreated(string id, string address, int port)
    {
        var jsonObject = new JsonObject
        {
            { "id", id },
            { "address", address },
            { "port", port }
        };
        var payload = jsonObject.ToString();

        LogAction("ConnectionConfigurationEvent", "DeviceCreated", payload);
    }

    public void LogDeviceStarted(string id)
    {
        var jsonObject = new JsonObject
        {
            { "id", id }
        };
        var payload = jsonObject.ToString();

        LogAction("ConnectionConfigurationEvent", "DeviceStarted", payload);
    }

    public void LogDeviceStopped(string id)
    {
        var jsonObject = new JsonObject
        {
            { "id", id }
        };
        var payload = jsonObject.ToString();

        LogAction("ConnectionConfigurationEvent", "DeviceStopped", payload);
    }

    public void LogDeviceDeleted(string id)
    {
        var jsonObject = new JsonObject
        {
            { "id", id }
        };
        var payload = jsonObject.ToString();

        LogAction("ConnectionConfigurationEvent", "DeviceDeleted", payload);
    }

    private void LogAction(string eventType, string value, string payload)
    {
        _logger.LogInformation($"Tracking Event EventType: {eventType}, Value: Modbus|{value}, PayloadDataJson: {payload}, Scope: {CONNECT_SCOPE}");
    }
}
